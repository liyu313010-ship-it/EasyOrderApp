import { config } from '../config'

interface RequestOptions extends UniApp.RequestOptions {
  loading?: boolean
  loadingText?: string
}

interface ResponseData<T = any> {
  success: boolean
  message?: string
  data: T
  errors?: string[]
}

class Request {
  private baseUrl: string
  private queue: Set<string>

  constructor() {
    this.baseUrl = config.baseUrl
    this.queue = new Set()
  }

  private getUrl(url: string): string {
    if (url.startsWith('http')) {
      return url
    }
    return `${this.baseUrl}${url}`
  }

  private showLoading(text: string = '加载中...') {
    if (this.queue.size === 0) {
      uni.showLoading({
        title: text,
        mask: true
      })
    }
    this.queue.add('loading')
  }

  private hideLoading() {
    this.queue.delete('loading') // Simplification: in real world might need request ID
    // Better logic: count requests
    this.queue.clear() // Force clear for now or implement counter
    uni.hideLoading()
  }
  
  // Basic counter for loading
  private loadingCount = 0
  private showGlobalLoading(text: string) {
    if (this.loadingCount === 0) {
      uni.showLoading({ title: text, mask: true })
    }
    this.loadingCount++
  }
  
  private hideGlobalLoading() {
    this.loadingCount--
    if (this.loadingCount <= 0) {
      this.loadingCount = 0
      uni.hideLoading()
    }
  }

  request<T>(options: RequestOptions): Promise<T> {
    return new Promise((resolve, reject) => {
      const { url, method = 'GET', data, header = {}, loading = false, loadingText = '加载中' } = options
      
      if (loading) {
        this.showGlobalLoading(loadingText)
      }

      // Token Injection
      const token = uni.getStorageSync(config.tokenKey)
      if (token) {
        header[config.tokenHeader] = `Bearer ${token}`
      }

      uni.request({
        url: this.getUrl(url),
        method,
        data,
        header: {
          'Content-Type': 'application/json',
          ...header
        },
        timeout: config.timeout,
        success: (res) => {
          if (res.statusCode >= 200 && res.statusCode < 300) {
            const raw = res.data as any
            if (raw && typeof raw.success === 'boolean') {
              const result = raw as ResponseData<T>
              if (result.success) {
                resolve(result as unknown as T)
              } else {
                this.handleError(result.message || '业务处理失败')
                reject(result)
              }
              return
            }

            resolve(raw as T)
          } else if (res.statusCode === 401) {
            this.handle401()
            reject(new Error('Unauthorized'))
          } else {
            this.handleError(`请求错误: ${res.statusCode}`)
            reject(res)
          }
        },
        fail: (err) => {
          this.handleError('网络连接失败，请检查网络')
          reject(err)
        },
        complete: () => {
          if (loading) {
            this.hideGlobalLoading()
          }
        }
      })
    })
  }

  private handleError(msg: string) {
    uni.showToast({
      title: msg,
      icon: 'none',
      duration: 2000
    })
  }

  private handle401() {
    uni.removeStorageSync(config.tokenKey)
    uni.showToast({
      title: '登录已过期，请重新登录',
      icon: 'none'
    })
    setTimeout(() => {
      uni.reLaunch({
        url: '/pages/login/login'
      })
    }, 1500)
  }

  get<T>(url: string, data?: any, options?: Omit<RequestOptions, 'url' | 'method' | 'data'>): Promise<T> {
    return this.request<T>({ url, method: 'GET', data, ...options })
  }

  post<T>(url: string, data?: any, options?: Omit<RequestOptions, 'url' | 'method' | 'data'>): Promise<T> {
    return this.request<T>({ url, method: 'POST', data, ...options })
  }

  put<T>(url: string, data?: any, options?: Omit<RequestOptions, 'url' | 'method' | 'data'>): Promise<T> {
    return this.request<T>({ url, method: 'PUT', data, ...options })
  }

  delete<T>(url: string, data?: any, options?: Omit<RequestOptions, 'url' | 'method' | 'data'>): Promise<T> {
    return this.request<T>({ url, method: 'DELETE', data, ...options })
  }
}

export const http = new Request()

export default http

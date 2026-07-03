const configuredBaseUrl = import.meta.env.VITE_API_BASE_URL?.trim()

let baseUrl = configuredBaseUrl || '/api'

// #ifdef MP-WEIXIN
baseUrl = import.meta.env.VITE_MP_API_BASE_URL?.trim() || 'http://127.0.0.1:5000/api'
// #endif

export const config = {
  baseUrl,
  assetBaseUrl: baseUrl.replace(/\/api\/?$/, ''),
    
  // Timeout for requests (ms)
  timeout: 10000,
  
  // Header key for auth token
  tokenHeader: 'Authorization',
  
  // Storage key for auth token
  tokenKey: 'token'
}

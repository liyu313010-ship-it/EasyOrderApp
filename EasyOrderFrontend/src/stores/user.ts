import { defineStore } from 'pinia'
import { ref } from 'vue'
import { authApi } from '../api'

export const useUserStore = defineStore('user', () => {
  const token = ref<string>('')
  const userId = ref<number>(0)
  const username = ref<string>('')
  const avatarUrl = ref<string>('')
  const role = ref<string>('User')
  const isLoggedIn = ref<boolean>(false)

  const login = async (usernameParam: string, password: string) => {
    try {
      const response = await authApi.login(usernameParam, password)
      if (response.success && response.data) {
        token.value = response.data.token
        userId.value = response.data.userId
        username.value = response.data.username
        avatarUrl.value = response.data.avatarUrl || ''
        role.value = response.data.role || 'User'
        isLoggedIn.value = true
        uni.setStorageSync('token', response.data.token)
        uni.setStorageSync('userId', response.data.userId)
        uni.setStorageSync('username', response.data.username)
        uni.setStorageSync('avatarUrl', response.data.avatarUrl || '')
        uni.setStorageSync('role', role.value)
        return true
      }
      return false
    } catch (error) {
      console.error('Login error:', error)
      return false
    }
  }

  const register = async (usernameParam: string, password: string, email: string, phone: string) => {
    try {
      const response = await authApi.register(usernameParam, password, email, phone)
      if (response.success && response.data) {
        token.value = response.data.token
        userId.value = response.data.userId
        username.value = response.data.username
        avatarUrl.value = response.data.avatarUrl || ''
        role.value = response.data.role || 'User'
        isLoggedIn.value = true
        uni.setStorageSync('token', response.data.token)
        uni.setStorageSync('userId', response.data.userId)
        uni.setStorageSync('username', response.data.username)
        uni.setStorageSync('avatarUrl', response.data.avatarUrl || '')
        uni.setStorageSync('role', role.value)
        return true
      }
      return false
    } catch (error) {
      console.error('Register error:', error)
      return false
    }
  }

  const wechatLogin = async (code: string) => {
    try {
      const response = await authApi.wechatLogin(code)
      if (response.success && response.data) {
        token.value = response.data.token
        userId.value = response.data.userId
        username.value = response.data.username
        avatarUrl.value = response.data.avatarUrl || ''
        role.value = response.data.role || 'User'
        isLoggedIn.value = true
        uni.setStorageSync('token', response.data.token)
        uni.setStorageSync('userId', response.data.userId)
        uni.setStorageSync('username', response.data.username)
        uni.setStorageSync('avatarUrl', response.data.avatarUrl || '')
        uni.setStorageSync('role', role.value)
        return true
      }
      return false
    } catch (error) {
      console.error('WeChat login error:', error)
      return false
    }
  }

  const logout = () => {
    token.value = ''
    userId.value = 0
    username.value = ''
    avatarUrl.value = ''
    role.value = 'User'
    isLoggedIn.value = false
    uni.removeStorageSync('token')
    uni.removeStorageSync('userId')
    uni.removeStorageSync('username')
    uni.removeStorageSync('avatarUrl')
    uni.removeStorageSync('role')
  }

  const initFromStorage = () => {
    const storedToken = uni.getStorageSync('token')
    const storedUserId = uni.getStorageSync('userId')
    const storedUsername = uni.getStorageSync('username')
    const storedAvatarUrl = uni.getStorageSync('avatarUrl')
    const storedRole = uni.getStorageSync('role')
    
    if (storedToken) {
      token.value = storedToken
      userId.value = storedUserId || 0
      username.value = storedUsername || ''
      avatarUrl.value = storedAvatarUrl || ''
      // 兼容升级前已持久化的管理员会话；下次登录后由后端 Role 覆盖。
      role.value = storedRole || (storedUsername === 'admin' ? 'Admin' : 'User')
      isLoggedIn.value = true
    }
  }

  const updateState = (data: { avatarUrl?: string }) => {
    if (data.avatarUrl !== undefined) {
      avatarUrl.value = data.avatarUrl
      uni.setStorageSync('avatarUrl', data.avatarUrl)
    }
  }

  return {
    token,
    userId,
    username,
    avatarUrl,
    role,
    isLoggedIn,
    login,
    register,
    wechatLogin,
    logout,
    initFromStorage,
    updateState
  }
}, {
  persist: true
})

import { defineStore } from 'pinia'
import { ref } from 'vue'
import { authApi } from '../api'

export const useUserStore = defineStore('user', () => {
  const token = ref<string>('')
  const userId = ref<number>(0)
  const username = ref<string>('')
  const avatarUrl = ref<string>('')
  const isLoggedIn = ref<boolean>(false)

  const login = async (usernameParam: string, password: string) => {
    try {
      const response = await authApi.login(usernameParam, password)
      if (response.success && response.data) {
        token.value = response.data.token
        userId.value = response.data.userId
        username.value = response.data.username
        avatarUrl.value = response.data.avatarUrl || ''
        isLoggedIn.value = true
        uni.setStorageSync('token', response.data.token)
        uni.setStorageSync('userId', response.data.userId)
        uni.setStorageSync('username', response.data.username)
        uni.setStorageSync('avatarUrl', response.data.avatarUrl || '')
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
        isLoggedIn.value = true
        uni.setStorageSync('token', response.data.token)
        uni.setStorageSync('userId', response.data.userId)
        uni.setStorageSync('username', response.data.username)
        uni.setStorageSync('avatarUrl', response.data.avatarUrl || '')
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
        isLoggedIn.value = true
        uni.setStorageSync('token', response.data.token)
        uni.setStorageSync('userId', response.data.userId)
        uni.setStorageSync('username', response.data.username)
        uni.setStorageSync('avatarUrl', response.data.avatarUrl || '')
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
    isLoggedIn.value = false
    uni.removeStorageSync('token')
    uni.removeStorageSync('userId')
    uni.removeStorageSync('username')
    uni.removeStorageSync('avatarUrl')
  }

  const initFromStorage = () => {
    const storedToken = uni.getStorageSync('token')
    const storedUserId = uni.getStorageSync('userId')
    const storedUsername = uni.getStorageSync('username')
    const storedAvatarUrl = uni.getStorageSync('avatarUrl')
    
    if (storedToken) {
      token.value = storedToken
      userId.value = storedUserId || 0
      username.value = storedUsername || ''
      avatarUrl.value = storedAvatarUrl || ''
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

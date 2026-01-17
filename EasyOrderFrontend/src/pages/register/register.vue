<template>
  <view class="register-page">
    <view class="register-content">
      <view class="logo-section">
        <view class="logo">
          <text class="logo-emoji">🍽️</text>
        </view>
        <text class="app-name">易点餐</text>
        <text class="app-slogan">美味即刻送达</text>
      </view>

      <view class="register-form card">
        <view class="form-item">
          <text class="form-label">用户名</text>
          <input class="form-input" v-model="username" placeholder="请输入用户名" />
        </view>

        <view class="form-item">
          <text class="form-label">密码</text>
          <input class="form-input" v-model="password" type="password" placeholder="请输入密码" />
        </view>

        <view class="form-item">
          <text class="form-label">邮箱</text>
          <input class="form-input" v-model="email" type="text" placeholder="请输入邮箱" />
        </view>

        <view class="form-item">
          <text class="form-label">手机</text>
          <input class="form-input" v-model="phone" type="number" placeholder="请输入手机号" />
        </view>

        <button class="btn btn-primary btn-block" :class="{ disabled: loading }" :disabled="loading" @click="handleRegister">
          {{ loading ? '注册中...' : '注册' }}
        </button>

        <view class="form-footer">
          <text class="footer-link" @click="goToLogin">已有账号？去登录</text>
        </view>
      </view>
    </view>
  </view>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useUserStore } from '../../stores/user'

const userStore = useUserStore()

const username = ref('')
const password = ref('')
const email = ref('')
const phone = ref('')
const loading = ref(false)

const handleRegister = async () => {
  if (!username.value || !password.value || !email.value || !phone.value) {
    uni.showToast({ title: '请完整填写信息', icon: 'none' })
    return
  }

  loading.value = true
  try {
    const success = await userStore.register(username.value, password.value, email.value, phone.value)
    if (success) {
      uni.showToast({ title: '注册成功', icon: 'success' })
      setTimeout(() => {
        uni.navigateBack()
      }, 1200)
    } else {
      uni.showToast({ title: '注册失败', icon: 'none' })
    }
  } catch (e) {
    uni.showToast({ title: '注册失败，请重试', icon: 'none' })
  } finally {
    loading.value = false
  }
}

const goToLogin = () => {
  uni.navigateTo({ url: '/pages/login/login' })
}
</script>

<style scoped>
.register-page {
  min-height: 100vh;
  background: linear-gradient(180deg, #FFF5F0 0%, #FFFFFF 100%);
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 60rpx 30rpx;
}

.register-content {
  width: 100%;
  max-width: 600rpx;
}

.logo-section {
  display: flex;
  flex-direction: column;
  align-items: center;
  margin-bottom: 60rpx;
}

.logo {
  width: 160rpx;
  height: 160rpx;
  border-radius: 50%;
  border: 8rpx solid rgba(255, 107, 53, 0.2);
  margin-bottom: 30rpx;
  box-shadow: 0 10rpx 40rpx rgba(255, 107, 53, 0.2);
  background: rgba(255, 107, 53, 0.08);
  display: flex;
  align-items: center;
  justify-content: center;
}

.logo-emoji {
  font-size: 72rpx;
}

.app-name {
  font-size: 48rpx;
  font-weight: bold;
  color: #FF6B35;
  margin-bottom: 10rpx;
}

.app-slogan {
  font-size: 28rpx;
  color: #999;
}

.card {
  background: white;
  border-radius: 20rpx;
  padding: 50rpx 40rpx;
  box-shadow: 0 8rpx 30rpx rgba(0, 0, 0, 0.08);
}

.form-item {
  margin-bottom: 30rpx;
}

.form-label {
  display: block;
  font-size: 28rpx;
  color: #666;
  margin-bottom: 15rpx;
}

.form-input {
  width: 100%;
  height: 90rpx;
  padding: 0 30rpx;
  border: 2rpx solid #E0E0E0;
  border-radius: 15rpx;
  font-size: 30rpx;
  background: white;
}

.form-input:focus {
  border-color: #FF6B35;
}

.btn {
  height: 90rpx;
  border-radius: 45rpx;
  font-size: 32rpx;
  font-weight: bold;
  margin-top: 20rpx;
}

.btn.disabled {
  opacity: 0.5;
  pointer-events: none;
}

.form-footer {
  display: flex;
  align-items: center;
  justify-content: center;
  margin-top: 40rpx;
}

.footer-link {
  font-size: 26rpx;
  color: #FF6B35;
  padding: 0 20rpx;
}
</style>

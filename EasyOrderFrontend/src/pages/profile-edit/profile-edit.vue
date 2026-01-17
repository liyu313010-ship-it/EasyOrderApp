<template>
  <view class="container">
    <view class="form-group card">
      <view class="form-item">
        <text class="label">手机号</text>
        <input class="input" v-model="form.phone" placeholder="请输入手机号" />
      </view>
      <view class="form-item">
        <text class="label">邮箱</text>
        <input class="input" v-model="form.email" placeholder="请输入邮箱" />
      </view>
    </view>
    
    <button class="btn btn-primary submit-btn" @click="submit" :loading="loading">保存修改</button>
  </view>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { userApi } from '../../api'
import { useUserStore } from '../../stores/user'

const userStore = useUserStore()
userStore.initFromStorage()
const loading = ref(false)
const form = ref({
  phone: '',
  email: ''
})

onMounted(async () => {
  if (!userStore.isLoggedIn) {
    uni.redirectTo({ url: '/pages/login/login' })
    return
  }
  await loadProfile()
})

const loadProfile = async () => {
  try {
    const res = await userApi.getProfile()
    if (res.success && res.data) {
      form.value.phone = res.data.phone || ''
      form.value.email = res.data.email || ''
    }
  } catch (e) {
    // Fail silently if getProfile is not implemented yet or fails
    console.log('Load profile failed', e)
  }
}

const submit = async () => {
  loading.value = true
  try {
    const res = await userApi.updateProfile(form.value)
    if (res.success) {
      uni.showToast({ title: '修改成功', icon: 'success' })
      setTimeout(() => {
        uni.navigateBack()
      }, 1500)
    } else {
      uni.showToast({ title: res.message || '修改失败', icon: 'none' })
    }
  } catch (e) {
    uni.showToast({ title: '修改失败', icon: 'none' })
  } finally {
    loading.value = false
  }
}
</script>

<style scoped>
.container {
  min-height: 100vh;
  background: #f5f5f5;
  padding: 20rpx;
}

.card {
  background: white;
  border-radius: 20rpx;
  padding: 0 30rpx;
  margin-bottom: 40rpx;
}

.form-item {
  display: flex;
  align-items: center;
  padding: 30rpx 0;
  border-bottom: 1rpx solid #f0f0f0;
}

.form-item:last-child {
  border-bottom: none;
}

.label {
  width: 160rpx;
  font-size: 30rpx;
  color: #333;
}

.input {
  flex: 1;
  font-size: 30rpx;
  color: #333;
}

.submit-btn {
  margin-top: 60rpx;
}
</style>
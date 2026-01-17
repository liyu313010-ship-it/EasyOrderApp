<template>
  <view class="page">
    <view class="card">
      <text class="title">发票</text>
      <text class="subtitle">开票信息（云端保存）</text>
    </view>

    <view class="card">
      <view class="form-item">
        <text class="label">发票抬头</text>
        <input class="input" v-model="form.title" placeholder="个人/公司名称" />
      </view>
      <view class="form-item">
        <text class="label">税号</text>
        <input class="input" v-model="form.taxNo" placeholder="公司税号（选填）" />
      </view>
      <view class="form-item">
        <text class="label">邮箱</text>
        <input class="input" v-model="form.email" placeholder="用于接收电子发票" />
      </view>
      <button class="btn btn-primary btn-block" :disabled="loading" @click="save">
        {{ loading ? '保存中...' : '保存' }}
      </button>
    </view>

    <view class="card">
      <text class="section">当前信息</text>
      <text class="line">抬头：{{ saved.title || '-' }}</text>
      <text class="line">税号：{{ saved.taxNo || '-' }}</text>
      <text class="line">邮箱：{{ saved.email || '-' }}</text>
    </view>
  </view>
</template>

<script setup lang="ts">
import { reactive, ref } from 'vue'
import { invoiceApi } from '../../api'
import { useUserStore } from '../../stores/user'

const userStore = useUserStore()
userStore.initFromStorage()

const loading = ref(false)
const saved = ref<any>({})
const form = reactive({ title: '', taxNo: '', email: '' })

const load = async () => {
  if (!userStore.isLoggedIn) {
    uni.showToast({ title: '请先登录', icon: 'none' })
    return
  }
  loading.value = true
  try {
    const res = await invoiceApi.getMine()
    if (res.success && res.data) {
      saved.value = res.data
      form.title = res.data.title || ''
      form.taxNo = res.data.taxNo || ''
      form.email = res.data.email || ''
    }
  } catch {
  } finally {
    loading.value = false
  }
}

const save = async () => {
  if (!form.title || !form.email) {
    uni.showToast({ title: '请填写抬头与邮箱', icon: 'none' })
    return
  }
  loading.value = true
  try {
    const res = await invoiceApi.save({ title: form.title, taxNo: form.taxNo, email: form.email })
    if (res.success && res.data) {
      saved.value = res.data
      uni.showToast({ title: '已保存', icon: 'success' })
    }
  } catch {
    uni.showToast({ title: '保存失败', icon: 'none' })
  } finally {
    loading.value = false
  }
}

load()
</script>

<style scoped>
.page {
  min-height: 100vh;
  background: #f5f5f5;
  padding: 20rpx 30rpx;
}
.card {
  background: #fff;
  border-radius: 20rpx;
  padding: 30rpx;
  margin-bottom: 20rpx;
  box-shadow: 0 4rpx 15rpx rgba(0, 0, 0, 0.05);
}
.title {
  display: block;
  font-size: 34rpx;
  font-weight: bold;
  color: #333;
}
.subtitle {
  display: block;
  margin-top: 10rpx;
  font-size: 26rpx;
  color: #666;
}
.form-item {
  margin-bottom: 18rpx;
}
.label {
  display: block;
  font-size: 26rpx;
  color: #666;
  margin-bottom: 10rpx;
}
.input {
  width: 100%;
  height: 80rpx;
  padding: 0 20rpx;
  border: 2rpx solid #E0E0E0;
  border-radius: 15rpx;
  font-size: 28rpx;
  background: white;
}
.section {
  display: block;
  font-size: 28rpx;
  font-weight: bold;
  color: #333;
  margin-bottom: 10rpx;
}
.line {
  display: block;
  margin-top: 8rpx;
  font-size: 26rpx;
  color: #666;
}
</style>

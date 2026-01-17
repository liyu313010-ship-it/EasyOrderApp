<template>
  <view class="page">
    <view class="card">
      <text class="title">订单统计</text>
      <text class="subtitle">按状态统计最近订单</text>
    </view>

    <view class="card grid">
      <view class="stat">
        <text class="num">{{ stats.total }}</text>
        <text class="label">全部</text>
      </view>
      <view class="stat">
        <text class="num">{{ stats.pending }}</text>
        <text class="label">待结算</text>
      </view>
      <view class="stat">
        <text class="num">{{ stats.paid }}</text>
        <text class="label">已支付</text>
      </view>
    </view>

    <view class="card">
      <button class="btn btn-primary btn-block" :disabled="loading" @click="load">
        {{ loading ? '加载中...' : '刷新统计' }}
      </button>
    </view>
  </view>
</template>

<script setup lang="ts">
import { reactive, ref } from 'vue'
import { useUserStore } from '../../stores/user'
import { orderApi } from '../../api'

const userStore = useUserStore()
userStore.initFromStorage()

const loading = ref(false)
const stats = reactive({ total: 0, pending: 0, paid: 0 })

const load = async () => {
  if (!userStore.isLoggedIn) {
    uni.showToast({ title: '请先登录', icon: 'none' })
    return
  }
  loading.value = true
  try {
    const res = await orderApi.getOrdersByUserId(userStore.userId)
    if (res.success && res.data) {
      const orders = res.data
      stats.total = orders.length
      stats.pending = orders.filter((o) => o.status === 'Submitted').length
      stats.paid = orders.filter((o) => o.status === 'Paid').length
    }
  } catch (e) {
    uni.showToast({ title: '加载失败', icon: 'none' })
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
.grid {
  display: flex;
  gap: 20rpx;
}
.stat {
  flex: 1;
  background: #FFF5F0;
  border-radius: 18rpx;
  padding: 24rpx 10rpx;
  text-align: center;
}
.num {
  display: block;
  font-size: 44rpx;
  font-weight: bold;
  color: #FF6B35;
}
.label {
  display: block;
  margin-top: 6rpx;
  font-size: 26rpx;
  color: #666;
}
</style>

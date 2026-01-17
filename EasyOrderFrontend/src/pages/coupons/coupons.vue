<template>
  <view class="page">
    <view class="card">
      <text class="title">优惠券</text>
      <text class="subtitle">可用优惠券与使用状态</text>
    </view>

    <view class="card">
      <view v-if="coupons.length === 0" class="empty">
        <text class="empty-text">暂无优惠券</text>
      </view>
      <view v-else class="list">
        <view v-for="c in coupons" :key="c.id" class="coupon">
          <view class="left">
            <text class="amount">¥{{ c.amount }}</text>
            <text class="desc">{{ c.title }}</text>
            <text class="desc2">满 {{ c.minSpend }} 可用</text>
          </view>
          <view class="right">
            <text class="time">有效期至：{{ c.expireAt }}</text>
            <text class="status" :class="{ used: c.used }">{{ c.used ? '已使用' : '可使用' }}</text>
          </view>
        </view>
      </view>
    </view>

    <view class="card">
      <button class="btn btn-primary btn-block" :disabled="loading" @click="load">
        {{ loading ? '加载中...' : '刷新' }}
      </button>
    </view>
  </view>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { couponApi, type UserCoupon } from '../../api'
import { useUserStore } from '../../stores/user'

const userStore = useUserStore()
userStore.initFromStorage()

const loading = ref(false)
const coupons = ref<UserCoupon[]>([])

const load = async () => {
  if (!userStore.isLoggedIn) {
    uni.showToast({ title: '请先登录', icon: 'none' })
    return
  }
  loading.value = true
  try {
    const res = await couponApi.getMine()
    if (res.success && res.data) coupons.value = res.data
  } catch {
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
.coupon {
  display: flex;
  justify-content: space-between;
  padding: 22rpx 0;
  border-bottom: 1rpx solid #f0f0f0;
}
.coupon:last-child {
  border-bottom: none;
}
.amount {
  display: block;
  font-size: 40rpx;
  font-weight: bold;
  color: #FF6B35;
}
.desc {
  display: block;
  margin-top: 6rpx;
  font-size: 26rpx;
  color: #666;
}
.desc2 {
  display: block;
  margin-top: 6rpx;
  font-size: 24rpx;
  color: #999;
}
.right {
  text-align: right;
}
.time {
  display: block;
  font-size: 24rpx;
  color: #999;
}
.status {
  display: block;
  margin-top: 10rpx;
  font-size: 26rpx;
  color: #4CAF50;
  font-weight: bold;
}
.status.used {
  color: #999;
}
.empty {
  padding: 40rpx 0;
  text-align: center;
}
.empty-text {
  color: #999;
}
</style>

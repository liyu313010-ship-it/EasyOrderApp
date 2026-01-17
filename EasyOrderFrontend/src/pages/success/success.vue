<template>
  <view class="success-page">
    <view class="success-content">
      <view class="success-icon-wrapper">
        <text class="success-icon">✓</text>
      </view>
      
      <text class="success-title">支付成功</text>
      <text class="success-desc">感谢您的订购，请耐心等待</text>
      
      <view class="order-info-card card">
        <view class="info-row">
          <text class="info-label">订单号</text>
          <text class="info-value">{{ orderNumber }}</text>
        </view>
        <view class="info-row">
          <text class="info-label">支付金额</text>
          <text class="info-value amount">¥{{ amount }}</text>
        </view>
        <view class="info-row">
          <text class="info-label">支付时间</text>
          <text class="info-value">{{ paymentTime }}</text>
        </view>
      </view>

      <view class="tips-section">
        <text class="tips-title">温馨提示</text>
        <text class="tips-item">• 请保留订单信息，以便查询</text>
        <text class="tips-item">• 餐品正在准备中，请耐心等待</text>
        <text class="tips-item">• 如有疑问，请联系服务员</text>
      </view>

      <view class="action-buttons">
        <button class="btn btn-outline btn-block" @click="viewOrders">查看订单</button>
        <button class="btn btn-primary btn-block" @click="goToMenu">继续点餐</button>
      </view>
    </view>
  </view>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { onLoad } from '@dcloudio/uni-app'
import { orderApi } from '../../api'
import { useUserStore } from '../../stores/user'

const orderNumber = ref('')
const amount = ref('0.00')
const paymentTime = ref('')

const userStore = useUserStore()

onLoad(async (options: any) => {
  userStore.initFromStorage()
  const orderId = options.orderId ? Number(options.orderId) : 0
  if (!orderId) {
    paymentTime.value = formatTime(new Date())
    return
  }

  try {
    const res = await orderApi.getOrderById(orderId)
    if (res.success && res.data) {
      orderNumber.value = res.data.orderNumber
      amount.value = Number(res.data.finalAmount).toFixed(2)
      paymentTime.value = res.data.paidAt ? formatTime(new Date(res.data.paidAt)) : formatTime(new Date())
      return
    }
  } catch {}

  orderNumber.value = `#${orderId}`
  paymentTime.value = formatTime(new Date())
})

const formatTime = (date: Date) => {
  const year = date.getFullYear()
  const month = String(date.getMonth() + 1).padStart(2, '0')
  const day = String(date.getDate()).padStart(2, '0')
  const hours = String(date.getHours()).padStart(2, '0')
  const minutes = String(date.getMinutes()).padStart(2, '0')
  const seconds = String(date.getSeconds()).padStart(2, '0')
  return `${year}-${month}-${day} ${hours}:${minutes}:${seconds}`
}

const viewOrders = () => {
  uni.switchTab({
    url: '/pages/order/order'
  })
}

const goToMenu = () => {
  uni.switchTab({
    url: '/pages/menu/menu'
  })
}
</script>

<style scoped>
.success-page {
  min-height: 100vh;
  background: linear-gradient(180deg, #FFF5F0 0%, #FFFFFF 100%);
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 60rpx 30rpx;
}

.success-content {
  width: 100%;
  max-width: 600rpx;
  display: flex;
  flex-direction: column;
  align-items: center;
}

.success-icon-wrapper {
  width: 200rpx;
  height: 200rpx;
  background: linear-gradient(135deg, #4CAF50 0%, #8BC34A 100%);
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  margin-bottom: 40rpx;
  box-shadow: 0 10rpx 40rpx rgba(76, 175, 80, 0.3);
  animation: scaleIn 0.5s ease-out;
}

@keyframes scaleIn {
  0% {
    transform: scale(0);
    opacity: 0;
  }
  50% {
    transform: scale(1.1);
  }
  100% {
    transform: scale(1);
    opacity: 1;
  }
}

.success-icon {
  font-size: 120rpx;
  color: white;
  font-weight: bold;
  line-height: 1;
}

.success-title {
  font-size: 48rpx;
  font-weight: bold;
  color: #333;
  margin-bottom: 15rpx;
}

.success-desc {
  font-size: 28rpx;
  color: #999;
  margin-bottom: 50rpx;
}

.card {
  width: 100%;
  background: white;
  border-radius: 20rpx;
  padding: 40rpx 30rpx;
  box-shadow: 0 8rpx 30rpx rgba(0, 0, 0, 0.08);
  margin-bottom: 40rpx;
}

.order-info-card {
  width: 100%;
}

.info-row {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 20rpx 0;
  border-bottom: 1rpx solid #f5f5f5;
}

.info-row:last-child {
  border-bottom: none;
}

.info-label {
  font-size: 28rpx;
  color: #666;
}

.info-value {
  font-size: 30rpx;
  color: #333;
  font-weight: bold;
}

.info-value.amount {
  font-size: 40rpx;
  color: #FF6B35;
}

.tips-section {
  width: 100%;
  background: #FFF9E6;
  border-radius: 20rpx;
  padding: 30rpx;
  margin-bottom: 50rpx;
  border-left: 6rpx solid #FFB84D;
}

.tips-title {
  display: block;
  font-size: 30rpx;
  font-weight: bold;
  color: #FFB84D;
  margin-bottom: 20rpx;
}

.tips-item {
  display: block;
  font-size: 26rpx;
  color: #666;
  line-height: 1.8;
  margin-bottom: 10rpx;
}

.action-buttons {
  width: 100%;
  display: flex;
  flex-direction: column;
  gap: 20rpx;
}

.btn {
  height: 90rpx;
  border-radius: 45rpx;
  font-size: 32rpx;
  font-weight: bold;
  display: flex;
  align-items: center;
  justify-content: center;
}

.btn-outline {
  background: transparent;
  border: 3rpx solid #FF6B35;
  color: #FF6B35;
}

.btn-primary {
  background: linear-gradient(135deg, #FF6B35 0%, #FF8C61 100%);
  color: white;
  box-shadow: 0 8rpx 25rpx rgba(255, 107, 53, 0.3);
}
</style>

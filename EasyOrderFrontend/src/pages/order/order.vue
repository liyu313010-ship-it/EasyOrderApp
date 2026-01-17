<template>
  <view class="order-page">
    <view v-if="loading" class="loading">
      <text>加载中...</text>
    </view>

    <view v-else>
      <view v-if="orders.length === 0" class="empty-orders">
        <text class="empty-icon">📋</text>
        <text class="empty-text">暂无订单</text>
        <button class="btn btn-primary" @click="goToMenu">去点餐</button>
      </view>

      <view v-else class="orders-list">
        <view 
          v-for="order in orders" 
          :key="order.id" 
          class="order-card card"
          @click="goToOrderDetail(order.id)"
        >
          <view class="order-header">
            <text class="order-number">订单号: {{ order.orderNumber }}</text>
            <view class="order-status" :class="getStatusClass(order.status)">
              {{ getStatusText(order.status) }}
            </view>
          </view>

          <view class="order-items-preview">
            <view 
              v-for="item in order.orderItems.slice(0, 3)" 
              :key="item.id"
              class="preview-item"
            >
              <image class="preview-image" :src="item.menuItemImage" mode="aspectFill"></image>
            </view>
            <view v-if="order.orderItems.length > 3" class="preview-more">
              <text class="more-text">+{{ order.orderItems.length - 3 }}</text>
            </view>
          </view>

          <view class="order-info">
            <text class="info-item">桌号: {{ order.tableNumber }}（{{ order.peopleCount || 1 }}人）</text>
            <text class="info-item">下单时间: {{ formatTime(order.createdAt) }}</text>
          </view>

          <view class="order-footer">
            <text class="order-total">¥{{ order.finalAmount }}</text>
            <view class="action-buttons">
              <view v-if="order.status === 'Submitted'" class="action-btn" @click.stop="goToPayment(order.id)">
                <text class="action-text">去结算</text>
              </view>
              <view v-if="canInvoice(order)" class="action-btn outline" @click.stop="goToInvoice(order.id)">
                <text class="action-text outline-text">开发票</text>
              </view>
              <view v-if="order.status === 'Paid' || order.status === 'Completed'" class="action-btn outline" @click.stop="goToReview(order.id)">
                <text class="action-text outline-text">去评价</text>
              </view>
            </view>
          </view>
        </view>
      </view>
    </view>
  </view>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { onShow } from '@dcloudio/uni-app'
import { useUserStore } from '../../stores/user'
import { orderApi, type Order } from '../../api'

const userStore = useUserStore()

const loading = ref(false)
const orders = ref<Order[]>([])

onMounted(async () => {
  userStore.initFromStorage()
  
  if (!userStore.isLoggedIn) {
    uni.showModal({
      title: '提示',
      content: '请先登录',
      success: (res) => {
        if (res.confirm) {
          uni.navigateTo({
            url: '/pages/login/login'
          })
        }
      }
    })
    return
  }

  await loadOrders()
})

onShow(() => {
  userStore.initFromStorage()
  if (userStore.isLoggedIn) loadOrders()
})

const loadOrders = async () => {
  try {
    loading.value = true
    const response = await orderApi.getOrdersByUserId(userStore.userId)
    if (response.success && response.data) {
      orders.value = response.data
    }
  } catch (error) {
    console.error('Load orders error:', error)
    uni.showToast({
      title: '加载订单失败',
      icon: 'none'
    })
  } finally {
    loading.value = false
  }
}

const getStatusClass = (status: string) => {
  const statusMap: any = {
    'Submitted': 'status-pending',
    'Paid': 'status-paid',
    'Preparing': 'status-preparing',
    'Ready': 'status-ready',
    'Completed': 'status-completed',
    'Cancelled': 'status-cancelled'
  }
  return statusMap[status] || ''
}

const getStatusText = (status: string) => {
  const statusMap: any = {
    'Submitted': '待结算',
    'Paid': '已支付',
    'Preparing': '制作中',
    'Ready': '待取餐',
    'Completed': '已完成',
    'Cancelled': '已取消'
  }
  return statusMap[status] || status
}

const formatTime = (time: string) => {
  const date = new Date(time)
  const year = date.getFullYear()
  const month = String(date.getMonth() + 1).padStart(2, '0')
  const day = String(date.getDate()).padStart(2, '0')
  const hours = String(date.getHours()).padStart(2, '0')
  const minutes = String(date.getMinutes()).padStart(2, '0')
  return `${year}-${month}-${day} ${hours}:${minutes}`
}

const goToMenu = () => {
  uni.switchTab({
    url: '/pages/menu/menu'
  })
}

const goToOrderDetail = (orderId: number) => {
  uni.navigateTo({
    url: `/pages/order-detail/order-detail?id=${orderId}`
  })
}

const canInvoice = (o: Order) => {
  if (!o) return false
  if (o.invoiceTitle) return false
  return o.status === 'Paid' || o.status === 'Served' || o.status === 'Completed'
}

const goToInvoice = (orderId: number) => {
  uni.navigateTo({
    url: `/pages/order-detail/order-detail?id=${orderId}&openInvoice=1`
  })
}

const goToPayment = (orderId: number) => {
  uni.navigateTo({
    url: `/pages/payment/payment?orderId=${orderId}`
  })
}

const goToReview = (orderId: number) => {
  uni.navigateTo({
    url: `/pages/review/review?orderId=${orderId}`
  })
}
</script>

<style scoped>
.order-page {
  min-height: 100vh;
  background: #f5f5f5;
  padding: 20rpx 30rpx;
}

.loading {
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 100rpx;
  color: #999;
  font-size: 28rpx;
}

.empty-orders {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding: 200rpx 60rpx;
}

.empty-icon {
  font-size: 150rpx;
  margin-bottom: 30rpx;
  opacity: 0.3;
}

.empty-text {
  font-size: 32rpx;
  color: #999;
  margin-bottom: 60rpx;
}

.orders-list {
  display: flex;
  flex-direction: column;
  gap: 20rpx;
}

.order-card {
  padding: 30rpx;
}

.order-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 25rpx;
  padding-bottom: 20rpx;
  border-bottom: 1rpx solid #f0f0f0;
}

.order-number {
  font-size: 28rpx;
  color: #666;
}

.order-status {
  padding: 8rpx 20rpx;
  border-radius: 20rpx;
  font-size: 24rpx;
  font-weight: bold;
}

.status-pending {
  background: #FFF3E0;
  color: #FF9800;
}

.status-paid {
  background: #E8F5E9;
  color: #4CAF50;
}

.status-preparing {
  background: #E3F2FD;
  color: #2196F3;
}

.status-ready {
  background: #F3E5F5;
  color: #9C27B0;
}

.status-completed {
  background: #ECEFF1;
  color: #607D8B;
}

.status-cancelled {
  background: #FFEBEE;
  color: #F44336;
}

.order-items-preview {
  display: flex;
  align-items: center;
  margin-bottom: 25rpx;
}

.preview-item {
  width: 100rpx;
  height: 100rpx;
  margin-right: 15rpx;
  border-radius: 10rpx;
  overflow: hidden;
  flex-shrink: 0;
}

.preview-image {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.preview-more {
  width: 100rpx;
  height: 100rpx;
  background: linear-gradient(135deg, #FF6B35 0%, #FF8C61 100%);
  border-radius: 10rpx;
  display: flex;
  align-items: center;
  justify-content: center;
  flex-shrink: 0;
}

.more-text {
  font-size: 28rpx;
  color: white;
  font-weight: bold;
}

.order-info {
  display: flex;
  flex-direction: column;
  margin-bottom: 25rpx;
}

.info-item {
  font-size: 26rpx;
  color: #999;
  margin-bottom: 10rpx;
}

.order-footer {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding-top: 20rpx;
  border-top: 1rpx solid #f0f0f0;
}

.order-total {
  font-size: 40rpx;
  font-weight: bold;
  color: #FF6B35;
}

.action-buttons {
  display: flex;
  gap: 15rpx;
}

.action-btn {
  padding: 15rpx 40rpx;
  background: linear-gradient(135deg, #FF6B35 0%, #FF8C61 100%);
  border-radius: 30rpx;
}

.action-btn.outline {
  background: transparent;
  border: 2rpx solid #FF6B35;
  padding: 13rpx 38rpx; /* Compensate for border */
}

.action-text {
  font-size: 28rpx;
  color: white;
  font-weight: bold;
}

.outline-text {
  color: #FF6B35;
}
</style>

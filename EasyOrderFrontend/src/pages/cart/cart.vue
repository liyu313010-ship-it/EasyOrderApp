<template>
  <view class="cart-page">
    <view v-if="cartItems.length === 0" class="empty-cart">
      <text class="empty-icon">🛒</text>
      <text class="empty-text">购物车是空的</text>
      <button class="btn btn-primary" @click="goToMenu">去点餐</button>
    </view>

    <view v-else class="cart-content">
      <view class="cart-header">
        <text class="header-title">购物车 ({{ totalCount }})</text>
        <text class="clear-btn" @click="handleClearCart">清空</text>
      </view>

      <scroll-view class="cart-list" scroll-y>
        <view 
          v-for="item in cartItems" 
          :key="item.menuItem.id" 
          class="cart-item"
          :class="{ 'slide-out': item.isRemoving }"
        >
          <image class="item-image" :src="item.menuItem.imageUrl" mode="aspectFill"></image>
          
          <view class="item-info">
            <text class="item-name">{{ item.menuItem.name }}</text>
            <text class="item-desc" v-if="item.spiceLevel">辣度：{{ item.spiceLevel }}</text>
            <text class="item-desc" v-else>{{ item.menuItem.description }}</text>
            <view class="item-footer">
              <text class="item-price">¥{{ item.menuItem.price }}</text>
              <view class="quantity-control">
                <view class="quantity-btn" @click="decreaseQuantity(item)">
                  <text class="quantity-icon">-</text>
                </view>
                <text class="quantity-text">{{ item.quantity }}</text>
                <view class="quantity-btn" @click="increaseQuantity(item)">
                  <text class="quantity-icon">+</text>
                </view>
              </view>
            </view>
          </view>

          <view class="delete-btn" @click="removeFromCart(item)">
            <text class="delete-icon">×</text>
          </view>
        </view>
      </scroll-view>

      <view class="table-number-section">
        <text class="table-label">桌号</text>
        <view class="table-selected" @click="goSelectTable">
          <text class="table-selected-text">{{ tableNumber ? `${tableNumber}（${peopleCount}人）` : '点击选择' }}</text>
          <text class="table-selected-arrow">›</text>
        </view>
      </view>

      <view class="cart-summary">
        <view class="summary-row">
          <text class="summary-label">商品总额</text>
          <text class="summary-value">¥{{ totalPrice }}</text>
        </view>
        <view class="summary-row">
          <text class="summary-label">优惠</text>
          <text class="summary-value discount">-¥0.00</text>
        </view>
        <view class="summary-row total">
          <text class="summary-label">合计</text>
          <text class="summary-value">¥{{ totalPrice }}</text>
        </view>
      </view>

      <view class="cart-footer">
        <view class="footer-info">
          <text class="footer-total">¥{{ totalPrice }}</text>
          <text class="footer-count">共 {{ totalCount }} 件</text>
        </view>
        <button class="btn btn-primary btn-lg" @click="goToCheckout">提交订单</button>
      </view>
    </view>

    <view v-if="showAnimation" class="cart-animation" :style="animationStyle">
      <image class="animation-image" :src="animationImage" mode="aspectFill"></image>
    </view>
  </view>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { onShow } from '@dcloudio/uni-app'
import { useCartStore } from '../../stores/cart'
import { useUserStore } from '../../stores/user'
import type { CartItem } from '../../api'

const cartStore = useCartStore()
const userStore = useUserStore()

type UiCartItem = CartItem & { isRemoving?: boolean }
const cartItems = ref<UiCartItem[]>([])
const tableNumber = ref('')
const peopleCount = ref<number>(1)
const showAnimation = ref(false)
const animationStyle = ref('')
const animationImage = ref('')

const totalCount = computed(() => cartItems.value.reduce((total: number, item: UiCartItem) => total + item.quantity, 0))
const totalPrice = computed(() => cartItems.value.reduce((total: number, item: UiCartItem) => total + item.menuItem.price * item.quantity, 0).toFixed(2))

onMounted(() => {
  cartItems.value = [...cartStore.cartItems]
  tableNumber.value = cartStore.tableNumber
  peopleCount.value = cartStore.peopleCount || 1
  userStore.initFromStorage()
})

onShow(() => {
  userStore.initFromStorage()
  cartItems.value = [...cartStore.cartItems]
  tableNumber.value = cartStore.tableNumber
  peopleCount.value = cartStore.peopleCount || 1
})

const increaseQuantity = (item: UiCartItem) => {
  item.quantity++
  cartStore.updateQuantity(item.menuItem.id, item.quantity, item.spiceLevel || '')
  playAddAnimation(item.menuItem.imageUrl)
}

const decreaseQuantity = (item: UiCartItem) => {
  if (item.quantity > 1) {
    item.quantity--
    cartStore.updateQuantity(item.menuItem.id, item.quantity, item.spiceLevel || '')
  }
}

const removeFromCart = (item: UiCartItem) => {
  item.isRemoving = true
  setTimeout(() => {
    cartStore.removeFromCart(item.menuItem.id, item.spiceLevel || '')
    cartItems.value = [...cartStore.cartItems]
  }, 300)
}

const handleClearCart = () => {
  uni.showModal({
    title: '确认清空',
    content: '确定要清空购物车吗？',
    success: (res) => {
      if (res.confirm) {
        cartStore.clearCart()
        cartItems.value = []
        uni.showToast({
          title: '购物车已清空',
          icon: 'success'
        })
      }
    }
  })
}

const goSelectTable = () => {
  uni.navigateTo({ url: '/pages/table-select/table-select' })
}

const goToMenu = () => {
  uni.switchTab({
    url: '/pages/menu/menu'
  })
}

const goToCheckout = () => {
  if (!tableNumber.value) {
    uni.showToast({
      title: '请输入桌号',
      icon: 'none'
    })
    return
  }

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

  uni.navigateTo({
    url: '/pages/checkout/checkout'
  })
}

const playAddAnimation = (imageUrl: string) => {
  animationImage.value = imageUrl
  showAnimation.value = true
  
  // #ifdef H5
  const cartButton = document.querySelector('.cart-float')
  if (cartButton) {
    const rect = cartButton.getBoundingClientRect()
    animationStyle.value = `
      left: ${rect.left + rect.width / 2}px;
      top: ${rect.top + rect.height / 2}px;
      transform: translate(-50%, -50%) scale(0.5);
      opacity: 1;
    `
  }
  // #endif

  setTimeout(() => {
    animationStyle.value = `
      transform: translate(-50%, -50%) scale(0);
      opacity: 0;
    `
  }, 50)

  setTimeout(() => {
    showAnimation.value = false
  }, 600)
}
</script>

<style scoped>
.cart-page {
  min-height: 100vh;
  background: #f5f5f5;
  padding-bottom: 200rpx;
}

.empty-cart {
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

.cart-content {
  padding: 20rpx 30rpx;
}

.cart-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 20rpx 0;
  margin-bottom: 20rpx;
}

.header-title {
  font-size: 36rpx;
  font-weight: bold;
  color: #333;
}

.clear-btn {
  font-size: 28rpx;
  color: #999;
}

.cart-list {
  max-height: 60vh;
  margin-bottom: 20rpx;
}

.cart-item {
  display: flex;
  background: white;
  border-radius: 20rpx;
  padding: 20rpx;
  margin-bottom: 20rpx;
  box-shadow: 0 4rpx 15rpx rgba(0, 0, 0, 0.05);
  position: relative;
  transition: all 0.3s ease;
}

.cart-item.slide-out {
  transform: translateX(-100%);
  opacity: 0;
}

.item-image {
  width: 160rpx;
  height: 160rpx;
  border-radius: 15rpx;
  margin-right: 20rpx;
  flex-shrink: 0;
}

.item-info {
  flex: 1;
  display: flex;
  flex-direction: column;
  justify-content: space-between;
}

.item-name {
  font-size: 30rpx;
  font-weight: bold;
  color: #333;
  margin-bottom: 10rpx;
  overflow: hidden;
  text-overflow: ellipsis;
  display: -webkit-box;
  -webkit-line-clamp: 2;
  line-clamp: 2;
  -webkit-box-orient: vertical;
}

.item-desc {
  font-size: 24rpx;
  color: #999;
  margin-bottom: 15rpx;
  overflow: hidden;
  text-overflow: ellipsis;
  display: -webkit-box;
  -webkit-line-clamp: 1;
  line-clamp: 1;
  -webkit-box-orient: vertical;
}

.item-footer {
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.item-price {
  font-size: 32rpx;
  font-weight: bold;
  color: #FF6B35;
}

.quantity-control {
  display: flex;
  align-items: center;
  background: #f5f5f5;
  border-radius: 30rpx;
  padding: 5rpx;
}

.quantity-btn {
  width: 50rpx;
  height: 50rpx;
  border-radius: 50%;
  background: white;
  display: flex;
  align-items: center;
  justify-content: center;
  box-shadow: 0 2rpx 8rpx rgba(0, 0, 0, 0.1);
}

.quantity-icon {
  font-size: 32rpx;
  color: #333;
  font-weight: bold;
  line-height: 1;
}

.quantity-text {
  width: 60rpx;
  text-align: center;
  font-size: 28rpx;
  color: #333;
  font-weight: bold;
}

.delete-btn {
  position: absolute;
  top: 10rpx;
  right: 10rpx;
  width: 50rpx;
  height: 50rpx;
  background: rgba(244, 67, 54, 0.1);
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
}

.delete-icon {
  font-size: 40rpx;
  color: #F44336;
  font-weight: bold;
  line-height: 1;
}

.table-number-section {
  background: white;
  border-radius: 20rpx;
  padding: 30rpx;
  margin-bottom: 20rpx;
  display: flex;
  align-items: center;
  box-shadow: 0 4rpx 15rpx rgba(0, 0, 0, 0.05);
}

.table-label {
  font-size: 28rpx;
  color: #666;
  margin-right: 30rpx;
  width: 100rpx;
}

.table-selected {
  flex: 1;
  height: 70rpx;
  padding: 0 20rpx;
  border: 2rpx solid #E0E0E0;
  border-radius: 15rpx;
  font-size: 28rpx;
  background: white;
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.table-selected-text {
  color: #333;
}

.table-selected-arrow {
  color: #999;
}

.cart-summary {
  background: white;
  border-radius: 20rpx;
  padding: 30rpx;
  margin-bottom: 20rpx;
  box-shadow: 0 4rpx 15rpx rgba(0, 0, 0, 0.05);
}

.summary-row {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 15rpx 0;
}

.summary-label {
  font-size: 28rpx;
  color: #666;
}

.summary-value {
  font-size: 32rpx;
  color: #333;
  font-weight: bold;
}

.summary-value.discount {
  color: #4CAF50;
}

.summary-row.total {
  border-top: 1rpx solid #f0f0f0;
  margin-top: 10rpx;
  padding-top: 20rpx;
}

.summary-row.total .summary-label {
  font-size: 32rpx;
  font-weight: bold;
  color: #333;
}

.summary-row.total .summary-value {
  font-size: 40rpx;
  color: #FF6B35;
}

.cart-footer {
  position: fixed;
  bottom: 0;
  left: 0;
  right: 0;
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 20rpx 30rpx;
  padding-bottom: calc(20rpx + env(safe-area-inset-bottom));
  background: white;
  box-shadow: 0 -4rpx 20rpx rgba(0, 0, 0, 0.1);
}

.footer-info {
  display: flex;
  flex-direction: column;
}

.footer-total {
  font-size: 44rpx;
  font-weight: bold;
  color: #FF6B35;
}

.footer-count {
  font-size: 24rpx;
  color: #999;
}

.cart-animation {
  position: fixed;
  width: 100rpx;
  height: 100rpx;
  border-radius: 50%;
  overflow: hidden;
  z-index: 1000;
  pointer-events: none;
  transition: all 0.5s cubic-bezier(0.25, 0.46, 0.45, 0.94);
}

.animation-image {
  width: 100%;
  height: 100%;
  object-fit: cover;
}
</style>

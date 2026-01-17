<template>
  <view class="detail-page">
    <view v-if="loading" class="loading">
      <text>加载中...</text>
    </view>

    <view v-else-if="!item" class="empty">
      <text class="empty-icon">🍽️</text>
      <text class="empty-text">未找到菜品</text>
    </view>

    <view v-else class="detail-content">
      <view class="image-wrapper">
        <image class="cover" :src="item.imageUrl" mode="aspectFill"></image>
        <view v-if="item.isRecommended" class="badge badge-hot">推荐</view>
        <view v-if="item.isSpicy" class="badge badge-spicy">辣</view>
      </view>

      <view class="info card">
        <text class="name">{{ item.name }}</text>
        <text class="desc">{{ item.description }}</text>
        <text class="sales-count">月售 {{ Math.floor(Math.random() * 500) + 50 }}</text>
        
        <view v-if="spiceList.length > 0" class="spice-selector">
          <text class="spice-title">选择辣度</text>
          <view class="spice-options">
            <view 
              v-for="opt in spiceList" 
              :key="opt" 
              class="spice-chip"
              :class="{ active: selectedSpice === opt }"
              @click="selectedSpice = opt"
            >
              {{ opt }}
            </view>
          </view>
        </view>

        <view class="price-row">
          <text class="price">{{ item.price }}</text>
          <view class="quantity">
            <view class="q-btn" @click="decrease">
              <text class="q-icon">-</text>
            </view>
            <text class="q-text">{{ quantity }}</text>
            <view class="q-btn" @click="increase">
              <text class="q-icon">+</text>
            </view>
          </view>
        </view>
        <button class="btn btn-primary btn-block btn-lg" @click="add">
          加入购物车
        </button>
      </view>

      <view class="meta card">
        <view class="meta-row">
          <text class="meta-label">分类</text>
          <text class="meta-value">{{ item.categoryName }}</text>
        </view>
        <view class="meta-row">
          <text class="meta-label">状态</text>
          <text class="meta-value">{{ item.isAvailable ? '可售' : '停售' }}</text>
        </view>
      </view>

      <view class="reviews-section card" v-if="reviews.length > 0">
        <text class="section-title">用户评价 ({{ reviews.length }})</text>
        <view class="review-list">
          <view v-for="review in reviews" :key="review.id" class="review-item">
            <view class="review-header">
              <text class="reviewer">{{ review.username }}</text>
              <view class="review-rating">
                <text v-for="s in review.rating" :key="s" class="star active">★</text>
              </view>
            </view>
            <text class="review-content">{{ review.comment || '此用户没有填写评价。' }}</text>
            <text class="review-date">{{ formatTime(review.createdAt) }}</text>
          </view>
        </view>
      </view>

      <view class="actions">
        <button class="btn btn-outline" @click="backToMenu">返回菜单</button>
      </view>
    </view>
  </view>
  </template>

<script setup lang="ts">
import { ref, computed } from 'vue'
import { onLoad } from '@dcloudio/uni-app'
import { useCartStore } from '../../stores/cart'
import { menuApi, reviewApi, type MenuItem, type Review } from '../../api'

const cart = useCartStore()

const loading = ref(false)
const item = ref<MenuItem | null>(null)
const quantity = ref(1)
const selectedSpice = ref('')
const reviews = ref<Review[]>([])

const spiceList = computed(() => {
  if (!item.value || !item.value.spiceOptions) return []
  return item.value.spiceOptions.split(/[,，]/).map(s => s.trim()).filter(Boolean)
})

onLoad(async (query: any) => {
  if (!query.id) return
  await loadItem(Number(query.id))
  await loadReviews(Number(query.id))
})

const loadItem = async (id: number) => {
  try {
    loading.value = true
    const res = await menuApi.getMenuItemById(id)
    if (res.success && res.data) {
      item.value = res.data
      // 默认选中第一个辣度
      if (item.value.spiceOptions) {
        const opts = item.value.spiceOptions.split(/[,，]/).map(s => s.trim()).filter(Boolean)
        if (opts.length > 0) selectedSpice.value = opts[0]
      }
    }
  } catch (e) {
    uni.showToast({ title: '加载失败', icon: 'none' })
  } finally {
    loading.value = false
  }
}

const loadReviews = async (id: number) => {
  try {
    const res = await reviewApi.getByMenuItem(id)
    if (res.success && res.data) {
      reviews.value = res.data
    }
  } catch {}
}

const formatTime = (time: string) => {
  const d = new Date(time)
  return `${d.getFullYear()}-${d.getMonth() + 1}-${d.getDate()}`
}

const increase = () => {
  quantity.value += 1
}

const decrease = () => {
  if (quantity.value > 1) quantity.value -= 1
}

const add = () => {
  if (!item.value) return
  if (spiceList.value.length > 0 && !selectedSpice.value) {
    uni.showToast({ title: '请选择辣度', icon: 'none' })
    return
  }
  cart.addToCart(item.value, quantity.value, selectedSpice.value)
}

const backToMenu = () => {
  uni.switchTab({ url: '/pages/menu/menu' })
}
</script>

<style scoped>
.detail-page {
  min-height: 100vh;
  background: #f5f5f5;
  padding: 20rpx 30rpx;
  padding-bottom: 200rpx;
}

.sales-count {
  font-size: 24rpx;
  color: #999;
  margin-bottom: 20rpx;
  display: block;
}

.spice-selector {
  margin-bottom: 20rpx;
  padding: 10rpx 0;
}

.spice-title {
  display: block;
  font-size: 26rpx;
  color: #666;
  margin-bottom: 15rpx;
}

.spice-options {
  display: flex;
  flex-wrap: wrap;
  gap: 15rpx;
}

.spice-chip {
  padding: 10rpx 24rpx;
  background: #f5f5f5;
  border-radius: 99rpx;
  font-size: 26rpx;
  color: #333;
  border: 2rpx solid transparent;
}

.spice-chip.active {
  background: #FFF5F0;
  border-color: #FF6B35;
  color: #FF6B35;
  font-weight: bold;
}

.loading,
.empty {
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 120rpx 60rpx;
  color: #999;
  font-size: 28rpx;
}

.empty-icon {
  font-size: 120rpx;
  margin-bottom: 20rpx;
}

.detail-content {
  display: flex;
  flex-direction: column;
  gap: 20rpx;
}

.image-wrapper {
  position: relative;
  height: 400rpx;
  border-radius: 20rpx;
  overflow: hidden;
}

.cover {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.image-wrapper .badge {
  position: absolute;
  top: 15rpx;
  left: 15rpx;
  padding: 6rpx 16rpx;
  border-radius: 20rpx;
  font-size: 20rpx;
  font-weight: bold;
  color: white;
}

.info {
  padding: 30rpx;
}

.name {
  font-size: 40rpx;
  font-weight: bold;
  color: #333;
  margin-bottom: 10rpx;
}

.desc {
  font-size: 26rpx;
  color: #999;
  line-height: 1.7;
  margin-bottom: 20rpx;
}

.price-row {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 20rpx;
}

.price {
  font-size: 44rpx;
  font-weight: bold;
  color: #FF6B35;
}

.quantity {
  display: flex;
  align-items: center;
  background: #f5f5f5;
  border-radius: 30rpx;
  padding: 5rpx;
}

.q-btn {
  width: 50rpx;
  height: 50rpx;
  border-radius: 50%;
  background: white;
  display: flex;
  align-items: center;
  justify-content: center;
  box-shadow: 0 2rpx 8rpx rgba(0, 0, 0, 0.1);
}

.q-icon {
  font-size: 32rpx;
  color: #333;
  font-weight: bold;
}

.q-text {
  width: 60rpx;
  text-align: center;
  font-size: 28rpx;
  color: #333;
  font-weight: bold;
}

.meta {
  padding: 20rpx 30rpx;
}

.meta-row {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 15rpx 0;
}

.meta-label {
  font-size: 28rpx;
  color: #666;
}

.meta-value {
  font-size: 30rpx;
  color: #333;
  font-weight: bold;
}

.actions {
  display: flex;
  justify-content: center;
  padding: 10rpx 0 30rpx;
}

.reviews-section {
  padding: 30rpx;
}

.review-list {
  display: flex;
  flex-direction: column;
  gap: 20rpx;
}

.review-item {
  border-bottom: 1rpx solid #eee;
  padding-bottom: 20rpx;
}

.review-item:last-child {
  border-bottom: none;
}

.review-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 10rpx;
}

.reviewer {
  font-size: 26rpx;
  color: #333;
  font-weight: bold;
}

.review-rating {
  display: flex;
  gap: 4rpx;
}

.star {
  font-size: 24rpx;
  color: #ddd;
}

.star.active {
  color: #FFD700;
}

.review-content {
  font-size: 26rpx;
  color: #666;
  margin-bottom: 10rpx;
  display: block;
}

.review-date {
  font-size: 22rpx;
  color: #999;
}
</style>

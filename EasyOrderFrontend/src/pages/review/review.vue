<template>
  <view class="review-page">
    <view v-if="loading" class="loading">
      <text>加载中...</text>
    </view>
    
    <view v-else-if="!order" class="empty">
      <text>订单不存在</text>
    </view>
    
    <view v-else class="content">
      <view class="section-title">评价菜品</view>
      
      <view v-for="item in order.orderItems" :key="item.id" class="review-item card">
        <view class="item-header">
          <image class="item-image" :src="item.menuItemImage" mode="aspectFill"></image>
          <text class="item-name">{{ item.menuItemName }}</text>
        </view>
        
        <view class="rating-area">
          <text class="label">评分：</text>
          <view class="stars">
            <text 
              v-for="star in 5" 
              :key="star" 
              class="star" 
              :class="{ active: getRating(item.menuItemId) >= star }"
              @click="setRating(item.menuItemId, star)"
            >★</text>
          </view>
        </view>
        
        <view class="comment-area">
          <textarea 
            class="comment-input" 
            placeholder="写下您的评价..." 
            :value="getComment(item.menuItemId)"
            @input="(e: any) => setComment(item.menuItemId, e.detail.value)"
          />
        </view>
        
        <button 
          class="btn btn-primary btn-sm submit-btn" 
          @click="submitReview(item.menuItemId)"
          :disabled="isReviewed(item.menuItemId)"
        >
          {{ isReviewed(item.menuItemId) ? '已评价' : '提交评价' }}
        </button>
      </view>
    </view>
  </view>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { onLoad } from '@dcloudio/uni-app'
import { orderApi, reviewApi, type Order } from '../../api'

const orderId = ref(0)
const loading = ref(false)
const order = ref<Order | null>(null)

// Local state for reviews
const ratings = ref<Record<number, number>>({})
const comments = ref<Record<number, string>>({})
const reviewedItems = ref<Set<number>>(new Set())

onLoad((query: any) => {
  if (query.orderId) {
    orderId.value = Number(query.orderId)
    loadOrder()
  }
})

const loadOrder = async () => {
  loading.value = true
  try {
    const res = await orderApi.getOrderById(orderId.value)
    if (res.success && res.data) {
      order.value = res.data
      // Initialize state
      order.value.orderItems.forEach(item => {
        ratings.value[item.menuItemId] = 5
        comments.value[item.menuItemId] = ''
      })
    }
  } catch (e) {
    uni.showToast({ title: '加载订单失败', icon: 'none' })
  } finally {
    loading.value = false
  }
}

const getRating = (menuItemId: number) => ratings.value[menuItemId] || 5
const setRating = (menuItemId: number, rating: number) => {
  if (isReviewed(menuItemId)) return
  ratings.value[menuItemId] = rating
}

const getComment = (menuItemId: number) => comments.value[menuItemId] || ''
const setComment = (menuItemId: number, val: string) => {
  comments.value[menuItemId] = val
}

const isReviewed = (menuItemId: number) => reviewedItems.value.has(menuItemId)

const submitReview = async (menuItemId: number) => {
  if (isReviewed(menuItemId)) return
  
  const rating = getRating(menuItemId)
  const comment = getComment(menuItemId)
  
  uni.showLoading({ title: '提交中' })
  try {
    const res = await reviewApi.create({
      orderId: orderId.value,
      menuItemId,
      rating,
      comment
    })
    
    if (res.success) {
      uni.showToast({ title: '评价成功', icon: 'success' })
      reviewedItems.value.add(menuItemId)
    } else {
      uni.showToast({ title: res.message || '评价失败', icon: 'none' })
    }
  } catch (e) {
    uni.showToast({ title: '评价失败', icon: 'none' })
  } finally {
    uni.hideLoading()
  }
}
</script>

<style scoped>
.review-page {
  min-height: 100vh;
  background: #f5f5f5;
  padding: 20rpx;
}

.section-title {
  font-size: 32rpx;
  font-weight: bold;
  margin-bottom: 20rpx;
  padding-left: 10rpx;
}

.review-item {
  margin-bottom: 20rpx;
  padding: 20rpx;
}

.item-header {
  display: flex;
  align-items: center;
  margin-bottom: 20rpx;
}

.item-image {
  width: 80rpx;
  height: 80rpx;
  border-radius: 8rpx;
  margin-right: 20rpx;
}

.item-name {
  font-size: 30rpx;
  font-weight: bold;
}

.rating-area {
  display: flex;
  align-items: center;
  margin-bottom: 20rpx;
}

.label {
  font-size: 28rpx;
  color: #666;
}

.stars {
  display: flex;
  gap: 10rpx;
}

.star {
  font-size: 40rpx;
  color: #ddd;
  transition: color 0.2s;
}

.star.active {
  color: #FFD700;
}

.comment-area {
  background: #f9f9f9;
  padding: 15rpx;
  border-radius: 8rpx;
  margin-bottom: 20rpx;
}

.comment-input {
  width: 100%;
  height: 100rpx;
  font-size: 28rpx;
}

.submit-btn {
  float: right;
}

.loading, .empty {
  text-align: center;
  padding: 50rpx;
  color: #999;
}
</style>

<template>
  <view class="page">
    <view class="card">
      <text class="title">评价管理</text>
      <text class="subtitle">查看与删除用户评价</text>
    </view>

    <view class="card">
      <view class="list-header">
        <text class="section-title">评价列表</text>
        <text class="link" @tap="loadReviews">刷新</text>
      </view>
      <view v-if="loading" class="loading"><text>加载中...</text></view>
      <view v-else>
        <view v-if="reviews.length === 0" class="empty"><text class="empty-text">暂无评价</text></view>
        <view v-else class="review-list">
          <view v-for="r in reviews" :key="r.id" class="review-row">
            <view class="row-meta grow">
              <text class="row-title">{{ r.menuItemName }}</text>
              <text class="row-sub">{{ r.username || ('用户#' + r.userId) }} · {{ formatTime(r.createdAt) }} · {{ r.rating }}分</text>
              <text v-if="r.comment" class="row-comment">{{ r.comment }}</text>
            </view>
            <view class="row-actions">
              <text class="row-action danger" @tap="deleteReview(r.id)">删除</text>
            </view>
          </view>
        </view>
      </view>
    </view>
  </view>
</template>

<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { onShow } from '@dcloudio/uni-app'
import { useUserStore } from '../../stores/user'
import { reviewApi, type Review } from '../../api'

const userStore = useUserStore()
const loading = ref(false)
const reviews = ref<Review[]>([])

const guardAdmin = () => {
  userStore.initFromStorage()
  if (!userStore.isLoggedIn || userStore.username !== 'admin') {
    uni.showToast({ title: '无权限，请用 admin 登录', icon: 'none' })
    setTimeout(() => uni.navigateBack(), 1200)
    return false
  }
  return true
}

const formatTime = (iso: string) => {
  const d = new Date(iso)
  const y = d.getFullYear()
  const m = String(d.getMonth() + 1).padStart(2, '0')
  const day = String(d.getDate()).padStart(2, '0')
  const hh = String(d.getHours()).padStart(2, '0')
  const mm = String(d.getMinutes()).padStart(2, '0')
  return `${y}-${m}-${day} ${hh}:${mm}`
}

const loadReviews = async () => {
  if (!guardAdmin()) return
  loading.value = true
  try {
    const res = await reviewApi.getAllForAdmin()
    if (res.success && res.data) reviews.value = res.data
  } catch {
    uni.showToast({ title: '加载评价失败', icon: 'none' })
  } finally {
    loading.value = false
  }
}

const deleteReview = async (id: number) => {
  if (!guardAdmin()) return
  uni.showModal({
    title: '确认删除',
    content: '确定要删除这条评价吗？',
    success: async (res) => {
      if (res.confirm) {
        try {
          const result = await reviewApi.delete(id)
          if (result.success) {
            uni.showToast({ title: '删除成功', icon: 'success' })
            await loadReviews()
          } else {
            uni.showToast({ title: result.message || '删除失败', icon: 'none' })
          }
        } catch {
          uni.showToast({ title: '删除失败', icon: 'none' })
        }
      }
    }
  })
}

onMounted(() => {
  guardAdmin()
})

onShow(() => {
  loadReviews()
})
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
.list-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 16rpx;
}
.section-title {
  font-size: 28rpx;
  font-weight: bold;
  color: #333;
}
.link {
  color: #FF6B35;
  font-size: 26rpx;
}
.loading {
  padding: 30rpx 0;
  text-align: center;
  color: #666;
}
.empty {
  padding: 40rpx 0;
  text-align: center;
}
.empty-text {
  color: #999;
}
.review-row {
  display: flex;
  align-items: flex-start;
  padding: 22rpx 0;
  border-bottom: 1rpx solid #f0f0f0;
}
.review-row:last-child {
  border-bottom: none;
}
.row-meta {
  display: flex;
  flex-direction: column;
}
.grow {
  flex: 1;
}
.row-title {
  font-size: 28rpx;
  font-weight: bold;
  color: #333;
}
.row-sub {
  margin-top: 8rpx;
  font-size: 24rpx;
  color: #999;
}
.row-comment {
  margin-top: 10rpx;
  font-size: 26rpx;
  color: #666;
  line-height: 1.6;
}
.row-actions {
  margin-left: 16rpx;
}
.row-action {
  color: #FF6B35;
  font-size: 26rpx;
}
.row-action.danger {
  color: #F44336;
}
</style>

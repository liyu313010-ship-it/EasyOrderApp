<template>
  <view class="featured-section">
    <view class="section-header">
      <view class="section-title-wrapper">
        <text class="section-icon">🔥</text>
        <text class="section-title">热门推荐</text>
      </view>
      <text class="section-more" @click="$emit('more')">查看全部 ›</text>
    </view>
    
    <scroll-view class="featured-scroll" scroll-x>
      <view class="featured-item" v-for="item in items" :key="item.id" @click="$emit('click-item', item.id)">
        <view class="featured-card">
          <view class="featured-image-wrapper">
              <view v-if="!item.imageUrl" class="featured-image placeholder">
              <text class="placeholder-emoji">🍽️</text>
            </view>
            <!-- 首页「热门推荐」菜品主图（你说的首页展示主图通常指这里的菜品图）
                 图片来源：MenuItem.imageUrl（后台菜品管理里填的图片URL）
                 使用本地图片：把图片放到 EasyOrderFrontend/src/static/menu/xxx.jpg
                 然后在后台把图片URL填为：/static/menu/xxx.jpg
                 建议尺寸：至少 800x600（容器约 320rpx * 240rpx，mode=aspectFill 会裁剪） -->
            <image v-else class="featured-image" :src="item.imageUrl" mode="aspectFill" @error="onImageError(item)"></image>
            <view v-if="item.isSpicy" class="badge badge-spicy">辣</view>
            <view v-if="item.isRecommended" class="badge badge-hot">推荐</view>
          </view>
          <view class="featured-info">
            <text class="featured-name">{{ item.name }}</text>
            <text class="featured-price">¥{{ item.price }}</text>
          </view>
        </view>
      </view>
    </scroll-view>
  </view>
</template>

<script setup lang="ts">
import type { MenuItem } from '../../api'

defineProps<{
  items: MenuItem[]
}>()

defineEmits(['more', 'click-item'])

const onImageError = (item: MenuItem) => {
  item.imageUrl = ''
}
</script>

<style scoped>
.featured-section {
  margin-bottom: 40rpx;
}

.section-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 30rpx;
  padding: 0 10rpx;
}

.section-title-wrapper {
  display: flex;
  align-items: center;
}

.section-icon {
  font-size: 40rpx;
  margin-right: 10rpx;
}

.section-title {
  font-size: 34rpx;
  font-weight: bold;
  color: #333;
}

.section-more {
  font-size: 26rpx;
  color: #999;
}

.featured-scroll {
  white-space: nowrap;
  padding-bottom: 20rpx; /* For shadow */
}

.featured-item {
  display: inline-block;
  width: 320rpx;
  margin-right: 24rpx;
  vertical-align: top;
}

.featured-card {
  background: white;
  border-radius: 24rpx;
  overflow: hidden;
  border: 1rpx solid var(--border-light);
  box-shadow: var(--shadow-sm);
}

.featured-image-wrapper {
  position: relative;
  height: 240rpx;
}

.featured-image {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.featured-image.placeholder {
  background: #F5F5F5;
  display: flex;
  align-items: center;
  justify-content: center;
}

.placeholder-emoji {
  font-size: 60rpx;
}

.featured-info {
  padding: 20rpx;
}

.featured-name {
  font-size: 30rpx;
  font-weight: bold;
  color: #333;
  margin-bottom: 10rpx;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}

.featured-price {
  font-size: 34rpx;
  color: #FF6B35;
  font-weight: bold;
}

.badge {
  position: absolute;
  top: 16rpx;
  left: 16rpx;
  padding: 6rpx 16rpx;
  border-radius: 12rpx;
  font-size: 20rpx;
  color: white;
  font-weight: bold;
}

.badge-spicy { background: #FF4D4F; }
.badge-hot { background: #FF9F43; left: auto; right: 16rpx; }
</style>

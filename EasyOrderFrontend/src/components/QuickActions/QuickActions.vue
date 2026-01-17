<template>
  <view class="quick-actions">
    <view class="action-item" @tap="$emit('scan')">
      <view class="action-icon scan-icon">
        <!-- 图2红框：此处为首页快捷入口 Icon。当前用 emoji 展示。
             替换为本地图片做法：
             1) 把图片放到 EasyOrderFrontend/src/static/icons/scan.png（示例）
             2) 用 <image class="icon-img" src="/static/icons/scan.png" mode="aspectFit" /> 替换下面的 <text>
             建议尺寸：至少 128x128（透明背景 PNG，显示更清晰） -->
        <text class="icon">📱</text>
      </view>
      <text class="action-text">扫码点餐</text>
    </view>

    <view class="action-item" @tap="$emit('menu')">
      <view class="action-icon menu-icon">
        <!-- 建议尺寸：至少 128x128 -->
        <text class="icon">🍽️</text>
      </view>
      <text class="action-text">浏览菜单</text>
    </view>

    <view class="action-item" @tap="$emit('cart')">
      <view class="action-icon cart-icon">
        <!-- 建议尺寸：至少 128x128 -->
        <text class="icon">🛒</text>
        <view v-if="cartCount > 0" class="badge">{{ cartCount }}</view>
      </view>
      <text class="action-text">购物车</text>
    </view>

    <view class="action-item" @tap="$emit('orders')">
      <view class="action-icon order-icon">
        <!-- 建议尺寸：至少 128x128 -->
        <text class="icon">📋</text>
      </view>
      <text class="action-text">我的订单</text>
    </view>
  </view>
</template>

<script setup lang="ts">
defineProps<{
  cartCount: number
}>()

defineEmits(['scan', 'menu', 'cart', 'orders'])
</script>

<style scoped>
.quick-actions {
  display: flex;
  justify-content: space-between;
  background: rgba(255, 255, 255, 0.96);
  padding: 40rpx 20rpx;
  border-radius: var(--radius-lg);
  border: 1rpx solid var(--border-light);
  box-shadow: var(--shadow-sm);
  margin-bottom: 40rpx;
}

.action-item {
  display: flex;
  flex-direction: column;
  align-items: center;
  flex: 1;
}

.action-icon {
  width: 100rpx;
  height: 100rpx;
  border-radius: 35rpx;
  display: flex;
  align-items: center;
  justify-content: center;
  margin-bottom: 16rpx;
  position: relative;
  transition: transform 0.2s;
}

.action-item:active .action-icon {
  transform: scale(0.95);
}

.scan-icon { background: linear-gradient(135deg, rgba(255, 107, 53, 0.12) 0%, rgba(255, 159, 67, 0.12) 100%); color: var(--brand-primary); }
.menu-icon { background: linear-gradient(135deg, rgba(255, 184, 77, 0.14) 0%, rgba(255, 215, 0, 0.14) 100%); color: #FFB84D; }
.cart-icon { background: linear-gradient(135deg, rgba(76, 175, 80, 0.14) 0%, rgba(139, 195, 74, 0.12) 100%); color: #4CAF50; }
.order-icon { background: linear-gradient(135deg, rgba(33, 150, 243, 0.14) 0%, rgba(3, 169, 244, 0.12) 100%); color: #2196F3; }

.icon {
  font-size: 48rpx;
}

/* 若改为本地图片，可添加：
   .icon-img { width: 56rpx; height: 56rpx; } */

.badge {
  position: absolute;
  top: -6rpx;
  right: -6rpx;
  background: #FF4D4F;
  color: white;
  font-size: 20rpx;
  padding: 4rpx 12rpx;
  border-radius: 20rpx;
  border: 2rpx solid white;
}

.action-text {
  font-size: 26rpx;
  color: #333;
  font-weight: 500;
}
</style>

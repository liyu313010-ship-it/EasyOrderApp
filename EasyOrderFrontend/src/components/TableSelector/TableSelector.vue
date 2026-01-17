<template>
  <view class="table-input-section">
    <view class="input-card card">
      <view class="input-header">
        <text class="input-icon">🪑</text>
        <text class="input-label">当前桌号</text>
      </view>
      <view class="table-selected" @click="$emit('select')">
        <text class="table-selected-text">{{ tableNumber ? `${tableNumber}号桌` : '点击选择桌号' }}</text>
        <text class="table-selected-arrow">›</text>
      </view>
      <button class="btn btn-primary btn-block btn-start" @click="$emit('select')">
        {{ tableNumber ? '更改桌号' : '开始点餐' }}
      </button>
    </view>
  </view>
</template>

<script setup lang="ts">
defineProps<{
  tableNumber: string
}>()

defineEmits(['select'])
</script>

<style scoped>
.input-card {
  background: white;
  border-radius: 30rpx;
  padding: 40rpx;
  box-shadow: 0 8rpx 30rpx rgba(0, 0, 0, 0.05);
}

.input-header {
  display: flex;
  align-items: center;
  margin-bottom: 20rpx;
}

.input-icon {
  font-size: 40rpx;
  margin-right: 15rpx;
}

.input-label {
  font-size: 32rpx;
  font-weight: bold;
  color: #333;
}

.table-selected {
  background: #F8F8F8;
  border-radius: 20rpx;
  padding: 30rpx;
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 30rpx;
}

.table-selected-text {
  font-size: 32rpx;
  color: #333;
  font-weight: 500;
}

.table-selected-arrow {
  color: #CCC;
  font-size: 32rpx;
}

.btn-start {
  background: linear-gradient(135deg, #FF6B35 0%, #FF9F43 100%);
  border-radius: 50rpx;
  font-size: 32rpx;
  font-weight: bold;
  box-shadow: 0 10rpx 20rpx rgba(255, 107, 53, 0.3);
  color: white;
}

.btn-block {
  width: 100%;
}

.btn {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  padding: 20rpx 40rpx;
}
</style>

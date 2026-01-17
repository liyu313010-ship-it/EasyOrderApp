<template>
  <view class="table-select-page">
    <view class="card">
      <text class="title">请选择桌号</text>
      <text class="subtitle">当前：{{ currentTable || '未设置' }}（{{ currentPeople }}人）</text>
    </view>

    <view class="card">
      <view class="people-row">
        <text class="people-label">用餐人数</text>
        <view class="people-ctrl">
          <view class="people-btn" @click="decPeople">-</view>
          <text class="people-value">{{ people }}</text>
          <view class="people-btn" @click="incPeople">+</view>
        </view>
      </view>
    </view>

    <view class="card grid">
      <view v-for="t in tables" :key="t.number" class="cell" :class="{ active: selected === String(t.number), disabled: t.isOccupied }" @click="select(t)">
        <text class="cell-text">{{ t.number }}</text>
      </view>
    </view>

    <view class="footer">
      <button class="btn btn-secondary" @click="clear">清除桌号</button>
      <button class="btn btn-primary" :disabled="!selected" @click="confirm">确认选择</button>
    </view>
  </view>
</template>

<script setup lang="ts">
import { computed, ref, onMounted } from 'vue'
import { useCartStore } from '../../stores/cart'
import { useUserStore } from '../../stores/user'
import { tableApi, type TableStatus } from '../../api'

const cartStore = useCartStore()
const userStore = useUserStore()

onMounted(() => {
  userStore.initFromStorage()
  if (!userStore.isLoggedIn) {
    uni.showToast({ title: '请先登录', icon: 'none' })
    setTimeout(() => {
      uni.navigateBack()
      // 如果是从分享链接直接进来的，可能需要跳转到登录页
      // uni.navigateTo({ url: '/pages/login/login' }) 
    }, 1000)
  }
})

const tables = ref<TableStatus[]>(Array.from({ length: 30 }, (_, i) => ({ number: i + 1, isOccupied: false })))
const selected = ref<string>(cartStore.tableNumber || '')
const currentTable = computed(() => cartStore.tableNumber)
const people = ref<number>(cartStore.peopleCount || 1)
const currentPeople = computed(() => cartStore.peopleCount || 1)

const load = async () => {
  try {
    const res = await tableApi.getStatus(30)
    if (res.success && res.data) tables.value = res.data
  } catch {}
}

const select = (t: TableStatus) => {
  if (t.isOccupied) {
    uni.showToast({ title: '该桌已被占用', icon: 'none' })
    return
  }
  selected.value = String(t.number)
}

const decPeople = () => {
  people.value = Math.max(1, people.value - 1)
}

const incPeople = () => {
  people.value = Math.min(20, people.value + 1)
}

const clear = () => {
  selected.value = ''
  cartStore.setTableNumber('')
  cartStore.setPeopleCount(1)
  uni.showToast({ title: '已清除', icon: 'success' })
}

const confirm = () => {
  if (!selected.value) return
  cartStore.setTableNumber(selected.value)
  cartStore.setPeopleCount(people.value)
  uni.showToast({ title: `桌号：${selected.value}（${people.value}人）`, icon: 'success' })
  setTimeout(() => uni.navigateBack(), 600)
}

load()
</script>

<style scoped>
.table-select-page {
  min-height: 100vh;
  background: #f5f5f5;
  padding: 20rpx 30rpx;
  padding-bottom: 160rpx;
}
.card {
  background: white;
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
.grid {
  display: flex;
  flex-wrap: wrap;
  gap: 16rpx;
}
.cell {
  width: calc((100% - 48rpx) / 4);
  height: 120rpx;
  border-radius: 18rpx;
  border: 2rpx solid #E0E0E0;
  display: flex;
  align-items: center;
  justify-content: center;
}
.cell.disabled {
  opacity: 0.4;
}
.cell.active {
  border-color: #FF6B35;
  background: #FFF5F0;
}
.cell-text {
  font-size: 34rpx;
  font-weight: bold;
  color: #333;
}
.footer {
  position: fixed;
  left: 0;
  right: 0;
  bottom: 0;
  display: flex;
  gap: 20rpx;
  padding: 20rpx 30rpx;
  padding-bottom: calc(20rpx + env(safe-area-inset-bottom));
  background: white;
  box-shadow: 0 -4rpx 20rpx rgba(0, 0, 0, 0.1);
}
.btn {
  flex: 1;
  height: 90rpx;
  border-radius: 45rpx;
  font-size: 30rpx;
  font-weight: bold;
}
.btn-secondary {
  background: #f5f5f5;
  color: #333;
}
.people-row {
  display: flex;
  align-items: center;
  justify-content: space-between;
}
.people-label {
  font-size: 28rpx;
  color: #333;
  font-weight: bold;
}
.people-ctrl {
  display: flex;
  align-items: center;
  gap: 18rpx;
}
.people-btn {
  width: 64rpx;
  height: 64rpx;
  border-radius: 16rpx;
  background: #f5f5f5;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 36rpx;
  color: #333;
}
.people-value {
  width: 80rpx;
  text-align: center;
  font-size: 32rpx;
  font-weight: bold;
  color: #FF6B35;
}
</style>

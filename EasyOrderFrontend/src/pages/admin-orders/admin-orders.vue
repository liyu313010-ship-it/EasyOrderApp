<template>
  <view class="page">
    <view class="toolbar card">
      <view><text class="title">进行中订单</text><text class="hint">每 5 秒自动刷新</text></view>
      <button class="small" @tap="load">刷新</button>
    </view>
    <view v-if="loading" class="empty">加载中...</view>
    <view v-else-if="orders.length === 0" class="empty">暂无进行中订单</view>
    <view v-for="order in orders" :key="order.id" class="card order">
      <view class="head">
        <text class="table">{{ order.orderType === 'Delivery' ? '外送' : `桌号 ${order.tableNumber}` }}</text>
        <text class="status">{{ statusText(order.status) }}</text>
      </view>
      <view v-for="item in order.orderItems" :key="item.id" class="item">
        <text class="grow">{{ item.menuItemName }} <text v-if="item.spiceLevel" class="muted">({{ item.spiceLevel }})</text></text>
        <text>x{{ item.quantity }}</text>
      </view>
      <text v-if="order.remark" class="remark">备注：{{ order.remark }}</text>
      <view class="foot">
        <text class="muted">{{ formatTime(order.createdAt) }} · {{ order.peopleCount }}人</text>
        <button v-if="order.status === 'Submitted'" class="action" @tap="transition(order.id, 'Preparing')">接单</button>
        <button v-else-if="order.status === 'Preparing'" class="action green" @tap="transition(order.id, 'Served')">上菜</button>
        <text v-else-if="order.status === 'Served'" class="waiting">等待顾客结算</text>
        <button v-else class="action" @tap="transition(order.id, 'Completed')">完成订单</button>
      </view>
    </view>
  </view>
</template>

<script setup lang="ts">
import { onMounted, onUnmounted, ref } from 'vue'
import { orderApi, type Order } from '../../api'
import { useUserStore } from '../../stores/user'

const userStore = useUserStore()
const orders = ref<Order[]>([])
const loading = ref(false)
let timer: ReturnType<typeof setInterval> | undefined

const guardAdmin = () => {
  userStore.initFromStorage()
  if (userStore.isLoggedIn && userStore.role === 'Admin') return true
  uni.showToast({ title: '无管理员权限', icon: 'none' })
  setTimeout(() => uni.navigateBack(), 800)
  return false
}

const load = async (quiet = false) => {
  if (!guardAdmin()) return
  if (!quiet) loading.value = true
  try {
    const response = await orderApi.getAllOrders(1, 100)
    if (response.success && response.data) {
      orders.value = response.data.items.filter((x) => ['Submitted', 'Preparing', 'Served', 'Paid'].includes(x.status))
    }
  } finally {
    if (!quiet) loading.value = false
  }
}

const transition = async (id: number, status: string) => {
  uni.showLoading({ title: '处理中' })
  try {
    const response = await orderApi.updateOrderStatus(id, status)
    if (!response.success) uni.showToast({ title: response.message, icon: 'none' })
    await load(true)
  } finally { uni.hideLoading() }
}

const statusText = (status: string) => ({ Submitted: '待接单', Preparing: '制作中', Served: '已上菜', Paid: '已支付' }[status] || status)
const formatTime = (value: string) => new Date(value).toLocaleString()

onMounted(async () => {
  await load()
  timer = setInterval(() => load(true), 5000)
})
onUnmounted(() => { if (timer) clearInterval(timer) })
</script>

<style scoped>
.page { min-height: 100vh; padding: 24rpx; background: #f5f5f5; }
.card { padding: 28rpx; margin-bottom: 20rpx; border-radius: 20rpx; background: #fff; }
.toolbar, .head, .foot, .item { display: flex; align-items: center; justify-content: space-between; }
.title { display: block; font-size: 34rpx; font-weight: 700; }
.hint, .muted { color: #999; font-size: 23rpx; }
.small, .action { margin: 0; padding: 0 28rpx; font-size: 25rpx; color: #ff6b35; background: #fff5f0; border: 0; }
.table { font-size: 31rpx; font-weight: 700; }
.status, .waiting { color: #ff6b35; font-size: 25rpx; }
.head { padding-bottom: 18rpx; margin-bottom: 14rpx; border-bottom: 1rpx solid #eee; }
.item { padding: 10rpx 0; font-size: 27rpx; }
.grow { flex: 1; }
.remark { display: block; margin: 14rpx 0; padding: 14rpx; color: #8b4500; background: #fff9f0; border-radius: 10rpx; }
.foot { margin-top: 20rpx; }
.action { color: #fff; background: #ff6b35; }
.action.green { background: #4caf50; }
.empty { padding: 120rpx 0; text-align: center; color: #999; }
</style>

<template>
  <view class="page">
    <view class="topbar">
      <view class="brand"><text>易点餐</text><text class="next">NEXT</text></view>
      <view class="top-actions">
        <view class="table-pill" @click="goSelectTable">⌖ {{ tableNumber || '选桌' }}</view>
        <view class="avatar" @click="goLogin">{{ avatarLetter }}</view>
      </view>
    </view>

    <view class="hero">
      <text class="eyebrow">不是翻菜单，是一起做决定</text>
      <text class="hero-title">今晚，想吃点什么？</text>
      <text class="hero-copy">说出人数、口味和预算，灵感会主动来找你。</text>
      <view class="ai-entry" @click="goSmartOrder()">
        <view class="spark">✦</view>
        <view class="ai-copy">
          <text class="ai-title">一句话生成今晚菜单</text>
          <text class="ai-example">例：4个人，微辣，预算300元</text>
        </view>
        <text class="arrow">→</text>
      </view>
      <scroll-view scroll-x class="prompt-scroll" :show-scrollbar="false">
        <view class="prompt-list">
          <view v-for="prompt in quickPrompts" :key="prompt" class="prompt" @click="goSmartOrder(prompt)">{{ prompt }}</view>
        </view>
      </scroll-view>
    </view>

    <view class="section-head">
      <view><text class="section-title">先把分歧变成共识</text><text class="section-caption">每个人都被照顾到</text></view>
      <text class="section-link" @click="goCoCreate">一起选 →</text>
    </view>
    <view class="decision-grid">
      <view class="decision-card consensus" @click="goCoCreate">
        <view class="card-meta"><text>同桌共创</text><text>● ● ●</text></view>
        <text class="card-title">3 分钟找到交集</text>
        <text class="card-copy">收集忌口与偏好，自动生成大家都满意的菜单。</text>
        <view class="tags"><text>微辣</text><text>不吃香菜</text></view>
      </view>
      <view class="decision-card passport" @click="goTastePassport">
        <view class="card-meta"><text>口味护照</text><text>◎</text></view>
        <text class="card-title">越点越懂你</text>
        <text class="card-copy">记住偏好、预算和忌口，拒绝千篇一律推荐。</text>
        <view class="tags"><text>{{ tasteSummary[0] }}</text><text>{{ tasteSummary[1] }}</text></view>
      </view>
    </view>

    <view v-if="activeOrder" class="timeline-card" @click="goToOrders">
      <view class="timeline-head">
        <text class="timeline-title">桌 {{ activeOrder.tableNumber || tableNumber || '--' }} · 今晚进度</text>
        <text class="eta">{{ etaText }}</text>
      </view>
      <view class="steps">
        <view v-for="(step, index) in orderSteps" :key="step.key" class="step">
          <view class="dot" :class="{ done: index < activeStep, active: index === activeStep }"></view>
          <text :class="{ activeText: index === activeStep }">{{ step.label }}</text>
        </view>
      </view>
    </view>

    <view class="section-head recommendations-head">
      <view><text class="section-title">此刻适合你</text><text class="section-caption">根据时间与口味护照轻轻推荐</text></view>
      <text class="section-link" @click="shuffleRecommendations">换一组 ↻</text>
    </view>
    <scroll-view scroll-x class="dish-scroll" :show-scrollbar="false">
      <view class="dish-list">
        <view v-for="(item, index) in recommendations" :key="item.id" class="dish-card" :class="`tone-${index % 3}`" @click="goToDetail(item.id)">
          <view class="dish-art"><image v-if="item.imageUrl" :src="item.imageUrl" mode="aspectFill" /><text v-else>{{ dishIcons[index % dishIcons.length] }}</text></view>
          <text class="dish-name">{{ item.name }}</text>
          <text class="dish-desc">{{ item.description || '今日推荐 · 好评之选' }}</text>
          <view class="dish-foot"><text>¥{{ item.price }}</text><view class="add" @click.stop="addItem(item)">+</view></view>
        </view>
        <view v-if="!recommendations.length" v-for="item in fallbackDishes" :key="item.name" class="dish-card" :class="item.tone">
          <view class="dish-art"><text>{{ item.icon }}</text></view><text class="dish-name">{{ item.name }}</text><text class="dish-desc">{{ item.desc }}</text><view class="dish-foot"><text>{{ item.price }}</text><view class="add" @click="goToMenu">→</view></view>
        </view>
      </view>
    </scroll-view>

    <view class="service-row">
      <view @click="handleScan"><text>⌗</text><text>扫码入桌</text></view>
      <view @click="goToMenu"><text>▤</text><text>浏览菜单</text></view>
      <view @click="goToCart"><text>▣</text><text>购物车{{ cartCount ? ` ${cartCount}` : '' }}</text></view>
      <view @click="goToOrders"><text>◷</text><text>订单</text></view>
    </view>
  </view>
</template>

<script setup lang="ts">
import { computed, ref } from 'vue'
// @ts-ignore
import { onLoad, onShow, onPullDownRefresh } from '@dcloudio/uni-app'
import { useCartStore } from '../../stores/cart'
import { useUserStore } from '../../stores/user'
import { menuApi, orderApi, type MenuItem, type Order } from '../../api'

const cartStore = useCartStore()
const userStore = useUserStore()
const tableNumber = ref('')
const featuredItems = ref<MenuItem[]>([])
const activeOrder = ref<Order | null>(null)
const rotation = ref(0)

const quickPrompts = ['2 人轻食不超 120', '朋友聚餐微辣', '一个人也要好好吃']
const dishIcons = ['◒', '⌁', '✣']
const fallbackDishes = [
  { name: '番茄牛腩', desc: '暖胃 · 2 人食', price: '¥58', icon: '◒', tone: 'tone-0' },
  { name: '青椒小炒肉', desc: '微辣 · 下饭', price: '¥36', icon: '⌁', tone: 'tone-1' },
  { name: '桂花冰豆花', desc: '清甜 · 解辣', price: '¥16', icon: '✣', tone: 'tone-2' }
]
const orderSteps = [
  { key: 'submitted', label: '已下单' }, { key: 'preparing', label: '制作中' },
  { key: 'serving', label: '正在上菜' }, { key: 'done', label: '已上齐' }
]

const cartCount = computed(() => cartStore.totalCount)
const avatarLetter = computed(() => userStore.isLoggedIn ? (userStore.username?.slice(0, 1) || '我') : '客')
const recommendations = computed(() => {
  if (!featuredItems.value.length) return []
  return [...featuredItems.value, ...featuredItems.value].slice(rotation.value, rotation.value + 3)
})
const tasteSummary = computed(() => {
  const saved = uni.getStorageSync('tastePassport') as { tags?: string[] } | ''
  return saved && saved.tags?.length ? [...saved.tags, '待探索'].slice(0, 2) : ['低油', '酸甜']
})
const activeStep = computed(() => {
  const status = (activeOrder.value?.status || '').toLowerCase()
  if (['completed', 'paid', 'finished'].includes(status)) return 3
  if (['ready', 'serving'].includes(status)) return 2
  if (['preparing', 'confirmed', 'processing'].includes(status)) return 1
  return 0
})
const etaText = computed(() => activeStep.value >= 3 ? '已经上齐，慢慢享用' : activeStep.value >= 2 ? '下一道马上到' : '预计 12 分钟上齐')

onLoad(() => initialize())
onShow(() => { userStore.initFromStorage(); tableNumber.value = cartStore.tableNumber; void loadActiveOrder() })
onPullDownRefresh(async () => { await Promise.all([loadMenu(), loadActiveOrder()]); uni.stopPullDownRefresh() })

async function initialize() {
  userStore.initFromStorage()
  tableNumber.value = cartStore.tableNumber
  await Promise.all([loadMenu(), loadActiveOrder()])
}
async function loadMenu() {
  try {
    const res = await menuApi.getAllMenuItems()
    if (res.success && res.data) featuredItems.value = res.data.filter(item => item.isAvailable && item.isRecommended).slice(0, 8)
  } catch (error) { console.warn('首页菜单暂不可用', error) }
}
async function loadActiveOrder() {
  activeOrder.value = null
  if (!userStore.isLoggedIn || !userStore.userId) return
  try {
    const res = await orderApi.getOrdersByUserId(userStore.userId)
    if (res.success && res.data) activeOrder.value = res.data.find(order => !['cancelled', 'completed', 'paid', 'finished'].includes(order.status.toLowerCase())) || null
  } catch (error) { console.warn('订单进度暂不可用', error) }
}
function goSmartOrder(prompt = '') { uni.navigateTo({ url: `/pages/smart-order/smart-order${prompt ? `?prompt=${encodeURIComponent(prompt)}` : ''}` }) }
function goTastePassport() { uni.navigateTo({ url: '/pages/taste-passport/taste-passport' }) }
function goCoCreate() { uni.navigateTo({ url: '/pages/table-co-create/table-co-create' }) }
function shuffleRecommendations() { if (featuredItems.value.length > 3) rotation.value = (rotation.value + 1) % featuredItems.value.length }
function addItem(item: MenuItem) { cartStore.addToCart(item) }
function goToMenu() { uni.switchTab({ url: '/pages/menu/menu' }) }
function goToCart() { uni.switchTab({ url: '/pages/cart/cart' }) }
function goToOrders() { uni.switchTab({ url: '/pages/order/order' }) }
function goToDetail(id: number) { uni.navigateTo({ url: `/pages/detail/detail?id=${id}` }) }
function goLogin() { userStore.isLoggedIn ? uni.switchTab({ url: '/pages/profile/profile' }) : uni.navigateTo({ url: '/pages/login/login' }) }
function goSelectTable() { uni.navigateTo({ url: '/pages/table-select/table-select' }) }
function handleScan() {
  uni.scanCode({
    success: ({ result }) => {
      const match = result.match(/[?&]tableNumber=([^&]+)/)
      if (match) { const number = decodeURIComponent(match[1]); tableNumber.value = number; cartStore.setTableNumber(number) }
      uni.showToast({ title: match ? '已加入餐桌' : '已扫码', icon: 'success' })
    },
    fail: () => uni.showToast({ title: '未识别到桌码', icon: 'none' })
  })
}
</script>

<style scoped>
.page{min-height:100vh;background:#fff8ee;color:#211a17;padding:44rpx 32rpx 54rpx;box-sizing:border-box}.topbar,.top-actions,.brand,.section-head,.card-meta,.timeline-head,.steps,.dish-foot{display:flex;align-items:center;justify-content:space-between}.brand{justify-content:flex-start;gap:12rpx;font-size:36rpx;font-weight:800}.next{background:#211a17;color:#fff;border-radius:999rpx;padding:5rpx 12rpx;font-size:16rpx;letter-spacing:2rpx}.top-actions{gap:12rpx}.table-pill{background:#fff;border:1rpx solid #f0ded1;border-radius:999rpx;padding:14rpx 20rpx;font-size:22rpx}.avatar{width:58rpx;height:58rpx;border-radius:50%;background:#ff5a2a;color:#fff;display:flex;align-items:center;justify-content:center;font-weight:700}.hero{margin-top:50rpx}.eyebrow{display:block;color:#ff5a2a;font-size:23rpx;font-weight:700;margin-bottom:14rpx}.hero-title{display:block;font-size:60rpx;line-height:1.16;font-weight:900;letter-spacing:-2rpx}.hero-copy{display:block;color:#74645b;font-size:26rpx;margin:18rpx 0 28rpx}.ai-entry{display:flex;align-items:center;background:#211a17;color:#fff;border-radius:32rpx;padding:28rpx;box-shadow:0 18rpx 40rpx rgba(33,26,23,.18)}.spark{width:70rpx;height:70rpx;border-radius:22rpx;background:#ff7043;display:flex;align-items:center;justify-content:center;font-size:34rpx}.ai-copy{flex:1;margin-left:22rpx}.ai-title,.ai-example{display:block}.ai-title{font-size:29rpx;font-weight:700}.ai-example{font-size:21rpx;color:#cbbdb4;margin-top:6rpx}.arrow{font-size:40rpx}.prompt-scroll{white-space:nowrap;margin-top:18rpx}.prompt-list{display:inline-flex;gap:12rpx}.prompt{background:#fff;border:1rpx solid #eddcd1;border-radius:999rpx;padding:12rpx 20rpx;font-size:21rpx}.section-head{margin:48rpx 0 20rpx}.section-title,.section-caption{display:block}.section-title{font-size:32rpx;font-weight:800}.section-caption{font-size:20rpx;color:#8a776c;margin-top:4rpx}.section-link{font-size:22rpx;color:#ff5a2a;font-weight:700}.decision-grid{display:grid;grid-template-columns:1fr 1fr;gap:18rpx}.decision-card{border-radius:30rpx;padding:24rpx;min-height:250rpx;box-sizing:border-box}.consensus{background:#ddf4e6}.passport{background:#ffdccf}.card-meta{font-size:20rpx;font-weight:700}.consensus .card-meta{color:#256b45}.passport .card-meta{color:#9c3b1e}.card-title{display:block;font-size:28rpx;font-weight:800;margin-top:22rpx}.card-copy{display:block;font-size:21rpx;line-height:1.55;color:#5d5049;margin-top:10rpx}.tags{display:flex;gap:8rpx;margin-top:18rpx;flex-wrap:wrap}.tags text{background:rgba(255,255,255,.75);border-radius:999rpx;padding:7rpx 12rpx;font-size:18rpx}.timeline-card{background:#fff;border:1rpx solid #f0ded1;border-radius:30rpx;padding:26rpx;margin-top:28rpx}.timeline-title{font-size:26rpx;font-weight:800}.eta{font-size:20rpx;color:#ff5a2a}.steps{margin-top:24rpx}.step{display:flex;flex-direction:column;align-items:center;gap:8rpx;color:#a99b92;font-size:18rpx}.dot{width:18rpx;height:18rpx;border-radius:50%;background:#e7ddd6}.dot.done{background:#43a36b}.dot.active{background:#ff5a2a;box-shadow:0 0 0 8rpx rgba(255,90,42,.12)}.activeText{color:#4d4039;font-weight:700}.recommendations-head{margin-top:48rpx}.dish-scroll{white-space:nowrap}.dish-list{display:inline-flex;gap:18rpx;padding-bottom:12rpx}.dish-card{display:inline-flex;vertical-align:top;flex-direction:column;width:240rpx;border-radius:28rpx;padding:20rpx;box-sizing:border-box}.tone-0{background:#ffe1d5}.tone-1{background:#ddf4e6}.tone-2{background:#f2e3ff}.dish-art{height:110rpx;border-radius:20rpx;background:rgba(255,255,255,.72);display:flex;align-items:center;justify-content:center;font-size:50rpx;overflow:hidden}.dish-art image{width:100%;height:100%}.dish-name{font-size:25rpx;font-weight:800;margin-top:16rpx}.dish-desc{font-size:18rpx;color:#74645b;overflow:hidden;text-overflow:ellipsis;margin-top:5rpx}.dish-foot{margin-top:16rpx;color:#ff5a2a;font-size:24rpx;font-weight:800}.add{width:40rpx;height:40rpx;border-radius:50%;background:#211a17;color:#fff;display:flex;align-items:center;justify-content:center}.service-row{display:grid;grid-template-columns:repeat(4,1fr);background:#211a17;border-radius:30rpx;padding:22rpx 10rpx;margin-top:38rpx}.service-row view{color:#c8bab1;display:flex;flex-direction:column;align-items:center;gap:7rpx;font-size:19rpx}.service-row view text:first-child{font-size:30rpx;color:#ff7043}@media (max-width:350px){.decision-grid{grid-template-columns:1fr}.hero-title{font-size:52rpx}}
</style>

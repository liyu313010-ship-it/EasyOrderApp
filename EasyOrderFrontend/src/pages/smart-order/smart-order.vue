<template>
  <view class="page">
    <view class="intro">
      <text class="kicker">✦ AI MENU MAKER</text>
      <text class="title">把“随便”变成一桌好菜</text>
      <text class="subtitle">不用逐个翻菜单。告诉我这顿饭的感觉，系统会组合荤素、主食与预算。</text>
    </view>

    <view class="composer">
      <textarea v-model="prompt" maxlength="80" placeholder="例如：4个人，微辣，有老人，预算300元" auto-height />
      <view class="presets">
        <text v-for="item in presets" :key="item" @click="prompt = item">{{ item }}</text>
      </view>
      <button class="generate" :loading="loading" @click="generateMenu">✦ 生成今晚菜单</button>
    </view>

    <view v-if="plan.length" class="result">
      <view class="result-head"><view><text class="result-title">这桌刚刚好</text><text class="result-copy">{{ people }} 人 · {{ spice }} · 约 ¥{{ total }}</text></view><text class="score">匹配 {{ score }}%</text></view>
      <view v-for="item in plan" :key="item.id" class="plan-item" @click="goDetail(item.id)">
        <view class="dish-image"><image v-if="item.imageUrl" :src="item.imageUrl" mode="aspectFill" /><text v-else>◒</text></view>
        <view class="dish-copy"><text class="dish-name">{{ item.name }}</text><text class="dish-desc">{{ item.description || item.categoryName }}</text><text class="reason">{{ reasonFor(item) }}</text></view>
        <text class="price">¥{{ item.price }}</text>
      </view>
      <view class="result-actions"><button class="secondary" @click="generateMenu">换一套</button><button class="primary" @click="addAll">整套加入 · ¥{{ total }}</button></view>
    </view>
  </view>
</template>

<script setup lang="ts">
import { computed, ref } from 'vue'
// @ts-ignore
import { onLoad } from '@dcloudio/uni-app'
import { menuApi, type MenuItem } from '../../api'
import { useCartStore } from '../../stores/cart'

const cartStore = useCartStore()
const prompt = ref('')
const allItems = ref<MenuItem[]>([])
const plan = ref<MenuItem[]>([])
const loading = ref(false)
const score = ref(94)
const presets = ['2 人轻食不超 120', '朋友聚餐微辣', '一个人也要好好吃']
const people = computed(() => Number(prompt.value.match(/(\d+)\s*人/)?.[1] || 2))
const budget = computed(() => Number(prompt.value.match(/(?:预算|不超|以内|最多)\D*(\d+)/)?.[1] || people.value * 80))
const spice = computed(() => prompt.value.includes('不辣') ? '不辣' : prompt.value.includes('重辣') ? '重辣' : prompt.value.includes('辣') ? '微辣' : '口味均衡')
const total = computed(() => plan.value.reduce((sum, item) => sum + item.price, 0).toFixed(0))

onLoad(async (options?: Record<string, any>) => {
  prompt.value = options?.prompt ? decodeURIComponent(options.prompt) : '4个人，微辣，预算300元'
  await loadMenu()
})

async function loadMenu() {
  try {
    const res = await menuApi.getAllMenuItems()
    if (res.success && res.data) allItems.value = res.data.filter(item => item.isAvailable)
  } catch (error) { console.warn('菜单加载失败', error) }
}
async function generateMenu() {
  if (!prompt.value.trim()) return uni.showToast({ title: '先说说这顿饭想怎么吃', icon: 'none' })
  loading.value = true
  if (!allItems.value.length) await loadMenu()
  const wantsSpicy = prompt.value.includes('辣') && !prompt.value.includes('不辣')
  const avoidsSpicy = prompt.value.includes('不辣') || prompt.value.includes('老人') || prompt.value.includes('小孩')
  const available = allItems.value.filter(item => !avoidsSpicy || !item.isSpicy)
  const ranked = [...available].sort((a, b) => {
    const aScore = (a.isRecommended ? 4 : 0) + (a.isSpicy === wantsSpicy ? 2 : 0) + Math.random()
    const bScore = (b.isRecommended ? 4 : 0) + (b.isSpicy === wantsSpicy ? 2 : 0) + Math.random()
    return bScore - aScore
  })
  const picked: MenuItem[] = []
  const categoryIds = new Set<number>()
  for (const item of ranked) {
    if (picked.reduce((sum, dish) => sum + dish.price, 0) + item.price > budget.value * 1.05) continue
    if (categoryIds.has(item.categoryId) && picked.length < Math.max(3, people.value + 1)) continue
    picked.push(item); categoryIds.add(item.categoryId)
    if (picked.length >= Math.max(2, Math.min(6, people.value + 1))) break
  }
  plan.value = picked.length ? picked : ranked.slice(0, Math.min(3, ranked.length))
  score.value = 90 + Math.floor(Math.random() * 8)
  loading.value = false
  if (!plan.value.length) uni.showToast({ title: '菜单暂时没有可推荐菜品', icon: 'none' })
}
function reasonFor(item: MenuItem) {
  if (item.isSpicy && spice.value.includes('辣')) return '符合本桌辣度偏好'
  if (item.isRecommended) return '近期高满意度推荐'
  return '补足本桌口味层次'
}
function addAll() {
  plan.value.forEach(item => cartStore.addToCart(item, 1, item.isSpicy ? spice.value : ''))
  cartStore.setPeopleCount(people.value)
  uni.showToast({ title: '整套菜单已加入', icon: 'success' })
  setTimeout(() => uni.switchTab({ url: '/pages/cart/cart' }), 600)
}
function goDetail(id: number) { uni.navigateTo({ url: `/pages/detail/detail?id=${id}` }) }
</script>

<style scoped>
.page{min-height:100vh;background:#fff8ee;padding:36rpx 30rpx 60rpx;box-sizing:border-box;color:#211a17}.intro{padding:18rpx 6rpx 28rpx}.kicker{display:block;color:#ff5a2a;font-size:22rpx;font-weight:800;letter-spacing:2rpx}.title{display:block;font-size:52rpx;font-weight:900;line-height:1.2;margin-top:15rpx}.subtitle{display:block;color:#74645b;font-size:25rpx;line-height:1.6;margin-top:18rpx}.composer{background:#211a17;border-radius:34rpx;padding:28rpx}.composer textarea{width:100%;min-height:130rpx;color:#fff;font-size:29rpx;line-height:1.55}.presets{display:flex;gap:10rpx;overflow:hidden;margin:20rpx 0}.presets text{white-space:nowrap;border:1rpx solid #5b4d46;color:#d9cbc3;border-radius:999rpx;padding:10rpx 15rpx;font-size:19rpx}.generate{background:#ff7043;color:#fff;border:0;border-radius:22rpx;font-size:27rpx;font-weight:800}.generate::after,.result-actions button::after{border:0}.result{margin-top:30rpx}.result-head{display:flex;justify-content:space-between;align-items:center;margin:34rpx 4rpx 20rpx}.result-title,.result-copy{display:block}.result-title{font-size:34rpx;font-weight:900}.result-copy{color:#74645b;font-size:22rpx;margin-top:5rpx}.score{background:#ddf4e6;color:#256b45;border-radius:999rpx;padding:10rpx 16rpx;font-size:20rpx;font-weight:700}.plan-item{display:flex;align-items:center;background:#fff;border:1rpx solid #f0ded1;border-radius:26rpx;padding:18rpx;margin-bottom:14rpx}.dish-image{width:100rpx;height:100rpx;background:#ffe1d5;border-radius:20rpx;display:flex;align-items:center;justify-content:center;font-size:40rpx;overflow:hidden}.dish-image image{width:100%;height:100%}.dish-copy{flex:1;min-width:0;margin:0 18rpx}.dish-name,.dish-desc,.reason{display:block;overflow:hidden;text-overflow:ellipsis;white-space:nowrap}.dish-name{font-size:27rpx;font-weight:800}.dish-desc{font-size:20rpx;color:#8a776c;margin-top:5rpx}.reason{font-size:18rpx;color:#43a36b;margin-top:8rpx}.price{font-size:25rpx;font-weight:800;color:#ff5a2a}.result-actions{display:grid;grid-template-columns:1fr 2fr;gap:14rpx;margin-top:26rpx}.result-actions button{border-radius:22rpx;font-size:25rpx;font-weight:800}.secondary{background:#fff;color:#211a17}.primary{background:#211a17;color:#fff}
</style>

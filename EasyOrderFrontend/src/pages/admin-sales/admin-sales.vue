<template>
  <view class="page">
    <view class="card">
      <text class="title">销售统计</text>
      <text class="subtitle">按周期查看订单与销售额</text>
    </view>

    <view class="card">
      <view class="list-header">
        <text class="section-title">销售统计</text>
        <view class="period-selector">
          <text class="period-opt" :class="{ active: period === 'week' }" @tap="loadSales('week')">周</text>
          <text class="period-opt" :class="{ active: period === 'month' }" @tap="loadSales('month')">月</text>
          <text class="period-opt" :class="{ active: period === 'year' }" @tap="loadSales('year')">年</text>
        </view>
      </view>

      <view v-if="loading" class="loading"><text>加载中...</text></view>
      <view v-else class="sales-list">
        <view class="sales-summary">
          <view class="summary-item">
            <text class="summary-val">¥{{ stats.reduce((acc, s) => acc + s.totalAmount, 0).toFixed(2) }}</text>
            <text class="summary-label">总销售额</text>
          </view>
          <view class="summary-item">
            <text class="summary-val">{{ stats.reduce((acc, s) => acc + s.orderCount, 0) }}</text>
            <text class="summary-label">总订单数</text>
          </view>
        </view>

        <view v-if="stats.length === 0" class="empty"><text class="empty-text">暂无数据</text></view>
        <view v-else>
          <view class="chart-card">
            <text class="chart-title">销售额趋势（折线图）</text>
            <canvas
              canvas-id="sales_line"
              id="sales_line"
              class="sales-canvas"
              :style="{ width: chartSize.widthPx + 'px', height: chartSize.heightPx + 'px' }"
            ></canvas>
            <text class="chart-hint">提示：横轴为日期，纵轴为销售额（¥）</text>
          </view>

          <view class="chart-list">
          <view v-for="s in stats" :key="s.date" class="stat-row">
            <text class="stat-date">{{ s.date }}</text>
            <view class="stat-bar-container">
              <view class="stat-bar" :style="{ width: (s.totalAmount / (maxAmount || 1) * 100) + '%' }"></view>
            </view>
            <text class="stat-amount">¥{{ s.totalAmount }}</text>
          </view>
          </view>
        </view>
      </view>
    </view>
  </view>
</template>

<script setup lang="ts">
import { computed, nextTick, onMounted, ref } from 'vue'
import { onShow } from '@dcloudio/uni-app'
import { useUserStore } from '../../stores/user'
import { salesApi, type SalesStat } from '../../api'

const userStore = useUserStore()
const loading = ref(false)
const period = ref<'week' | 'month' | 'year'>('month')
const stats = ref<SalesStat[]>([])

const guardAdmin = () => {
  userStore.initFromStorage()
  if (!userStore.isLoggedIn || userStore.username !== 'admin') {
    uni.showToast({ title: '无权限，请用 admin 登录', icon: 'none' })
    setTimeout(() => uni.navigateBack(), 1200)
    return false
  }
  return true
}

const maxAmount = computed(() => Math.max(...stats.value.map((s) => s.totalAmount), 0))

const chartSize = computed(() => {
  const widthPx = uni.upx2px(690)
  const heightPx = uni.upx2px(260)
  return { widthPx, heightPx }
})

const drawLineChart = () => {
  if (stats.value.length === 0) return
  const { widthPx, heightPx } = chartSize.value
  const ctx = uni.createCanvasContext('sales_line')
  const paddingLeft = uni.upx2px(20)
  const paddingRight = uni.upx2px(20)
  const paddingTop = uni.upx2px(20)
  const paddingBottom = uni.upx2px(40)
  const w = widthPx
  const h = heightPx
  const plotW = w - paddingLeft - paddingRight
  const plotH = h - paddingTop - paddingBottom

  const maxV = Math.max(...stats.value.map((s) => s.totalAmount), 0) || 1
  const minV = Math.min(...stats.value.map((s) => s.totalAmount), maxV)
  const span = Math.max(maxV - minV, 1)

  const points =
    stats.value.length === 1
      ? [
          {
            x: paddingLeft + plotW / 2,
            y: paddingTop + (1 - (stats.value[0].totalAmount - minV) / span) * plotH
          }
        ]
      : stats.value.map((s, i) => {
          const x = paddingLeft + (i * plotW) / (stats.value.length - 1)
          const y = paddingTop + (1 - (s.totalAmount - minV) / span) * plotH
          return { x, y }
        })

  ctx.clearRect(0, 0, w, h)

  ctx.setStrokeStyle('#f0f0f0')
  ctx.setLineWidth(1)
  for (let i = 0; i < 3; i++) {
    const y = paddingTop + (i * plotH) / 2
    ctx.beginPath()
    ctx.moveTo(paddingLeft, y)
    ctx.lineTo(w - paddingRight, y)
    ctx.stroke()
  }

  if (points.length > 1) {
    ctx.setStrokeStyle('#FF6B35')
    ctx.setLineWidth(2)
    ctx.beginPath()
    ctx.moveTo(points[0].x, points[0].y)
    for (let i = 1; i < points.length; i++) ctx.lineTo(points[i].x, points[i].y)
    ctx.stroke()
  }

  ctx.setFillStyle('#FF6B35')
  for (const p of points) {
    ctx.beginPath()
    ctx.arc(p.x, p.y, 3, 0, Math.PI * 2)
    ctx.fill()
  }

  ctx.setFillStyle('#999')
  ctx.setFontSize(10)
  const firstLabel = stats.value[0].date
  const lastLabel = stats.value[stats.value.length - 1].date
  ctx.fillText(firstLabel, paddingLeft, h - uni.upx2px(10))
  if (stats.value.length > 1) {
    ctx.fillText(lastLabel, w - paddingRight - uni.upx2px(140), h - uni.upx2px(10))
  }

  ctx.setFillStyle('#666')
  ctx.setFontSize(10)
  ctx.fillText(`¥${maxV.toFixed(0)}`, paddingLeft, paddingTop + uni.upx2px(10))
  ctx.fillText(`¥${minV.toFixed(0)}`, paddingLeft, paddingTop + plotH + uni.upx2px(14))

  ctx.draw()
}

const loadSales = async (p: 'week' | 'month' | 'year') => {
  if (!guardAdmin()) return
  period.value = p
  loading.value = true
  try {
    const res = await salesApi.getStats(p)
    if (res.success && res.data) stats.value = res.data
  } finally {
    loading.value = false
  }
  await nextTick()
  setTimeout(() => drawLineChart(), 80)
}

onMounted(() => {
  guardAdmin()
})

onShow(() => {
  loadSales(period.value)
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
.period-selector {
  display: flex;
  gap: 12rpx;
}
.period-opt {
  font-size: 24rpx;
  padding: 8rpx 18rpx;
  border-radius: 999rpx;
  background: #f5f5f5;
  color: #666;
}
.period-opt.active {
  background: #FFF5F0;
  border: 2rpx solid rgba(255, 107, 53, 0.35);
  color: #FF6B35;
  font-weight: bold;
}
.loading {
  padding: 30rpx 0;
  text-align: center;
  color: #666;
}
.sales-summary {
  display: flex;
  gap: 20rpx;
  margin-bottom: 18rpx;
}
.summary-item {
  flex: 1;
  background: #fafafa;
  border-radius: 16rpx;
  padding: 18rpx 20rpx;
}
.summary-val {
  display: block;
  font-size: 30rpx;
  font-weight: bold;
  color: #333;
}
.summary-label {
  display: block;
  margin-top: 8rpx;
  font-size: 24rpx;
  color: #999;
}
.empty {
  padding: 40rpx 0;
  text-align: center;
}
.empty-text {
  color: #999;
}
.chart-list {
  display: flex;
  flex-direction: column;
  gap: 16rpx;
}
.chart-card {
  background: #fafafa;
  border-radius: 16rpx;
  padding: 18rpx 20rpx;
  margin-bottom: 18rpx;
}
.chart-title {
  display: block;
  font-size: 26rpx;
  font-weight: bold;
  color: #333;
  margin-bottom: 12rpx;
}
.sales-canvas {
  background: #fff;
  border-radius: 12rpx;
}
.chart-hint {
  display: block;
  margin-top: 10rpx;
  font-size: 22rpx;
  color: #999;
}
.stat-row {
  display: flex;
  align-items: center;
  gap: 12rpx;
}
.stat-date {
  width: 180rpx;
  font-size: 24rpx;
  color: #666;
}
.stat-bar-container {
  flex: 1;
  height: 16rpx;
  border-radius: 10rpx;
  background: #f0f0f0;
  overflow: hidden;
}
.stat-bar {
  height: 100%;
  background: #FF6B35;
  border-radius: 10rpx;
}
.stat-amount {
  width: 160rpx;
  text-align: right;
  font-size: 24rpx;
  color: #333;
}
</style>

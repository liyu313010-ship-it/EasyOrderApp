<template>
  <view class="page">
    <view class="hero">
      <text class="title">后台管理</text>
      <text class="subtitle">按业务模块独立维护，减少页面耦合</text>
    </view>
    <view class="grid">
      <view v-for="item in modules" :key="item.url" class="card" @tap="open(item.url)">
        <text class="icon">{{ item.icon }}</text>
        <view class="copy">
          <text class="name">{{ item.name }}</text>
          <text class="desc">{{ item.desc }}</text>
        </view>
        <text class="arrow">›</text>
      </view>
    </view>
  </view>
</template>

<script setup lang="ts">
import { onMounted } from 'vue'
import { useUserStore } from '../../stores/user'

const userStore = useUserStore()
const modules = [
  { icon: '🍽️', name: '菜单管理', desc: '分类、菜品与上下架', url: '/pages/admin-menu/admin-menu' },
  { icon: '🧾', name: '订单管理', desc: '接单、制作与上菜', url: '/pages/admin-orders/admin-orders' },
  { icon: '▦', name: '桌码管理', desc: '生成和打印桌码', url: '/pages/admin-tables/admin-tables' },
  { icon: '👥', name: '用户管理', desc: '状态与临时密码', url: '/pages/admin-users/admin-users' },
  { icon: '🎟️', name: '优惠券管理', desc: '创建和发放优惠券', url: '/pages/admin-coupons/admin-coupons' },
  { icon: '⭐', name: '评价管理', desc: '查看与处理评价', url: '/pages/admin-reviews/admin-reviews' },
  { icon: '📈', name: '销售统计', desc: '订单与收入趋势', url: '/pages/admin-sales/admin-sales' },
  { icon: '💬', name: '消息中心', desc: '用户消息和客服会话', url: '/pages/messages/messages' }
]

const guardAdmin = () => {
  userStore.initFromStorage()
  if (userStore.isLoggedIn && userStore.role === 'Admin') return true
  uni.showToast({ title: '无管理员权限', icon: 'none' })
  setTimeout(() => uni.navigateBack(), 800)
  return false
}

const open = (url: string) => {
  if (guardAdmin()) uni.navigateTo({ url })
}

onMounted(guardAdmin)
</script>

<style scoped>
.page { min-height: 100vh; padding: 28rpx; background: #f5f5f5; }
.hero { padding: 36rpx; margin-bottom: 24rpx; border-radius: 24rpx; color: #fff; background: linear-gradient(135deg, #ff6b35, #ff9f43); }
.title, .subtitle, .name, .desc { display: block; }
.title { font-size: 42rpx; font-weight: 700; }
.subtitle { margin-top: 10rpx; font-size: 25rpx; opacity: .9; }
.grid { display: grid; grid-template-columns: 1fr 1fr; gap: 20rpx; }
.card { min-height: 170rpx; padding: 26rpx; border-radius: 22rpx; background: #fff; display: flex; align-items: center; box-shadow: 0 5rpx 18rpx rgba(0,0,0,.05); }
.icon { font-size: 44rpx; margin-right: 18rpx; }
.copy { flex: 1; }
.name { color: #333; font-size: 29rpx; font-weight: 700; }
.desc { margin-top: 8rpx; color: #999; font-size: 22rpx; line-height: 1.4; }
.arrow { color: #bbb; font-size: 40rpx; }
@media (max-width: 460px) { .grid { grid-template-columns: 1fr; } }
</style>

<template>
  <view class="index-page">
    <view v-if="showSplash" class="splash-screen">
      <view class="splash-content">
        <text class="splash-logo">🥘</text>
        <text class="splash-title">易点餐</text>
        <text class="splash-subtitle">美味即刻送达...</text>
      </view>
    </view>

    <view class="header">
      <view class="login-entry" @click="goLogin">
        <text class="login-text">{{ isLoggedIn ? (username || '已登录') : '点击登录' }}</text>
      </view>
      <view v-if="!logoUrl" class="logo placeholder">
        <text class="logo-emoji">🍽️</text>
      </view>
      <image v-else class="logo" :src="logoUrl" mode="aspectFill" @error="() => (logoUrl = '')"></image>
      <text class="title">易点餐</text>
      <text class="subtitle">让点餐更简单，让生活更美味</text>
      <view class="header-bg-curve"></view>
    </view>

    <view class="content">
      <HomeBanner :images="bannerImages" />

      <QuickActions 
        :cart-count="cartCount"
        @scan="handleScan"
        @menu="goToMenu"
        @cart="goToCart"
        @orders="goToOrders"
      />

      <FeaturedItems 
        :items="featuredItems"
        @more="goToMenu"
        @click-item="goToDetail"
      />

      <TableSelector 
        :table-number="tableNumber"
        @select="goSelectTable"
      />
    </view>

    <view class="footer">
      <text class="footer-text">© 2025 易点餐 · 让美食触手可及</text>
    </view>
  </view>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
// @ts-ignore
import { onShow, onPullDownRefresh } from '@dcloudio/uni-app'
import { useCartStore } from '../../stores/cart'
import { useUserStore } from '../../stores/user'
import { menuApi, type MenuItem } from '../../api'
import HomeBanner from '../../components/HomeBanner/HomeBanner.vue'
import QuickActions from '../../components/QuickActions/QuickActions.vue'
import FeaturedItems from '../../components/FeaturedItems/FeaturedItems.vue'
import TableSelector from '../../components/TableSelector/TableSelector.vue'

const cartStore = useCartStore()
const userStore = useUserStore()

const tableNumber = ref('')
const featuredItems = ref<MenuItem[]>([])
// 首页「易点餐」Logo（图1红框：左上圆形图）
// 替换为本地图片：把文件放到 EasyOrderFrontend/src/static/ui/logo.png
// 然后把 logoUrl 设为：'/static/ui/logo.png'
// 建议尺寸：至少 280x280（圆形显示，最好透明背景 PNG），高清可用 512x512
const logoUrl = ref('')

// 首页红框「三个轮播图」（图1红框中间的大卡片）
// 替换为本地图片：把文件放到 EasyOrderFrontend/src/static/banners/banner1.jpg...banner3.jpg
// 然后把 bannerImages 设为：['/static/banners/banner1.jpg','/static/banners/banner2.jpg','/static/banners/banner3.jpg']
// 建议尺寸：1500x720（对应页面约 750x360 rpx），JPG/PNG 均可，比例尽量接近 2.08:1
const bannerImages = ref<string[]>(['', '', ''])
const showSplash = ref(true)

const cartCount = computed(() => cartStore.totalCount)
const isLoggedIn = computed(() => userStore.isLoggedIn)
const username = computed(() => userStore.username)

onMounted(async () => {
  // Simulate splash screen delay
  setTimeout(() => {
    showSplash.value = false
  }, 2000)

  userStore.initFromStorage()
  
  if (cartStore.tableNumber) {
    tableNumber.value = cartStore.tableNumber
  }

  await loadFeaturedItems()
})

onShow(() => {
  userStore.initFromStorage()
  tableNumber.value = cartStore.tableNumber
})

onPullDownRefresh(async () => {
  await loadFeaturedItems()
  uni.stopPullDownRefresh()
})

const loadFeaturedItems = async () => {
  try {
    const res = await menuApi.getAllMenuItems()
    if (res.success && res.data) {
      featuredItems.value = res.data.filter((item: MenuItem) => item.isRecommended).slice(0, 5)
    }
  } catch (error) {
    console.error('Load featured items error:', error)
  }
}

const handleScan = () => {
  if (!isLoggedIn.value) {
    uni.showToast({
      title: '请先登录',
      icon: 'none'
    })
    setTimeout(() => {
      uni.navigateTo({ url: '/pages/login/login' })
    }, 1500)
    return
  }

  uni.scanCode({
    success: (res) => {
      console.log('Scan result:', res.result)
      const params = parseQueryParams(res.result)
      if (params.tableNumber) {
        tableNumber.value = params.tableNumber
        cartStore.setTableNumber(params.tableNumber)
        uni.showToast({
          title: '桌号已设置',
          icon: 'success'
        })
      }
      goToMenu()
    },
    fail: () => {
      uni.showToast({
        title: '扫码失败',
        icon: 'none'
      })
    }
  })
}

const parseQueryParams = (url: string) => {
  const params: any = {}
  const queryString = url.split('?')[1]
  if (queryString) {
    queryString.split('&').forEach(param => {
      const [key, value] = param.split('=')
      params[key] = decodeURIComponent(value)
    })
  }
  return params
}

const goSelectTable = () => {
  if (!isLoggedIn.value) {
    uni.showToast({
      title: '请先登录',
      icon: 'none'
    })
    setTimeout(() => {
      uni.navigateTo({ url: '/pages/login/login' })
    }, 1500)
    return
  }
  uni.navigateTo({ url: '/pages/table-select/table-select' })
}

const goToMenu = () => {
  uni.switchTab({
    url: '/pages/menu/menu'
  })
}

const goLogin = () => {
  if (isLoggedIn.value) {
    uni.switchTab({ url: '/pages/profile/profile' })
    return
  }
  uni.navigateTo({ url: '/pages/login/login' })
}

const goToCart = () => {
  uni.switchTab({
    url: '/pages/cart/cart'
  })
}

const goToOrders = () => {
  uni.switchTab({
    url: '/pages/order/order'
  })
}

const goToDetail = (id: number) => {
  uni.navigateTo({
    url: `/pages/detail/detail?id=${id}`
  })
}
</script>

<style scoped>
.index-page {
  min-height: 100vh;
  background: #f8f8f8;
  position: relative;
}

/* Splash Screen */
.splash-screen {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background: #FF6B35;
  z-index: 9999;
  display: flex;
  align-items: center;
  justify-content: center;
  animation: fadeOut 0.5s ease-out 1.8s forwards;
}

.splash-content {
  text-align: center;
  color: white;
}

.splash-logo {
  font-size: 120rpx;
  display: block;
  margin-bottom: 20rpx;
  animation: bounce 1s infinite;
}

.splash-title {
  font-size: 60rpx;
  font-weight: bold;
  display: block;
  margin-bottom: 10rpx;
}

.splash-subtitle {
  font-size: 30rpx;
  opacity: 0.9;
}

@keyframes bounce {
  0%, 100% { transform: translateY(0); }
  50% { transform: translateY(-20rpx); }
}

@keyframes fadeOut {
  to { opacity: 0; visibility: hidden; }
}

/* Header */
.header {
  background: linear-gradient(135deg, #FF6B35 0%, #FF9F43 100%);
  padding: 80rpx 40rpx 100rpx;
  color: white;
  border-radius: 0 0 50rpx 50rpx;
  box-shadow: 0 10rpx 30rpx rgba(255, 107, 53, 0.2);
  position: relative;
  margin-bottom: -60rpx;
}

.login-entry {
  position: absolute;
  top: 60rpx;
  right: 30rpx;
  background: rgba(255, 255, 255, 0.2);
  padding: 10rpx 24rpx;
  border-radius: 30rpx;
  border: 2rpx solid rgba(255, 255, 255, 0.4);
}

.login-text {
  font-size: 26rpx;
  font-weight: bold;
}

.logo {
  width: 140rpx;
  height: 140rpx;
  border-radius: 50%;
  border: 6rpx solid rgba(255, 255, 255, 0.3);
  margin-bottom: 20rpx;
  background: white;
}

.logo.placeholder {
  display: flex;
  align-items: center;
  justify-content: center;
}

.logo-emoji {
  font-size: 64rpx;
}

.title {
  font-size: 48rpx;
  font-weight: bold;
  margin-bottom: 10rpx;
}

.subtitle {
  font-size: 28rpx;
  opacity: 0.9;
}

.content {
  padding: 0 30rpx 40rpx;
}

.footer {
  text-align: center;
  padding: 40rpx 0 60rpx;
}

.footer-text {
  font-size: 24rpx;
  color: #CCC;
}
</style>

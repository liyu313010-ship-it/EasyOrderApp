<template>
  <view class="menu-page">
    <view class="search-bar">
      <view class="table-bar" @click="goSelectTable">
        <text class="table-text">桌号：{{ tableNumber || '未设置' }}</text>
        <text class="table-arrow">›</text>
      </view>
      <view class="search-input-wrapper">
        <text class="search-icon">🔍</text>
        <input class="search-input" v-model="searchKeyword" placeholder="搜索菜品" @input="handleSearch" />
      </view>
    </view>

    <view class="menu-content">
      <scroll-view class="category-sidebar" scroll-y>
        <view 
          v-for="category in categories" 
          :key="category.id" 
          class="category-item"
          :class="{ active: selectedCategoryId === category.id }"
          @click="selectCategory(category.id)"
        >
          <text class="category-icon">{{ category.icon || '🍽️' }}</text>
          <text class="category-name">{{ category.name }}</text>
        </view>
      </scroll-view>

      <scroll-view class="menu-items" scroll-y @scrolltolower="loadMore">
        <view v-if="loading" class="loading">
          <text>加载中...</text>
        </view>

        <view v-else-if="filteredItems.length === 0" class="empty">
          <text class="empty-icon">🍽️</text>
          <text class="empty-text">暂无菜品</text>
        </view>

        <view v-else class="items-list">
          <view 
            v-for="item in filteredItems" 
            :key="item.id" 
            class="menu-item"
            @click="goToDetail(item.id)"
          >
            <view class="item-image-wrapper">
              <image v-if="item.imageUrl" class="item-image" :src="item.imageUrl" mode="aspectFill" lazy-load @error="onMenuImageError(item)"></image>
              <view v-else class="item-image placeholder">
                <text class="placeholder-emoji">🍽️</text>
              </view>
              <view v-if="item.isRecommended" class="badge badge-hot">推荐</view>
              <view v-if="item.isSpicy" class="badge badge-spicy">辣</view>
            </view>

            <view class="item-info">
              <text class="item-name">{{ item.name }}</text>
              <text class="item-desc">{{ item.description }}</text>
              <text class="item-sales">月售 {{ Math.floor(Math.random() * 500) + 50 }}</text>
              <view class="item-footer">
                <text class="item-price">¥{{ item.price }}</text>
                <view class="add-btn" @click.stop="addToCart(item)">
                  <text class="add-icon">+</text>
                </view>
              </view>
            </view>
          </view>
        </view>

        <view v-if="hasMore" class="load-more">
          <text>加载更多...</text>
        </view>
      </scroll-view>
    </view>

    <view v-if="cartCount > 0" class="cart-float" @click="goToCart">
      <view class="cart-icon-wrapper">
        <text class="cart-icon">🛒</text>
        <view class="cart-badge">{{ cartCount }}</view>
      </view>
      <view class="cart-info">
        <text class="cart-total">¥{{ cartTotal }}</text>
        <text class="cart-text">去结算</text>
      </view>
    </view>
  </view>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
// @ts-ignore
import { onShow, onPullDownRefresh } from '@dcloudio/uni-app'
import { useCartStore } from '../../stores/cart'
import { menuApi, type Category, type MenuItem } from '../../api'

const cartStore = useCartStore()

const categories = ref<Category[]>([])
const menuItems = ref<MenuItem[]>([])
const selectedCategoryId = ref<number>(0)
const searchKeyword = ref('')
const loading = ref(false)
const displayCount = ref(20)
const fallbackMenu = ''
const tableNumber = ref('')

const cartCount = computed(() => cartStore.totalCount)
const cartTotal = computed(() => cartStore.totalPrice.toFixed(2))

const filteredItemsAll = computed(() => {
  let items = menuItems.value
  if (selectedCategoryId.value > 0) {
    items = items.filter((item: MenuItem) => item.categoryId === selectedCategoryId.value)
  }
  if (searchKeyword.value) {
    const keyword = searchKeyword.value.toLowerCase()
    items = items.filter((item: MenuItem) =>
      item.name.toLowerCase().includes(keyword) ||
      item.description.toLowerCase().includes(keyword)
    )
  }
  return items
})

const filteredItems = computed(() => {
  return filteredItemsAll.value.slice(0, displayCount.value)
})

const hasMore = computed(() => {
  return filteredItemsAll.value.length > displayCount.value
})

onMounted(async () => {
  tableNumber.value = cartStore.tableNumber
  await loadData()
})

onShow(() => {
  tableNumber.value = cartStore.tableNumber
})

onPullDownRefresh(async () => {
  await loadData()
  uni.stopPullDownRefresh()
})

const loadData = async () => {
  loading.value = true
  try {
    await Promise.all([loadCategories(), loadMenuItems()])
  } finally {
    loading.value = false
  }
}

const loadCategories = async () => {
  try {
    const response = await menuApi.getCategories()
    if (response.success && response.data) {
      categories.value = response.data
      if (categories.value.length > 0 && selectedCategoryId.value === 0) {
        selectedCategoryId.value = categories.value[0].id
      }
    }
  } catch (error) {
    console.error('Load categories error:', error)
  }
}

const loadMenuItems = async () => {
  try {
    const response = await menuApi.getAllMenuItems()
    if (response.success && response.data) {
      menuItems.value = response.data
    }
  } catch (error) {
    console.error('Load menu items error:', error)
  }
}

const onMenuImageError = (item: MenuItem) => {
  item.imageUrl = fallbackMenu
}

const selectCategory = async (categoryId: number) => {
  selectedCategoryId.value = categoryId
  displayCount.value = 20
}

const handleSearch = () => {
  displayCount.value = 20
}

const loadMore = () => {
  if (hasMore.value) {
    displayCount.value += 20
  }
}

const addToCart = (item: MenuItem) => {
  cartStore.addToCart(item, 1)
}

const goToDetail = (id: number) => {
  uni.navigateTo({
    url: `/pages/detail/detail?id=${id}`
  })
}

const goToCart = () => {
  uni.switchTab({
    url: '/pages/cart/cart'
  })
}

const goSelectTable = () => {
  uni.navigateTo({ url: '/pages/table-select/table-select' })
}
</script>

<style scoped>
.menu-page {
  height: 100vh;
  display: flex;
  flex-direction: column;
  background: #f8f8f8;
}

.search-bar {
  padding: 20rpx 30rpx;
  background: white;
  box-shadow: 0 4rpx 20rpx rgba(0, 0, 0, 0.03);
  z-index: 10;
}

.table-bar {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 10rpx 10rpx 20rpx;
  color: #333;
  font-weight: bold;
}

.table-text {
  font-size: 30rpx;
}

.table-arrow {
  font-size: 26rpx;
  color: #999;
}

.search-input-wrapper {
  display: flex;
  align-items: center;
  height: 80rpx;
  padding: 0 30rpx;
  background: #f5f5f5;
  border-radius: 40rpx;
}

.search-icon {
  font-size: 36rpx;
  margin-right: 15rpx;
  opacity: 0.5;
}

.search-input {
  flex: 1;
  font-size: 28rpx;
  color: #333;
}

.menu-content {
  flex: 1;
  display: flex;
  overflow: hidden;
}

.category-sidebar {
  width: 180rpx;
  background: #f8f8f8;
  height: 100%;
}

.category-item {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding: 35rpx 10rpx;
  position: relative;
  transition: all 0.3s;
}

.category-item.active {
  background: white;
  font-weight: bold;
}

.category-item.active::before {
  content: '';
  position: absolute;
  left: 0;
  top: 30rpx;
  bottom: 30rpx;
  width: 8rpx;
  background: #FF6B35;
  border-radius: 0 8rpx 8rpx 0;
}

.category-icon {
  font-size: 44rpx;
  margin-bottom: 8rpx;
}

.category-name {
  font-size: 24rpx;
  color: #666;
  text-align: center;
}

.category-item.active .category-name {
  color: #FF6B35;
}

.menu-items {
  flex: 1;
  background: white;
  padding: 20rpx;
}

.loading,
.empty {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding: 100rpx 0;
  color: #999;
  font-size: 28rpx;
}

.empty-icon {
  font-size: 100rpx;
  margin-bottom: 20rpx;
  opacity: 0.5;
}

.items-list {
  display: flex;
  flex-direction: column;
  gap: 30rpx;
  padding-bottom: 150rpx; /* Space for cart float */
}

.menu-item {
  display: flex;
  background: white;
  /* border-radius: 20rpx; */
  /* box-shadow: 0 4rpx 16rpx rgba(0,0,0,0.04); */
  padding-bottom: 30rpx;
  border-bottom: 1rpx solid #f5f5f5;
}

.menu-item:last-child {
  border-bottom: none;
}

.item-image-wrapper {
  position: relative;
  width: 220rpx;
  height: 220rpx;
  margin-right: 24rpx;
  flex-shrink: 0;
  border-radius: 16rpx;
  overflow: hidden;
}

.item-image {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.item-image.placeholder {
  background: #f0f0f0;
  display: flex;
  align-items: center;
  justify-content: center;
}

.placeholder-emoji {
  font-size: 60rpx;
}

.item-image-wrapper .badge {
  position: absolute;
  top: 0;
  left: 0;
  padding: 4rpx 12rpx;
  font-size: 20rpx;
  color: white;
  font-weight: bold;
  border-bottom-right-radius: 16rpx;
}

.badge-hot { background: #FF9F43; }
.badge-spicy { background: #FF4D4F; top: auto; bottom: 0; left: auto; right: 0; border-radius: 16rpx 0 0 0; }

.item-info {
  flex: 1;
  display: flex;
  flex-direction: column;
  justify-content: space-between;
  padding-top: 5rpx;
}

.item-name {
  font-size: 32rpx;
  font-weight: bold;
  color: #333;
  margin-bottom: 8rpx;
}

.item-desc {
  font-size: 24rpx;
  color: #999;
  line-height: 1.4;
  margin-bottom: 15rpx;
  display: -webkit-box;
  -webkit-line-clamp: 2;
  line-clamp: 2;
  -webkit-box-orient: vertical;
  overflow: hidden;
}

.item-sales {
  font-size: 22rpx;
  color: #999;
  margin-bottom: 10rpx;
}

.item-footer {
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.item-price {
  font-size: 36rpx;
  font-weight: bold;
  color: #FF6B35;
}

.item-price::before {
  content: '¥';
  font-size: 24rpx;
  margin-right: 2rpx;
}

.add-btn {
  width: 56rpx;
  height: 56rpx;
  background: #FF6B35;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  box-shadow: 0 4rpx 10rpx rgba(255, 107, 53, 0.3);
}

.add-icon {
  color: white;
  font-size: 36rpx;
  font-weight: bold;
  line-height: 1;
  margin-top: -4rpx;
}

.load-more {
  text-align: center;
  padding: 20rpx;
  color: #999;
  font-size: 24rpx;
}

/* Cart Float */
.cart-float {
  position: fixed;
  bottom: 40rpx;
  left: 30rpx;
  right: 30rpx;
  height: 100rpx;
  background: #333;
  border-radius: 50rpx;
  display: flex;
  align-items: center;
  padding: 0 30rpx;
  box-shadow: 0 10rpx 30rpx rgba(0, 0, 0, 0.2);
  z-index: 100;
  animation: slideUp 0.3s ease-out;
}

@keyframes slideUp {
  from { transform: translateY(100%); opacity: 0; }
  to { transform: translateY(0); opacity: 1; }
}

.cart-icon-wrapper {
  position: relative;
  width: 90rpx;
  height: 90rpx;
  margin-top: -30rpx;
  background: #FF6B35;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  margin-right: 24rpx;
  box-shadow: 0 -4rpx 10rpx rgba(0,0,0,0.1);
  border: 6rpx solid #333;
}

.cart-icon {
  font-size: 48rpx;
}

.cart-badge {
  position: absolute;
  top: -5rpx;
  right: -5rpx;
  background: #FF4D4F;
  color: white;
  font-size: 20rpx;
  font-weight: bold;
  min-width: 36rpx;
  height: 36rpx;
  border-radius: 18rpx;
  display: flex;
  align-items: center;
  justify-content: center;
  border: 2rpx solid #333;
}

.cart-info {
  flex: 1;
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.cart-total {
  font-size: 36rpx;
  font-weight: bold;
  color: white;
}

.cart-text {
  font-size: 30rpx;
  font-weight: bold;
  color: #FF6B35;
  background: white;
  padding: 10rpx 24rpx;
  border-radius: 30rpx;
}
</style>

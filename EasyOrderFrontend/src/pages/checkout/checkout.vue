<template>
  <view class="checkout-page">
    <view v-if="cartItems.length === 0" class="empty">
      <text class="empty-icon">🧾</text>
      <text class="empty-text">购物车为空</text>
      <button class="btn btn-primary" @click="goToMenu">去点餐</button>
    </view>

    <view v-else>
      <view class="card">
        <view class="header">
          <text class="title">提交订单</text>
          <view class="table" @click="goSelectTable">
            <text>桌号: {{ tableNumber || '点击选择' }}（{{ peopleCount }}人）</text>
            <text class="arrow">›</text>
          </view>
        </view>

        <view class="items">
          <view v-for="item in cartItems" :key="item.menuItem.id" class="item">
            <view v-if="!item.menuItem.imageUrl" class="img placeholder">
              <text class="img-emoji">🍽️</text>
            </view>
            <image v-else class="img" :src="item.menuItem.imageUrl" mode="aspectFill"></image>
            <view class="info">
              <text class="name">{{ item.menuItem.name }}</text>
              <text class="desc" v-if="item.spiceLevel">辣度：{{ item.spiceLevel }}</text>
              <text class="desc" v-else>{{ item.menuItem.description }}</text>
            </view>
            <text class="qty">x{{ item.quantity }}</text>
            <text class="price">¥{{ (item.menuItem.price * item.quantity).toFixed(2) }}</text>
          </view>
        </view>

        <view class="summary">
          <view class="row">
            <text class="label">商品总额</text>
            <text class="value">¥{{ totalPrice }}</text>
          </view>
          <view class="row">
            <text class="label">优惠</text>
            <text class="value discount">-¥0.00</text>
          </view>
          <view class="row total">
            <text class="label">合计</text>
            <text class="value">¥{{ totalPrice }}</text>
          </view>
        </view>
      </view>

      <view class="card">
        <text class="section-title">备注</text>
        <textarea
          class="remark"
          v-model="remark"
          placeholder="请输入备注信息（选填）"
          maxlength="200"
        ></textarea>
      </view>

      <view class="footer">
        <view class="footer-info">
          <text class="footer-label">合计</text>
          <text class="footer-amount">¥{{ totalPrice }}</text>
        </view>
        <button class="btn btn-primary btn-lg" :disabled="submitting" @click="goToPay">
          {{ submitting ? '提交中...' : '提交订单' }}
        </button>
      </view>
    </view>
  </view>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { onShow } from '@dcloudio/uni-app'
import { useCartStore } from '../../stores/cart'
import { useUserStore } from '../../stores/user'
import { orderApi, addressApi, type CartItem, type Address } from '../../api'
import { newRequestId } from '../../utils/id'

const cartStore = useCartStore()
const userStore = useUserStore()

const cartItems = ref<CartItem[]>([])
const tableNumber = ref('')
const remark = ref('')
const submitting = ref(false)
const clientRequestId = ref('')
const peopleCount = ref<number>(1)

// Order Type
const orderType = ref<'DineIn' | 'Delivery'>('DineIn')
const addresses = ref<Address[]>([])
const selectedAddressId = ref<number | undefined>(undefined)
const currentAddress = computed(() => addresses.value.find(a => a.id === selectedAddressId.value))

onMounted(() => {
  cartItems.value = [...cartStore.cartItems]
  tableNumber.value = cartStore.tableNumber
  peopleCount.value = cartStore.peopleCount || 1
  userStore.initFromStorage()
  if (userStore.isLoggedIn) {
    loadAddresses()
  }
})

onShow(() => {
  cartItems.value = [...cartStore.cartItems]
  tableNumber.value = cartStore.tableNumber
  peopleCount.value = cartStore.peopleCount || 1
  if (userStore.isLoggedIn && addresses.value.length === 0) {
    loadAddresses()
  }
})

const loadAddresses = async () => {
  try {
    const res = await addressApi.getMine()
    if (res.success && res.data) {
      addresses.value = res.data
      const def = res.data.find(a => a.isDefault)
      if (def) selectedAddressId.value = def.id
      else if (res.data.length > 0) selectedAddressId.value = res.data[0].id
    }
  } catch {}
}

const toggleOrderType = (type: 'DineIn' | 'Delivery') => {
  orderType.value = type
}

const goToAddress = () => {
  uni.navigateTo({ url: '/pages/addresses/addresses?select=true' })
}
// Listen for address selection (global event or simple refresh)
uni.$on('addressSelected', (addr: Address) => {
  if (!addresses.value.find(a => a.id === addr.id)) {
    addresses.value.push(addr)
  }
  selectedAddressId.value = addr.id
})

const totalPrice = computed(() => {
  return cartItems.value
    .reduce((total: number, item: CartItem) => total + item.menuItem.price * item.quantity, 0)
    .toFixed(2)
})

const goToMenu = () => {
  uni.switchTab({ url: '/pages/menu/menu' })
}

const goSelectTable = () => {
  uni.navigateTo({ url: '/pages/table-select/table-select' })
}

const goToPay = async () => {
  if (!tableNumber.value) {
    uni.showToast({ title: '请输入桌号', icon: 'none' })
    return
  }
  cartStore.setTableNumber(tableNumber.value)
  cartStore.setPeopleCount(peopleCount.value)

  if (!userStore.isLoggedIn) {
    uni.showModal({
      title: '提示',
      content: '请先登录',
      success: (res) => {
        if (res.confirm) {
          uni.navigateTo({ url: '/pages/login/login' })
        }
      }
    })
    return
  }

  if (submitting.value) return
  submitting.value = true
  try {
    const cartSnapshot = [...cartStore.cartItems]
    if (cartSnapshot.length === 0) {
      uni.showToast({ title: '购物车为空', icon: 'none' })
      return
    }

    clientRequestId.value ||= newRequestId('order')
    const orderResponse = await orderApi.createOrder({
      clientRequestId: clientRequestId.value,
      orderItems: cartSnapshot.map((item: CartItem) => ({
        menuItemId: item.menuItem.id,
        quantity: item.quantity,
        remark: item.spiceLevel ? `辣度：${item.spiceLevel}` : ''
      })),
      remark: remark.value,
      tableNumber: orderType.value === 'DineIn' ? tableNumber.value : '',
      peopleCount: peopleCount.value,
      orderType: orderType.value,
      addressId: orderType.value === 'Delivery' ? selectedAddressId.value : undefined
    })

    if (!orderResponse.success || !orderResponse.data) {
      uni.showToast({ title: orderResponse.message || '创建订单失败', icon: 'none' })
      return
    }

    cartStore.clearCart()
    clientRequestId.value = ''
    uni.showToast({ title: '已提交订单', icon: 'success' })
    setTimeout(() => uni.switchTab({ url: '/pages/order/order' }), 600)
  } catch {
    uni.showToast({ title: '创建订单失败，请重试', icon: 'none' })
  } finally {
    submitting.value = false
  }
}
</script>

<style scoped>
.checkout-page {
  min-height: 100vh;
  background: #f5f5f5;
  padding: 20rpx 30rpx;
  padding-bottom: 240rpx;
}

.empty {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding: 200rpx 60rpx;
}

.empty-icon {
  font-size: 150rpx;
  margin-bottom: 30rpx;
  opacity: 0.3;
}

.empty-text {
  font-size: 32rpx;
  color: #999;
  margin-bottom: 60rpx;
}

.card {
  background: white;
  border-radius: 20rpx;
  padding: 30rpx;
  margin-bottom: 20rpx;
  box-shadow: 0 4rpx 15rpx rgba(0, 0, 0, 0.05);
}

.header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20rpx;
  padding-bottom: 20rpx;
  border-bottom: 1rpx solid #f0f0f0;
}

.title {
  font-size: 32rpx;
  font-weight: bold;
  color: #333;
}

.table {
  font-size: 28rpx;
  color: #FF6B35;
  font-weight: bold;
  display: flex;
  align-items: center;
  gap: 8rpx;
}

.arrow {
  color: rgba(255, 107, 53, 0.8);
}

.items {
  margin: 10rpx 0 20rpx;
}

.item {
  display: flex;
  align-items: center;
  padding: 15rpx 0;
  border-bottom: 1rpx solid #f5f5f5;
}

.item:last-child {
  border-bottom: none;
}

.img {
  width: 100rpx;
  height: 100rpx;
  border-radius: 10rpx;
  margin-right: 15rpx;
}
.img.placeholder {
  background: #FFF5F0;
  border: 2rpx solid rgba(255, 107, 53, 0.2);
  display: flex;
  align-items: center;
  justify-content: center;
}
.img-emoji {
  font-size: 44rpx;
}

.info {
  flex: 1;
  display: flex;
  flex-direction: column;
}

.name {
  font-size: 28rpx;
  color: #333;
  margin-bottom: 6rpx;
}

.desc {
  font-size: 24rpx;
  color: #999;
  overflow: hidden;
  text-overflow: ellipsis;
  display: -webkit-box;
  -webkit-line-clamp: 1;
  line-clamp: 1;
  -webkit-box-orient: vertical;
}

.qty {
  width: 80rpx;
  text-align: right;
  font-size: 26rpx;
  color: #666;
}

.price {
  width: 140rpx;
  text-align: right;
  font-size: 32rpx;
  font-weight: bold;
  color: #FF6B35;
}

.summary {
  padding-top: 20rpx;
  border-top: 1rpx solid #f0f0f0;
}

.row {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 12rpx 0;
}

.label {
  font-size: 28rpx;
  color: #666;
}

.value {
  font-size: 32rpx;
  color: #333;
  font-weight: bold;
}

.value.discount {
  color: #4CAF50;
}

.row.total {
  margin-top: 10rpx;
  padding-top: 20rpx;
  border-top: 1rpx solid #f0f0f0;
}

.row.total .value {
  font-size: 44rpx;
  color: #FF6B35;
}

.section-title {
  display: block;
  font-size: 32rpx;
  font-weight: bold;
  color: #333;
  margin-bottom: 20rpx;
}

.remark {
  width: 100%;
  min-height: 140rpx;
  padding: 20rpx;
  border: 2rpx solid #E0E0E0;
  border-radius: 15rpx;
  font-size: 28rpx;
  color: #333;
  background: white;
}

.footer {
  position: fixed;
  bottom: 0;
  left: 0;
  right: 0;
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 20rpx 30rpx;
  padding-bottom: calc(20rpx + env(safe-area-inset-bottom));
  background: white;
  box-shadow: 0 -4rpx 20rpx rgba(0, 0, 0, 0.1);
}

.footer-info {
  display: flex;
  flex-direction: column;
}

.footer-label {
  font-size: 24rpx;
  color: #999;
}

.footer-amount {
  font-size: 48rpx;
  font-weight: bold;
  color: #FF6B35;
}

.order-type-switch {
  display: flex;
  background: #f0f0f0;
  border-radius: 30rpx;
  padding: 4rpx;
}
.type-opt {
  padding: 10rpx 30rpx;
  font-size: 28rpx;
  color: #666;
  border-radius: 26rpx;
  transition: all 0.3s;
}
.type-opt.active {
  background: white;
  color: #FF6B35;
  font-weight: bold;
  box-shadow: 0 2rpx 8rpx rgba(0,0,0,0.1);
}
.delivery-info {
  margin-top: 20rpx;
  padding: 20rpx;
  background: #fafafa;
  border-radius: 12rpx;
}
.info-label {
  font-size: 24rpx;
  color: #999;
  margin-bottom: 10rpx;
  display: block;
}
.address-box {
  display: flex;
  justify-content: space-between;
  align-items: center;
}
.addr-top {
  font-size: 30rpx;
  font-weight: bold;
  color: #333;
  margin-right: 20rpx;
}
.addr-detail {
  font-size: 26rpx;
  color: #666;
  margin-top: 6rpx;
  display: block;
}
.divider {
  height: 1rpx;
  background: #f0f0f0;
  margin: 30rpx 0;
}
.placeholder {
  color: #bbb;
}
</style>

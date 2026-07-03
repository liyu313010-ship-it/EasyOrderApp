<template>
  <view class="payment-page">
    <view v-if="loading" class="loading">
      <text>加载中...</text>
    </view>

    <view v-else>
      <view class="order-info card">
        <view class="info-header">
          <text class="info-title">订单信息</text>
          <text class="table-number">桌号: {{ tableNumber }}（{{ peopleCount }}人）</text>
        </view>
        
        <view class="order-items">
          <view v-for="(item, idx) in items" :key="idx" class="order-item">
            <view v-if="!item.imageUrl" class="item-image placeholder">
              <text class="img-emoji">🍽️</text>
            </view>
            <image v-else class="item-image" :src="item.imageUrl" mode="aspectFill"></image>
            <view class="item-details">
              <text class="item-name">{{ item.name }}</text>
              <text class="item-quantity">x{{ item.quantity }}</text>
            </view>
            <text class="item-price">¥{{ (item.unitPrice * item.quantity).toFixed(2) }}</text>
          </view>
        </view>

        <view class="order-summary">
          <view class="summary-row">
            <text class="summary-label">商品总额</text>
            <text class="summary-value">¥{{ totalPrice }}</text>
          </view>
          <view class="summary-row">
            <text class="summary-label">优惠</text>
            <text class="summary-value discount">-¥{{ discountPrice }}</text>
          </view>
          <view class="summary-row total">
            <text class="summary-label">实付金额</text>
            <text class="summary-value">¥{{ payablePrice }}</text>
          </view>
        </view>
      </view>

      <view class="card">
        <text class="section-title">优惠券</text>
        <view v-if="eligibleCoupons.length === 0" class="hint-row">
          <text class="hint-text">暂无可用优惠券</text>
          <text class="link" @click="goCoupons">查看我的优惠券</text>
        </view>
        <view v-else class="coupon-chips">
          <view class="chip" :class="{ active: !selectedCouponId }" @tap="selectCoupon(0)">
            <text class="chip-text">不使用</text>
          </view>
          <view v-for="c in eligibleCoupons" :key="c.id" class="chip" :class="{ active: selectedCouponId === c.id }" @tap="selectCoupon(c.id)">
            <text class="chip-text">{{ c.title }} -¥{{ c.amount }}</text>
          </view>
        </view>
      </view>

      <view class="card">
        <view class="section-head">
          <text class="section-title">地址</text>
          <text class="link" @click="goAddresses">管理</text>
        </view>
        <view v-if="addresses.length === 0" class="hint-row">
          <text class="hint-text">暂无地址（堂食可不选）</text>
        </view>
        <view v-else class="address-list">
          <view v-for="a in addresses" :key="a.id" class="address-item" :class="{ active: selectedAddressId === a.id }" @tap="selectedAddressId = a.id">
            <text class="addr-line">{{ a.name }} {{ a.phone }}</text>
            <text class="addr-line2">{{ a.detail }}</text>
          </view>
          <view class="address-item" :class="{ active: selectedAddressId === 0 }" @tap="selectedAddressId = 0">
            <text class="addr-line">不选择地址</text>
          </view>
        </view>
      </view>

      <view class="card">
        <view class="section-head">
          <text class="section-title">发票</text>
          <text class="link" @click="goInvoices">编辑</text>
        </view>
        <view class="invoice-row">
          <switch :checked="needInvoice" @change="(e:any)=>needInvoice=e.detail.value" color="#FF6B35" />
          <text class="invoice-text">需要发票</text>
        </view>
        <view v-if="needInvoice" class="invoice-info">
          <text class="invoice-line">抬头：{{ invoiceProfile.title || '未填写' }}</text>
          <text class="invoice-line">邮箱：{{ invoiceProfile.email || '未填写' }}</text>
        </view>
      </view>

      <view class="payment-methods card">
        <text class="section-title">选择支付方式</text>
        
        <view 
          v-for="method in paymentMethods" 
          :key="method.id" 
          class="payment-method"
          :class="{ active: selectedPayment === method.id }"
          @tap="selectPayment(method.id)"
        >
          <view class="method-icon">
            <text class="icon">{{ method.icon }}</text>
          </view>
          <text class="method-name">{{ method.name }}</text>
          <view class="method-check">
            <view v-if="selectedPayment === method.id" class="check-icon">✓</view>
          </view>
        </view>
      </view>

      <view v-if="remark" class="remark-section card">
        <text class="section-title">备注</text>
        <text class="remark-text">{{ remark }}</text>
      </view>

      <view class="agreement" @tap="agreed = !agreed">
        <text class="checkbox-icon">{{ agreed ? '☑' : '☐' }}</text>
        <text class="agreement-text">我已阅读并同意《服务协议》和《隐私政策》</text>
      </view>

      <view class="payment-footer">
        <view class="footer-info">
          <text class="footer-label">实付金额</text>
          <text class="footer-amount">¥{{ payablePrice }}</text>
        </view>
        <button 
          class="btn btn-primary btn-lg" 
          :class="{ disabled: paying || !agreed || !selectedPayment }"
          :disabled="paying || !agreed || !selectedPayment"
          @click="handlePayment"
        >
          {{ paying ? '结算中...' : '立即结算' }}
        </button>
      </view>
    </view>
  </view>
</template>

<script setup lang="ts">
import { ref, computed } from 'vue'
import { onLoad } from '@dcloudio/uni-app'
import { useUserStore } from '../../stores/user'
import { addressApi, couponApi, invoiceApi, orderApi, type Address, type InvoiceProfile, type UserCoupon } from '../../api'
import { newRequestId } from '../../utils/id'

const userStore = useUserStore()

const loading = ref(false)
const paying = ref(false)
const settlementIdempotencyKey = ref('')
type PaymentItem = { name: string; imageUrl: string; unitPrice: number; quantity: number }

const existingOrderId = ref<number>(0)
const items = ref<PaymentItem[]>([])
const tableNumber = ref('')
const peopleCount = ref<number>(1)
const selectedPayment = ref('')
const remark = ref('')
const agreed = ref(false)

const addresses = ref<Address[]>([])
const selectedAddressId = ref<number>(0)
const coupons = ref<UserCoupon[]>([])
const selectedCouponId = ref<number>(0)
const needInvoice = ref(false)
const invoiceProfile = ref<InvoiceProfile>({ title: '', taxNo: '', email: '' })

const paymentMethods = [
  { id: 'wechat', name: '微信支付', icon: '💚' },
  { id: 'alipay', name: '支付宝', icon: '💙' },
  { id: 'balance', name: '余额支付', icon: '💰' }
]

const totalPrice = computed(() => {
  return items.value
    .reduce((total: number, item) => total + item.unitPrice * item.quantity, 0)
    .toFixed(2)
})

const eligibleCoupons = computed(() => {
  const total = Number(totalPrice.value)
  const today = new Date()
  today.setHours(0, 0, 0, 0)
  return coupons.value.filter((c) => {
    if (c.used) return false
    if (total < c.minSpend) return false
    const exp = new Date(`${c.expireAt}T23:59:59`)
    return exp >= today
  })
})

const selectedCoupon = computed(() => {
  if (!selectedCouponId.value) return null
  return eligibleCoupons.value.find((c) => c.id === selectedCouponId.value) || null
})

const discountPrice = computed(() => {
  const c = selectedCoupon.value
  if (!c) return '0.00'
  const total = Number(totalPrice.value)
  return Math.min(total, c.amount).toFixed(2)
})

const payablePrice = computed(() => {
  const total = Number(totalPrice.value)
  const discount = Number(discountPrice.value)
  return Math.max(0, total - discount).toFixed(2)
})

const loadExistingOrder = async (orderId: number) => {
  try {
    loading.value = true
    const response = await orderApi.getOrderById(orderId)
    if (response.success && response.data) {
      existingOrderId.value = response.data.id
      tableNumber.value = response.data.tableNumber
      peopleCount.value = response.data.peopleCount || 1
      remark.value = response.data.remark || ''
      items.value = response.data.orderItems.map((oi) => ({
        name: oi.menuItemName,
        imageUrl: oi.menuItemImage,
        unitPrice: oi.unitPrice,
        quantity: oi.quantity
      }))
      return
    }
    uni.showToast({ title: response.message || '订单不存在', icon: 'none' })
  } catch (e) {
    uni.showToast({ title: '加载订单失败', icon: 'none' })
  } finally {
    loading.value = false
  }
}

onLoad(async (query: any) => {
  userStore.initFromStorage()
  const orderId = query.orderId ? Number(query.orderId) : 0
  if (!orderId) {
    uni.showToast({ title: '订单参数缺失', icon: 'none' })
    setTimeout(() => uni.navigateBack(), 600)
    return
  }

  if (!userStore.isLoggedIn) {
    uni.showToast({ title: '请先登录', icon: 'none' })
    setTimeout(() => uni.navigateTo({ url: '/pages/login/login' }), 600)
    return
  }

  await loadExistingOrder(orderId)

  try {
    const [cRes, aRes, iRes] = await Promise.all([couponApi.getMine(), addressApi.getMine(), invoiceApi.getMine()])
    if (cRes.success && cRes.data) coupons.value = cRes.data
    if (aRes.success && aRes.data) {
      addresses.value = aRes.data
      const def = addresses.value.find((x) => x.isDefault)
      selectedAddressId.value = def ? def.id : 0
    }
    if (iRes.success && iRes.data) {
      invoiceProfile.value = iRes.data
      needInvoice.value = Boolean(iRes.data.title && iRes.data.email)
    }
  } catch {}
})

const selectPayment = (methodId: string) => {
  selectedPayment.value = methodId
}

const selectCoupon = (id: number) => {
  selectedCouponId.value = id
}

const goCoupons = () => {
  uni.navigateTo({ url: '/pages/coupons/coupons' })
}

const goAddresses = () => {
  uni.navigateTo({ url: '/pages/addresses/addresses' })
}

const goInvoices = () => {
  uni.navigateTo({ url: '/pages/invoices/invoices' })
}

const handlePayment = async () => {
  if (paying.value) return
  if (!agreed.value) {
    uni.showToast({
      title: '请先同意协议',
      icon: 'none'
    })
    return
  }

  if (!selectedPayment.value) {
    uni.showToast({
      title: '请选择支付方式',
      icon: 'none'
    })
    return
  }

  if (!userStore.isLoggedIn) {
    uni.showToast({
      title: '请先登录',
      icon: 'none'
    })
    return
  }

  paying.value = true

  try {
    const orderId = existingOrderId.value
    if (!orderId) {
      uni.showToast({ title: '订单参数缺失', icon: 'none' })
      return
    }

    if (needInvoice.value && (!invoiceProfile.value.title || !invoiceProfile.value.email)) {
      uni.showToast({ title: '请先填写开票信息', icon: 'none' })
      return
    }

    settlementIdempotencyKey.value ||= newRequestId('settle')
    const paymentResponse = await orderApi.settleOrder(orderId, {
      idempotencyKey: settlementIdempotencyKey.value,
      paymentMethod: selectedPayment.value,
      userCouponId: selectedCouponId.value || undefined,
      addressId: selectedAddressId.value || undefined,
      needInvoice: needInvoice.value
    })

    if (paymentResponse.success) {
      uni.redirectTo({ url: `/pages/success/success?orderId=${orderId}` })
      return
    }

    uni.showToast({ title: paymentResponse.message || '支付失败', icon: 'none' })
  } catch (error) {
    console.error('Payment error:', error)
    uni.showToast({
      title: '结算失败，请重试',
      icon: 'none'
    })
  } finally {
    paying.value = false
  }
}
</script>

<style scoped>
.payment-page {
  min-height: 100vh;
  background: #f5f5f5;
  padding: 20rpx 30rpx;
  padding-bottom: 250rpx;
}

.loading {
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 100rpx;
  color: #999;
  font-size: 28rpx;
}

.card {
  background: white;
  border-radius: 20rpx;
  padding: 30rpx;
  margin-bottom: 20rpx;
  box-shadow: 0 4rpx 15rpx rgba(0, 0, 0, 0.05);
}

.info-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 30rpx;
  padding-bottom: 20rpx;
  border-bottom: 1rpx solid #f0f0f0;
}

.info-title {
  font-size: 32rpx;
  font-weight: bold;
  color: #333;
}

.table-number {
  font-size: 28rpx;
  color: #FF6B35;
  font-weight: bold;
}

.order-items {
  margin-bottom: 30rpx;
}

.order-item {
  display: flex;
  align-items: center;
  padding: 20rpx 0;
  border-bottom: 1rpx solid #f5f5f5;
}

.order-item:last-child {
  border-bottom: none;
}

.item-image {
  width: 120rpx;
  height: 120rpx;
  border-radius: 15rpx;
  margin-right: 20rpx;
  flex-shrink: 0;
}
.item-image.placeholder {
  background: #FFF5F0;
  border: 2rpx solid rgba(255, 107, 53, 0.2);
  display: flex;
  align-items: center;
  justify-content: center;
}
.img-emoji {
  font-size: 52rpx;
}

.item-details {
  flex: 1;
  display: flex;
  flex-direction: column;
}

.item-name {
  font-size: 28rpx;
  color: #333;
  margin-bottom: 10rpx;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.item-quantity {
  font-size: 24rpx;
  color: #999;
}

.item-price {
  font-size: 32rpx;
  font-weight: bold;
  color: #FF6B35;
}

.order-summary {
  padding-top: 20rpx;
  border-top: 1rpx solid #f0f0f0;
}

.summary-row {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 15rpx 0;
}

.summary-label {
  font-size: 28rpx;
  color: #666;
}

.summary-value {
  font-size: 32rpx;
  color: #333;
  font-weight: bold;
}

.summary-value.discount {
  color: #4CAF50;
}

.summary-row.total {
  margin-top: 10rpx;
  padding-top: 20rpx;
  border-top: 1rpx solid #f0f0f0;
}

.summary-row.total .summary-label {
  font-size: 32rpx;
  font-weight: bold;
  color: #333;
}

.summary-row.total .summary-value {
  font-size: 44rpx;
  color: #FF6B35;
}

.section-title {
  display: block;
  font-size: 32rpx;
  font-weight: bold;
  color: #333;
  margin-bottom: 25rpx;
}

.payment-methods {
  padding: 30rpx;
}

.payment-method {
  display: flex;
  align-items: center;
  padding: 25rpx 20rpx;
  border: 2rpx solid #E0E0E0;
  border-radius: 15rpx;
  margin-bottom: 20rpx;
  transition: all 0.3s ease;
}

.payment-method.active {
  border-color: #FF6B35;
  background: linear-gradient(135deg, #FFF5F0 0%, #FFE8DC 100%);
}

.method-icon {
  width: 80rpx;
  height: 80rpx;
  background: #f5f5f5;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  margin-right: 20rpx;
}

.method-icon .icon {
  font-size: 40rpx;
}

.method-name {
  flex: 1;
  font-size: 30rpx;
  color: #333;
}

.method-check {
  width: 50rpx;
  height: 50rpx;
  border: 3rpx solid #E0E0E0;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  transition: all 0.3s ease;
}

.payment-method.active .method-check {
  border-color: #FF6B35;
  background: #FF6B35;
}

.check-icon {
  font-size: 32rpx;
  color: white;
  font-weight: bold;
  line-height: 1;
}

.remark-section {
  padding: 30rpx;
}

.remark-text {
  font-size: 26rpx;
  color: #666;
  line-height: 1.7;
}

.agreement {
  display: flex;
  align-items: center;
  padding: 20rpx 30rpx;
}
.checkbox-icon {
  font-size: 34rpx;
  color: #FF6B35;
}

.agreement-text {
  flex: 1;
  font-size: 26rpx;
  color: #666;
  margin-left: 15rpx;
}

.payment-footer {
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

.btn.disabled {
  opacity: 0.5;
  pointer-events: none;
}

.section-head {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 20rpx;
}
.link {
  font-size: 26rpx;
  color: #FF6B35;
}
.hint-row {
  display: flex;
  align-items: center;
  justify-content: space-between;
}
.hint-text {
  font-size: 26rpx;
  color: #999;
}
.coupon-chips {
  display: flex;
  flex-wrap: wrap;
  gap: 14rpx;
}
.chip {
  padding: 14rpx 20rpx;
  border-radius: 999rpx;
  background: #f5f5f5;
  color: #333;
  font-size: 24rpx;
}
.chip.active {
  background: #FFF5F0;
  border: 2rpx solid rgba(255, 107, 53, 0.35);
  color: #FF6B35;
  font-weight: bold;
}
.chip-text {
  font-size: 24rpx;
}
.address-list {
  display: flex;
  flex-direction: column;
  gap: 16rpx;
}
.address-item {
  padding: 18rpx 20rpx;
  border-radius: 16rpx;
  background: #f8f8f8;
}
.address-item.active {
  background: #FFF5F0;
  border: 2rpx solid rgba(255, 107, 53, 0.35);
}
.addr-line {
  font-size: 26rpx;
  font-weight: bold;
  color: #333;
}
.addr-line2 {
  display: block;
  margin-top: 8rpx;
  font-size: 24rpx;
  color: #666;
}
.invoice-row {
  display: flex;
  align-items: center;
  gap: 14rpx;
}
.invoice-text {
  font-size: 26rpx;
  color: #666;
}
.invoice-info {
  margin-top: 14rpx;
}
.invoice-line {
  display: block;
  font-size: 24rpx;
  color: #666;
  line-height: 1.7;
}
</style>

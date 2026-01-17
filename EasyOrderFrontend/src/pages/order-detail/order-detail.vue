<template>
  <view class="order-detail-page">
    <view v-if="loading" class="loading">
      <text>加载中...</text>
    </view>

    <view v-else-if="!order" class="empty">
      <text class="empty-icon">📋</text>
      <text class="empty-text">未找到订单</text>
    </view>

    <view v-else>
      <view class="order-card card">
        <view class="header">
          <text class="number">订单号: {{ order.orderNumber }}</text>
          <view class="status" :class="getStatusClass(order.status)">
            {{ getStatusText(order.status) }}
          </view>
        </view>

        <view class="info">
          <text class="info-item">桌号: {{ order.tableNumber }}（{{ order.peopleCount || 1 }}人）</text>
          <text class="info-item">下单时间: {{ formatTime(order.createdAt) }}</text>
          <text class="info-item" v-if="order.paidAt">支付时间: {{ formatTime(order.paidAt) }}</text>
          <text class="info-item" v-if="order.paymentMethod">支付方式: {{ getPaymentText(order.paymentMethod) }}</text>
          <text class="info-item" v-if="order.appliedCouponTitle">优惠券: {{ order.appliedCouponTitle }}</text>
          <text class="info-item" v-if="order.remark">备注: {{ order.remark }}</text>
        </view>

        <view class="items">
          <view v-for="item in order.orderItems" :key="item.id" class="item-row">
            <view v-if="!item.menuItemImage" class="item-image placeholder">
              <text class="img-emoji">🍽️</text>
            </view>
            <image v-else class="item-image" :src="item.menuItemImage" mode="aspectFill"></image>
            <view class="item-info">
              <text class="item-name">{{ item.menuItemName }}</text>
              <text class="item-remark" v-if="item.remark">备注：{{ item.remark }}</text>
            </view>
            <text class="item-qty">x{{ item.quantity }}</text>
            <text class="item-price">¥{{ item.subtotal.toFixed(2) }}</text>
          </view>
        </view>

        <view class="summary">
          <view class="row">
            <text class="label">商品总额</text>
            <text class="value">¥{{ order.totalAmount.toFixed(2) }}</text>
          </view>
          <view class="row">
            <text class="label">优惠</text>
            <text class="value">-¥{{ order.discountAmount.toFixed(2) }}</text>
          </view>
          <view class="row total">
            <text class="label">实付金额</text>
            <text class="value">¥{{ order.finalAmount.toFixed(2) }}</text>
          </view>
        </view>
      </view>

      <view class="actions">
        <button class="btn btn-outline" @click="backToOrders">返回订单</button>
        <button class="btn btn-primary" v-if="order.status==='Submitted'" @click="goToPay">去结算</button>
      </view>
      
      <view class="invoice-card card">
        <view class="section-title">发票信息</view>
        <view v-if="order.invoiceTitle" class="invoice-info">
          <text class="info-item">抬头: {{ order.invoiceTitle }}</text>
          <text class="info-item">税号: {{ order.invoiceTaxNo }}</text>
          <text class="info-item">邮箱: {{ order.invoiceEmail }}</text>
        </view>
        <view v-else-if="canIssueInvoice(order)" class="invoice-actions">
          <button class="btn btn-primary btn-sm" @click="openInvoiceModal">申请开票</button>
        </view>
        <view v-else class="invoice-empty">
            <text class="info-item">订单未完成，暂不可开票</text>
        </view>
      </view>
    </view>

    <!-- Invoice Modal -->
    <view class="modal-mask" v-if="showInvoiceModal" @click="showInvoiceModal = false">
      <view class="modal-content" @click.stop>
        <view class="modal-header">申请开票</view>
        <view class="modal-body">
          <input class="input" v-model="invoiceForm.title" placeholder="发票抬头" />
          <input class="input" v-model="invoiceForm.taxNo" placeholder="税号" />
          <input class="input" v-model="invoiceForm.email" placeholder="接收邮箱" />
          <view class="checkbox-row" @click="invoiceForm.saveToProfile = !invoiceForm.saveToProfile">
            <text class="checkbox-icon">{{ invoiceForm.saveToProfile ? '☑' : '☐' }}</text>
            <text>保存到常用发票</text>
          </view>
        </view>
        <button class="btn btn-primary" @click="submitInvoice">提交</button>
      </view>
    </view>
  </view>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { onLoad } from '@dcloudio/uni-app'
import { orderApi, invoiceApi, type Order } from '../../api'

const loading = ref(false)
const order = ref<Order | null>(null)
const showInvoiceModal = ref(false)
const invoiceForm = ref({
  title: '',
  taxNo: '',
  email: '',
  saveToProfile: false
})

onLoad(async (query: any) => {
  if (!query.id) return
  await loadOrder(Number(query.id))
  if (String(query.openInvoice) === '1' && order.value && canIssueInvoice(order.value) && !order.value.invoiceTitle) {
    await openInvoiceModal()
  }
})

const loadOrder = async (id: number) => {
  try {
    loading.value = true
    const res = await orderApi.getOrderById(id)
    if (res.success && res.data) {
      order.value = res.data
    }
  } catch (e) {
    uni.showToast({ title: '加载订单失败', icon: 'none' })
  } finally {
    loading.value = false
  }
}

const canIssueInvoice = (order: Order) => {
  if (!order) return false
  return ['Paid', 'Served', 'Completed'].includes(order.status)
}

const openInvoiceModal = async () => {
  showInvoiceModal.value = true
  // Try to load default invoice profile
  try {
    const res = await invoiceApi.getMine()
    if (res.success && res.data) {
      invoiceForm.value.title = res.data.title || ''
      invoiceForm.value.taxNo = res.data.taxNo || ''
      invoiceForm.value.email = res.data.email || ''
    }
  } catch (e) {
    // ignore
  }
}

const submitInvoice = async () => {
  if (!order.value) return
  if (!invoiceForm.value.title || !invoiceForm.value.email) {
    uni.showToast({ title: '请填写完整信息', icon: 'none' })
    return
  }

  try {
    const res = await orderApi.issueInvoice(order.value.id, invoiceForm.value)
    if (res.success) {
      order.value = res.data
      showInvoiceModal.value = false
      uni.showToast({ title: '申请成功', icon: 'success' })
    } else {
      uni.showToast({ title: res.message || '申请失败', icon: 'none' })
    }
  } catch (e) {
    uni.showToast({ title: '申请失败', icon: 'none' })
  }
}

const getStatusClass = (status: string) => {
  const map: any = {
    Submitted: 'status-pending',
    Paid: 'status-paid',
    Preparing: 'status-preparing',
    Ready: 'status-ready',
    Completed: 'status-completed',
    Cancelled: 'status-cancelled'
  }
  return map[status] || ''
}

const getStatusText = (status: string) => {
  const map: any = {
    Submitted: '待结算',
    Paid: '已支付',
    Preparing: '制作中',
    Ready: '待取餐',
    Completed: '已完成',
    Cancelled: '已取消'
  }
  return map[status] || status
}

const getPaymentText = (method: string) => {
  const map: any = {
    wechat: '微信支付',
    alipay: '支付宝',
    balance: '余额支付'
  }
  return map[method] || method
}

const formatTime = (time: string) => {
  const date = new Date(time)
  const y = date.getFullYear()
  const m = String(date.getMonth() + 1).padStart(2, '0')
  const d = String(date.getDate()).padStart(2, '0')
  const hh = String(date.getHours()).padStart(2, '0')
  const mm = String(date.getMinutes()).padStart(2, '0')
  const ss = String(date.getSeconds()).padStart(2, '0')
  return `${y}-${m}-${d} ${hh}:${mm}:${ss}`
}

const backToOrders = () => {
  uni.switchTab({ url: '/pages/order/order' })
}

const goToPay = () => {
  if (!order.value) return
  uni.navigateTo({ url: `/pages/payment/payment?orderId=${order.value.id}` })
}
</script>

<style scoped>
.order-detail-page {
  min-height: 100vh;
  background: #f5f5f5;
  padding: 20rpx 30rpx;
  padding-bottom: 200rpx;
}

.loading,
.empty {
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 120rpx 60rpx;
  color: #999;
  font-size: 28rpx;
}

.empty-icon {
  font-size: 120rpx;
  margin-bottom: 20rpx;
}

.order-card {
  padding: 30rpx;
}

.header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20rpx;
  padding-bottom: 20rpx;
  border-bottom: 1rpx solid #f0f0f0;
}

.number {
  font-size: 28rpx;
  color: #666;
}

.status {
  padding: 8rpx 20rpx;
  border-radius: 20rpx;
  font-size: 24rpx;
  font-weight: bold;
}

.status-pending { background: #FFF3E0; color: #FF9800; }
.status-paid { background: #E8F5E9; color: #4CAF50; }
.status-preparing { background: #E3F2FD; color: #2196F3; }
.status-ready { background: #F3E5F5; color: #9C27B0; }
.status-completed { background: #ECEFF1; color: #607D8B; }
.status-cancelled { background: #FFEBEE; color: #F44336; }

.info {
  display: flex;
  flex-direction: column;
  gap: 10rpx;
  margin-bottom: 20rpx;
}

.info-item {
  font-size: 26rpx;
  color: #999;
}

.items {
  margin: 10rpx 0 20rpx;
}

.item-row {
  display: flex;
  align-items: center;
  padding: 15rpx 0;
  border-bottom: 1rpx solid #f5f5f5;
}

.item-row:last-child { border-bottom: none; }

.item-image { width: 100rpx; height: 100rpx; border-radius: 10rpx; margin-right: 15rpx; display: flex; align-items: center; justify-content: center; }
.item-image.placeholder { background: #FFF5F0; border: 2rpx solid rgba(255, 107, 53, 0.2); }
.img-emoji { font-size: 44rpx; }

.item-info { flex: 1; display: flex; flex-direction: column; }

.item-name { font-size: 28rpx; color: #333; margin-bottom: 6rpx; }

.item-remark { font-size: 24rpx; color: #999; }

.item-qty { width: 80rpx; text-align: right; font-size: 26rpx; color: #666; }

.item-price { width: 140rpx; text-align: right; font-size: 32rpx; font-weight: bold; color: #FF6B35; }

.summary { padding-top: 20rpx; border-top: 1rpx solid #f0f0f0; }

.row { display: flex; justify-content: space-between; align-items: center; padding: 12rpx 0; }

.label { font-size: 28rpx; color: #666; }

.value { font-size: 32rpx; color: #333; font-weight: bold; }

.row.total { margin-top: 10rpx; padding-top: 20rpx; border-top: 1rpx solid #f0f0f0; }

.row.total .value { font-size: 44rpx; color: #FF6B35; }

.actions { display: flex; gap: 20rpx; justify-content: center; margin-top: 20rpx; }

.invoice-card { margin-top: 20rpx; }
.section-title { font-size: 32rpx; font-weight: bold; margin-bottom: 20rpx; }
.invoice-info { display: flex; flex-direction: column; gap: 10rpx; }
.invoice-actions { display: flex; justify-content: flex-end; }

/* Modal Styles */
.modal-mask {
  position: fixed; top: 0; left: 0; right: 0; bottom: 0;
  background: rgba(0, 0, 0, 0.5); z-index: 999;
  display: flex; align-items: center; justify-content: center;
}
.modal-content {
  background: white; width: 600rpx; border-radius: 20rpx; padding: 40rpx;
}
.modal-header { text-align: center; font-size: 36rpx; font-weight: bold; margin-bottom: 40rpx; }
.modal-body { display: flex; flex-direction: column; gap: 30rpx; margin-bottom: 40rpx; }
.input {
  border: 1rpx solid #ddd; height: 80rpx; border-radius: 10rpx; padding: 0 20rpx; font-size: 28rpx;
}
.checkbox-row { display: flex; align-items: center; gap: 10rpx; font-size: 28rpx; color: #666; }
.checkbox-icon { font-size: 36rpx; color: #FF6B35; }
</style>

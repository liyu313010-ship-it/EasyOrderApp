<template>
  <view class="page">
    <view class="card">
      <text class="title">优惠券管理</text>
      <text class="subtitle">创建、删除与全员发放</text>
    </view>

    <view class="card">
      <text class="section-title">发放优惠券</text>
      <view class="form-item">
        <text class="label">标题</text>
        <input class="input" v-model="couponForm.title" placeholder="例如：新春红包" />
      </view>
      <view class="form-item">
        <text class="label">金额</text>
        <input class="input" v-model="couponForm.amount" type="number" placeholder="50" />
      </view>
      <view class="form-item">
        <text class="label">最低消费</text>
        <input class="input" v-model="couponForm.minSpend" type="number" placeholder="100" />
      </view>
      <view class="form-item">
        <text class="label">有效期(天)</text>
        <input class="input" v-model="couponForm.expireDays" type="number" placeholder="30" />
      </view>
      <button class="btn btn-primary btn-block" :disabled="saving" @tap="createCoupon">创建并保存</button>
    </view>

    <view class="card">
      <view class="list-header">
        <text class="section-title">优惠券列表</text>
        <text class="link" @tap="loadCoupons">刷新</text>
      </view>
      <view class="grant-row">
        <input class="input grant-input" v-model="grantUserId" type="number" placeholder="输入用户ID，用于定向发放" />
      </view>
      <view v-if="loading" class="loading"><text>加载中...</text></view>
      <view v-else class="coupon-list">
        <view v-if="coupons.length === 0" class="empty"><text class="empty-text">暂无优惠券</text></view>
        <view v-else>
          <view v-for="c in coupons" :key="c.id" class="admin-row">
            <view class="row-meta grow">
              <text class="row-title">{{ c.title }}</text>
              <text class="row-sub">¥{{ c.amount }} (满{{ c.minSpend }}可用) · {{ c.expireDays }}天有效</text>
            </view>
            <view class="row-actions">
              <text class="row-action" @tap="grantCoupon(c)">发放给用户</text>
              <text class="row-action" @tap="distributeCoupon(c)">全员发放</text>
              <text class="row-action danger" @tap="deleteCoupon(c)">删除</text>
            </view>
          </view>
        </view>
      </view>
    </view>
  </view>
</template>

<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { onShow } from '@dcloudio/uni-app'
import { useUserStore } from '../../stores/user'
import { couponApi, type Coupon } from '../../api'

const userStore = useUserStore()
const loading = ref(false)
const saving = ref(false)
const coupons = ref<Coupon[]>([])
const couponForm = ref({ title: '', amount: '', minSpend: '', expireDays: '' })
const grantUserId = ref('')

const guardAdmin = () => {
  userStore.initFromStorage()
  if (!userStore.isLoggedIn || userStore.username !== 'admin') {
    uni.showToast({ title: '无权限，请用 admin 登录', icon: 'none' })
    setTimeout(() => uni.navigateBack(), 1200)
    return false
  }
  return true
}

const loadCoupons = async () => {
  if (!guardAdmin()) return
  loading.value = true
  try {
    const res = await couponApi.getAllForAdmin()
    if (res.success && res.data) coupons.value = res.data
  } finally {
    loading.value = false
  }
}

const createCoupon = async () => {
  if (!guardAdmin()) return
  if (!couponForm.value.title || !couponForm.value.amount) return uni.showToast({ title: '请填写完整', icon: 'none' })
  saving.value = true
  try {
    const res = await couponApi.create({
      title: couponForm.value.title,
      amount: Number(couponForm.value.amount),
      minSpend: Number(couponForm.value.minSpend || 0),
      expireDays: Number(couponForm.value.expireDays || 30)
    })
    if (res.success) {
      uni.showToast({ title: '已创建', icon: 'success' })
      couponForm.value = { title: '', amount: '', minSpend: '', expireDays: '' }
      await loadCoupons()
    } else {
      uni.showToast({ title: res.message || '创建失败', icon: 'none' })
    }
  } finally {
    saving.value = false
  }
}

const deleteCoupon = async (c: Coupon) => {
  if (!guardAdmin()) return
  uni.showModal({
    title: '删除优惠券',
    content: '确定要删除吗？',
    success: async (res) => {
      if (res.confirm) {
        await couponApi.delete(c.id)
        await loadCoupons()
      }
    }
  })
}

const distributeCoupon = async (c: Coupon) => {
  if (!guardAdmin()) return
  uni.showModal({
    title: '全员发放',
    content: `确定要将「${c.title}」发放给所有活跃用户吗？`,
    success: async (res) => {
      if (res.confirm) {
        uni.showLoading({ title: '发放中' })
        try {
          const r = await couponApi.distribute(c.id)
          if (r.success) uni.showToast({ title: r.message, icon: 'success' })
          else uni.showToast({ title: r.message || '发放失败', icon: 'none' })
        } finally {
          uni.hideLoading()
        }
      }
    }
  })
}

const grantCoupon = async (c: Coupon) => {
  if (!guardAdmin()) return
  const userId = Number(grantUserId.value)
  if (!userId) return uni.showToast({ title: '请输入用户ID', icon: 'none' })
  uni.showModal({
    title: '定向发放',
    content: `确定要将「${c.title}」发放给用户ID=${userId} 吗？`,
    success: async (res) => {
      if (res.confirm) {
        uni.showLoading({ title: '发放中' })
        try {
          const r = await couponApi.grantToUser(c.id, userId)
          if (r.success) uni.showToast({ title: r.message || '已发放', icon: 'success' })
          else uni.showToast({ title: r.message || '发放失败', icon: 'none' })
        } finally {
          uni.hideLoading()
        }
      }
    }
  })
}

onMounted(() => {
  guardAdmin()
})

onShow(() => {
  loadCoupons()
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
.section-title {
  font-size: 28rpx;
  font-weight: bold;
  color: #333;
}
.form-item {
  margin-top: 18rpx;
}
.label {
  display: block;
  font-size: 26rpx;
  color: #666;
  margin-bottom: 10rpx;
}
.input {
  width: 100%;
  height: 80rpx;
  padding: 0 20rpx;
  border: 2rpx solid #E0E0E0;
  border-radius: 15rpx;
  font-size: 28rpx;
  background: #fff;
}
.btn {
  height: 80rpx;
  line-height: 80rpx;
  border-radius: 16rpx;
  font-size: 28rpx;
}
.btn-primary {
  background: #FF6B35;
  color: #fff;
}
.btn-block {
  width: 100%;
  margin-top: 22rpx;
}
.list-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 16rpx;
}
.grant-row {
  margin-bottom: 12rpx;
}
.grant-input {
  width: 100%;
}
.link {
  color: #FF6B35;
  font-size: 26rpx;
}
.loading {
  padding: 30rpx 0;
  text-align: center;
  color: #666;
}
.empty {
  padding: 40rpx 0;
  text-align: center;
}
.empty-text {
  color: #999;
}
.admin-row {
  display: flex;
  align-items: center;
  padding: 22rpx 0;
  border-bottom: 1rpx solid #f0f0f0;
}
.admin-row:last-child {
  border-bottom: none;
}
.row-meta {
  display: flex;
  flex-direction: column;
}
.grow {
  flex: 1;
}
.row-title {
  font-size: 28rpx;
  font-weight: bold;
  color: #333;
}
.row-sub {
  margin-top: 8rpx;
  font-size: 24rpx;
  color: #999;
}
.row-actions {
  display: flex;
  align-items: center;
  gap: 18rpx;
}
.row-action {
  color: #FF6B35;
  font-size: 26rpx;
}
.row-action.danger {
  color: #F44336;
}
</style>

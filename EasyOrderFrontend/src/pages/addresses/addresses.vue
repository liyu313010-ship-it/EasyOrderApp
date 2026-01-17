<template>
  <view class="page">
    <view class="card">
      <text class="title">地址管理</text>
      <text class="subtitle">已登录用户的收货地址</text>
    </view>

    <view class="card">
      <view class="form">
        <view class="form-item">
          <text class="label">收货人</text>
          <input class="input" v-model="form.name" placeholder="姓名" />
        </view>
        <view class="form-item">
          <text class="label">手机号</text>
          <input class="input" v-model="form.phone" type="number" placeholder="手机号" />
        </view>
        <view class="form-item">
          <text class="label">地址</text>
          <input class="input" v-model="form.detail" placeholder="详细地址" />
        </view>
        <view class="switch-row">
          <switch :checked="form.isDefault" @change="(e: any) => (form.isDefault = e.detail.value)" color="#FF6B35" />
          <text class="switch-text">设为默认</text>
        </view>
        <button class="btn btn-primary btn-block" :disabled="loading" @click="add">添加地址</button>
      </view>
    </view>

    <view class="card">
      <view v-if="list.length === 0" class="empty">
        <text class="empty-text">暂无地址</text>
      </view>
      <view v-else class="list">
        <view v-for="a in list" :key="a.id" class="addr" @tap="selectAddress(a)">
          <view class="info">
            <text class="name">{{ a.name }} {{ a.phone }}</text>
            <text class="detail">{{ a.detail }}</text>
            <text v-if="a.isDefault" class="tag">默认</text>
          </view>
          <view class="ops">
            <text class="op" @tap.stop="remove(a.id)">删除</text>
          </view>
        </view>
      </view>
    </view>
  </view>
</template>

<script setup lang="ts">
import { reactive, ref } from 'vue'
import { addressApi, type Address } from '../../api'
import { useUserStore } from '../../stores/user'

const userStore = useUserStore()
userStore.initFromStorage()

const list = ref<Address[]>([])
const loading = ref(false)
const form = reactive({ name: '', phone: '', detail: '', isDefault: false })

const load = async () => {
  if (!userStore.isLoggedIn) {
    uni.showToast({ title: '请先登录', icon: 'none' })
    return
  }
  loading.value = true
  try {
    const res = await addressApi.getMine()
    if (res.success && res.data) list.value = res.data
  } catch {
    uni.showToast({ title: '加载失败', icon: 'none' })
  } finally {
    loading.value = false
  }
}

const add = () => {
  if (!form.name || !form.phone || !form.detail) {
    uni.showToast({ title: '请填写完整', icon: 'none' })
    return
  }
  doAdd()
}

const doAdd = async () => {
  if (!userStore.isLoggedIn) return
  loading.value = true
  try {
    const res = await addressApi.create({
      name: form.name,
      phone: form.phone,
      detail: form.detail,
      isDefault: form.isDefault
    })
    if (res.success) {
      form.name = ''
      form.phone = ''
      form.detail = ''
      form.isDefault = false
      await load()
      uni.showToast({ title: '已添加', icon: 'success' })
    }
  } catch {
    uni.showToast({ title: '添加失败', icon: 'none' })
  } finally {
    loading.value = false
  }
}

const remove = async (id: number) => {
  loading.value = true
  try {
    const res = await addressApi.remove(id)
    if (res.success) {
      await load()
      uni.showToast({ title: '已删除', icon: 'success' })
    }
  } catch {
    uni.showToast({ title: '删除失败', icon: 'none' })
  } finally {
    loading.value = false
  }
}

const setDefault = async (id: number) => {
  const cur = list.value.find((x) => x.id === id)
  if (!cur || cur.isDefault) return
  loading.value = true
  try {
    const res = await addressApi.setDefault(id)
    if (res.success) {
      await load()
      uni.showToast({ title: '已设为默认', icon: 'success' })
    }
  } catch {
  } finally {
    loading.value = false
  }
}

const selectAddress = (a: Address) => {
  setDefault(a.id)
}

load()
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
.form-item {
  margin-bottom: 18rpx;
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
  background: white;
}
.switch-row {
  display: flex;
  align-items: center;
  gap: 14rpx;
  margin-bottom: 18rpx;
}
.switch-text {
  color: #666;
  font-size: 26rpx;
}
.addr {
  display: flex;
  justify-content: space-between;
  gap: 20rpx;
  padding: 22rpx 0;
  border-bottom: 1rpx solid #f0f0f0;
}
.addr:last-child {
  border-bottom: none;
}
.name {
  display: block;
  font-size: 28rpx;
  font-weight: bold;
  color: #333;
}
.detail {
  display: block;
  margin-top: 6rpx;
  font-size: 26rpx;
  color: #666;
}
.tag {
  display: inline-block;
  margin-top: 10rpx;
  font-size: 22rpx;
  color: #FF6B35;
  font-weight: bold;
}
.ops {
  display: flex;
  align-items: center;
}
.op {
  color: #FF6B35;
  font-weight: bold;
}
.empty {
  padding: 40rpx 0;
  text-align: center;
}
.empty-text {
  color: #999;
}
</style>

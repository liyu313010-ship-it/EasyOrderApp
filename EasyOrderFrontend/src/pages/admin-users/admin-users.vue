<template>
  <view class="page">
    <view class="card">
      <text class="title">用户管理</text>
      <text class="subtitle">仅管理员可操作</text>
    </view>

    <view class="card">
      <view class="list-header">
        <text class="section-title">用户列表</text>
        <text class="link" @tap="loadUsers">刷新</text>
      </view>
      <view v-if="loading" class="loading"><text>加载中...</text></view>
      <view v-else class="user-list">
        <view v-if="users.length === 0" class="empty"><text class="empty-text">暂无用户</text></view>
        <view v-else>
          <view v-for="u in users" :key="u.id" class="admin-row">
            <view class="row-meta grow">
              <text class="row-title">
                {{ u.username }}
                <text class="role-tag" v-if="u.role === 'Admin'">管理员</text>
              </text>
              <text class="row-sub">{{ u.phone || '无电话' }} · {{ formatTime(u.createdAt) }}注册</text>
            </view>
            <view class="row-actions">
              <button class="btn btn-sm btn-outline" :disabled="u.role === 'Admin'" @tap="resetPassword(u)">
                重置密码
              </button>
              <button class="btn btn-sm" :class="u.isActive ? 'btn-outline' : 'btn-success'" @tap="toggleUserStatus(u)">
                {{ u.isActive ? '禁用' : '启用' }}
              </button>
            </view>
          </view>
          <view class="pager">
            <button class="btn btn-sm" :disabled="page <= 1" @tap="loadUsers(page - 1)">上一页</button>
            <text>{{ page }} / {{ totalPages || 1 }}</text>
            <button class="btn btn-sm" :disabled="page >= totalPages" @tap="loadUsers(page + 1)">下一页</button>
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
import { userApi, type User } from '../../api'

const userStore = useUserStore()
const users = ref<User[]>([])
const loading = ref(false)
const page = ref(1)
const totalPages = ref(1)

const guardAdmin = () => {
  userStore.initFromStorage()
  if (!userStore.isLoggedIn || userStore.role !== 'Admin') {
    uni.showToast({ title: '无权限，请用 admin 登录', icon: 'none' })
    setTimeout(() => uni.navigateBack(), 1200)
    return false
  }
  return true
}

const formatTime = (iso: string) => {
  const d = new Date(iso)
  const hh = d.getHours().toString().padStart(2, '0')
  const mm = d.getMinutes().toString().padStart(2, '0')
  return `${hh}:${mm}`
}

const loadUsers = async (targetPage = page.value) => {
  if (!guardAdmin()) return
  loading.value = true
  try {
    const res = await userApi.getAll(targetPage, 20)
    if (res.success && res.data) {
      users.value = res.data.items
      page.value = res.data.page
      totalPages.value = res.data.totalPages
    }
  } finally {
    loading.value = false
  }
}

const toggleUserStatus = async (u: User) => {
  if (!guardAdmin()) return
  if (u.role === 'Admin') return uni.showToast({ title: '无法修改管理员状态', icon: 'none' })
  const newStatus = !u.isActive
  try {
    const res = await userApi.updateStatus(u.id, newStatus)
    if (res.success) {
      u.isActive = newStatus
      uni.showToast({ title: '已更新', icon: 'success' })
    }
  } catch {}
}

const resetPassword = async (u: User) => {
  if (!guardAdmin()) return
  if (u.role === 'Admin') return uni.showToast({ title: '不允许重置管理员密码', icon: 'none' })
  uni.showModal({
    title: '重置密码',
    content: `确定要为「${u.username}」生成一次性临时密码吗？`,
    success: async (res) => {
      if (!res.confirm) return
      uni.showLoading({ title: '处理中' })
      try {
        const r = await userApi.resetPassword(u.id)
        if (r.success && r.data?.temporaryPassword) {
          uni.showModal({
            title: '临时密码（仅显示一次）',
            content: r.data.temporaryPassword,
            showCancel: false,
            confirmText: '我已保存'
          })
        } else uni.showToast({ title: r.message || '操作失败', icon: 'none' })
      } finally {
        uni.hideLoading()
      }
    }
  })
}

onMounted(() => {
  guardAdmin()
})

onShow(() => {
  loadUsers()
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
.role-tag {
  margin-left: 12rpx;
  font-size: 22rpx;
  color: #FF6B35;
  border: 1rpx solid rgba(255, 107, 53, 0.35);
  padding: 2rpx 10rpx;
  border-radius: 999rpx;
}
.row-actions {
  display: flex;
  align-items: center;
  gap: 10rpx;
}
.btn {
  height: 64rpx;
  line-height: 64rpx;
  padding: 0 20rpx;
  border-radius: 14rpx;
  font-size: 24rpx;
}
.btn-sm {
  height: 58rpx;
  line-height: 58rpx;
}
.btn-outline {
  background: #fff;
  border: 2rpx solid rgba(255, 107, 53, 0.35);
  color: #FF6B35;
}
.btn-success {
  background: #4CAF50;
  border: 2rpx solid #4CAF50;
  color: #fff;
}
.pager {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 20rpx;
  margin-top: 24rpx;
}
</style>

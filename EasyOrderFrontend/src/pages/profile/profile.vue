<template>
  <view class="profile-page">
    <view class="header card">
      <button class="avatar" @tap="uploadAvatar" plain="true">
        <image v-if="avatarUrl" :src="avatarUrl" class="avatar-img" mode="aspectFill"></image>
        <text v-else class="avatar-emoji">👤</text>
      </button>
      <view class="info">
        <text class="name">{{ username || '未登录' }}</text>
        <text v-if="!isAdmin" class="table">当前桌号：{{ tableNumber || '未设置' }}</text>
        <text v-else class="table">管理员账号</text>
        <text class="build">Build: 2026-01-16-01</text>
      </view>
      <button class="btn btn-primary" v-if="!isLoggedIn" @click="goLogin">登录 / 注册</button>
      <button class="btn btn-primary" v-else @click="logout">退出登录</button>
    </view>

    <view class="menu card">
      <template v-if="isAdmin">
        <navigator url="/pages/admin-users/admin-users" class="menu-item">
          <text>用户管理</text>
        </navigator>
        <navigator url="/pages/admin/admin?tab=category" class="menu-item">
          <text>后台管理</text>
        </navigator>
        <navigator url="/pages/admin-coupons/admin-coupons" class="menu-item">
          <text>优惠券管理</text>
        </navigator>
        <navigator url="/pages/admin-reviews/admin-reviews" class="menu-item">
          <text>评价管理</text>
        </navigator>
        <navigator url="/pages/admin-sales/admin-sales" class="menu-item">
          <text>销售统计</text>
        </navigator>
        <navigator url="/pages/messages/messages" class="menu-item">
          <view class="row">
            <text>消息中心</text>
            <view v-if="unreadTotal > 0" class="badge"><text class="badge-text">{{ unreadTotal }}</text></view>
          </view>
        </navigator>
        <view class="menu-item" @tap="goEditProfile">
          <text>修改资料</text>
        </view>
      </template>
      <template v-else>
        <navigator url="/pages/profile-stats/profile-stats" class="menu-item">
          <text>订单统计</text>
        </navigator>
        <navigator url="/pages/coupons/coupons" class="menu-item">
          <text>优惠券</text>
        </navigator>
        <navigator url="/pages/addresses/addresses" class="menu-item">
          <text>地址管理</text>
        </navigator>
        <navigator url="/pages/invoices/invoices" class="menu-item">
          <text>发票</text>
        </navigator>
        <navigator url="/pages/messages/messages" class="menu-item">
          <view class="row">
            <text>消息中心</text>
            <view v-if="unreadTotal > 0" class="badge"><text class="badge-text">{{ unreadTotal }}</text></view>
          </view>
        </navigator>
        <navigator url="/pages/order/order" class="menu-item">
          <text>我的订单</text>
        </navigator>
        <navigator url="/pages/cart/cart" class="menu-item">
          <text>我的购物车</text>
        </navigator>
        <view class="menu-item" @tap="goEditProfile">
          <text>修改资料</text>
        </view>
      </template>
    </view>
  </view>
</template>

<script setup lang="ts">
import { computed, ref } from 'vue'
import { onShow } from '@dcloudio/uni-app'
import { useUserStore } from '../../stores/user'
import { useCartStore } from '../../stores/cart'
import { chatApi, messageApi, userApi } from '../../api'
import { config } from '../../config'

const userStore = useUserStore()
const cartStore = useCartStore()
userStore.initFromStorage()

const username = computed(() => userStore.username)
const avatarUrl = computed(() => userStore.avatarUrl)
const isLoggedIn = computed(() => userStore.isLoggedIn)
const isAdmin = computed(() => userStore.isLoggedIn && userStore.username === 'admin')
const tableNumber = computed(() => cartStore.tableNumber)

const unreadSystem = ref(0)
const unreadChat = ref(0)
const unreadTotal = computed(() => unreadSystem.value + unreadChat.value)

const loadUnread = async () => {
  if (!isLoggedIn.value) {
    unreadSystem.value = 0
    unreadChat.value = 0
    return
  }
  try {
    if (isAdmin.value) {
      const [sys, conv] = await Promise.all([messageApi.getUnreadCount(), chatApi.adminGetConversations()])
      if (sys.success) unreadSystem.value = Number(sys.data || 0)
      if (conv.success && conv.data) {
        unreadChat.value = conv.data.reduce((acc, c) => acc + (c.unreadForAdmin || 0), 0)
      } else {
        unreadChat.value = 0
      }
    } else {
      const [sys, chat] = await Promise.all([messageApi.getUnreadCount(), chatApi.getMyUnreadCount()])
      if (sys.success) unreadSystem.value = Number(sys.data || 0)
      if (chat.success) unreadChat.value = Number(chat.data || 0)
    }
  } catch {
    unreadSystem.value = 0
    unreadChat.value = 0
  }
}

onShow(() => {
  userStore.initFromStorage()
  loadUnread()
})

const goLogin = () => {
  uni.navigateTo({ url: '/pages/login/login' })
}

const goEditProfile = () => {
  if (!isLoggedIn.value) {
    uni.showToast({ title: '请先登录', icon: 'none' })
    setTimeout(() => {
      uni.setStorageSync('postLoginRedirect', '/pages/profile-edit/profile-edit')
      uni.navigateTo({ url: '/pages/login/login' })
    }, 1500)
    return
  }
  uni.showToast({ title: '进入修改资料', icon: 'none' })
  uni.navigateTo({ url: '/pages/profile-edit/profile-edit' })
}

const logout = () => {
  userStore.logout()
  unreadSystem.value = 0
  unreadChat.value = 0
  uni.showToast({ title: '已退出登录', icon: 'success' })
}

const uploadAvatar = () => {
  uni.showToast({ title: '选择头像', icon: 'none' })
  if (!isLoggedIn.value) {
    uni.setStorageSync('postLoginRedirect', '/pages/profile/profile')
    uni.navigateTo({ url: '/pages/login/login' })
    return
  }

  uni.chooseImage({
    count: 1,
    success: (res) => {
      const tempFilePath = res.tempFilePaths[0]
      uni.showLoading({ title: '上传中...' })

      uni.uploadFile({
        url: `${config.baseUrl}/Files/upload`,
        filePath: tempFilePath,
        name: 'file',
        header: {
          'Authorization': `Bearer ${userStore.token}`
        },
        success: async (uploadRes) => {
          try {
            const data = JSON.parse(uploadRes.data)
            if (data.success && data.data) {
              const newAvatarUrl = data.data.url
              // Update user profile with new avatar URL
              const updateRes = await userApi.updateProfile({ avatarUrl: newAvatarUrl })
              if (updateRes.success) {
                userStore.updateState({ avatarUrl: newAvatarUrl })
                uni.showToast({ title: '头像更新成功' })
              } else {
                uni.showToast({ title: '更新资料失败', icon: 'none' })
              }
            } else {
              uni.showToast({ title: '上传失败', icon: 'none' })
            }
          } catch (e) {
            console.error(e)
            uni.showToast({ title: '上传失败', icon: 'none' })
          }
        },
        fail: (err) => {
          console.error(err)
          uni.showToast({ title: '上传失败', icon: 'none' })
        },
        complete: () => {
          uni.hideLoading()
        }
      })
    },
    fail: (err) => {
      console.error(err)
    }
  })
}
</script>

<style scoped>
.profile-page {
  min-height: 100vh;
  background: #f5f5f5;
  padding: 20rpx 30rpx;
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
  align-items: center;
  gap: 20rpx;
}
.avatar {
  width: 140rpx;
  height: 140rpx;
  border-radius: 50%;
  background: #FFF5F0;
  border: 6rpx solid rgba(255, 107, 53, 0.25);
  display: flex;
  align-items: center;
  justify-content: center;
  overflow: hidden;
  padding: 0;
  margin: 0;
}
.avatar-img {
  width: 100%;
  height: 100%;
}
.avatar-emoji {
  font-size: 64rpx;
}
.info {
  flex: 1;
  display: flex;
  flex-direction: column;
}
.name {
  font-size: 36rpx;
  font-weight: bold;
  color: #333;
}
.table {
  font-size: 26rpx;
  color: #666;
  margin-top: 8rpx;
}
.build {
  font-size: 22rpx;
  color: #bbb;
  margin-top: 6rpx;
}
.menu {
  display: flex;
  flex-direction: column;
}
.menu-item {
  padding: 24rpx 10rpx;
  border-bottom: 1rpx solid #f0f0f0;
  font-size: 28rpx;
}
.menu-item:last-child {
  border-bottom: none;
}
.row {
  display: flex;
  align-items: center;
  justify-content: space-between;
}
.badge {
  min-width: 44rpx;
  height: 44rpx;
  border-radius: 22rpx;
  padding: 0 14rpx;
  background: #F44336;
  display: flex;
  align-items: center;
  justify-content: center;
}
.badge-text {
  color: #fff;
  font-size: 22rpx;
  font-weight: bold;
}
</style>

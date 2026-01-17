<template>
  <view class="page">
    <view class="card">
      <text class="title">消息中心</text>
      <text class="subtitle">系统通知与沟通</text>
      <view class="tabs">
        <view v-if="!isAdmin" class="tab" :class="{ active: activeTab === 'system' }" @tap="activeTab = 'system'">系统消息</view>
        <view class="tab" :class="{ active: activeTab === 'chat' }" @tap="activeTab = 'chat'">{{ isAdmin ? '聊天' : '与管理员' }}</view>
        <view v-if="isAdmin" class="tab" :class="{ active: activeTab === 'systemSend' }" @tap="activeTab = 'systemSend'">系统消息</view>
      </view>
    </view>

    <view v-if="!isAdmin && activeTab === 'system'" class="card">
      <view v-if="sysList.length === 0" class="empty">
        <text class="empty-text">暂无消息</text>
      </view>
      <view v-else class="list">
        <view v-for="m in sysList" :key="m.id" class="msg" :class="{ unread: !m.read }" @tap="markRead(m.id)">
          <text class="msg-title">{{ m.title }}</text>
          <text class="msg-body">{{ m.body }}</text>
          <text class="msg-time">{{ m.time }}</text>
        </view>
      </view>
    </view>

    <template v-if="activeTab === 'chat'">
      <view v-if="!isAdmin" class="chat card">
        <scroll-view class="chat-scroll" scroll-y :scroll-into-view="chatScrollIntoView">
          <view v-if="chatList.length === 0" class="empty">
            <text class="empty-text">暂无聊天记录</text>
          </view>
          <view v-else class="chat-list">
            <view
              v-for="m in chatList"
              :key="m.id"
              class="chat-row"
              :class="{ me: m.senderRole === 'User' }"
              :id="`msg-${m.id}`"
            >
              <view v-if="m.senderRole === 'Admin'" class="avatar-wrap">
                <text class="avatar-emoji">🛎️</text>
              </view>
              <view class="bubble">
                <text class="bubble-text">{{ m.content }}</text>
                <text class="bubble-time">{{ formatChatTime(m.createdAt) }}</text>
              </view>
              <view v-if="m.senderRole === 'User'" class="avatar-wrap">
                <image v-if="myAvatarUrl" :src="myAvatarUrl" class="avatar-img" mode="aspectFill"></image>
                <text v-else class="avatar-emoji">👤</text>
              </view>
            </view>
          </view>
        </scroll-view>

        <view class="chat-input">
          <input class="input" v-model="chatText" placeholder="请输入消息..." :disabled="sending" />
          <button class="btn btn-primary" :class="{ disabled: sending || !chatText.trim() }" :disabled="sending || !chatText.trim()" @tap="sendChat">
            {{ sending ? '发送中' : '发送' }}
          </button>
        </view>
      </view>

      <view v-else class="card">
        <view class="list-header">
          <text class="section-title">用户消息</text>
          <text class="link" @tap="loadConversations">刷新</text>
        </view>
        <view v-if="loadingConversations" class="loading"><text>加载中...</text></view>
        <view v-else>
          <view v-if="conversations.length === 0" class="empty"><text class="empty-text">暂无会话</text></view>
          <view v-else class="user-list">
            <view
              v-for="c in conversations"
              :key="c.userId"
              class="admin-row"
              :class="{ active: selectedUserId === c.userId }"
              @tap="selectConversation(c)"
            >
              <view v-if="!c.avatarUrl" class="thumb placeholder">
                <text class="thumb-emoji">👤</text>
              </view>
              <image v-else class="thumb" :src="c.avatarUrl" mode="aspectFill"></image>
              <view class="row-meta grow">
                <text class="row-title">{{ c.username || ('用户#' + c.userId) }}</text>
                <text class="row-sub">{{ c.lastContent }}</text>
              </view>
              <view class="row-actions">
                <view v-if="c.unreadForAdmin > 0" class="badge">{{ c.unreadForAdmin }}</view>
                <text class="row-sub">{{ formatChatTime(c.lastAt) }}</text>
              </view>
            </view>
          </view>
        </view>
      </view>

      <view v-if="isAdmin" class="chat card">
        <view v-if="!selectedUserId" class="empty"><text class="empty-text">请选择一个用户会话</text></view>
        <view v-else>
          <view class="chat-head">
            <text class="chat-title">与 {{ selectedUsername || ('用户#' + selectedUserId) }} 沟通</text>
            <text class="link" @tap="loadAdminChat">刷新</text>
          </view>
          <scroll-view class="chat-scroll" scroll-y :scroll-into-view="adminScrollIntoView">
            <view v-if="loadingAdminChat" class="loading"><text>加载中...</text></view>
            <view v-else-if="adminChatList.length === 0" class="empty"><text class="empty-text">暂无聊天记录</text></view>
            <view v-else class="chat-list">
              <view
                v-for="m in adminChatList"
                :key="m.id"
                class="chat-row"
                :class="{ me: m.senderRole === 'Admin' }"
                :id="`admin-msg-${m.id}`"
              >
                <view v-if="m.senderRole === 'User'" class="avatar-wrap">
                  <image v-if="selectedAvatarUrl" :src="selectedAvatarUrl" class="avatar-img" mode="aspectFill"></image>
                  <text v-else class="avatar-emoji">👤</text>
                </view>
                <view class="bubble">
                  <text class="bubble-text">{{ m.content }}</text>
                  <text class="bubble-time">{{ formatChatTime(m.createdAt) }}</text>
                </view>
                <view v-if="m.senderRole === 'Admin'" class="avatar-wrap">
                  <text class="avatar-emoji">🛎️</text>
                </view>
              </view>
            </view>
          </scroll-view>

          <view class="chat-input">
            <input class="input" v-model="adminChatText" placeholder="回复消息..." :disabled="adminSending" />
            <button class="btn btn-primary" :class="{ disabled: adminSending || !adminChatText.trim() }" :disabled="adminSending || !adminChatText.trim()" @tap="adminSendChat">
              {{ adminSending ? '发送中' : '发送' }}
            </button>
          </view>
        </view>
      </view>
    </template>

    <view v-if="isAdmin && activeTab === 'systemSend'" class="card">
      <view class="list-header">
        <text class="section-title">发送系统消息</text>
        <text class="link" @tap="loadConversations">最近会话</text>
      </view>
      <view class="form-item">
        <text class="label">用户ID</text>
        <input class="input" v-model="sysUserId" type="number" placeholder="例如：8" />
      </view>
      <view v-if="conversations.length > 0" class="quick-users">
        <text class="quick-title">从最近会话选择</text>
        <view class="quick-list">
          <view v-for="c in conversations.slice(0, 8)" :key="c.userId" class="quick-item" @tap="pickSysUser(c.userId, c.username)">
            <text class="quick-text">{{ c.username || ('用户#' + c.userId) }}</text>
          </view>
        </view>
      </view>
      <view class="form-item">
        <text class="label">标题</text>
        <input class="input" v-model="sysTitle" placeholder="例如：优惠券已发放" />
      </view>
      <view class="form-item">
        <text class="label">内容</text>
        <textarea class="textarea" v-model="sysBody" placeholder="请输入系统消息内容"></textarea>
      </view>
      <button class="btn btn-primary btn-block" :class="{ disabled: sysSending }" :disabled="sysSending" @tap="sendSystem">
        {{ sysSending ? '发送中' : '发送' }}
      </button>
    </view>
  </view>
</template>

<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { onShow, onHide } from '@dcloudio/uni-app'
import { chatApi, messageApi, type ChatConversation, type ChatMessage, type MessageItem } from '../../api'
import { useUserStore } from '../../stores/user'

const userStore = useUserStore()
userStore.initFromStorage()

const myAvatarUrl = computed(() => userStore.avatarUrl)
const isAdmin = computed(() => userStore.isLoggedIn && userStore.username === 'admin')

const activeTab = ref<'system' | 'chat' | 'systemSend'>('system')
const sysList = ref<MessageItem[]>([])
const chatList = ref<ChatMessage[]>([])
const chatText = ref('')
const sending = ref(false)
const chatScrollIntoView = ref('')
let chatTimer: number | null = null

const conversations = ref<ChatConversation[]>([])
const loadingConversations = ref(false)
const selectedUserId = ref<number>(0)
const selectedUsername = ref('')
const selectedAvatarUrl = ref<string>('')
const loadingAdminChat = ref(false)
const adminChatList = ref<ChatMessage[]>([])
const adminChatText = ref('')
const adminSending = ref(false)
const adminScrollIntoView = ref('')

const sysUserId = ref('')
const sysTitle = ref('')
const sysBody = ref('')
const sysSending = ref(false)

const loadSystem = async () => {
  if (!userStore.isLoggedIn) {
    uni.showToast({ title: '请先登录', icon: 'none' })
    return
  }
  try {
    const res = await messageApi.getMine()
    if (res.success && res.data) sysList.value = res.data
  } catch {
    uni.showToast({ title: '加载失败', icon: 'none' })
  }
}

const markRead = async (id: number) => {
  const m = sysList.value.find((x) => x.id === id)
  if (!m || m.read) return
  m.read = true
  try {
    await messageApi.markRead(id)
  } catch {}
}

const loadChat = async () => {
  if (!userStore.isLoggedIn) {
    uni.showToast({ title: '请先登录', icon: 'none' })
    return
  }
  try {
    const res = await chatApi.getMine()
    if (res.success && res.data) {
      chatList.value = res.data
      const last = chatList.value[chatList.value.length - 1]
      chatScrollIntoView.value = last ? `msg-${last.id}` : ''
    }
  } catch {
    uni.showToast({ title: '加载失败', icon: 'none' })
  }
}

const loadConversations = async () => {
  if (!userStore.isLoggedIn) {
    uni.showToast({ title: '请先登录', icon: 'none' })
    return
  }
  loadingConversations.value = true
  try {
    const res = await chatApi.adminGetConversations()
    if (res.success && res.data) conversations.value = res.data
  } finally {
    loadingConversations.value = false
  }
}

const loadAdminChat = async () => {
  if (!userStore.isLoggedIn) {
    uni.showToast({ title: '请先登录', icon: 'none' })
    return
  }
  if (!selectedUserId.value) return
  loadingAdminChat.value = true
  try {
    const res = await chatApi.adminGetChat(selectedUserId.value)
    if (res.success && res.data) {
      adminChatList.value = res.data
      const last = adminChatList.value[adminChatList.value.length - 1]
      adminScrollIntoView.value = last ? `admin-msg-${last.id}` : ''
    }
  } finally {
    loadingAdminChat.value = false
  }
}

const selectConversation = async (c: ChatConversation) => {
  selectedUserId.value = c.userId
  selectedUsername.value = c.username
  selectedAvatarUrl.value = c.avatarUrl || ''
  await loadAdminChat()
}

const adminSendChat = async () => {
  if (adminSending.value) return
  if (!selectedUserId.value) return
  const content = adminChatText.value.trim()
  if (!content) return
  adminSending.value = true
  try {
    const res = await chatApi.adminSend(selectedUserId.value, { content })
    if (res.success) {
      adminChatText.value = ''
      await loadAdminChat()
      await loadConversations()
    } else {
      uni.showToast({ title: res.message || '发送失败', icon: 'none' })
    }
  } catch {
    uni.showToast({ title: '发送失败', icon: 'none' })
  } finally {
    adminSending.value = false
  }
}

const sendChat = async () => {
  if (sending.value) return
  const content = chatText.value.trim()
  if (!content) return
  if (!userStore.isLoggedIn) {
    uni.showToast({ title: '请先登录', icon: 'none' })
    return
  }
  sending.value = true
  try {
    const res = await chatApi.sendMine({ content })
    if (res.success) {
      chatText.value = ''
      await loadChat()
    } else {
      uni.showToast({ title: res.message || '发送失败', icon: 'none' })
    }
  } catch {
    uni.showToast({ title: '发送失败', icon: 'none' })
  } finally {
    sending.value = false
  }
}

const formatChatTime = (iso: string) => {
  const d = new Date(iso)
  const hh = String(d.getHours()).padStart(2, '0')
  const mm = String(d.getMinutes()).padStart(2, '0')
  return `${hh}:${mm}`
}

const startChatPolling = () => {
  stopChatPolling()
  chatTimer = setInterval(() => {
    if (activeTab.value !== 'chat') return
    if (isAdmin.value) {
      loadConversations()
      if (selectedUserId.value) loadAdminChat()
    } else {
      loadChat()
    }
  }, 4000) as unknown as number
}

const stopChatPolling = () => {
  if (chatTimer) {
    clearInterval(chatTimer)
    chatTimer = null
  }
}

const pickSysUser = (userId: number, username: string) => {
  sysUserId.value = String(userId)
  if (!sysTitle.value) {
    sysTitle.value = `来自管理员的通知`
  }
  if (!selectedUserId.value) {
    selectedUserId.value = userId
    selectedUsername.value = username
  }
}

const sendSystem = async () => {
  if (sysSending.value) return
  if (!userStore.isLoggedIn) {
    uni.showToast({ title: '请先登录', icon: 'none' })
    return
  }
  if (!isAdmin.value) return
  const userId = Number(sysUserId.value)
  const title = sysTitle.value.trim()
  const body = sysBody.value.trim()
  if (!userId || !title || !body) {
    uni.showToast({ title: '请填写用户ID/标题/内容', icon: 'none' })
    return
  }
  sysSending.value = true
  try {
    const res = await messageApi.adminSend({ userId, title, body })
    if (res.success) {
      uni.showToast({ title: '已发送', icon: 'success' })
      sysBody.value = ''
    } else {
      uni.showToast({ title: res.message || '发送失败', icon: 'none' })
    }
  } catch {
    uni.showToast({ title: '发送失败', icon: 'none' })
  } finally {
    sysSending.value = false
  }
}

watch(activeTab, async (val) => {
  if (val === 'system') {
    await loadSystem()
    stopChatPolling()
    return
  }
  if (val === 'chat') {
    if (isAdmin.value) await loadConversations()
    else await loadChat()
    startChatPolling()
    return
  }
  if (val === 'systemSend') {
    if (isAdmin.value) await loadConversations()
    stopChatPolling()
  }
})

onShow(async () => {
  userStore.initFromStorage()
  if (isAdmin.value) {
    if (activeTab.value === 'system') activeTab.value = 'chat'
    if (activeTab.value === 'chat') await loadConversations()
    if (activeTab.value === 'systemSend') await loadConversations()
  } else {
    if (activeTab.value === 'systemSend') activeTab.value = 'system'
    if (activeTab.value === 'system') await loadSystem()
    if (activeTab.value === 'chat') await loadChat()
    if (activeTab.value === 'chat') startChatPolling()
  }
})

onHide(() => {
  stopChatPolling()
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
.tabs {
  display: flex;
  gap: 16rpx;
  margin-top: 20rpx;
}
.tab {
  padding: 14rpx 24rpx;
  border-radius: 999rpx;
  background: #f5f5f5;
  color: #666;
  font-size: 26rpx;
}
.tab.active {
  background: #FFF5F0;
  border: 2rpx solid rgba(255, 107, 53, 0.35);
  color: #FF6B35;
  font-weight: bold;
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
.user-list {
  display: flex;
  flex-direction: column;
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
.admin-row.active {
  background: #FFF5F0;
}
.thumb {
  width: 72rpx;
  height: 72rpx;
  border-radius: 50%;
  overflow: hidden;
  margin-right: 16rpx;
  flex-shrink: 0;
}
.thumb.placeholder {
  background: #FFF5F0;
  border: 4rpx solid rgba(255, 107, 53, 0.2);
  display: flex;
  align-items: center;
  justify-content: center;
}
.thumb-emoji {
  font-size: 34rpx;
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
  flex-direction: column;
  align-items: flex-end;
  gap: 10rpx;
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
  color: #fff;
  font-size: 22rpx;
  font-weight: bold;
}
.chat-head {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 16rpx;
}
.chat-title {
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
.textarea {
  width: 100%;
  min-height: 180rpx;
  padding: 20rpx;
  border: 2rpx solid #E0E0E0;
  border-radius: 15rpx;
  font-size: 28rpx;
  background: #fff;
}
.btn-block {
  width: 100%;
  margin-top: 22rpx;
}
.quick-users {
  margin-top: 18rpx;
  background: #fafafa;
  border-radius: 16rpx;
  padding: 16rpx;
}
.quick-title {
  display: block;
  font-size: 24rpx;
  color: #666;
  margin-bottom: 12rpx;
}
.quick-list {
  display: flex;
  flex-wrap: wrap;
  gap: 12rpx;
}
.quick-item {
  padding: 10rpx 16rpx;
  border-radius: 999rpx;
  background: #fff;
  border: 2rpx solid rgba(255, 107, 53, 0.2);
}
.quick-text {
  font-size: 24rpx;
  color: #FF6B35;
}
.msg {
  padding: 22rpx 0;
  border-bottom: 1rpx solid #f0f0f0;
}
.msg:last-child {
  border-bottom: none;
}
.msg.unread .msg-title {
  color: #FF6B35;
}
.msg-title {
  display: block;
  font-size: 28rpx;
  font-weight: bold;
  color: #333;
}
.msg-body {
  display: block;
  margin-top: 8rpx;
  font-size: 26rpx;
  color: #666;
}
.msg-time {
  display: block;
  margin-top: 10rpx;
  font-size: 24rpx;
  color: #999;
}
.empty {
  padding: 40rpx 0;
  text-align: center;
}
.empty-text {
  color: #999;
}
.chat {
  padding-bottom: 10rpx;
}
.chat-scroll {
  height: 760rpx;
}
.chat-list {
  display: flex;
  flex-direction: column;
  gap: 18rpx;
  padding-bottom: 20rpx;
}
.chat-row {
  display: flex;
  justify-content: flex-start;
  align-items: flex-end;
  gap: 14rpx;
}
.chat-row.me {
  justify-content: flex-end;
}
.avatar-wrap {
  width: 64rpx;
  height: 64rpx;
  border-radius: 50%;
  background: #FFF5F0;
  border: 4rpx solid rgba(255, 107, 53, 0.2);
  display: flex;
  align-items: center;
  justify-content: center;
  overflow: hidden;
  flex-shrink: 0;
}
.avatar-img {
  width: 100%;
  height: 100%;
}
.avatar-emoji {
  font-size: 34rpx;
}
.bubble {
  max-width: 520rpx;
  background: #f5f5f5;
  border-radius: 18rpx;
  padding: 18rpx 20rpx;
}
.chat-row.me .bubble {
  background: #FFF5F0;
  border: 2rpx solid rgba(255, 107, 53, 0.25);
}
.bubble-text {
  display: block;
  font-size: 28rpx;
  color: #333;
  line-height: 1.6;
}
.bubble-time {
  display: block;
  margin-top: 10rpx;
  font-size: 22rpx;
  color: #999;
  text-align: right;
}
.chat-input {
  display: flex;
  align-items: center;
  gap: 16rpx;
  padding-top: 18rpx;
  border-top: 1rpx solid #f0f0f0;
}
.input {
  flex: 1;
  height: 80rpx;
  padding: 0 18rpx;
  border-radius: 14rpx;
  border: 2rpx solid #E0E0E0;
  background: #fff;
  font-size: 28rpx;
}
.btn.disabled {
  opacity: 0.5;
  pointer-events: none;
}
</style>

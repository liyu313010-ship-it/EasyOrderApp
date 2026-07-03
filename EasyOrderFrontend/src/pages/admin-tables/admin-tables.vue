<template>
  <view class="page">
    <view class="card form">
      <text class="title">生成桌码</text>
      <input v-model="tableNumber" class="input" placeholder="桌号，例如 A01" />
      <button class="primary" :disabled="saving" @tap="generate">{{ saving ? '生成中' : '生成并保存' }}</button>
      <canvas canvas-id="qr-current" class="canvas" />
      <image v-if="currentImage" :src="currentImage" class="current" mode="widthFix" @longpress="saveImage(currentImage)" />
      <text v-if="currentImage" class="hint">长按二维码保存或打印</text>
    </view>

    <view class="card">
      <view class="head"><text class="title">已保存桌码</text><text class="link" @tap="load">刷新</text></view>
      <canvas canvas-id="qr-list" class="hidden-canvas" />
      <view v-if="loading" class="empty">加载中...</view>
      <view v-else-if="codes.length === 0" class="empty">暂无桌码</view>
      <view v-for="code in codes" :key="code.id" class="row">
        <image v-if="code.image" :src="code.image" class="thumb" @longpress="saveImage(code.image)" />
        <view class="grow"><text class="name">桌号 {{ code.tableNumber }}</text><text class="content">{{ code.qrContent }}</text></view>
      </view>
    </view>
  </view>
</template>

<script setup lang="ts">
import { onMounted, ref } from 'vue'
import UQRCode from 'uqrcodejs'
import { tableApi } from '../../api'
import { useUserStore } from '../../stores/user'

type Code = { id: number; tableNumber: string; qrContent: string; updatedAt: string; image?: string }
const userStore = useUserStore()
const tableNumber = ref('')
const currentImage = ref('')
const codes = ref<Code[]>([])
const loading = ref(false)
const saving = ref(false)

const guardAdmin = () => {
  userStore.initFromStorage()
  if (userStore.isLoggedIn && userStore.role === 'Admin') return true
  uni.showToast({ title: '无管理员权限', icon: 'none' }); setTimeout(() => uni.navigateBack(), 800); return false
}

const renderQr = async (content: string, canvasId: string, size: number) => {
  const qr = new UQRCode(); qr.data = content; qr.size = size; qr.make()
  const context = uni.createCanvasContext(canvasId); qr.canvasContext = context; qr.drawCanvas()
  return new Promise<string>((resolve, reject) => setTimeout(() => uni.canvasToTempFilePath({ canvasId, success: result => resolve(result.tempFilePath), fail: reject }), 250))
}

const load = async () => {
  if (!guardAdmin()) return
  loading.value = true
  try {
    const response = await tableApi.adminGetQrCodes()
    if (response.success && response.data) {
      codes.value = response.data.map(x => ({ ...x, image: '' }))
      for (const code of codes.value) {
        try { code.image = await renderQr(code.qrContent, 'qr-list', 150) } catch { code.image = '' }
      }
    }
  } finally { loading.value = false }
}

const generate = async () => {
  const value = tableNumber.value.trim()
  if (!value) return uni.showToast({ title: '请输入桌号', icon: 'none' })
  saving.value = true
  try {
    const response = await tableApi.adminUpsertQrCode({ tableNumber: value })
    if (!response.success || !response.data) return uni.showToast({ title: response.message, icon: 'none' })
    currentImage.value = await renderQr(response.data.qrContent, 'qr-current', 220)
    await load()
  } finally { saving.value = false }
}

const saveImage = (filePath: string) => uni.saveImageToPhotosAlbum({ filePath, success: () => uni.showToast({ title: '已保存', icon: 'success' }), fail: () => uni.showToast({ title: '保存失败', icon: 'none' }) })
onMounted(load)
</script>

<style scoped>
.page { min-height: 100vh; padding: 24rpx; background: #f5f5f5; }.card { padding: 28rpx; margin-bottom: 20rpx; border-radius: 20rpx; background: #fff; }
.title { display: block; margin-bottom: 18rpx; font-size: 32rpx; font-weight: 700; }.input { box-sizing: border-box; width: 100%; height: 78rpx; padding: 0 18rpx; border: 1rpx solid #ddd; border-radius: 12rpx; }
.primary { margin-top: 18rpx; color: #fff; background: #ff6b35; }.canvas, .hidden-canvas { position: fixed; left: -1000px; width: 220px; height: 220px; }.current { display: block; width: 440rpx; margin: 28rpx auto 10rpx; }
.hint, .empty { display: block; padding: 24rpx; text-align: center; color: #999; }.head, .row { display: flex; align-items: center; }.head { justify-content: space-between; }.link { color: #ff6b35; }
.row { padding: 18rpx 0; border-top: 1rpx solid #eee; }.thumb { width: 150rpx; height: 150rpx; margin-right: 20rpx; }.grow { flex: 1; min-width: 0; }.name, .content { display: block; }.name { font-weight: 700; }.content { margin-top: 8rpx; overflow: hidden; color: #999; font-size: 22rpx; text-overflow: ellipsis; white-space: nowrap; }
</style>

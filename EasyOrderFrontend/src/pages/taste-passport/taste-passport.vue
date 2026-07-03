<template>
  <view class="page">
    <view class="passport-head"><text class="passport-icon">◎</text><view><text class="kicker">MY TASTE PASSPORT</text><text class="title">让每次推荐，都更像你</text></view></view>
    <text class="subtitle">偏好只保存在你的设备中；随时修改，推荐会立即跟着变。</text>

    <view class="card">
      <text class="label">我的口味标签</text>
      <view class="tag-grid"><view v-for="tag in allTags" :key="tag" :class="{ selected: selectedTags.includes(tag) }" @click="toggleTag(tag)">{{ tag }}</view></view>
    </view>

    <view class="card">
      <view class="row"><view><text class="label">每人舒适预算</text><text class="hint">用于控制智能菜单的价格</text></view><text class="budget">¥{{ budget }}</text></view>
      <slider :value="budget" min="30" max="200" step="10" activeColor="#FF5A2A" backgroundColor="#EBDDD3" @change="budget = $event.detail.value" />
    </view>

    <view class="card">
      <text class="label">绝对不要出现</text>
      <input v-model="avoidText" placeholder="例如：花生过敏、不要香菜" />
      <text class="warning">涉及过敏时，请在下单备注中再次确认。</text>
    </view>

    <button class="save" @click="save">保存我的口味护照</button>
  </view>
</template>

<script setup lang="ts">
import { ref } from 'vue'
// @ts-ignore
import { onLoad } from '@dcloudio/uni-app'

const allTags = ['不辣', '微辣', '重辣', '低油', '少盐', '酸甜', '清淡', '爱吃肉', '多蔬菜', '素食', '不要香菜', '愿意尝鲜']
const selectedTags = ref<string[]>(['微辣', '低油', '酸甜'])
const budget = ref(80)
const avoidText = ref('')

onLoad(() => {
  const saved = uni.getStorageSync('tastePassport') as { tags?: string[]; budget?: number; avoidText?: string } | ''
  if (!saved) return
  selectedTags.value = saved.tags || selectedTags.value
  budget.value = saved.budget || budget.value
  avoidText.value = saved.avoidText || ''
})
function toggleTag(tag: string) {
  const index = selectedTags.value.indexOf(tag)
  if (index >= 0) selectedTags.value.splice(index, 1)
  else selectedTags.value.push(tag)
}
function save() {
  uni.setStorageSync('tastePassport', { tags: selectedTags.value, budget: budget.value, avoidText: avoidText.value, updatedAt: new Date().toISOString() })
  uni.showToast({ title: '口味护照已更新', icon: 'success' })
  setTimeout(() => uni.navigateBack(), 500)
}
</script>

<style scoped>
.page{min-height:100vh;background:#fff8ee;padding:44rpx 30rpx 70rpx;box-sizing:border-box;color:#211a17}.passport-head{display:flex;align-items:center;gap:22rpx}.passport-icon{width:86rpx;height:86rpx;border-radius:28rpx;background:#ffdccf;color:#ff5a2a;display:flex;align-items:center;justify-content:center;font-size:48rpx}.kicker,.title,.subtitle,.label,.hint,.warning{display:block}.kicker{font-size:19rpx;color:#ff5a2a;font-weight:800;letter-spacing:2rpx}.title{font-size:40rpx;font-weight:900;margin-top:6rpx}.subtitle{font-size:24rpx;color:#74645b;line-height:1.6;margin:26rpx 6rpx}.card{background:#fff;border:1rpx solid #f0ded1;border-radius:30rpx;padding:28rpx;margin-bottom:20rpx}.label{font-size:28rpx;font-weight:800}.tag-grid{display:flex;flex-wrap:wrap;gap:14rpx;margin-top:24rpx}.tag-grid view{background:#f6eee8;color:#6d5d54;border-radius:999rpx;padding:14rpx 22rpx;font-size:23rpx;border:2rpx solid transparent}.tag-grid .selected{background:#211a17;color:#fff;border-color:#211a17}.row{display:flex;justify-content:space-between;align-items:center}.hint{font-size:20rpx;color:#9b8b82;margin-top:6rpx}.budget{font-size:38rpx;color:#ff5a2a;font-weight:900}.card input{background:#fff8ee;border-radius:18rpx;padding:20rpx;margin-top:20rpx;font-size:25rpx}.warning{font-size:19rpx;color:#ad6b49;margin-top:14rpx}.save{background:#211a17;color:#fff;border-radius:24rpx;font-size:28rpx;font-weight:800;margin-top:32rpx}.save::after{border:0}
</style>

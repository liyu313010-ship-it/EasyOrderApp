<template>
  <view class="welcome-card card">
    <swiper class="welcome-swiper" circular autoplay interval="4000" duration="800" indicator-dots indicator-color="rgba(255,255,255,0.6)" indicator-active-color="#FF6B35">
      <swiper-item v-for="(img, idx) in displayImages" :key="idx">
        <view v-if="!img" class="welcome-image placeholder" :class="`banner-bg-${idx % 3}`">
          <text class="banner-emoji">{{ ['🍔', '🍜', '🍣'][idx % 3] }}</text>
          <text class="banner-text">扫码点餐 · 尽享美味</text>
        </view>
        <image v-else class="welcome-image" :src="img" mode="aspectFill" @error="onBannerError(idx)"></image>
      </swiper-item>
    </swiper>
  </view>
</template>

<script setup lang="ts">
import { ref, watch, toRef } from 'vue'

const props = defineProps<{
  images: string[]
}>()

// 图1红框：轮播图展示区域
// 传入 images 时建议使用本地静态资源路径，例如：'/static/banners/banner1.jpg'
// 建议尺寸：1500x720（或至少 750x360），mode=aspectFill 会裁剪边缘以铺满
const displayImages = ref<string[]>([])

watch(() => props.images, (newVal) => {
  displayImages.value = [...newVal]
}, { immediate: true })

const onBannerError = (idx: number) => {
  displayImages.value[idx] = ''
}
</script>

<style scoped>
.welcome-card {
  border-radius: var(--radius-lg);
  overflow: hidden;
  border: 1rpx solid var(--border-light);
  box-shadow: var(--shadow-md);
  margin-bottom: 40rpx;
}

.welcome-swiper {
  height: 360rpx;
}

.welcome-image {
  width: 100%;
  height: 100%;
}

.welcome-image.placeholder {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
}

.banner-bg-0 { background: linear-gradient(135deg, #FF9A9E 0%, #FECFEF 100%); }
.banner-bg-1 { background: linear-gradient(135deg, #A18CD1 0%, #FBC2EB 100%); }
.banner-bg-2 { background: linear-gradient(135deg, #84FAB0 0%, #8FD3F4 100%); }

.banner-emoji {
  font-size: 80rpx;
  margin-bottom: 20rpx;
}

.banner-text {
  font-size: 32rpx;
  color: white;
  font-weight: bold;
  text-shadow: 0 2rpx 10rpx rgba(0,0,0,0.1);
}
</style>

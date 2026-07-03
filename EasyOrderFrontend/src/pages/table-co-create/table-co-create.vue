<template>
  <view class="page">
    <view class="hero"><text class="kicker">TABLE SYNC</text><text class="title">大家不用客气，<br />先说清楚再点菜</text><text class="subtitle">每个人选择 2～3 个标签，系统只推荐所有人都能接受的菜。</text></view>

    <view class="room-card">
      <view class="room-head"><view><text class="room-label">本桌口味房间</text><text class="room-code">{{ roomCode }}</text></view><button size="mini" @click="shareRoom">邀请朋友</button></view>
      <view class="members"><view v-for="member in members" :key="member.name"><text class="member-avatar">{{ member.name.slice(0,1) }}</text><text>{{ member.name }}</text><text class="member-state">{{ member.ready ? '已选择' : '等待中' }}</text></view></view>
    </view>

    <view class="choice-card"><text class="choice-title">我是第 {{ members.length }} 位，今天想要</text><view class="tag-grid"><view v-for="tag in tags" :key="tag" :class="{ selected: myTags.includes(tag) }" @click="toggle(tag)">{{ tag }}</view></view><button class="confirm" @click="confirmTaste">确认我的选择</button></view>

    <view v-if="confirmed" class="consensus"><text class="consensus-kicker">共同交集已找到</text><text class="consensus-title">{{ consensusText }}</text><text class="consensus-copy">已避开香菜与重辣，建议预算约 ¥{{ members.length * 75 }}</text><button @click="makeSharedMenu">按共识生成菜单 →</button></view>
  </view>
</template>

<script setup lang="ts">
import { computed, ref } from 'vue'
const roomCode = ref(String(Math.floor(1000 + Math.random() * 9000)))
const members = ref([{ name: '我', ready: false }, { name: '小林', ready: true }, { name: '阿哲', ready: true }])
const tags = ['清淡', '微辣', '重辣', '爱吃肉', '多蔬菜', '不要香菜', '控制预算', '想尝新菜']
const myTags = ref<string[]>(['微辣', '多蔬菜'])
const confirmed = ref(false)
const consensusText = computed(() => ['微辣', '荤素均衡', ...myTags.value.filter(item => !['微辣', '多蔬菜'].includes(item))].slice(0, 3).join(' · '))
function toggle(tag: string) { const i = myTags.value.indexOf(tag); i >= 0 ? myTags.value.splice(i, 1) : myTags.value.length < 3 ? myTags.value.push(tag) : uni.showToast({ title: '最多选 3 个重点', icon: 'none' }) }
function confirmTaste() { members.value[0].ready = true; confirmed.value = true; uni.setStorageSync('tableConsensus', { roomCode: roomCode.value, tags: myTags.value, members: members.value.length }) }
function shareRoom() { uni.setClipboardData({ data: `加入我的易点餐口味房间：${roomCode.value}`, success: () => uni.showToast({ title: '邀请口令已复制', icon: 'success' }) }) }
function makeSharedMenu() { const prompt = `${members.value.length}个人，${consensusText.value}，预算${members.value.length * 75}元`; uni.navigateTo({ url: `/pages/smart-order/smart-order?prompt=${encodeURIComponent(prompt)}` }) }
</script>

<style scoped>
.page{min-height:100vh;background:#eff9f2;padding:40rpx 30rpx 70rpx;box-sizing:border-box;color:#173f2a}.hero{padding:10rpx 6rpx 30rpx}.kicker,.title,.subtitle,.room-label,.room-code,.choice-title,.consensus-kicker,.consensus-title,.consensus-copy{display:block}.kicker{font-size:20rpx;font-weight:800;letter-spacing:3rpx;color:#43a36b}.title{font-size:50rpx;line-height:1.25;font-weight:900;margin-top:12rpx}.subtitle{font-size:24rpx;line-height:1.6;color:#52705f;margin-top:18rpx}.room-card,.choice-card,.consensus{background:#fff;border-radius:32rpx;padding:28rpx;margin-bottom:20rpx}.room-head{display:flex;justify-content:space-between;align-items:center}.room-label{font-size:21rpx;color:#6a8172}.room-code{font-size:40rpx;font-weight:900;letter-spacing:6rpx}.room-head button{background:#ddf4e6;color:#256b45;border:0;border-radius:999rpx}.members{display:grid;grid-template-columns:repeat(3,1fr);gap:12rpx;margin-top:26rpx}.members>view{display:flex;flex-direction:column;align-items:center;gap:7rpx;font-size:21rpx}.member-avatar{width:62rpx;height:62rpx;border-radius:50%;background:#ffdccf;color:#9c3b1e;display:flex;align-items:center;justify-content:center;font-weight:800}.member-state{font-size:17rpx;color:#43a36b}.choice-title{font-size:29rpx;font-weight:800}.tag-grid{display:flex;flex-wrap:wrap;gap:13rpx;margin:24rpx 0}.tag-grid view{background:#eff7f1;border-radius:999rpx;padding:14rpx 21rpx;font-size:22rpx;border:2rpx solid transparent}.tag-grid .selected{background:#256b45;color:#fff}.confirm,.consensus button{background:#173f2a;color:#fff;border-radius:22rpx;font-size:26rpx;font-weight:800}.confirm::after,.consensus button::after{border:0}.consensus{background:#173f2a;color:#fff}.consensus-kicker{font-size:20rpx;color:#8bd3a8;font-weight:800}.consensus-title{font-size:34rpx;font-weight:900;margin-top:12rpx}.consensus-copy{font-size:22rpx;color:#b8cebf;margin:12rpx 0 24rpx}.consensus button{background:#ff7043}
</style>

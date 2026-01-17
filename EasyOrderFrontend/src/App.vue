<template>
  <view class="app">
    <router-view />
  </view>
</template>

<script setup lang="ts">
</script>

<style>
@import './styles/common.css';

page {
  background-color: #f7f7fb;
  font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', 'Roboto', 'Oxygen', 'Ubuntu', 'Cantarell', 'Fira Sans', 'Droid Sans', 'Helvetica Neue', sans-serif;
}

.app {
  width: 100%;
  min-height: 100vh;
}
</style>

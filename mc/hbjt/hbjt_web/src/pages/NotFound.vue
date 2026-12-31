<template>
  <div class="no-found lz-pane">
    <img :src="noFound" alt="">
    <div>页面走丢了...</div>
  </div>
</template>
<script setup>
import noFound from '@/assets/svgs/page-no-found.svg';
</script>
<style lang="scss" scoped>
.no-found {
  display: flex;
  justify-content: center;
  align-items: center;
  flex-direction: column;
  min-height: 81.5vh;

  img {
    width: 200px;
    margin-bottom: 20px;
  }
}
</style>

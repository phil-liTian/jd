<template>
  <MallProductIndex />
</template>

<script lang="ts" setup>
import store from '@/store';
const mallproductURL = `${config.shoppingmp}MallProduct/Index?mallID=${store.getters.mallId}`
  window.location.href = mallproductURL
</script>

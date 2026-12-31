<!--
 * @Author: phil
 * @Date: 2025-07-08 10:04:15
-->
<script setup lang="ts">
import { defineAsyncComponent, h } from "vue";
// Ensure the module is correctly imported or provide a type declaration
// import Button from "remoteApp/Button.vue";
const Button = defineAsyncComponent(() => import("remoteApp/Button"));
</script>
<template>
  <Button>
    <div>我是父组件中的内容</div>
  </Button>
</template>

<style scoped>
.logo {
  height: 6em;
  padding: 1.5em;
  will-change: filter;
  transition: filter 300ms;
}
.logo:hover {
  filter: drop-shadow(0 0 2em #646cffaa);
}
.logo.vue:hover {
  filter: drop-shadow(0 0 2em #42b883aa);
}
</style>

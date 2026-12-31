<!--
 * @Author: phil
 * @Date: 2025-05-01 09:01:12
-->
<script setup>
import { getCurrentInstance } from 'vue'
// import HelloWorld from './components/HelloWorld.vue'
</script>

<template>
  <div>
    <h1>test1</h1>
    <slot />
    <!-- <HelloWorld /> -->
  </div>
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

<!--
 * @Author: phil
 * @Date: 2025-05-01 09:01:12
-->
<script setup>
import { ref } from 'vue'

defineProps({
  msg: String,
})

const count = ref(0)
</script>

<template>
  <p>hello world</p>
</template>

<style scoped>
.read-the-docs {
  color: #888;
}
</style>

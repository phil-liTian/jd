<!--
 * @Author: phil
 * @Date: 2025-07-08 10:06:15
-->
<template>
  <div>我是remote的button组件 1
{{ msg }}
    <slot></slot>
  </div>
</template>

<script setup>

const  props = defineProps({
  msg: {
    type: String,
    default: "我是remote的button组件"
  }
});
</script>

<style scoped lang="less"></style>

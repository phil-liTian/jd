<!--
 * @Author: phil
 * @Date: 2025-12-03 15:06:28
-->
<template>
  <el-main>
    <!-- <PageLayout /> -->
    <slot></slot>
  </el-main>
</template>

<script setup>
  import PageLayout from '../../page/index.vue';
</script>

<style scoped lang="less">
  .el-main {
    // border: 10px solid #f2f6fc;
    // background-color: #fff;
    margin: 10px;
    padding: 10px;
    background-color: #fff;
  }
</style>

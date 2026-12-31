<template>
  <div class="demo-page">demo-page{{ getTest }}</div>
</template>

<script setup>
import { useAppStore } from '@s/modules/app';
import demoReq from '@a/demo/index';
const { getTest } = useAppStore();

demoReq.requestGetTest();
</script>

<style scoped lang="less"></style>

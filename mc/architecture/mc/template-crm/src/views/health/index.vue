<!--
 * @Author: phil
 * @Date: 2026-07-14 17:20:42
-->
<template>
  <div class="health-page">
    <h2>健康检测</h2>
    <div class="search-row">
      <el-input
        v-model="keyword"
        placeholder="输入关键字"
        class="search-input"
        data-testid="search-input"
      />
      <el-button type="primary" :loading="loading" data-testid="search-btn" @click="onSearch">
        搜索
      </el-button>
    </div>
    <p v-if="errorMsg" class="error" data-testid="error-msg">{{ errorMsg }}</p>
    <p v-else-if="result" class="result" data-testid="result">搜索结果：{{ result }}</p>
  </div>
</template>

<script setup lang="ts">
  import { ref } from 'vue';
  import healthReq from '@a/health/index';

  defineOptions({
    name: 'healthIndex',
  });

  definePage({
    name: 'Health',
    meta: {
      title: '健康检测',
    },
  });

  const keyword = ref('');
  const result = ref('');
  const loading = ref(false);
  const errorMsg = ref('');

  async function onSearch() {
    loading.value = true;
    errorMsg.value = '';
    result.value = '';
    try {
      const res = await healthReq.requestGetTest();
      const name = (res as { d?: { name?: string } })?.d?.name ?? '';
      result.value = name || '无结果';
    } catch {
      errorMsg.value = '搜索失败';
    } finally {
      loading.value = false;
    }
  }
</script>

<style scoped lang="less">
  .health-page {
    padding: 16px;

    .search-row {
      display: flex;
      gap: 8px;
      margin-top: 12px;

      .search-input {
        width: 240px;
      }
    }

    .result,
    .error {
      margin-top: 12px;
    }

    .error {
      color: #f56c6c;
    }
  }
</style>

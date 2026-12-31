<!--
 * @Author: phil
 * @Date: 2025-10-16 16:57:37
-->
<route lang="json">
{
  "name": "index",
  "meta": {
    "auth": true
  }
}
</route>

<template>
  <div class="meta-source">
    <jd-table :formConfig="sourceFormConfig" :columns="sourceColumns" :api="requestGetDemo"></jd-table>
  </div>
</template>

<script setup>
import JdTable from 'remoteApp/JDTable'
import { requestGetDemo } from '@a/demo/index'
import { sourceColumns, sourceFormConfig } from './data.config'
requestGetDemo()
</script>

<style lang="less">
.meta-source {
  padding: 20px;

  .jd-table {
    .jd-form {
      padding: 0 100px;
    }
  }
}
</style>

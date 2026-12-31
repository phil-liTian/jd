<template>
  <div class="basic-info-tab">
    <el-descriptions :column="2" border>
      <el-descriptions-item label="客户ID">
        {{ customerInfo?.id || '—' }}
      </el-descriptions-item>
      <el-descriptions-item label="客户编号">
        {{ customerInfo?.customerNo || '—' }}
      </el-descriptions-item>
      <el-descriptions-item label="手机号">
        {{ customerInfo?.mobile || '—' }}
      </el-descriptions-item>
      <el-descriptions-item label="客户名称">
        {{ customerInfo?.profile?.customerName || '—' }}
      </el-descriptions-item>
      <el-descriptions-item label="当前状态">
        <el-tag
          :type="customerInfo?.customerStatus === 'NORMAL' ? 'success' : 'danger'"
          size="small"
        >
          {{ customerInfo?.customerStatusName || customerInfo?.customerStatus || '—' }}
        </el-tag>
      </el-descriptions-item>
      <el-descriptions-item label="居住地址">
        {{ customerInfo?.profile?.address || '—' }}
      </el-descriptions-item>
      <el-descriptions-item label="电子邮箱">
        {{ customerInfo?.profile?.email || '—' }}
      </el-descriptions-item>
      <el-descriptions-item label="标签" :span="2">
        <template v-if="customerInfo?.tags && customerInfo.tags.length > 0">
          <el-tag
            v-for="tag in customerInfo.tags"
            :key="tag"
            size="small"
            class="tag-item"
          >
            {{ tag }}
          </el-tag>
        </template>
        <span v-else>—</span>
      </el-descriptions-item>
    </el-descriptions>
  </div>
</template>

<script setup lang="ts">
import type { CustomerDetail360 } from '../../types'

defineProps<{ customerInfo?: CustomerDetail360 }>()
</script>

<style scoped lang="scss">
.basic-info-tab {
  padding: 4px 0;

  .tag-item {
    margin-right: 6px;
    margin-bottom: 2px;
  }
}
</style>
<template>
  <el-dialog v-model="show" :title="itemInfo.unitName + '关联商户列表'" @close="show = false">
    <jt-table :data="itemInfo.shops" :columns="column" max-height="500"> </jt-table>
  </el-dialog>
</template>

<script setup lang="ts">
import { column } from './options'
import type { TlementUnitListResp } from '@/api/types/liquidation'
const show = defineModel<boolean>()
const { itemInfo = {} } = defineProps<{
  itemInfo: Partial<TlementUnitListResp>
}>()
</script>

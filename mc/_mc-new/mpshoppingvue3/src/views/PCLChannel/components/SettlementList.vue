<template>
  <el-table :data="balanceList" border stripe style="width: 100%">
    <el-table-column prop="ChannelName" label="渠道名称" min-width="150" align="center" />
    <el-table-column prop="Balance" label="余额" width="150" align="center" />
    <el-table-column prop="UpdateTime" label="更新时间" width="180" align="center" />
  </el-table>
</template>

<script lang="ts" setup>
import { ref, watch } from 'vue'

const props = defineProps<{
  balanceList: any[]
}>()

const balanceList = ref<any[]>([])

watch(
  () => props.balanceList,
  (newVal) => {
    balanceList.value = newVal
  },
  { immediate: true }
)
</script>

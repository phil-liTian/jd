<template>
  <el-table :data="channels" border stripe style="width: 100%">
    <el-table-column prop="Name" label="渠道名称" min-width="150" align="center" />
    <el-table-column prop="CompanyCode" label="公司编码" width="120" align="center" />
    <el-table-column prop="SourceTypeName" label="来源类型" width="120" align="center" />
    <el-table-column prop="CreatedOn" label="创建时间" width="180" align="center" />
  </el-table>
</template>

<script lang="ts" setup>
import { ref, watch } from 'vue'

const props = defineProps<{
  channels: any[]
}>()

const channels = ref<any[]>([])

watch(
  () => props.channels,
  (newVal) => {
    channels.value = newVal
  },
  { immediate: true }
)
</script>

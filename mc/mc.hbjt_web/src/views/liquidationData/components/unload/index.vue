<template>
  <jt-dialog :show="show" title="下载清算单" @close="onClose" @ok="onUnload" cancelText="关闭" okText="下载">
    <el-checkbox v-model="checkAll" :indeterminate="isIndeterminate" @change="handleCheckAllChange">全选</el-checkbox>
    <el-checkbox-group v-model="unloadData" @change="handleCheckedCitiesChange">
      <div v-for="(item, idx) in unloadList" :key="idx" style="margin: 0 15px">
        <el-checkbox :label="item.label" :value="item.value">
          {{ item.label }}
        </el-checkbox>
      </div>
    </el-checkbox-group>
  </jt-dialog>
</template>
<script setup lang="ts">
import { type CheckboxValueType,ElMessage } from 'element-plus'
import { unload } from '../../components/utils'
import type { SettlementListResp ,PageItemResp } from '@/api/types/liquidation.ts'
const checkAll = ref(false)
const isIndeterminate = ref(false)
const show = defineModel<boolean>()
const unloadData = ref<string[]>([])

const { unloadList = [], currentData = {},mergeFileName='' } = defineProps<{
  unloadList: { label: string; value: string }[]
  currentData: SettlementListResp | PageItemResp,
  mergeFileName?:string
}>()
const handleCheckAllChange = (val: CheckboxValueType) => {
  unloadData.value = val ? unloadList.map((i) => i.value) : []
  isIndeterminate.value = false
}
const handleCheckedCitiesChange = (value: CheckboxValueType[]) => {
  const checkedCount = value.length
  checkAll.value = checkedCount === unloadList.length
  isIndeterminate.value = checkedCount > 0 && checkedCount < unloadList.length
}

const onUnload = () => {
  // 下载逻辑
  if(unloadData.value.length === 0) return ElMessage.error('请先选择需要下载的列表')
  const data: any = []
  unloadData.value.forEach((url) => {
    const item = unloadList.find((i) => i.value === url)
    data.push({
      url,
      fileName: item?.label,
    })
  })
  console.log(mergeFileName,'mergeFileName')
  unload(data, currentData.settlementOrder,mergeFileName)
}

const onClose = () => {
  show.value = false
  unloadData.value = []
  isIndeterminate.value = false
  checkAll.value = false
}
</script>

<template>
  <el-dialog v-model="proxyShow" title="更新库存" width="40%" @close="handleClose">
    <el-form :model="formData" label-width="140px">
      <el-form-item label="当前库存">
        <el-text>{{ stockInfo.oldStoreCount }}</el-text>
      </el-form-item>
      <el-form-item label="调整方式">
        <el-radio-group v-model="formData.adjustType">
          <el-radio :label="1">增加</el-radio>
          <el-radio :label="-1">减少</el-radio>
        </el-radio-group>
      </el-form-item>
      <el-form-item label="调整数量" required>
        <el-input-number v-model="formData.storeCount" :min="1" :max="999999" />
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button type="primary" @click="handleSave">保存</el-button>
      <el-button @click="handleClose">关闭</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, computed, watch } from 'vue'
import { ElMessage } from 'element-plus'
import store from '@/store'
import type { UpdateStoreCountRequest } from '../etypes'

interface StockInfo {
  specID: number
  oldStoreCount: number
  newStoreCount: number
}

interface Props {
  show: boolean
  stockInfo: StockInfo
}

interface Emits {
  (e: 'update:show', value: boolean): void
  (e: 'save', data: UpdateStoreCountRequest): void
}

const props = withDefaults(defineProps<Props>(), {
  show: false,
  stockInfo: () => ({
    specID: 0,
    oldStoreCount: 0,
    newStoreCount: 0
  })
})

const emit = defineEmits<Emits>()

const proxyShow = computed({
  get: () => props.show,
  set: (val) => emit('update:show', val)
})

const formData = ref({
  adjustType: 1,
  storeCount: 0
})

watch(
  () => props.show,
  (val) => {
    if (val) {
      formData.value = {
        adjustType: 1,
        storeCount: 0
      }
    }
  }
)

const handleSave = () => {
  if (!formData.value.storeCount || formData.value.storeCount <= 0) {
    ElMessage.warning('请输入大于0的整数')
    return
  }
  
  emit('save', {
    specID: props.stockInfo.specID,
    storeCount: formData.value.storeCount * formData.value.adjustType,
    mallID: store.getters.mallId,
    groupId: store.getters.groupId
  })
}

const handleClose = () => {
  emit('update:show', false)
}
</script>

<style scoped lang="scss"></style>
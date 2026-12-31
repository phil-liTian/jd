<template>
  <el-dialog v-model="showProxy" title="编辑库存" width="30%">
    <el-form :model="form" label-width="120px">
      <el-form-item label="当前库存：">
        <el-text type="info">{{ form.currentStoreCount }}</el-text>
      </el-form-item>
      <el-form-item label="操作类型：">
        <el-radio-group v-model="form.operationType">
          <el-radio :label="1">增加</el-radio>
          <el-radio :label="2">减少</el-radio>
        </el-radio-group>
      </el-form-item>
      <el-form-item v-if="form.operationType === 2">
        <el-text type="warning" size="small">
          减少数量不能超过当前库存（{{ form.currentStoreCount }}）
        </el-text>
      </el-form-item>
      <el-form-item label="数量：">
        <el-input-number
          v-model="form.count"
          :min="1"
          :max="form.operationType === 2 ? form.currentStoreCount : 999999"
        />
      </el-form-item>
      <el-form-item label="新库存：">
        <el-text type="primary">{{ newStoreCount }}</el-text>
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button @click="showProxy = false">取消</el-button>
      <el-button type="primary" :loading="saving" @click="handleSave">确定</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, reactive, computed, watch } from 'vue'
import { ElMessage } from 'element-plus'
import store from '@/store'
import { updateStoreCountAPI } from '../api'

const props = defineProps<{
  show: boolean
  specID: number
  currentStoreCount: number
}>()

const emit = defineEmits<{
  (e: 'update:show', val: boolean): void
  (e: 'success'): void
}>()

const showProxy = useVModel(props, 'show', emit)
const saving = ref(false)

const form = reactive({
  currentStoreCount: 0,
  operationType: 1,
  count: 1
})

const newStoreCount = computed(() => {
  return form.operationType === 1
    ? form.currentStoreCount + form.count
    : form.currentStoreCount - form.count
})

watch(showProxy, (val) => {
  if (val) {
    form.currentStoreCount = props.currentStoreCount
    form.operationType = 1
    form.count = 1
  }
})

watch(() => form.operationType, () => {
  form.count = 1
})

const handleSave = async () => {
  const adjustCount = form.operationType === 1 ? form.count : -form.count
  saving.value = true
  try {
    const result = await updateStoreCountAPI({
      id: props.specID,
      storeCount: adjustCount,
      mallID: store.getters.mallId,
      groupId:store.getters.groupId
    }) as any

    if (result?.AlertMessage) {
      ElMessage.error(result.AlertMessage)
    } else if (result?.Code === 1 || (!result?.AlertMessage && !result?.Message)) {
      ElMessage.success('库存更新成功')
      showProxy.value = false
      emit('success')
    } else {
      ElMessage.error(result?.Message || '库存更新失败')
    }
  } catch (error) {
    console.error('库存更新失败:', error)
    ElMessage.error('库存更新失败')
  } finally {
    saving.value = false
  }
}
</script>
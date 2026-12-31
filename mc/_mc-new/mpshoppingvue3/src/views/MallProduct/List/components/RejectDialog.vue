<template>
  <el-dialog v-model="visible" title="商品驳回" width="500px" :close-on-click-modal="false" @close="handleClose">
    <el-form :model="formData" label-width="120px">
      <el-form-item label="选择驳回理由：">
        <el-select v-model="formData.ReasonSelect" placeholder="请选择" style="width: 100%">
          <el-option label="其他" value="0" />
          <el-option label="商品信息不完整" value="1" />
          <el-option label="商品图片不符合规范" value="2" />
          <el-option label="商品价格异常" value="3" />
          <el-option label="商品分类错误" value="4" />
          <el-option label="商品描述违规" value="5" />
        </el-select>
      </el-form-item>
      <el-form-item label="补充说明：">
        <el-input v-model="formData.ReasonText" type="textarea" :rows="4" maxlength="30" placeholder="补充说明（限30个字）" />
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button @click="handleClose">取消</el-button>
      <el-button v-if="!isBatch" type="primary" @click="handleConfirm" :loading="submitting">驳回</el-button>
      <el-button v-else type="primary" @click="handleBatchConfirm" :loading="submitting">批量驳回</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { rejectProductAPI, batchRejectAPI } from '../api'
import store from '@/store'

const visible = ref(false)
const submitting = ref(false)
const productId = ref(0)
const isBatch = ref(false)
const productIds = ref<number[]>([])
const formData = ref({
  ReasonSelect: '0',
  ReasonText: ''
})

const open = (id: number, batch: boolean, ids?: number[]) => {
  productId.value = id
  isBatch.value = batch
  productIds.value = ids || []
  visible.value = true
}

const handleConfirm = async () => {
  if (!formData.value.ReasonText && formData.value.ReasonSelect === '0') {
    ElMessage.warning('请输入驳回理由')
    return
  }
  await ElMessageBox.confirm('确定驳回该商品？', '提示', { type: 'warning' })
  submitting.value = true
  try {
    const reason = formData.value.ReasonSelect === '0' 
      ? formData.value.ReasonText 
      : formData.value.ReasonText 
        ? `${getReasonText(formData.value.ReasonSelect)}：${formData.value.ReasonText}` 
        : getReasonText(formData.value.ReasonSelect)
    const res: any = await rejectProductAPI({ ProductID: productId.value, RejectReson: reason, MallID: store.getters.mallId })
    if (res?.Code === 1) {
      ElMessage.success('驳回成功')
      emit('success')
      handleClose()
    } else {
      ElMessage.error(res?.Message || '驳回失败')
    }
  } catch (error) {
    ElMessage.error('驳回失败')
  } finally {
    submitting.value = false
  }
}

const handleBatchConfirm = async () => {
  if (!formData.value.ReasonText && formData.value.ReasonSelect === '0') {
    ElMessage.warning('请输入驳回理由')
    return
  }
  await ElMessageBox.confirm('确定批量驳回所选商品？', '提示', { type: 'warning' })
  submitting.value = true
  try {
    const reason = formData.value.ReasonSelect === '0' 
      ? formData.value.ReasonText 
      : formData.value.ReasonText 
        ? `${getReasonText(formData.value.ReasonSelect)}：${formData.value.ReasonText}` 
        : getReasonText(formData.value.ReasonSelect)
    const res: any = await batchRejectAPI({ ProductIDs: productIds.value, RejectReson: reason, MallID: store.getters.mallId, IsPass: false })
    if (res?.Code === 1) {
      ElMessage.success('批量驳回成功')
      emit('success')
      handleClose()
    } else {
      ElMessage.error(res?.Message || '批量驳回失败')
    }
  } catch (error) {
    ElMessage.error('批量驳回失败')
  } finally {
    submitting.value = false
  }
}

const getReasonText = (value: string) => {
  const map: Record<string, string> = {
    '0': '其他',
    '1': '商品信息不完整',
    '2': '商品图片不符合规范',
    '3': '商品价格异常',
    '4': '商品分类错误',
    '5': '商品描述违规'
  }
  return map[value] || '其他'
}

const handleClose = () => {
  visible.value = false
  formData.value = { ReasonSelect: '0', ReasonText: '' }
  productId.value = 0
  isBatch.value = false
  productIds.value = []
}

const emit = defineEmits(['success'])

defineExpose({ open })
</script>

<style scoped lang="scss">
</style>
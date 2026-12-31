<template>
  <el-dialog
    v-model="dialogVisible"
    title="服务标签适用范围"
    width="40%"
    :before-close="handleClose"
  >
    <el-form ref="formRef" :model="formData" label-width="150px">
      <el-form-item label="适用范围">
        <el-radio-group v-model="formData.labelScope">
          <el-radio :value="1">全场通用</el-radio>
          <el-radio :value="2">商场自营商户通用</el-radio>
          <el-radio :value="3">不通用</el-radio>
        </el-radio-group>
        <div style="margin-top: 10px; line-height: 1.8">
          <el-text type="info" style="font-size: 12px">
            全场通用：商场所有店铺均默认选中此标签
          </el-text>
          <br />
          <el-text type="info" style="font-size: 12px">
            商场自营商户通用：仅限商场自营商户默认选中此标签
          </el-text>
          <br />
          <el-text type="info" style="font-size: 12px">
            不通用：由商户自行决定是否选择此标签
          </el-text>
        </div>
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button type="primary" @click="handleSave">保存</el-button>
      <el-button @click="handleClose">取消</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, watch } from 'vue'
import { ElMessage } from 'element-plus'
import { updateLabelScopeAPI } from '../api'
import type { LabelScopeFormData } from '../etypes'

interface Props {
  visible: boolean
  formData: LabelScopeFormData
}

interface Emits {
  (e: 'update:visible', value: boolean): void
  (e: 'success'): void
}

const props = defineProps<Props>()
const emit = defineEmits<Emits>()

const dialogVisible = ref(false)
const formRef = ref()

// 监听 visible 变化
watch(
  () => props.visible,
  (val) => {
    dialogVisible.value = val
  }
)

// 监听 dialogVisible 变化
watch(dialogVisible, (val) => {
  emit('update:visible', val)
})

// 关闭弹窗
const handleClose = () => {
  dialogVisible.value = false
}

// 保存
const handleSave = async () => {
  try {
    const result = await updateLabelScopeAPI({
      Id: props.formData.id,
      MallID: props.formData.mallId,
      LabelScope: props.formData.labelScope
    }) as any
    if (result?.Code === 1) {
      ElMessage.success('操作成功')
      handleClose()
      emit('success')
    } else {
      ElMessage.error(result?.Message || '操作失败')
    }
  } catch (error) {
    ElMessage.error('操作失败')
    console.error(error)
  }
}
</script>

<style scoped lang="scss">
</style>
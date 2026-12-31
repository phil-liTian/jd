<template>
  <el-dialog v-model="visible" title="评论配置" width="600px" :close-on-click-modal="false" @close="handleClose">
    <el-form :model="form" label-width="120px">
      <el-form-item label="隐藏评论">
        <el-switch v-model="form.IsHideCommont" />
        <el-text type="info" style="margin-left: 10px">开启后将隐藏C端评价入口的展示</el-text>
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button type="primary" @click="handleSave">确定</el-button>
      <el-button @click="handleClose">取消</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, watch, computed } from 'vue'
import { ElMessage } from 'element-plus'
import { SetConfigAPI } from '../api'
import store from '@/store'

const props = defineProps<{
  modelValue: boolean
  isHideCommont: boolean
}>()

const emit = defineEmits<{
  (e: 'update:modelValue', value: boolean): void
  (e: 'saved'): void
}>()

const visible = computed({
  get: () => props.modelValue,
  set: (val) => emit('update:modelValue', val)
})

const form = ref({
  IsHideCommont: false
})

// 监听弹窗打开，初始化表单
watch(
  () => props.modelValue,
  (val) => {
    if (val) {
      form.value.IsHideCommont = props.isHideCommont
    }
  }
)

// 保存配置
const handleSave = async () => {
  try {
    const res: any = await SetConfigAPI(store.getters.mallId, form.value.IsHideCommont)
    if (res.Code === 1) {
      ElMessage.success('保存成功')
      emit('saved')
      handleClose()
    } else {
      ElMessage.error(res.Message || '保存失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '保存失败')
  }
}

// 关闭弹窗
const handleClose = () => {
  emit('update:modelValue', false)
}
</script>

<style scoped lang="scss">
</style>
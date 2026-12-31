<template>
  <el-dialog
    v-model="visibleProxy"
    title="添加备注信息"
    width="600px"
    :close-on-click-modal="false"
  >
    <el-form :model="form" label-width="120px">
      <el-form-item label="订单备注：" required>
        <el-input v-model="form.orderNote" type="textarea" :rows="3" maxlength="50" placeholder="请输入备注" style="width: 100%" show-word-limit />
      </el-form-item>
      <el-form-item>
        <span style="color: grey; float: right">限50个字</span>
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button type="primary" @click="handleSubmit">保存</el-button>
      <el-button @click="handleCancel">取消</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive } from 'vue'
import { ElMessage } from 'element-plus'
import * as api from '../../api'

interface Props {
  visible: boolean
  orderId: number
  mallId: number
}

interface Emits {
  (e: 'update:visible', value: boolean): void
}

const props = defineProps<Props>()
const emit = defineEmits<Emits>()
const visibleProxy = useVModel(props, 'visible', emit)

const form = reactive({
  orderId: props.orderId,
  mallId: props.mallId,
  orderNote: '',
})

const handleSubmit = async () => {
  if (!form.orderNote.trim()) {
    ElMessage.warning('请输入备注信息')
    return
  }

  try {
    const res: any = await api.OrderSaveOrderNoteAPI({
      OrderID: props.orderId,
      MallID: props.mallId,
      OrderNote: form.orderNote,
    })

    if (res.Code === 1) {
      ElMessage.success('保存成功')
      emit('update:visible', false)
    } else {
      ElMessage.error(res.Message || '保存失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '保存失败')
  }
}

const handleCancel = () => {
  emit('update:visible', false)
}
</script>
<style scoped></style>

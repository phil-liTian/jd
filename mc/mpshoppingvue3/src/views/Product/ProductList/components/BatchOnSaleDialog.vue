<template>
  <el-dialog
    v-model="dialogVisible"
    title="批量上下架"
    width="600px"
    :close-on-click-modal="false"
    @close="handleClose"
  >
    <el-form ref="formRef" :model="form" label-width="120px">
      <el-form-item label="已选商品：">
        <span>{{ productIds.length }} 个</span>
      </el-form-item>
      
      <el-form-item label="操作类型：">
        <el-radio-group v-model="form.OnSaleStatus">
          <el-radio :label="1">上架</el-radio>
          <el-radio :label="0">下架</el-radio>
        </el-radio-group>
      </el-form-item>
      
      <el-form-item label="备注说明：">
        <el-input
          v-model="form.Remark"
          type="textarea"
          :rows="3"
          placeholder="请输入备注说明"
        />
      </el-form-item>
    </el-form>

    <template #footer>
      <el-button @click="handleClose">取消</el-button>
      <el-button type="primary" @click="handleSubmit" :loading="loading">确定</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive, computed } from 'vue'
import { ElMessage, FormInstance } from 'element-plus'
import store from '@/store'
import * as API from '../api'

interface Props {
  show: boolean
  productIds: number[]
}

interface Emits {
  (e: 'update:show', value: boolean): void
  (e: 'success'): void
}

const props = defineProps<Props>()
const emit = defineEmits<Emits>()

const dialogVisible = computed({
  get: () => props.show,
  set: (value) => emit('update:show', value),
})

const formRef = ref<FormInstance>()
const loading = ref(false)

const form = reactive({
  OnSaleStatus: 1,
  Remark: '',
})

const shopId = computed(() => store.getters.shopId)
const groupId = computed(() => store.getters.groupId)

// 关闭弹窗
const handleClose = () => {
  dialogVisible.value = false
  form.OnSaleStatus = 1
  form.Remark = ''
}

// 提交
const handleSubmit = async () => {
  if (props.productIds.length === 0) {
    ElMessage.warning('请先选择商品')
    return
  }
  
  loading.value = true
  try {
    const res: any = await API.batchChangeOnSaleStatusAPI({
      ProductIDs: props.productIds,
      OnSaleStatus: form.OnSaleStatus,
      Remark: form.Remark,
      ShopID: shopId.value,
      GroupId: groupId.value,
    })
    
    if (res.Code === 1) {
      ElMessage.success('操作成功')
      emit('success')
      handleClose()
    } else {
      ElMessage.error(res.Message || '操作失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '操作失败')
  } finally {
    loading.value = false
  }
}
</script>
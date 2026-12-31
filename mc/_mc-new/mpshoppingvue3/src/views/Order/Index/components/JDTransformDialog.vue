<template>
  <el-dialog
    v-model="visibleProxy"
    title="京东速配转成普通物流订单"
    width="600px"
    :close-on-click-modal="false"
  >
    <el-form :model="form" label-width="120px">
      <el-table :data="form.expressList" border style="width: 100%">
        <el-table-column label="物流公司" width="200">
          <template #default="{ row }">
            <el-select v-model="row.expressCompanyId" placeholder="请选择" style="width: 100%">
              <el-option label="请选择" :value="0" />
              <el-option v-for="company in expressCompanies" :key="company.ID" :label="company.CompanyName" :value="company.ID" />
            </el-select>
          </template>
        </el-table-column>
        <el-table-column label="快递单号" width="250">
          <template #default="{ row }">
            <el-input v-model="row.expressNumber" placeholder="请输入快运单号" />
          </template>
        </el-table-column>
      </el-table>
    </el-form>
    <template #footer>
      <el-button type="primary" @click="handleSubmit">确定</el-button>
      <el-button @click="handleCancel">关闭</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive, watch } from 'vue'
import { ElMessage } from 'element-plus'
import * as api from '../../api'

interface Props {
  visible: boolean
  orderId: number
  mallId: number
  shopId: number
}

interface Emits {
  (e: 'update:visible', value: boolean): void
  (e: 'refresh'): void
}

const props = defineProps<Props>()
const emit = defineEmits<Emits>()
const visibleProxy = useVModel(props, 'visible', emit)

const expressCompanies = ref<any[]>([])

const form = reactive({
  orderId: props.orderId,
  mallId: props.mallId,
  shopId: props.shopId,
  expressList: Array(1).fill({
    expressCompanyId: 0,
    expressNumber: '',
  }),
})

const getExpressCompanies = async () => {
  try {
    const res: any = await api.OrderGetExpressCompanysAPI()

    if (res.Code === 1) {
      expressCompanies.value = res.Data || []
    } else {
      ElMessage.error(res.Message || '获取物流公司失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '获取物流公司失败')
  }
}

const handleSubmit = async () => {
  const valid = form.expressList.every((item) => {
    return item.expressCompanyId && item.expressNumber
  })

  if (!valid) {
    ElMessage.warning('请完善物流信息')
    return
  }

  try {
    const res: any = await api.OrderJDTransformAPI({
      OrderID: props.orderId,
      MallID: props.mallId,
      ShopID: props.shopId,
      ExpressList: form.expressList,
    })

    if (res.Code === 1) {
      ElMessage.success('转换成功')
      emit('update:visible', false)
      emit('refresh')
    } else {
      ElMessage.error(res.Message || '转换失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '转换失败')
  }
}

const handleCancel = () => {
  emit('update:visible', false)
}

watch(
  () => props.visible,
  (val) => {
    if (val) {
      getExpressCompanies()
    }
  }
)
</script>

<style scoped lang="scss">
:deep(.el-dialog__body) {
  max-height: 70vh;
  overflow-y: auto;
}
</style>

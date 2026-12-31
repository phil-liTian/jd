<template>
  <el-dialog v-model="visibleProxy" title="京东速配" width="600px" :close-on-click-modal="false">
    <el-form :model="form" label-width="120px">
      <el-form-item label="包裹数量：" required>
        <el-input-number v-model="form.waybillCount" :min="0" :max="999" placeholder="请输入包裹数量" style="width: 100%" />
        <span>个</span>
      </el-form-item>
      <el-form-item label="预约提货时间：" required>
        <el-date-picker
          v-model="form.pickUpStartTime"
          type="datetime"
          placeholder="预约提货时间开始"
          format="YYYY-MM-DD HH:mm:ss"
          value-format="YYYY-MM-DD HH:mm:ss"
          style="width: 100%"
        />
      </el-form-item>
      <el-form-item label="商品类型：" required>
        <el-select v-model="form.goodsType" placeholder="请选择" style="width: 100%">
          <el-option label="食品小吃" :value="1" />
          <el-option label="饮料" :value="2" />
          <el-option label="鲜花" :value="3" />
          <el-option label="文印票务" :value="8" />
          <el-option label="便利店" :value="9" />
          <el-option label="同城电商" :value="19" />
          <el-option label="医药" :value="20" />
          <el-option label="蛋糕" :value="21" />
          <el-option label="酒品" :value="24" />
          <el-option label="小商品市场" :value="25" />
          <el-option label="服装" :value="26" />
          <el-option label="汽修零配" :value="27" />
          <el-option label="数码" :value="28" />
          <el-option label="小龙虾" :value="29" />
          <el-option label="其他" :value="5" />
        </el-select>
      </el-form-item>
      <el-form-item label="用户期望送达时间：">
        <span>{{ sbdTimeDesc }}</span>
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button type="primary" @click="handleSubmit">确定</el-button>
      <el-button @click="handleCancel">关闭</el-button>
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
  (e: 'refresh'): void
}

const props = defineProps<Props>()
const emit = defineEmits<Emits>()
const visibleProxy = useVModel(props, 'visible', emit)

const sbdTimeDesc = ref('无')

const form = reactive({
  orderId: props.orderId,
  mallId: props.mallId,
  waybillCount: 0,
  pickUpStartTime: '',
  goodsType: 1,
})

const handleSubmit = async () => {
  try {
    const res: any = await api.OrderJDSendAPI({
      OrderID: props.orderId,
      MallID: props.mallId,
      WaybillCount: form.waybillCount,
      PickUpStartTime: form.pickUpStartTime,
      GoodsType: form.goodsType,
    })

    if (res.Code === 1) {
      ElMessage.success('发送成功')
      emit('update:visible', false)
      emit('refresh')
    } else {
      ElMessage.error(res.Message || '发送失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '发送失败')
  }
}

const handleCancel = () => {
  emit('update:visible', false)
}
</script>

<style scoped lang="scss">
:deep(.el-dialog__body) {
  max-height: 70vh;
  overflow-y: auto;
}
</style>

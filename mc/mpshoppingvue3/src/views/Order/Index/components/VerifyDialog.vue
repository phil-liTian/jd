<template>
  <el-dialog v-model="visibleProxy" title="验证" width="400px" :close-on-click-modal="false">
    <div class="verify-dialog">
      <p>
        提货券：<span class="coupon-text">{{ couponText }}</span>
      </p>
      <p>确认要验证吗？</p>
    </div>
    <template #footer>
      <el-button @click="handleCancel">关闭</el-button>
      <el-button type="primary" @click="handleVerify">验证</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { ElMessage } from 'element-plus'
import * as api from '../../api'

interface Props {
  visible: boolean
  orderId: number
  couponText: string
}

interface Emits {
  (e: 'update:visible', value: boolean): void
  (e: 'verify'): void
}

const props = defineProps<Props>()
const emit = defineEmits<Emits>()
const visibleProxy = useVModel(props, 'visible', emit)

const handleVerify = async () => {
  try {
    const res: any = await api.OrderVerifyCouponAPI({
      OrderID: props.orderId,
    })

    if (res.Code === 1) {
      ElMessage.success('验证成功')
      emit('verify')
    } else {
      ElMessage.error(res.Message || '验证失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '验证失败')
  }
}

const handleCancel = () => {
  emit('update:visible', false)
}
</script>

<style scoped lang="scss">
.verify-dialog {
  text-align: center;
  padding: 20px;
}

.coupon-text {
  color: red;
  font-weight: bold;
}

p {
  margin-bottom: 15px;
  font-size: 16px;
}
</style>

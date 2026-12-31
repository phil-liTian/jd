<template>
  <el-dialog v-model="visibleProxy" title="券明细" width="1200px" :close-on-click-modal="false">
    <div class="coupon-detail-dialog">
      <el-table :data="couponList" border style="width: 100%">
        <el-table-column prop="productName" label="商品名称" width="150" align="center" />
        <el-table-column prop="specName" label="规格名称" width="120" align="center" />
        <el-table-column v-if="!isTiktokOrder" prop="templateName" label="券模板名称" width="220" align="center" />
        <el-table-column v-if="!isTiktokOrder" prop="templateNo" label="券模板编号" width="220" align="center" />
        <el-table-column prop="couponCode" label="券码" width="180" align="center" />
        <el-table-column prop="statusName" label="状态" width="120" align="center">
          <template #default="{ row }">
            <el-tag :type="coDetailStatusType(row.status)">
              {{ row.statusName }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column v-if="!isTiktokOrder" label="发放失败原因" width="200" align="center">
          <template #default="{ row }">
            {{ row.status === 2 ? row.failReason : '' }}
          </template>
        </el-table-column>
      </el-table>
    </div>
    <template #footer>
      <el-button @click="handleCancel">关闭</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, computed, watch } from 'vue'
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

const couponList = ref<any[]>([])
const orderType = ref<number>(0)

const isTiktokOrder = computed(() => orderType.value === 4)

const coDetailStatusType = (status: number): 'success' | 'warning' | 'danger' | 'info' | '' => {
  const map: Record<number, 'success' | 'warning' | 'danger' | 'info' | ''> = {
    0: 'info',
    1: 'success',
    2: 'danger',
    3: 'warning',
    4: 'warning',
    5: '',
    6: 'info',
  }
  return map[status] ?? 'info'
}

const normalizeCouponItem = (item: any) => ({
  productName: item.ProductName ?? item.productName ?? '',
  specName: item.SpecName ?? item.specName ?? '',
  templateName: item.CVRName ?? item.templateName ?? '',
  templateNo: item.CVRNo ?? item.templateNo ?? '',
  couponCode: item.VCode ?? item.couponCode ?? '',
  status: item.CODetailStatus ?? item.status ?? 0,
  statusName: item.CODetailStatusName ?? item.statusName ?? '',
  failReason: item.SendFailMsg ?? item.failReason ?? '',
})

const getCouponDetailList = async () => {
  try {
    const res: any = await api.OrderGetCouponDetailListAPI({
      orderID: props.orderId,
      OrderID: props.orderId,
      mallId: props.mallId,
    })

    const code = res?.Code ?? (res?.success ? 1 : 0)
    if (code === 1) {
      const data = res?.Data || res?.model || {}
      orderType.value = Number(data?.OrderType ?? 0)
      const list = data?.CouponOrderDetails ?? data?.list1 ?? []
      couponList.value = Array.isArray(list) ? list.map(normalizeCouponItem) : []
    } else {
      ElMessage.error(res?.Message || '获取券明细失败')
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '获取券明细失败')
  }
}

const handleCancel = () => {
  emit('update:visible', false)
}

watch(
  () => visibleProxy.value,
  (val) => {
    if (val) {
      couponList.value = []
      orderType.value = 0
      getCouponDetailList()
    }
  }
)
</script>

<style lang="scss" scoped>
:deep(.el-dialog__body) {
  max-height: 70vh;
  overflow-y: auto;
}
</style>

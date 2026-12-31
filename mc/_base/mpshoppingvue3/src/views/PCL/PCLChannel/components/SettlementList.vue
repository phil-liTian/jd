<template>
  <el-dialog
    v-model="showProxy"
    title="项目资金池余额列表"
    width="800px"
    :close-on-click-modal="false"
    @close="handleClose"
  >
    <el-table
      v-loading="loading"
      :data="balanceList"
      border
      stripe
      style="width: 100%"
    >
      <el-table-column prop="MallID" label="项目ID" width="100" align="center" />
      <el-table-column prop="MallName" label="项目名称" min-width="200" align="center" show-overflow-tooltip />
      <el-table-column prop="Balance" label="资金池余额" width="150" align="center">
        <template #default="{ row }">
          {{ formatMoney(row.Balance) }}
        </template>
      </el-table-column>
    </el-table>

    <template #footer>
      <el-button @click="handleClose">关闭</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, computed, watch } from 'vue'
import { ElMessage } from 'element-plus'
import { getSettlementBalanceList } from '../api'
import { type SettlementBalanceModel } from '../etypes'

interface Props {
  show: boolean
  channelId: number
}

interface Emits {
  (e: 'update:show', value: boolean): void
}

const props = defineProps<Props>()
const emit = defineEmits<Emits>()

const showProxy = computed({
  get: () => props.show,
  set: (val) => emit('update:show', val)
})

const loading = ref(false)
const balanceList = ref<SettlementBalanceModel[]>([])

// 格式化金额
const formatMoney = (amount: number) => {
  if (amount === null || amount === undefined) return '0.00'
  return amount.toFixed(2)
}

// 加载资金池余额列表
const loadBalanceList = async () => {
  loading.value = true
  try {
    const res = await getSettlementBalanceList({ ChannelID: props.channelId })
    if (res.Code === 1) {
      balanceList.value = res.Data || []
    } else {
      ElMessage.error(res.Message || '获取资金池余额失败')
    }
  } catch (error) {
    ElMessage.error('获取资金池余额失败')
  } finally {
    loading.value = false
  }
}

// 关闭弹窗
const handleClose = () => {
  showProxy.value = false
  balanceList.value = []
}

watch(
  () => props.show,
  (val) => {
    if (val) {
      loadBalanceList()
    }
  }
)
</script>
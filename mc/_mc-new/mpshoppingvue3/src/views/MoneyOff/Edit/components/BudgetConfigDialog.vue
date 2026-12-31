<template>
  <el-dialog
    v-model="showProxy"
    title="配置单商户预算上限"
    width="700px"
    :close-on-click-modal="false"
  >
    <!-- 顶部预算信息栏 -->
    <div class="budget-header">
      当前总预算上限：<span class="budget-num">{{ localGroupTotal.toFixed(2) }}</span>元，
      剩余可用预算：<span class="budget-num">{{ localGroupRemain.toFixed(2) }}</span>元，
      可支配预算：<span class="budget-num">{{ optRemainBudget.toFixed(2) }}</span>元
    </div>

    <!-- 商户预算列表 -->
    <div class="shop-budget-list">
      <div v-for="row in localBudgetList" :key="row.ShopID" class="shop-budget-item">
        <div class="shop-budget-row">
          <label class="shop-name">{{ row.ShopName }}：</label>
          <el-input-number
            v-model="row._newBudget"
            :precision="2"
            :min="0"
            :max="getRowMax(row)"
            :value-on-clear="null"
            :disabled="disabled"
            class="budget-input"
            controls-position="right"
            @change="(val: number | null) => handleBudgetChange(row, val)"
          />
          <span class="unit">元</span>
        </div>
        <div class="remain-tip" :class="{ 'has-budget': row._newBudget !== null && row._newBudget > 0 }">
          {{ (row._newBudget !== null && row._newBudget > 0)
            ? `剩余可用预算：${calcRemain(row).toFixed(2)}元`
            : '当前未配置预算，按活动总预算计算' }}
        </div>
      </div>
    </div>

    <template #footer>
      <el-button v-if="!disabled" type="primary" @click="handleConfirm">保存</el-button>
      <el-button @click="showProxy = false">取消</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, computed, watch } from 'vue'
import { ElMessage } from 'element-plus'
import { useVModel } from '@vueuse/core'

interface Props {
  show: boolean
  disabled?: boolean
  totalBudget: number        // 活动总预算（所有组共享）
  groupTotalBudget: number   // 该组当前已配置的商户预算之和
  groupRemainBudget: number  // 该组商户剩余预算之和
  allGroupAllocated: number  // 所有组已配置的 TotalBudget 总和（用于计算可支配预算）
  shopIds: number[]
  budgetList: any[]
}

interface Emits {
  (e: 'update:show', value: boolean): void
  (e: 'confirm', budgetList: any[]): void
}

const props = withDefaults(defineProps<Props>(), {
  disabled: false,
  groupTotalBudget: null,
  groupRemainBudget: null,
  allGroupAllocated: null,
  shopIds: () => [],
  budgetList: () => []
})
const emit = defineEmits<Emits>()

const showProxy = useVModel(props, 'show', emit)

// localBudgetList 每行结构：
//   _origBudget  - 弹窗打开时的原始 TotalBudget（固定不变，用于计算 RemainBudget 增量）
//   _origRemain  - 弹窗打开时的原始 RemainBudget（固定不变）
//   _newBudget   - 用户当前输入的新预算值（绑定到 v-model）
const localBudgetList = ref<any[]>([])

// 弹窗打开时初始化
watch(() => props.show, (val) => {
  if (!val) return
  localBudgetList.value = props.budgetList.map((item) => {
    const orig = Number(item.TotalBudget) || null
    const origRemain = Number(item.RemainBudget) || null
    return {
      ...item,
      _origBudget: orig,
      _origRemain: origRemain,
      _newBudget: orig,
    }
  })
})

// 该组弹框内当前输入的 TotalBudget 之和（对应 totalBudgetModel）
const localGroupTotal = computed(() =>
  localBudgetList.value.reduce((sum, r) => sum + (r._newBudget !== null ? Number(r._newBudget) || 0 : 0), 0)
)

// 该组弹框内当前的 RemainBudget 之和（对应 reaminBudgetModel）
const localGroupRemain = computed(() =>
  localBudgetList.value.reduce((sum, r) => sum + calcRemain(r), 0)
)

// 可支配预算 = 活动总预算 - (所有组已分配总和 - 该组原始分配 + 该组当前输入之和)
// = 活动总预算 - allGroupAllocated + groupTotalBudget - localGroupTotal
// 对应原始 getOptRemainBudget：TotalBudget - 所有 _shopBudgetList 中所有商户 TotalBudget 之和
const optRemainBudget = computed(() => {
  const otherGroupsAllocated = props.allGroupAllocated - props.groupTotalBudget
  return Math.max(0, Number(props.totalBudget) - otherGroupsAllocated - localGroupTotal.value)
})

// 每行最大可输入值 = 总预算 - 其他组已分配 - 本组其他商户当前输入之和
const getRowMax = (row: any) => {
  const otherGroupsAllocated = props.allGroupAllocated - props.groupTotalBudget
  const otherRowsInGroup = localBudgetList.value
    .filter((r) => r.ShopID !== row.ShopID)
    .reduce((sum, r) => sum + (Number(r._newBudget) || 0), 0)
  return Math.max(0, Number(props.totalBudget) - otherGroupsAllocated - otherRowsInGroup)
}

// 计算该行的剩余预算（展示用）
// 对应原始：RemainBudget = oldRemain + (newBudget - origBudget)
// 新商户（origBudget=0）：RemainBudget = newBudget（全部可用）
const calcRemain = (row: any): number => {
  const newBudget = Number(row._newBudget) || 0
  if (!row._origBudget) {
    // 新商户：剩余 = 新配置额度（全部可用）
    return newBudget
  }
  // 已有历史：剩余 = 原始剩余 + (新值 - 原始值)
  const incr = newBudget - Number(row._origBudget)
  return Math.max(0, Number(row._origRemain) + incr)
}

// 单个商户预算变化处理
const handleBudgetChange = (row: any, val: number | null) => {
  const newVal = val !== null && val !== undefined ? Number(val) : null

  // 当输入为 null（清空）或者超出可配置上限时，清空该行（与老版本行为一致：超出则清空）
  if (newVal === null) {
    row._newBudget = null
    return
  }

  // 减少预算时：新值不能低于已使用量（已用 = 原始总额 - 原始剩余）
  if (row._origBudget > 0 && newVal < row._origBudget) {
    const used = Number(row._origBudget) - Number(row._origRemain)
    if (newVal < used - 0.001) {
      ElMessage.warning('修改预算不能低于已使用量（已用：' + used.toFixed(2) + '元）')
      row._newBudget = row._origBudget
      return
    }
  }
}

// 保存
const handleConfirm = () => {
  // 兜底校验：该组商户预算之和不能超过可支配预算上限
  if (optRemainBudget.value < -0.001) {
    ElMessage.warning(`商户预算合计超过可支配预算，请重新配置`)
    return
  }
  emit('confirm', localBudgetList.value.map((row) => ({
    ID: row.ID || 0,
    ShopID: row.ShopID,
    ShopName: row.ShopName,
    TotalBudget: row._newBudget !== null ? (Number(row._newBudget) || 0) : 0,
    RemainBudget: row._newBudget !== null ? calcRemain(row) : 0,
  })))
  showProxy.value = false
}

 
</script>

<style scoped lang="scss">
.budget-header {
  padding: 12px 16px;
  background-color: #e8f4ff;
  border-radius: 4px;
  margin-bottom: 20px;
  color: #21a1ff;
  font-size: 14px;
  line-height: 1.6;

  .budget-num {
    font-weight: 600;
  }
}

.shop-budget-list {
  max-height: 450px;
  overflow-y: auto;
}

.shop-budget-item {
  margin-bottom: 20px;

  .shop-budget-row {
    display: flex;
    align-items: center;
    gap: 8px;

    .shop-name {
      width: 180px;
      text-align: right;
      font-size: 14px;
      color: #606266;
      flex-shrink: 0;
    }

    .budget-input {
      width: 200px;
    }

    .unit {
      font-size: 14px;
      color: #606266;
    }
  }

  .remain-tip {
    margin-top: 6px;
    margin-left: 190px;
    font-size: 12px;
    color: #909399;

    &.has-budget {
      color: #21a1ff;
    }
  }
}
</style>

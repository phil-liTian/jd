<template>
  <div class="trigger-config">
    <div class="panel-header">
      <h3>触发方式配置</h3>
      <el-tabs v-model="activeTab" class="header-tabs" stretch>
        <el-tab-pane label="时机触发" name="1" />
        <el-tab-pane label="定时触发" name="2" />
      </el-tabs>
    </div>

    <div class="tab-content" v-if="activeTab === '1'">
      <div class="card">
        <div class="card-header">
          <div class="icon-wrap">
            <el-icon><Lightning /></el-icon>
          </div>
          <div class="card-meta">
            <div class="card-title">选择触发时机</div>
            <div class="card-desc">当用户完成指定行为时触发发放规则。</div>
          </div>
        </div>
        <el-form ref="ruleFormRef" :model="ruleForm" :rules="activeRules" class="trigger-form">
          <el-form-item prop="triggerCode">
            <el-select v-model="ruleForm.triggerCode" placeholder="请选择触发时机" clearable :loading="loading" @change="changeTrigger" @focus="onSelectFocus">
              <template #label="{ value }">
                <span>{{ getTriggerNameById(value) }}</span>
              </template>
              <el-option v-for="item in triggerOptions" :key="item.value" :label="item.label" :value="item.value">
                <div class="busibar">
                  <span>{{ item.label }}</span>
                  <span class="rightcon">{{ item.code }}</span>
                </div>
              </el-option>
            </el-select>
          </el-form-item>
        </el-form>
      </div>
    </div>

    <div class="tab-content" v-else>
      <div class="card">
        <div class="card-header">
          <div class="icon-wrap">
            <el-icon><Timer /></el-icon>
          </div>
          <div class="card-meta">
            <div class="card-title">周期性触发</div>
            <div class="card-desc">选择周期并设置触发时间。</div>
          </div>
        </div>
        <el-form ref="ruleFormRef" :model="ruleForm" :rules="activeRules" class="trigger-form schedule-form">
          <el-row :gutter="12">
            <el-col :span="8">
              <el-form-item prop="grantBusinessUnit">
                <el-select v-model="ruleForm.grantBusinessUnit" placeholder="请选择周期">
                  <el-option v-for="item in cycleOptions" :key="item.value" :label="item.label" :value="item.value" />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="10">
              <el-form-item prop="grantBusinessTime">
                <el-date-picker
                  v-if="ruleForm.grantBusinessUnit === 'year'"
                  v-model="ruleForm.grantBusinessTime"
                  type="datetime"
                  placeholder="请选择年月日时分秒"
                  format="YYYY-MM-DD HH:mm:ss"
                  value-format="YYYY-MM-DD HH:mm:ss"
                  style="width: 100%"
                />
                <el-date-picker
                  v-else-if="ruleForm.grantBusinessUnit === 'month'"
                  v-model="ruleForm.grantBusinessTime"
                  type="datetime"
                  placeholder="请选择月日时分秒"
                  format="MM-DD HH:mm:ss"
                  value-format="MM-DD HH:mm:ss"
                  style="width: 100%"
                />
                <el-time-picker v-else v-model="ruleForm.grantBusinessTime" placeholder="请选择时分秒" format="HH:mm:ss" value-format="HH:mm:ss" style="width: 100%" />
              </el-form-item>
            </el-col>
          </el-row>
        </el-form>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted, computed, watch, nextTick } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import type { FormInstance, FormRules } from 'element-plus'
import { Lightning, Timer } from '@element-plus/icons-vue'
import { TriggerInfoByAccount } from '@/api/operation/equity'
import { getLocalesKey } from '@/i18n'

interface TimeOption {
  value: string | number
  label: string
}

const props = defineProps<{
  propInfo?: {
    grantBusinessType?: number | string
    grantBusinessTriggerId?: number | string
    grantBusinessUnit?: string
    grantBusinessTime?: string
  }
  progId: string
  benefitId: string
  bocId?: string
}>()

const emit = defineEmits('change-trigger')

const ruleFormRef = ref<FormInstance>()
const activeTab = ref<'1' | '2'>('1')
const timeOptions = ref<TimeOption[]>([])
const loading = ref(false)
const isInitialized = ref(false) // 标记是否已初始化
const isUserChangingTrigger = ref(false) // 标记用户是否正在切换触发时机
const isOptionsLoaded = ref(false) // 标记时机选项是否已加载
const pendingTriggerCode = ref<any>(null) // 等待设置的 triggerCode
const previousTriggerCodeBeforeChange = ref<any>(null) // 在用户选择前保存的值

const ruleForm = reactive({
  triggerCode: '' as string | number,
  grantBusinessUnit: 'day',
  grantBusinessTime: '10:00:00' as string | number | Date | undefined
})

interface TriggerOption {
  value: string | number
  label: string
  code: string
}
const triggerOptions = ref<TriggerOption[]>([])

const cycleOptions = [
  { label: '每年', value: 'year' },
  { label: '每月', value: 'month' },
  { label: '每日', value: 'day' }
]

const rulesTime: FormRules = {
  triggerCode: [{ required: true, message: '请选择触发时机', trigger: 'change' }]
}

const rulesSchedule: FormRules = {
  grantBusinessUnit: [{ required: true, message: '请选择周期', trigger: 'change' }],
  grantBusinessTime: [{ required: true, message: '请选择时分秒', trigger: 'change' }]
}

const activeRules = computed(() => (activeTab.value === '1' ? rulesTime : rulesSchedule))

// 计算当前选中的触发时机文本 - 确保始终显示名称而不是数字ID
const currentTriggerText = computed(() => {
  if (!ruleForm.triggerCode || triggerOptions.value.length === 0) {
    return ''
  }
  const found = triggerOptions.value.find((item) => item.value === ruleForm.triggerCode)
  return found ? found.label : ''
})

// 根据ID获取触发时机名称
const getTriggerNameById = (id: string | number) => {
  if (!id || triggerOptions.value.length === 0) {
    return ''
  }
  const found = triggerOptions.value.find((item) => item.value === id)
  return found ? found.label : String(id)
}

// 监听propInfo变化，及时更新表单数据
watch(
  () => props.propInfo,
  (newPropInfo) => {
    if (newPropInfo) {
      // 只在首次初始化时设置tab和表单数据
      if (!isInitialized.value) {
        activeTab.value = newPropInfo.grantBusinessType ? (String(newPropInfo.grantBusinessType) as '1' | '2') : '1'
        ruleForm.grantBusinessUnit = newPropInfo.grantBusinessUnit || 'day'
        ruleForm.grantBusinessTime = newPropInfo.grantBusinessTime || '10:00:00'

        // 在初始化时设置 triggerCode
        if (newPropInfo.grantBusinessTriggerId) {
          const triggerCode = newPropInfo.grantBusinessTriggerId
          // 不立即设置，等待选项加载完成后再设置
          // 这里保存到临时变量
          pendingTriggerCode.value = triggerCode
        }

        isInitialized.value = true
      }
    }
  },
  { deep: true, immediate: true }
)

// 监听周期变化，重置时间值格式
watch(
  () => ruleForm.grantBusinessUnit,
  (newUnit, oldUnit) => {
    if (newUnit === 'year' && oldUnit !== 'year') {
      // 切换到年：显示年月日时分秒
      const now = new Date()
      const year = now.getFullYear()
      const month = String(now.getMonth() + 1).padStart(2, '0')
      const day = String(now.getDate()).padStart(2, '0')
      const hours = String(now.getHours()).padStart(2, '0')
      const minutes = String(now.getMinutes()).padStart(2, '0')
      const seconds = String(now.getSeconds()).padStart(2, '0')
      ruleForm.grantBusinessTime = `${year}-${month}-${day} ${hours}:${minutes}:${seconds}`
    } else if (newUnit === 'month' && oldUnit !== 'month') {
      // 切换到月：显示月日时分秒
      const now = new Date()
      const month = String(now.getMonth() + 1).padStart(2, '0')
      const day = String(now.getDate()).padStart(2, '0')
      const hours = String(now.getHours()).padStart(2, '0')
      const minutes = String(now.getMinutes()).padStart(2, '0')
      const seconds = String(now.getSeconds()).padStart(2, '0')
      ruleForm.grantBusinessTime = `${month}-${day} ${hours}:${minutes}:${seconds}`
    } else if (newUnit === 'day' && oldUnit !== 'day') {
      // 切换到日：显示日时分秒
      const now = new Date()
      const day = String(now.getDate()).padStart(2, '0')
      const hours = String(now.getHours()).padStart(2, '0')
      const minutes = String(now.getMinutes()).padStart(2, '0')
      const seconds = String(now.getSeconds()).padStart(2, '0')
      ruleForm.grantBusinessTime = `${day} ${hours}:${minutes}:${seconds}`
    } else if (newUnit === 'month' && oldUnit === 'year') {
      // 从年切换到月：从年月日时分秒切换到月日时分秒
      if (ruleForm.grantBusinessTime && ruleForm.grantBusinessTime.toString().includes(' ')) {
        const dateTime = ruleForm.grantBusinessTime.toString().split(' ')[1] // 获取时分秒部分
        const now = new Date()
        const month = String(now.getMonth() + 1).padStart(2, '0')
        const day = String(now.getDate()).padStart(2, '0')
        ruleForm.grantBusinessTime = `${month}-${day} ${dateTime}`
      }
    } else if (newUnit === 'day' && (oldUnit === 'year' || oldUnit === 'month')) {
      // 从年或月切换到日：只保留日时分秒
      if (ruleForm.grantBusinessTime && ruleForm.grantBusinessTime.toString().includes(' ')) {
        const parts = ruleForm.grantBusinessTime.toString().split(' ')
        const timePart = parts[parts.length - 1] // 获取时分秒部分
        const now = new Date()
        const day = String(now.getDate()).padStart(2, '0')
        ruleForm.grantBusinessTime = `${day} ${timePart}`
      }
    } else if (oldUnit === 'year' || oldUnit === 'month' || oldUnit === 'day') {
      // 从日期时间选择器切换到时间选择器：只保留时分秒
      if (ruleForm.grantBusinessTime && ruleForm.grantBusinessTime.toString().includes(' ')) {
        const parts = ruleForm.grantBusinessTime.toString().split(' ')
        ruleForm.grantBusinessTime = parts[parts.length - 1] // 获取时分秒部分
      } else {
        ruleForm.grantBusinessTime = '10:00:00'
      }
    }
  }
)

const exportParam = () => {
  if (activeTab.value === '1') {
    if (!ruleForm.triggerCode) {
      ElMessage.error('请选择触发时机')
      return
    }
    const result = {
      grantBusinessType: 1,
      grantBusinessTriggerId: Number(ruleForm.triggerCode)
    }
    return result
  }
  if (!ruleForm.grantBusinessUnit) {
    ElMessage.error('请选择周期')
    return
  }
  if (!ruleForm.grantBusinessTime) {
    ElMessage.error('请选择时分秒')
    return
  }
  return {
    grantBusinessType: 2,
    grantBusinessUnit: ruleForm.grantBusinessUnit,
    grantBusinessTime: ruleForm.grantBusinessTime
  }
}

// 添加获取时机数据的方法
const loadTimeOptions = async () => {
  loading.value = true
  try {
    const param = {
      progId: props.progId,
      accountId: props.benefitId,
      accountType: 3,
      bizRuleCode: 'bizrule.offl_cly.loyalty.benefit_grant'
    }
    const response = await TriggerInfoByAccount(param)
    if (response && response.data) {
      triggerOptions.value = response.data.map((item: any) => ({
        value: item.id,
        label: item.triggerName[getLocalesKey()],
        code: item.triggerCode
      }))

      // 标记选项已加载
      isOptionsLoaded.value = true

      // 选项加载完成后，如果有等待的triggerCode值，进行设置
      if (pendingTriggerCode.value) {
        ruleForm.triggerCode = pendingTriggerCode.value
      } else if (props.propInfo?.grantBusinessTriggerId) {
        const triggerCode = props.propInfo.grantBusinessTriggerId
        // 直接设置值，保持数据类型一致
        ruleForm.triggerCode = triggerCode
      }

      // 发送 change-trigger 事件（只在初始化时发送，避免覆盖用户选择）
      if (!triggerOptions.value.length) {
        ElMessage.error('当前忠诚度计划暂未配置可用的触发时机，请先在忠诚度计划的时机配置中添加后再试')
      } else if (!ruleForm.triggerCode) {
        // 只有当 ruleForm.triggerCode 没有值时，才设置第一个选项并发送事件
        ruleForm.triggerCode = triggerOptions.value[0].value
        emit('change-trigger', { id: triggerOptions.value[0].value })
      } else {
        // 如果已经有值，直接发送事件
        emit('change-trigger', { id: ruleForm.triggerCode })
      }
    } else {
      triggerOptions.value = []
    }
  } catch (error) {
    console.error('获取时机选项失败:', error)
    triggerOptions.value = []
  } finally {
    loading.value = false
  }
}

const onSelectFocus = () => {
  // 当用户打开下拉框时，保存当前的值
  previousTriggerCodeBeforeChange.value = ruleForm.triggerCode
}

const changeTrigger = (item) => {
  isUserChangingTrigger.value = true // 标记用户正在切换
  ElMessageBox.confirm('时机切换后，下方配置内容需要清空重新配置，确认后继续。', '确认')
    .then(() => {
      // 确认后，确保使用用户选择的值（v-model 已经更新）
      emit('change-trigger', { id: item, clear: true })
    })
    .catch(() => {
      // 取消时恢复原来的值
      ruleForm.triggerCode = previousTriggerCodeBeforeChange.value
    })
    .finally(() => {
      // 无论确认还是取消，都重置标记
      setTimeout(() => {
        isUserChangingTrigger.value = false
      }, 100)
    })
}

onMounted(() => {
  loadTimeOptions()
})

defineExpose({
  exportParam
})
</script>
<style scoped lang="scss">
.panel-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 12px;
  gap: 12px;
}

.header-tabs {
  :deep(.el-tabs__header) {
    margin: 0;
    border: none;
    display: flex;
    justify-content: flex-end;

    .el-tabs__nav-wrap {
      padding: 0;
    }

    .el-tabs__nav {
      border: none;
      background: #f1f3f8;
      border-radius: 12px;
      padding: 4px;
      display: inline-flex;
      gap: 6px;
      box-shadow: inset 0 1px 2px rgba(0, 0, 0, 0.04);
    }

    .el-tabs__item {
      border: none;
      padding: 0 10px;
      margin: 0;
      min-width: 90px;
      text-align: center;
      border-radius: 10px;
      font-weight: 600;
      font-size: 14px;
      color: #768198;
      transition: all 0.2s ease;
      background: transparent;

      &.is-active {
        color: #316ff4;
        background: #fff;
        box-shadow: 0 2px 8px rgba(0, 0, 0, 0.08);
      }
    }
  }

  :deep(.el-tabs__active-bar) {
    display: none;
  }

  :deep(.el-tabs__content) {
    display: none;
  }
}

.tab-content {
  background: #fff;
  border-radius: 12px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.04);
  padding: 12px;
}

.card {
  border: 1px solid #e4ecff;
  border-radius: 12px;
  padding: 20px;
}
:deep(.el-tabs__nav-wrap:after) {
  display: none;
}

.card-header {
  display: flex;
  align-items: center;
  gap: 12px;
  margin-bottom: 16px;
}

.icon-wrap {
  width: 42px;
  height: 42px;
  background: #e7efff;
  color: #316ff4;
  display: flex;
  align-items: center;
  justify-content: center;
  border-radius: 50%;
  font-size: 20px;
}

.card-meta {
  display: flex;
  flex-direction: column;
}

.card-title {
  font-size: 16px;
  font-weight: 600;
  color: #1f2330;
  line-height: 22px;
}

.card-desc {
  font-size: 13px;
  color: #6b7280;
  margin-top: 4px;
}

.trigger-form {
  padding: 0 4px 4px;

  :deep(.el-form-item) {
    margin-bottom: 0;
  }

  :deep(.el-select) {
    width: 320px;
  }
}

.schedule-form {
  :deep(.el-select),
  :deep(.el-time-picker) {
    width: 100%;
  }
}

.schedule-card {
  min-height: 120px;
  display: flex;
  align-items: center;
  justify-content: center;
  color: #8c95a6;
  font-size: 14px;
  background: #fafbff;
  border-style: dashed;
}

.busibar {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.rightcon {
  color: #909399;
  font-size: 12px;
}

@media (max-width: 768px) {
  .header-tabs :deep(.el-tabs__item) {
    padding: 8px 14px;
  }

  .trigger-form :deep(.el-select) {
    width: 100%;
  }
}
</style>

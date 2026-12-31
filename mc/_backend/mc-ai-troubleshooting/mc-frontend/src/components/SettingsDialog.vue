<script setup lang="ts">
import { ref, watch, onMounted, computed } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { useAuthStore } from '../stores/auth'
import { useThemeStore } from '../stores/theme'
import {
  fetchUserPreferences, updateUserPreferences,
  fetchSystemSettings, updateSystemSettings,
  fetchSystemPrompt, updateSystemPrompt, resetSystemPrompt,
  fetchEnabledBusinesses,
  fetchCircuitStatus, resetCircuit,
} from '../api'

const props = defineProps<{ open: boolean; tab: string }>()
const emit = defineEmits<{ 'update:open': [boolean] }>()
const auth = useAuthStore()
const theme = useThemeStore()

const activeTab = ref(props.tab)
watch(() => props.tab, t => activeTab.value = t)

// 通用设置
const notifEnabled = ref(false)
// 账号信息 - mallId 设置
const mallIdInput = ref<string>('')
// 系统设置
const defaultModel = ref('')
const temperature = ref<number>(0)
const maxLoopRounds = ref(8)
const queryTimeoutSec = ref(30)
const providers = ref<any[]>([])
const promptContent = ref('')
const promptCustomized = ref(false)
const promptLoading = ref(false)

const promptRows = computed(() => 22)

const TOOL_TYPE_OPTIONS = [
  { label: '业务日志（biz_log）', value: 'biz_log' },
  { label: '链路追踪（trace）', value: 'trace' },
  { label: '中心日志（central_log）', value: 'central_log' },
  { label: '操作日志（operate_log）', value: 'operate_log' },
  { label: '业务插件（plugin）', value: 'plugin' },
] as const

const CIRCUIT_STATE_OPEN = 'OPEN'
const CIRCUIT_STATE_HALF_OPEN = 'HALF_OPEN'

type EnabledBusinessOption = { businessCode: string; businessName: string }
type CircuitStatusResponse = {
  exists?: boolean
  key?: string
  channelId?: string
  businessTag?: string
  toolType?: string
  circuitState?: string
  failureCount?: number
  circuitOpenAt?: string
  lastFailureAt?: string
  updatedAt?: string
  descriptions?: string[]
}

const enabledBusinesses = ref<EnabledBusinessOption[]>([])
const circuitFormRef = ref()
const circuitForm = ref({
  channelId: '',
  businessTag: '',
  toolType: '',
  reason: '',
})
const circuitLoading = ref(false)
const circuitStatus = ref<CircuitStatusResponse | null>(null)

const circuitRules = {
  channelId: [{ required: true, message: '请输入 channelId', trigger: 'blur' }],
  businessTag: [{ required: true, message: '请选择业务标识', trigger: 'change' }],
  toolType: [{ required: true, message: '请选择工具类型', trigger: 'change' }],
}

const hasCircuitRecord = computed(() => {
  if (!circuitStatus.value) return false
  if (circuitStatus.value.exists === false) return false
  return true
})
const showResetButton = computed(() => {
  if (!hasCircuitRecord.value) return false
  const s = circuitStatus.value?.circuitState
  return s === CIRCUIT_STATE_OPEN || s === CIRCUIT_STATE_HALF_OPEN
})

onMounted(async () => {
  try {
    const p = await fetchUserPreferences()
    notifEnabled.value = !!p.notificationEnabled
    const s = await fetchSystemSettings()
    defaultModel.value = s.defaultModel || ''
    temperature.value = s.temperature ?? 0
    maxLoopRounds.value = s.maxLoopRounds ?? 8
    queryTimeoutSec.value = s.queryTimeoutSec ?? 30
    providers.value = s.providers || []
    const pr = await fetchSystemPrompt()
    promptContent.value = pr.content || ''
    promptCustomized.value = !!pr.customized
    enabledBusinesses.value = await fetchEnabledBusinesses()
    mallIdInput.value = auth.currentUser?.mallId != null ? String(auth.currentUser.mallId) : ''
  } catch { ElMessage.error('加载设置失败') }
})

const queryCircuitStatus = async () => {
  const frm = circuitFormRef.value
  if (!frm) return
  const ok = await frm.validate().catch(() => false)
  if (!ok) return

  circuitLoading.value = true
  try {
    const r = await fetchCircuitStatus({
      channelId: circuitForm.value.channelId.trim(),
      businessTag: circuitForm.value.businessTag,
      toolType: circuitForm.value.toolType,
    })
    if (!r || r.exists === false) circuitStatus.value = { exists: false }
    else circuitStatus.value = r
  } catch {
    ElMessage.error('查询失败')
  } finally {
    circuitLoading.value = false
  }
}

const doResetCircuit = async () => {
  if (!showResetButton.value) return
  try {
    await ElMessageBox.confirm(
      '将清零失败计数并关闭熔断。恢复后需要你手动重试一次排障/查询以验证是否已恢复。',
      '确认恢复？',
      { type: 'warning', confirmButtonText: '恢复', cancelButtonText: '取消' }
    )
  } catch { return }

  circuitLoading.value = true
  try {
    await resetCircuit({
      channelId: circuitForm.value.channelId.trim(),
      businessTag: circuitForm.value.businessTag,
      toolType: circuitForm.value.toolType,
      reason: circuitForm.value.reason?.trim() || undefined,
    })
    ElMessage.success('已恢复，可重试')
    await queryCircuitStatus()
  } catch {
    ElMessage.error('恢复失败')
  } finally {
    circuitLoading.value = false
  }
}

const savePreferences = async () => {
  try { await updateUserPreferences({ notificationEnabled: notifEnabled.value }); ElMessage.success('已保存') }
  catch { ElMessage.error('保存失败') }
}
const saveMallId = async () => {
  try {
    const v = mallIdInput.value.trim()
    if (!v) { auth.clearMallId(); mallIdInput.value = '' }
    else {
      const n = Number(v)
      if (!Number.isInteger(n) || n <= 0) { ElMessage.warning('商场ID 须为正整数'); return }
      auth.setMallId(n)
    }
    ElMessage.success('已保存')
  } catch { ElMessage.error('保存失败') }
}
const saveSystemSettings = async () => {
  try {
    await updateSystemSettings({
      defaultModel: defaultModel.value || null,
      temperature: temperature.value || null,
      maxLoopRounds: maxLoopRounds.value,
      queryTimeoutSec: queryTimeoutSec.value,
    })
    ElMessage.success('已保存，下次排障生效')
  } catch { ElMessage.error('保存失败') }
}
const savePrompt = async () => {
  if (!promptContent.value.trim()) { ElMessage.warning('提示词不能为空'); return }
  promptLoading.value = true
  try {
    await updateSystemPrompt(promptContent.value)
    promptCustomized.value = true
    ElMessage.success('已保存')
  } catch { ElMessage.error('保存失败') }
  finally { promptLoading.value = false }
}
const doResetPrompt = async () => {
  try {
    const r = await resetSystemPrompt()
    promptContent.value = r.content
    promptCustomized.value = false
    ElMessage.success('已恢复默认')
  } catch { ElMessage.error('恢复失败') }
}
</script>

<template>
  <el-dialog :model-value="props.open" @update:model-value="emit('update:open', $event)"
             title="设置" width="72%" top="5vh" class="settings-dialog"
             :close-on-click-modal="false">
    <el-tabs v-model="activeTab" tab-position="left" class="settings-tabs">
      <el-tab-pane label="账号信息" name="account">
        <el-descriptions :column="1" border>
          <el-descriptions-item label="头像"><el-avatar :size="40" :src="auth.currentUser?.avatar||undefined" /></el-descriptions-item>
          <el-descriptions-item label="姓名">{{ auth.currentUser?.realName || auth.currentUser?.name }}</el-descriptions-item>
          <el-descriptions-item label="账号ID">{{ auth.currentUser?.id }}</el-descriptions-item>
          <el-descriptions-item label="绑定商场">{{ auth.currentUser?.mallIdList?.join(', ') || '未绑定' }}</el-descriptions-item>
        </el-descriptions>
        <el-divider content-position="left">商场 ID（未绑定时手动指定）</el-divider>
        <el-form label-width="140px">
          <el-form-item label="当前生效商场">
            <el-input v-model="mallIdInput" placeholder="输入商场ID" style="width:220px" clearable />
            <el-button type="primary" @click="saveMallId" style="margin-left:8px">保存</el-button>
            <span class="hint">生效优先级：手动设置 &gt; 账号绑定</span>
          </el-form-item>
        </el-form>
      </el-tab-pane>

      <el-tab-pane label="通用设置" name="general">
        <el-form label-width="140px">
          <el-form-item label="主题">
            <el-radio-group :model-value="theme.mode" @change="theme.toggle()">
              <el-radio value="light">浅色</el-radio>
              <el-radio value="dark">深色</el-radio>
            </el-radio-group>
          </el-form-item>
          <el-form-item label="接收通知消息">
            <el-switch v-model="notifEnabled" />
            <span class="hint">推送通道即将推出</span>
          </el-form-item>
          <el-form-item><el-button type="primary" @click="savePreferences">保存</el-button></el-form-item>
        </el-form>
      </el-tab-pane>

      <el-tab-pane label="系统设置" name="system">
        <el-form label-width="120px">
          <el-form-item label="默认模型">
            <el-select v-model="defaultModel" clearable style="width:100%">
              <el-option-group v-for="p in providers" :key="p.code" :label="p.name||p.code">
                <el-option v-for="m in (p.models||[])" :key="p.code+':'+m" :label="p.code+':'+m" :value="p.code+':'+m" />
              </el-option-group>
            </el-select>
          </el-form-item>
          <el-form-item label="温度"><el-slider v-model="temperature" :min="0" :max="2" :step="0.1" show-input /></el-form-item>
          <el-form-item label="最大轮次"><el-input-number v-model="maxLoopRounds" :min="1" :max="20" /></el-form-item>
          <el-form-item label="查询超时(秒)"><el-input-number v-model="queryTimeoutSec" :min="5" :max="120" /></el-form-item>
          <el-form-item><el-button type="primary" @click="saveSystemSettings">保存</el-button></el-form-item>
        </el-form>

        <el-divider>Agent 系统提示词</el-divider>
        <el-input v-model="promptContent" type="textarea" :rows="promptRows"
                  class="prompt-editor" placeholder="输入系统提示词（Markdown）" />
        <div class="prompt-actions">
          <el-button type="primary" :loading="promptLoading" @click="savePrompt">保存提示词</el-button>
          <el-button @click="doResetPrompt">恢复默认</el-button>
          <span v-if="promptCustomized" class="hint">已自定义</span>
        </div>
      </el-tab-pane>

      <el-tab-pane label="熔断恢复" name="circuit">
        <el-form ref="circuitFormRef" :model="circuitForm" :rules="circuitRules" label-width="120px">
          <el-form-item label="channelId" prop="channelId">
            <el-input v-model="circuitForm.channelId" placeholder="请输入 channelId" clearable style="max-width: 360px" />
          </el-form-item>
          <el-form-item label="业务标识" prop="businessTag">
            <el-select v-model="circuitForm.businessTag" filterable placeholder="请选择业务标识" style="max-width: 360px">
              <el-option v-for="b in enabledBusinesses" :key="b.businessCode" :label="b.businessName" :value="b.businessCode" />
            </el-select>
          </el-form-item>
          <el-form-item label="工具类型" prop="toolType">
            <el-select v-model="circuitForm.toolType" placeholder="请选择工具类型" style="max-width: 360px">
              <el-option v-for="t in TOOL_TYPE_OPTIONS" :key="t.value" :label="t.label" :value="t.value" />
            </el-select>
          </el-form-item>
          <el-form-item label="原因（可选）">
            <el-input v-model="circuitForm.reason" placeholder="可填写恢复原因（选填）" clearable style="max-width: 520px" />
          </el-form-item>
          <el-form-item>
            <el-button type="primary" :loading="circuitLoading" @click="queryCircuitStatus">查询</el-button>
            <el-button v-if="showResetButton" type="warning" :loading="circuitLoading" @click="doResetCircuit">恢复</el-button>
          </el-form-item>
        </el-form>

        <el-divider>状态</el-divider>
        <el-empty v-if="!hasCircuitRecord" description="暂无熔断记录" />
        <div v-else>
          <el-descriptions :column="1" border>
            <el-descriptions-item label="Key">{{ circuitStatus?.key || '-' }}</el-descriptions-item>
            <el-descriptions-item label="熔断状态">{{ circuitStatus?.circuitState || '-' }}</el-descriptions-item>
            <el-descriptions-item label="失败次数">{{ circuitStatus?.failureCount ?? '-' }}</el-descriptions-item>
            <el-descriptions-item label="熔断开启时间">{{ circuitStatus?.circuitOpenAt || '-' }}</el-descriptions-item>
            <el-descriptions-item label="最近失败时间">{{ circuitStatus?.lastFailureAt || '-' }}</el-descriptions-item>
            <el-descriptions-item label="更新时间">{{ circuitStatus?.updatedAt || '-' }}</el-descriptions-item>
          </el-descriptions>

          <el-divider v-if="(circuitStatus?.descriptions || []).length">说明</el-divider>
          <el-alert
            v-for="(d, i) in (circuitStatus?.descriptions || [])"
            :key="i"
            type="info"
            :title="d"
            :closable="false"
            style="margin-bottom: 8px"
          />
        </div>
      </el-tab-pane>
    </el-tabs>
  </el-dialog>
</template>

<style scoped>
.settings-tabs { height: 72vh; }
.settings-tabs :deep(.el-tabs__content) { height: 72vh; overflow-y: auto; padding-right: 8px; }
.prompt-editor :deep(textarea) {
  font-family: ui-monospace, SFMono-Regular, Menlo, Consolas, monospace;
  font-size: 13px; line-height: 1.6;
  min-height: 420px;
}
.prompt-actions { margin-top: 8px; display: flex; align-items: center; gap: 8px; }
.hint { margin-left: 12px; color: var(--el-text-color-secondary); font-size: 12px; }
</style>

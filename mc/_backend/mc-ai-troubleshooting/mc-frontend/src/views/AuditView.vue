<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { fetchAuditLogs, fetchCircuitStatus, resetCircuit } from '../api'
import { useBusinessOptions } from '../composables/useBusinessOptions'

const STATUS_CIRCUIT_OPEN = 'circuit_open'
const STATE_OPEN = 'OPEN'
const STATE_HALF_OPEN = 'HALF_OPEN'

const { options: businessOptions, load: loadBusinessOptions } = useBusinessOptions()

const logs    = ref<unknown[]>([])
const total   = ref(0)
const loading = ref(false)
const page    = ref(1)
const pageSize = ref(20)

const filters = ref({
  sessionId: '', requestId: '', channelId: '', toolType: '',
  statusCode: '', businessTag: '',
})
const dateRange  = ref<[Date, Date] | null>(null)

// 详情 drawer
const drawerVisible = ref(false)
const selected      = ref<any>(null)

type CircuitLive = {
  exists?: boolean
  circuitState?: string
  failureCount?: number
  message?: string
}

const circuitLive = ref<CircuitLive | null>(null)
const circuitLoading = ref(false)
const circuitError = ref(false)
let circuitQueryGen = 0

function hasCircuitKey(row: any): boolean {
  return !!(row?.channelId && row?.businessTag && row?.toolType)
}

const showCircuitPanel = computed(() =>
  selected.value?.statusCode === STATUS_CIRCUIT_OPEN && hasCircuitKey(selected.value)
)

const showResetButton = computed(() => {
  const live = circuitLive.value
  if (!showCircuitPanel.value || !live || live.exists === false) return false
  const s = live.circuitState
  return s === STATE_OPEN || s === STATE_HALF_OPEN
})

const circuitLiveText = computed(() => {
  if (circuitLoading.value) return '加载中…'
  if (circuitError.value) return '实时状态获取失败'
  const live = circuitLive.value
  if (!live) return '-'
  if (live.exists === false) return live.message || '无熔断记录'
  const s = live.circuitState
  if (s === STATE_OPEN || s === STATE_HALF_OPEN) {
    const n = live.failureCount
    return n != null ? `${s} · 失败 ${n} 次` : s
  }
  return '当前已恢复'
})

onMounted(() => { load(); loadBusinessOptions() })

async function load() {
  loading.value = true
  try {
    const params: Record<string, unknown> = { page: page.value - 1, size: pageSize.value }
    Object.entries(filters.value).forEach(([k, v]) => { if (v) params[k] = v })
    if (dateRange.value) {
      params.startDate = dateRange.value[0].toISOString()
      params.endDate   = dateRange.value[1].toISOString()
    }
    const res = await fetchAuditLogs(params)
    logs.value  = res.data.items ?? []
    total.value = res.data.total ?? 0
  } finally { loading.value = false }
}

async function loadCircuitLive(row: any, gen: number) {
  circuitLoading.value = true
  circuitError.value = false
  circuitLive.value = null
  try {
    const r = await fetchCircuitStatus({
      channelId: String(row.channelId).trim(),
      businessTag: String(row.businessTag).trim(),
      toolType: String(row.toolType).trim(),
    })
    if (gen !== circuitQueryGen) return
    if (!r || r.exists === false) circuitLive.value = { exists: false, message: r?.message }
    else circuitLive.value = r
  } catch {
    if (gen !== circuitQueryGen) return
    circuitError.value = true
    circuitLive.value = null
  } finally {
    if (gen === circuitQueryGen) circuitLoading.value = false
  }
}

function openDetail(row: any) {
  selected.value = row
  drawerVisible.value = true
  circuitLive.value = null
  circuitError.value = false
  circuitLoading.value = false
  const gen = ++circuitQueryGen
  if (row?.statusCode === STATUS_CIRCUIT_OPEN && hasCircuitKey(row)) {
    void loadCircuitLive(row, gen)
  }
}

async function doResetCircuit() {
  if (!showResetButton.value || !selected.value) return
  try {
    await ElMessageBox.confirm(
      '将清零失败计数并关闭熔断。恢复后需要你手动重试一次排障/查询以验证是否已恢复。',
      '确认恢复？',
      { type: 'warning', confirmButtonText: '恢复', cancelButtonText: '取消' }
    )
  } catch {
    return
  }

  const row = selected.value
  const gen = circuitQueryGen
  circuitLoading.value = true
  try {
    await resetCircuit({
      channelId: String(row.channelId).trim(),
      businessTag: String(row.businessTag).trim(),
      toolType: String(row.toolType).trim(),
    })
    if (gen !== circuitQueryGen) return
    ElMessage.success('已恢复，可重试')
    await loadCircuitLive(row, gen)
  } catch {
    if (gen !== circuitQueryGen) return
    ElMessage.error('恢复失败')
  } finally {
    if (gen === circuitQueryGen) circuitLoading.value = false
  }
}

function statusTagType(s: string) {
  if (s === 'success')      return 'success'
  if (s === 'no_data')      return 'info'
  if (s === 'blocked')      return 'info'
  if (s === STATUS_CIRCUIT_OPEN) return 'danger'
  if (s === 'timeout')      return 'warning'
  return 'danger'
}

function formatTime(t: string) {
  return t ? new Date(t).toLocaleString('zh-CN') : '-'
}
function formatWindow(t: string) {
  return t ? new Date(t).toLocaleTimeString('zh-CN') : '-'
}

function formatSnapshot(json: string) {
  try { return JSON.stringify(JSON.parse(json), null, 2) } catch { return json }
}
</script>

<template>
  <div>
    <el-card style="margin-bottom:16px">
      <el-form :model="filters" inline>
        <el-form-item label="时间范围">
          <el-date-picker v-model="dateRange" type="daterange"
            start-placeholder="开始" end-placeholder="结束"
            value-format="YYYY-MM-DDTHH:mm:ssZ" />
        </el-form-item>
        <el-form-item label="工具类型">
          <el-select v-model="filters.toolType" clearable placeholder="全部" style="width:140px">
            <el-option label="业务日志"   value="biz_log" />
            <el-option label="链路Trace"  value="trace" />
            <el-option label="操作日志"   value="operate_log" />
            <el-option label="服务器检查" value="server_log" />
            <el-option label="中央日志"   value="central_log" />
            <el-option label="Dify文档"   value="dify_doc" />
          </el-select>
        </el-form-item>
        <el-form-item label="调用状态">
          <el-select v-model="filters.statusCode" clearable placeholder="全部" style="width:130px">
            <el-option label="成功"   value="success" />
            <el-option label="无数据" value="no_data" />
            <el-option label="被阻断" value="blocked" />
            <el-option label="超时"   value="timeout" />
            <el-option label="熔断"   value="circuit_open" />
            <el-option label="异常"   value="error" />
          </el-select>
        </el-form-item>
        <el-form-item label="业务标识">
          <el-select v-model="filters.businessTag" clearable filterable placeholder="全部" style="width:150px">
            <el-option v-for="b in businessOptions" :key="b.businessCode"
                       :label="b.businessName !== b.businessCode ? `${b.businessName} (${b.businessCode})` : b.businessCode"
                       :value="b.businessCode" />
          </el-select>
        </el-form-item>
        <el-form-item label="会话ID">
          <el-input v-model="filters.sessionId" clearable placeholder="session id..." style="width:200px" />
        </el-form-item>
        <el-form-item label="消息ID">
          <el-input v-model="filters.requestId" clearable placeholder="request id..." style="width:200px" />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="page=1;load()">查询</el-button>
          <el-button @click="filters={sessionId:'',requestId:'',channelId:'',toolType:'',statusCode:'',businessTag:''};dateRange=null;page=1;load()">重置</el-button>
        </el-form-item>
      </el-form>
    </el-card>

    <el-table :data="logs" v-loading="loading" stripe>
      <el-table-column label="时间" width="160">
        <template #default="{ row }">{{ formatTime((row as any).createdAt) }}</template>
      </el-table-column>
      <el-table-column label="消息ID" prop="requestId" width="220" show-overflow-tooltip />
      <el-table-column label="工具类型" prop="toolType" width="120" />
      <el-table-column label="业务标识"  prop="businessTag" width="110" />
      <el-table-column label="状态" width="100">
        <template #default="{ row }">
          <el-tag :type="statusTagType((row as any).statusCode) as any" size="small">
            {{ (row as any).statusCode }}
          </el-tag>
        </template>
      </el-table-column>
      <el-table-column label="耗时(ms)"  prop="durationMs"   width="100" />
      <el-table-column label="返回条数"  prop="resultCount"  width="90" />
      <el-table-column label="阻断/错误原因" min-width="200">
        <template #default="{ row }">
          {{ (row as any).blockReason || (row as any).errorMessage || '-' }}
        </template>
      </el-table-column>
      <el-table-column label="操作" width="80" fixed="right">
        <template #default="{ row }">
          <el-button link type="primary" @click="openDetail(row)">详情</el-button>
        </template>
      </el-table-column>
    </el-table>

    <el-pagination v-if="total > 0"
      v-model:current-page="page" v-model:page-size="pageSize"
      :total="total" layout="total, prev, pager, next"
      style="margin-top:16px" @change="load" />

    <!-- 详情 Drawer -->
    <el-drawer v-model="drawerVisible" title="审计详情" size="480px" :append-to-body="true">
      <template v-if="selected">
        <el-descriptions :column="1" border size="small">
          <el-descriptions-item label="工具类型">{{ selected.toolType }}</el-descriptions-item>
          <el-descriptions-item label="业务标识">{{ selected.businessTag }}</el-descriptions-item>
          <el-descriptions-item label="调用状态">
            <span style="display:inline-flex;align-items:center;gap:8px;flex-wrap:wrap">
              <el-tag :type="statusTagType(selected.statusCode) as any" size="small">
                {{ selected.statusCode }}
              </el-tag>
              <el-button
                v-if="showResetButton"
                link
                type="warning"
                size="small"
                :loading="circuitLoading"
                @click="doResetCircuit"
              >取消熔断</el-button>
            </span>
          </el-descriptions-item>
          <el-descriptions-item v-if="showCircuitPanel" label="实时熔断">
            {{ circuitLiveText }}
          </el-descriptions-item>
          <el-descriptions-item label="耗时">{{ selected.durationMs }} ms</el-descriptions-item>
          <el-descriptions-item label="返回条数">{{ selected.resultCount }}</el-descriptions-item>
          <el-descriptions-item label="是否有更多">{{ selected.hasMore ? '是' : '否' }}</el-descriptions-item>
          <el-descriptions-item label="sessionId">{{ selected.sessionId || '-' }}</el-descriptions-item>
          <el-descriptions-item label="channelId">{{ selected.channelId || '-' }}</el-descriptions-item>
          <el-descriptions-item label="requestId">{{ selected.requestId || '-' }}</el-descriptions-item>
          <el-descriptions-item label="服务列表">
            {{ (selected.serviceNames || []).join(', ') || '-' }}
          </el-descriptions-item>
          <el-descriptions-item label="时间窗口">
            {{ formatWindow(selected.timeWindowStart) }} ~ {{ formatWindow(selected.timeWindowEnd) }}
          </el-descriptions-item>
          <el-descriptions-item v-if="selected.blockReason" label="阻断原因">
            {{ selected.blockReason }}
          </el-descriptions-item>
          <el-descriptions-item v-if="selected.errorMessage" label="错误信息">
            <span style="color:#ef4444;word-break:break-all">{{ selected.errorMessage }}</span>
          </el-descriptions-item>
          <el-descriptions-item label="创建时间">{{ formatTime(selected.createdAt) }}</el-descriptions-item>
        </el-descriptions>

        <!-- 入参快照 -->
        <div v-if="selected.requestParams" style="margin-top:16px">
          <div style="font-weight:500;font-size:13px;margin-bottom:6px">入参</div>
          <pre class="json-block">{{ JSON.stringify(JSON.parse(selected.requestParams), null, 2) }}</pre>
        </div>

        <!-- 出参快照 -->
        <div v-if="selected.responseSnapshot" style="margin-top:16px">
          <div style="font-weight:500;font-size:13px;margin-bottom:6px">出参（前3条）</div>
          <pre class="json-block">{{ formatSnapshot(selected.responseSnapshot) }}</pre>
        </div>
      </template>
    </el-drawer>
  </div>
</template>

<style scoped>
.json-block {
  background: var(--el-bg-color-page);
  border: 1px solid var(--el-border-color);
  border-radius: 6px;
  padding: 10px 12px;
  font-size: 12px;
  font-family: 'Menlo', 'Monaco', 'Courier New', monospace;
  line-height: 1.6;
  white-space: pre-wrap;
  word-break: break-all;
  max-height: 320px;
  overflow-y: auto;
  margin: 0;
}
</style>

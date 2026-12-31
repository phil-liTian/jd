<script setup lang="ts">
import { ref, reactive, onMounted, watch } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import {
  fetchReplayFixtures,
  fetchReplayFixture,
  importReplayFixture,
  importReplayFixtureFromRecord,
  updateReplayFixture,
  patchReplayFixtureStatus,
  deleteReplayFixture,
  exportReplayFixture,
  replayFixtureSemi,
  fetchReplayImportCandidates,
} from '../api'
import { useBusinessOptions } from '../composables/useBusinessOptions'
import { FAULT_CATEGORY_OPTIONS, faultIconLabel, faultTagType } from '../utils/faultCategory'

const { options: businessOptions, load: loadBusinessOptions } = useBusinessOptions()

// ---- 主 Tab ----
const mainTab = ref<'fixtures' | 'candidates'>('fixtures')

// ---- 用例库 ----
const fixtures = ref<any[]>([])
const fixtureTotal = ref(0)
const fixtureLoading = ref(false)
const fixturePage = ref(1)
const fixturePageSize = ref(20)
const fixtureFilters = ref({
  status: '',
  businessTag: '',
  tag: '',
  keyword: '',
})

const importDialogVisible = ref(false)
const importSessionId = ref('')
const importing = ref(false)

// ---- 导入候选 ----
const candidates = ref<any[]>([])
const candidateTotal = ref(0)
const candidateLoading = ref(false)
const candidatePage = ref(1)
const candidatePageSize = ref(20)
const candidateReason = ref('bad_feedback')

// ---- 详情 Drawer ----
const drawerVisible = ref(false)
const drawerLoading = ref(false)
const detailTab = ref('basic')
const selectedFixture = ref<any>(null)
const replayResult = ref<any>(null)
const replaying = ref(false)
const saving = ref(false)

// 期望断言编辑表单（与 selectedFixture 分离，便于编辑）
const editForm = reactive({
  title: '',
  description: '',
  tags: [] as string[],
  expectation: emptyExpectation(),
})

const STATUS_OPTIONS = [
  { label: '草稿', value: 'DRAFT' },
  { label: '激活', value: 'ACTIVE' },
  { label: '归档', value: 'ARCHIVED' },
]

const REASON_OPTIONS = [
  { label: '点踩反馈', value: 'bad_feedback' },
  { label: '低置信度', value: 'low_confidence' },
  { label: '未知分类', value: 'unknown_category' },
]

const SOURCE_LABELS: Record<string, string> = {
  MANUAL: '手动创建',
  IMPORT_SESSION: '会话导入',
  IMPORT_FEEDBACK: '反馈导入',
}

function emptyExpectation() {
  return {
    toolCalls: [] as any[],
    faultCategoryIn: [] as string[],
    minConfidence: 50,
    mustMention: [] as string[],
    mustNotMention: [] as string[],
  }
}

onMounted(() => {
  loadBusinessOptions()
  loadFixtures()
})

watch(mainTab, (tab) => {
  if (tab === 'candidates' && !candidates.value.length) {
    loadCandidates()
  }
})

// ---- 用例库加载 ----
async function loadFixtures() {
  fixtureLoading.value = true
  try {
    const params: Record<string, unknown> = {
      page: fixturePage.value - 1,
      size: fixturePageSize.value,
    }
    Object.entries(fixtureFilters.value).forEach(([k, v]) => {
      if (v) params[k] = v
    })
    const res = await fetchReplayFixtures(params)
    fixtures.value = res.data.items ?? []
    fixtureTotal.value = res.data.total ?? 0
  } finally {
    fixtureLoading.value = false
  }
}

function resetFixtureFilters() {
  fixtureFilters.value = { status: '', businessTag: '', tag: '', keyword: '' }
  fixturePage.value = 1
  loadFixtures()
}

// ---- 导入候选加载 ----
async function loadCandidates() {
  candidateLoading.value = true
  try {
    const res = await fetchReplayImportCandidates({
      reason: candidateReason.value,
      page: candidatePage.value - 1,
      size: candidatePageSize.value,
    })
    candidates.value = res.data.items ?? []
    candidateTotal.value = res.data.total ?? 0
  } finally {
    candidateLoading.value = false
  }
}

// ---- 从会话导入 ----
async function doImportFromSession() {
  if (!importSessionId.value.trim()) {
    ElMessage.warning('请输入 sessionId')
    return
  }
  importing.value = true
  try {
    const res = await importReplayFixture({
      sessionId: importSessionId.value.trim(),
      autoGenerateExpectation: true,
    })
    ElMessage.success(`导入成功，共 ${res.data.toolAuditCount ?? 0} 条工具快照`)
    importDialogVisible.value = false
    importSessionId.value = ''
    mainTab.value = 'fixtures'
    await loadFixtures()
    if (res.data.id) {
      await openDetail({ id: res.data.id })
    }
  } catch (e: any) {
    ElMessage.error(e.response?.data?.error || e.message || '导入失败')
  } finally {
    importing.value = false
  }
}

// ---- 候选一键导入 ----
async function doImportFromRecord(row: any) {
  if (row.alreadyImported) {
    ElMessage.info('该记录已导入')
    return
  }
  try {
    const res = await importReplayFixtureFromRecord({
      operationRecordId: row.operationRecordId,
      autoGenerateExpectation: true,
    })
    ElMessage.success('导入成功')
    mainTab.value = 'fixtures'
    await loadFixtures()
    if (res.data.id) {
      await openDetail({ id: res.data.id })
    }
  } catch (e: any) {
    ElMessage.error(e.response?.data?.error || e.message || '导入失败')
  }
}

// ---- 详情 Drawer ----
async function openDetail(row: any) {
  drawerVisible.value = true
  drawerLoading.value = true
  detailTab.value = 'basic'
  replayResult.value = null
  try {
    const res = await fetchReplayFixture(row.id)
    selectedFixture.value = res.data
    syncEditForm(res.data)
  } finally {
    drawerLoading.value = false
  }
}

function syncEditForm(fixture: any) {
  editForm.title = fixture.title ?? ''
  editForm.description = fixture.description ?? ''
  editForm.tags = [...(fixture.tags ?? [])]
  const exp = fixture.expectation ?? {}
  editForm.expectation = {
    toolCalls: (exp.toolCalls ?? []).map((tc: any) => ({
      seq: tc.seq,
      tool: tc.tool ?? 'query_data_sources',
      optional: tc.optional ?? false,
      args: {
        businessTag: tc.args?.businessTag ?? '',
        sourcesContain: [...(tc.args?.sourcesContain ?? [])],
        sourcesExact: [...(tc.args?.sourcesExact ?? [])],
        requireOneOf: [...(tc.args?.requireOneOf ?? [])],
      },
    })),
    faultCategoryIn: [...(exp.faultCategoryIn ?? [])],
    minConfidence: exp.minConfidence ?? 50,
    mustMention: [...(exp.mustMention ?? [])],
    mustNotMention: [...(exp.mustNotMention ?? [])],
  }
}

// ---- 期望断言编辑 ----
function addToolCallExpectation() {
  const seq = editForm.expectation.toolCalls.length + 1
  editForm.expectation.toolCalls.push({
    seq,
    tool: 'query_data_sources',
    optional: false,
    args: { businessTag: '', sourcesContain: [], sourcesExact: [], requireOneOf: [] },
  })
}

function removeToolCallExpectation(idx: number) {
  editForm.expectation.toolCalls.splice(idx, 1)
  editForm.expectation.toolCalls.forEach((tc: any, i: number) => { tc.seq = i + 1 })
}

async function saveExpectation() {
  if (!selectedFixture.value) return
  saving.value = true
  try {
    const res = await updateReplayFixture(selectedFixture.value.id, {
      title: editForm.title,
      description: editForm.description,
      tags: editForm.tags,
      expectation: editForm.expectation,
    })
    selectedFixture.value = res.data
    ElMessage.success('保存成功')
    loadFixtures()
  } catch (e: any) {
    ElMessage.error(e.response?.data?.error || e.message || '保存失败')
  } finally {
    saving.value = false
  }
}

// ---- 状态操作 ----
async function doActivate(row: any) {
  await patchReplayFixtureStatus(row.id, 'ACTIVE')
  ElMessage.success('已激活')
  loadFixtures()
  if (selectedFixture.value?.id === row.id) {
    selectedFixture.value.status = 'ACTIVE'
  }
}

async function doArchive(row: any) {
  await patchReplayFixtureStatus(row.id, 'ARCHIVED')
  ElMessage.success('已归档')
  loadFixtures()
  if (selectedFixture.value?.id === row.id) {
    selectedFixture.value.status = 'ARCHIVED'
  }
}

async function doDelete(row: any) {
  await ElMessageBox.confirm(`确认删除用例「${row.title}」？`, '确认删除', { type: 'warning' })
  await deleteReplayFixture(row.id)
  ElMessage.success('已删除')
  if (selectedFixture.value?.id === row.id) {
    drawerVisible.value = false
  }
  loadFixtures()
}

async function doExport(row: any) {
  try {
    const res = await exportReplayFixture(row.id)
    const blob = new Blob([res.data], { type: 'application/json' })
    const url = URL.createObjectURL(blob)
    const a = document.createElement('a')
    a.href = url
    a.download = `fixture-${row.id}.json`
    a.click()
    URL.revokeObjectURL(url)
  } catch (e: any) {
    ElMessage.error(e.response?.data?.error || e.message || '导出失败')
  }
}

async function doReplay(row: any) {
  replaying.value = true
  try {
    const res = await replayFixtureSemi(row.id)
    replayResult.value = res.data
    detailTab.value = 'replayResult'
    if (res.data.passed) {
      ElMessage.success('回放通过')
    } else {
      ElMessage.warning('回放未通过')
    }
    if (!drawerVisible.value || selectedFixture.value?.id !== row.id) {
      await openDetail(row)
      replayResult.value = res.data
      detailTab.value = 'replayResult'
    }
  } catch (e: any) {
    ElMessage.error(e.response?.data?.error || e.message || '回放失败')
  } finally {
    replaying.value = false
  }
}

// ---- 工具函数 ----
function formatTime(t: string) {
  return t ? new Date(t).toLocaleString('zh-CN') : '-'
}

function statusLabel(s: string) {
  return STATUS_OPTIONS.find(o => o.value === s)?.label ?? s
}

function statusTagType(s: string) {
  if (s === 'ACTIVE') return 'success'
  if (s === 'ARCHIVED') return 'info'
  return 'warning'
}

function sourceLabel(s: string) {
  return SOURCE_LABELS[s] ?? s
}

function formatJson(val: unknown) {
  if (val == null) return '-'
  if (typeof val === 'string') {
    try { return JSON.stringify(JSON.parse(val), null, 2) } catch { return val }
  }
  return JSON.stringify(val, null, 2)
}

function assertionIcon(a: any) {
  if (a.passed) return '✓'
  if (a.level === 'SOFT') return '~'
  return '✗'
}

function assertionColor(a: any) {
  if (a.passed) return 'var(--el-color-success)'
  if (a.level === 'SOFT') return 'var(--el-color-warning)'
  return 'var(--el-color-danger)'
}
</script>

<template>
  <div class="replay-root">
    <el-tabs v-model="mainTab" tab-position="left" class="main-tabs">
      <!-- ═══ 用例库 Tab ═══ -->
      <el-tab-pane label="用例库" name="fixtures">
        <div class="tab-content">
          <div class="tab-header">
            <h2 class="tab-title">回放用例库</h2>
            <el-button type="primary" @click="importDialogVisible = true">从会话导入</el-button>
          </div>

          <el-card style="margin-bottom:16px">
            <el-form :model="fixtureFilters" inline>
              <el-form-item label="状态">
                <el-select v-model="fixtureFilters.status" clearable placeholder="全部" style="width:120px">
                  <el-option v-for="o in STATUS_OPTIONS" :key="o.value" :label="o.label" :value="o.value" />
                </el-select>
              </el-form-item>
              <el-form-item label="业务标识">
                <el-select v-model="fixtureFilters.businessTag" clearable filterable placeholder="全部" style="width:150px">
                  <el-option v-for="b in businessOptions" :key="b.businessCode"
                             :label="b.businessName !== b.businessCode ? `${b.businessName} (${b.businessCode})` : b.businessCode"
                             :value="b.businessCode" />
                </el-select>
              </el-form-item>
              <el-form-item label="标签">
                <el-input v-model="fixtureFilters.tag" clearable placeholder="标签..." style="width:140px" />
              </el-form-item>
              <el-form-item label="关键词">
                <el-input v-model="fixtureFilters.keyword" clearable placeholder="标题/问题..." style="width:180px" />
              </el-form-item>
              <el-form-item>
                <el-button type="primary" @click="fixturePage=1;loadFixtures()">查询</el-button>
                <el-button @click="resetFixtureFilters">重置</el-button>
              </el-form-item>
            </el-form>
          </el-card>

          <el-table :data="fixtures" v-loading="fixtureLoading" stripe>
            <el-table-column label="标题" prop="title" min-width="180" show-overflow-tooltip />
            <el-table-column label="业务" width="140">
              <template #default="{ row }">
                <el-tag v-for="t in row.businessTags" :key="t" size="small" type="info" style="margin-right:4px">{{ t }}</el-tag>
                <span v-if="!row.businessTags?.length">-</span>
              </template>
            </el-table-column>
            <el-table-column label="标签" width="120">
              <template #default="{ row }">
                <el-tag v-for="t in (row.tags ?? []).slice(0,2)" :key="t" size="small" style="margin-right:4px">{{ t }}</el-tag>
                <span v-if="!row.tags?.length">-</span>
              </template>
            </el-table-column>
            <el-table-column label="来源" width="100">
              <template #default="{ row }">{{ sourceLabel(row.source) }}</template>
            </el-table-column>
            <el-table-column label="工具快照" width="90" align="center">
              <template #default="{ row }">{{ row.toolAudits?.length ?? 0 }}</template>
            </el-table-column>
            <el-table-column label="状态" width="90">
              <template #default="{ row }">
                <el-tag :type="statusTagType(row.status) as any" size="small">{{ statusLabel(row.status) }}</el-tag>
              </template>
            </el-table-column>
            <el-table-column label="更新时间" width="160">
              <template #default="{ row }">{{ formatTime(row.updatedAt) }}</template>
            </el-table-column>
            <el-table-column label="操作" width="280" fixed="right">
              <template #default="{ row }">
                <el-button link type="primary" @click="openDetail(row)">详情</el-button>
                <el-button v-if="row.status !== 'ACTIVE'" link type="success" @click="doActivate(row)">激活</el-button>
                <el-button v-if="row.status !== 'ARCHIVED'" link type="info" @click="doArchive(row)">归档</el-button>
                <el-button link type="primary" @click="doExport(row)">导出</el-button>
                <el-button v-if="row.status === 'DRAFT'" link type="danger" @click="doDelete(row)">删除</el-button>
                <el-button link type="warning" :loading="replaying" @click="doReplay(row)">执行回放</el-button>
              </template>
            </el-table-column>
          </el-table>

          <el-pagination v-if="fixtureTotal > 0"
            v-model:current-page="fixturePage" v-model:page-size="fixturePageSize"
            :total="fixtureTotal" layout="total, prev, pager, next"
            style="margin-top:16px" @change="loadFixtures" />
        </div>
      </el-tab-pane>

      <!-- ═══ 导入候选 Tab ═══ -->
      <el-tab-pane label="导入候选" name="candidates">
        <div class="tab-content">
          <div class="tab-header">
            <h2 class="tab-title">导入候选</h2>
          </div>

          <el-card style="margin-bottom:16px">
            <el-form inline>
              <el-form-item label="筛选原因">
                <el-select v-model="candidateReason" style="width:160px">
                  <el-option v-for="o in REASON_OPTIONS" :key="o.value" :label="o.label" :value="o.value" />
                </el-select>
              </el-form-item>
              <el-form-item>
                <el-button type="primary" @click="candidatePage=1;loadCandidates()">查询</el-button>
              </el-form-item>
            </el-form>
          </el-card>

          <el-table :data="candidates" v-loading="candidateLoading" stripe>
            <el-table-column label="问题" prop="question" min-width="200" show-overflow-tooltip />
            <el-table-column label="点踩原因" prop="feedbackReason" width="160" show-overflow-tooltip>
              <template #default="{ row }">{{ row.feedbackReason || '-' }}</template>
            </el-table-column>
            <el-table-column label="置信度" width="90" align="center">
              <template #default="{ row }">{{ row.confidenceScore ?? '-' }}%</template>
            </el-table-column>
            <el-table-column label="分类" width="120">
              <template #default="{ row }">
                <el-tag v-if="row.faultCategory" :type="faultTagType(row.faultCategory)" size="small">
                  {{ faultIconLabel(row.faultCategory) }}
                </el-tag>
                <span v-else>-</span>
              </template>
            </el-table-column>
            <el-table-column label="已导入" width="90" align="center">
              <template #default="{ row }">
                <el-tag :type="row.alreadyImported ? 'info' : 'success'" size="small">
                  {{ row.alreadyImported ? '是' : '否' }}
                </el-tag>
              </template>
            </el-table-column>
            <el-table-column label="操作" width="100" fixed="right">
              <template #default="{ row }">
                <el-button link type="primary" :disabled="row.alreadyImported" @click="doImportFromRecord(row)">
                  一键导入
                </el-button>
              </template>
            </el-table-column>
          </el-table>

          <el-pagination v-if="candidateTotal > 0"
            v-model:current-page="candidatePage" v-model:page-size="candidatePageSize"
            :total="candidateTotal" layout="total, prev, pager, next"
            style="margin-top:16px" @change="loadCandidates" />
        </div>
      </el-tab-pane>
    </el-tabs>

    <!-- 从会话导入 Dialog -->
    <el-dialog v-model="importDialogVisible" title="从会话导入" width="480px">
      <el-form label-width="100px">
        <el-form-item label="Session ID" required>
          <el-input v-model="importSessionId" placeholder="输入 chatSessionId / taskId" clearable />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="importDialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="importing" @click="doImportFromSession">导入</el-button>
      </template>
    </el-dialog>

    <!-- 详情 Drawer -->
    <el-drawer v-model="drawerVisible" title="用例详情" size="60%" :append-to-body="true">
      <div v-loading="drawerLoading">
        <template v-if="selectedFixture">
          <el-tabs v-model="detailTab">
            <!-- 基本信息 -->
            <el-tab-pane label="基本信息" name="basic">
              <el-descriptions :column="1" border size="small">
                <el-descriptions-item label="标题">{{ selectedFixture.title }}</el-descriptions-item>
                <el-descriptions-item label="描述">{{ selectedFixture.description || '-' }}</el-descriptions-item>
                <el-descriptions-item label="状态">
                  <el-tag :type="statusTagType(selectedFixture.status) as any" size="small">
                    {{ statusLabel(selectedFixture.status) }}
                  </el-tag>
                </el-descriptions-item>
                <el-descriptions-item label="来源">{{ sourceLabel(selectedFixture.source) }}</el-descriptions-item>
                <el-descriptions-item label="来源 Session">{{ selectedFixture.sourceSessionId || '-' }}</el-descriptions-item>
                <el-descriptions-item label="业务标识">
                  {{ (selectedFixture.businessTags ?? []).join(', ') || '-' }}
                </el-descriptions-item>
                <el-descriptions-item label="标签">
                  {{ (selectedFixture.tags ?? []).join(', ') || '-' }}
                </el-descriptions-item>
                <el-descriptions-item label="创建人">{{ selectedFixture.createdByName || selectedFixture.createdBy || '-' }}</el-descriptions-item>
                <el-descriptions-item label="创建时间">{{ formatTime(selectedFixture.createdAt) }}</el-descriptions-item>
                <el-descriptions-item label="更新时间">{{ formatTime(selectedFixture.updatedAt) }}</el-descriptions-item>
              </el-descriptions>
            </el-tab-pane>

            <!-- 输入快照 -->
            <el-tab-pane label="输入快照" name="input">
              <div class="section-label">用户问题</div>
              <div class="text-block">{{ selectedFixture.question || '-' }}</div>
              <div v-if="selectedFixture.conversationHistory?.length" style="margin-top:16px">
                <div class="section-label">对话历史</div>
                <div v-for="(turn, i) in selectedFixture.conversationHistory" :key="i" class="turn-item">
                  <el-tag :type="turn.role === 'user' ? '' : 'success'" size="small">{{ turn.role === 'user' ? '用户' : 'AI' }}</el-tag>
                  <span class="turn-text">{{ turn.text }}</span>
                </div>
              </div>
              <el-empty v-if="!selectedFixture.question && !selectedFixture.conversationHistory?.length" description="无输入快照" />
            </el-tab-pane>

            <!-- 工具快照 -->
            <el-tab-pane label="工具快照" name="audits">
              <el-collapse v-if="selectedFixture.toolAudits?.length">
                <el-collapse-item v-for="audit in selectedFixture.toolAudits" :key="audit.seq"
                                  :title="`#${audit.seq} ${audit.toolType}${audit.businessTag ? ' · ' + audit.businessTag : ''}`">
                  <el-descriptions :column="2" border size="small">
                    <el-descriptions-item label="工具类型">{{ audit.toolType }}</el-descriptions-item>
                    <el-descriptions-item label="业务标识">{{ audit.businessTag || '-' }}</el-descriptions-item>
                    <el-descriptions-item label="状态">{{ audit.statusCode || '-' }}</el-descriptions-item>
                    <el-descriptions-item label="插件">{{ audit.pluginCode || '-' }}</el-descriptions-item>
                  </el-descriptions>
                  <div v-if="audit.requestParams" style="margin-top:12px">
                    <div class="section-label">请求参数</div>
                    <pre class="json-block">{{ formatJson(audit.requestParams) }}</pre>
                  </div>
                  <div v-if="audit.responseSnapshot" style="margin-top:12px">
                    <div class="section-label">响应快照</div>
                    <pre class="json-block">{{ formatJson(audit.responseSnapshot) }}</pre>
                  </div>
                </el-collapse-item>
              </el-collapse>
              <el-empty v-else description="无工具快照" />
            </el-tab-pane>

            <!-- 期望断言（可编辑） -->
            <el-tab-pane label="期望断言" name="expectation">
              <el-form label-width="120px" style="max-width:720px">
                <el-form-item label="标题">
                  <el-input v-model="editForm.title" />
                </el-form-item>
                <el-form-item label="描述">
                  <el-input v-model="editForm.description" type="textarea" :rows="2" />
                </el-form-item>
                <el-form-item label="标签">
                  <el-select v-model="editForm.tags" multiple filterable allow-create default-first-option
                             placeholder="输入后回车添加" style="width:100%" />
                </el-form-item>

                <el-divider content-position="left">工具调用期望</el-divider>
                <div v-for="(tc, idx) in editForm.expectation.toolCalls" :key="idx" class="tool-call-card">
                  <div class="tool-call-header">
                    <span>#{{ tc.seq }} {{ tc.tool }}</span>
                    <el-button link type="danger" @click="removeToolCallExpectation(idx)">删除</el-button>
                  </div>
                  <el-form-item label="工具">
                    <el-input v-model="tc.tool" />
                  </el-form-item>
                  <el-form-item label="可选">
                    <el-switch v-model="tc.optional" />
                  </el-form-item>
                  <el-form-item label="业务标识">
                    <el-input v-model="tc.args.businessTag" />
                  </el-form-item>
                  <el-form-item label="sourcesContain">
                    <el-select v-model="tc.args.sourcesContain" multiple filterable allow-create
                               default-first-option placeholder="如 biz_log" style="width:100%" />
                  </el-form-item>
                </div>
                <el-button style="margin-bottom:16px" @click="addToolCallExpectation">+ 添加工具调用</el-button>

                <el-divider content-position="left">结论期望</el-divider>
                <el-form-item label="允许分类">
                  <el-checkbox-group v-model="editForm.expectation.faultCategoryIn">
                    <el-checkbox v-for="c in FAULT_CATEGORY_OPTIONS" :key="c.value" :value="c.value">
                      {{ c.label }}
                    </el-checkbox>
                  </el-checkbox-group>
                </el-form-item>
                <el-form-item label="最低置信度">
                  <el-slider v-model="editForm.expectation.minConfidence" :min="0" :max="100" show-input />
                </el-form-item>
                <el-form-item label="必含关键词">
                  <el-select v-model="editForm.expectation.mustMention" multiple filterable allow-create
                             default-first-option placeholder="输入后回车添加" style="width:100%" />
                </el-form-item>
                <el-form-item label="禁止关键词">
                  <el-select v-model="editForm.expectation.mustNotMention" multiple filterable allow-create
                             default-first-option placeholder="输入后回车添加" style="width:100%" />
                </el-form-item>

                <el-form-item>
                  <el-button type="primary" :loading="saving" @click="saveExpectation">保存期望</el-button>
                  <el-button v-if="selectedFixture.status !== 'ACTIVE'"
                             type="success" @click="doActivate(selectedFixture)">激活</el-button>
                </el-form-item>
              </el-form>
            </el-tab-pane>

            <!-- 金标准结论 -->
            <el-tab-pane label="金标准结论" name="golden">
              <template v-if="selectedFixture.golden">
                <el-descriptions :column="1" border size="small">
                  <el-descriptions-item label="故障分类">
                    <el-tag :type="faultTagType(selectedFixture.golden.faultCategory)" size="small">
                      {{ faultIconLabel(selectedFixture.golden.faultCategory) }}
                    </el-tag>
                  </el-descriptions-item>
                  <el-descriptions-item label="置信度">{{ selectedFixture.golden.confidenceScore ?? '-' }}%</el-descriptions-item>
                  <el-descriptions-item label="推理轮次">{{ selectedFixture.golden.loopRounds ?? '-' }}</el-descriptions-item>
                </el-descriptions>
                <div style="margin-top:16px">
                  <div class="section-label">结论文本</div>
                  <div class="text-block">{{ selectedFixture.golden.conclusionText || '-' }}</div>
                </div>
              </template>
              <el-empty v-else description="无金标准结论" />
            </el-tab-pane>

            <!-- 回放结果 -->
            <el-tab-pane label="回放结果" name="replayResult">
              <div style="margin-bottom:12px">
                <el-button type="warning" :loading="replaying" @click="doReplay(selectedFixture)">执行回放</el-button>
              </div>
              <template v-if="replayResult">
                <el-alert :type="replayResult.passed ? 'success' : 'error'" :closable="false" style="margin-bottom:16px">
                  <template #title>
                    {{ replayResult.passed ? '回放通过' : '回放未通过' }}
                    <span v-if="replayResult.durationMs"> · 耗时 {{ replayResult.durationMs }}ms</span>
                  </template>
                  <div v-if="replayResult.errorMessage">{{ replayResult.errorMessage }}</div>
                </el-alert>

                <div v-if="replayResult.assertions?.length" class="section-label">断言结果</div>
                <div v-for="(a, i) in replayResult.assertions" :key="i" class="assertion-item">
                  <span class="assertion-icon" :style="{ color: assertionColor(a) }">{{ assertionIcon(a) }}</span>
                  <span class="assertion-rule">{{ a.rule }}</span>
                  <el-tag :type="a.level === 'HARD' ? 'danger' : 'warning'" size="small">{{ a.level }}</el-tag>
                  <div v-if="a.message" class="assertion-msg">{{ a.message }}</div>
                  <div v-if="a.expected || a.actual" class="assertion-detail">
                    <span v-if="a.expected">期望: {{ a.expected }}</span>
                    <span v-if="a.actual">实际: {{ a.actual }}</span>
                  </div>
                </div>

                <div v-if="replayResult.actualToolCalls?.length" style="margin-top:16px">
                  <div class="section-label">实际工具调用</div>
                  <pre class="json-block">{{ formatJson(replayResult.actualToolCalls) }}</pre>
                </div>

                <div v-if="replayResult.actualConclusion" style="margin-top:16px">
                  <div class="section-label">实际结论</div>
                  <pre class="json-block">{{ formatJson(replayResult.actualConclusion) }}</pre>
                </div>
              </template>
              <el-empty v-else description="尚未执行回放，点击上方按钮开始" />
            </el-tab-pane>
          </el-tabs>
        </template>
      </div>
    </el-drawer>
  </div>
</template>

<style scoped>
.replay-root {
  min-height: calc(100vh - 88px);
}
.main-tabs {
  min-height: 600px;
}
.main-tabs :deep(.el-tabs__content) {
  padding-left: 16px;
}
.tab-content {
  padding: 0 8px;
}
.tab-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 16px;
}
.tab-title {
  font-size: 18px;
  font-weight: 600;
  color: var(--el-text-color-primary);
  margin: 0;
}
.section-label {
  font-weight: 500;
  font-size: 13px;
  margin-bottom: 8px;
  color: var(--el-text-color-primary);
}
.text-block {
  background: var(--el-fill-color-light);
  border-radius: 6px;
  padding: 12px;
  font-size: 13px;
  line-height: 1.6;
  color: var(--el-text-color-regular);
  white-space: pre-wrap;
  word-break: break-word;
}
.turn-item {
  display: flex;
  align-items: flex-start;
  gap: 8px;
  margin-bottom: 8px;
  padding: 8px;
  background: var(--el-fill-color-lighter);
  border-radius: 6px;
}
.turn-text {
  font-size: 13px;
  color: var(--el-text-color-regular);
  flex: 1;
}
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
.tool-call-card {
  border: 1px solid var(--el-border-color);
  border-radius: 8px;
  padding: 12px 16px;
  margin-bottom: 12px;
  background: var(--el-fill-color-lighter);
}
.tool-call-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  font-weight: 500;
  margin-bottom: 8px;
  color: var(--el-text-color-primary);
}
.assertion-item {
  padding: 8px 12px;
  margin-bottom: 8px;
  border: 1px solid var(--el-border-color);
  border-radius: 6px;
  background: var(--el-fill-color-lighter);
}
.assertion-icon {
  font-weight: 700;
  margin-right: 8px;
}
.assertion-rule {
  font-weight: 500;
  margin-right: 8px;
}
.assertion-msg {
  font-size: 12px;
  color: var(--el-text-color-regular);
  margin-top: 4px;
}
.assertion-detail {
  font-size: 12px;
  color: var(--el-text-color-secondary);
  margin-top: 4px;
  display: flex;
  gap: 16px;
}
</style>

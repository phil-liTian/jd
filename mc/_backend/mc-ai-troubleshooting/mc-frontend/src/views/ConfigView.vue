<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { fetchConfigs, createConfig, updateConfig, disableConfig, detectTags } from '../api'

interface BizLogConfig {
  enabled?: boolean
  bizName: string
  indexPattern: string
}

interface TraceConfig {
  enabled?: boolean
  services?: ServiceInfo[]
}

interface CentralLogConfig {
  enabled?: boolean
  services?: CentralLogService[]
}

interface OperateLogConfig {
  enabled?: boolean
  bizId: string
}

interface ServiceInfo {
  systemId: string
  description: string
}

interface CentralLogService {
  appName: string
  description: string
}

interface BusinessConfig {
  id?: string
  businessCode: string
  businessName: string
  businessDescription: string
  keywords: string[]
  businessRulesMd: string
  difyDatasetId?: string
  bizLogConfig?: BizLogConfig | null
  traceConfig?: TraceConfig | null
  centralLogConfig?: CentralLogConfig | null
  operateLogConfig?: OperateLogConfig | null
  promptOverrides?: { systemPromptSuffix?: string }
  isEnabled?: boolean
  configVersion?: number
}

const configs = ref<BusinessConfig[]>([])
const loading = ref(false)
const searchText = ref('')
const statusFilter = ref('')
const drawerVisible = ref(false)
const isEditing = ref(false)
const activeTab = ref('basic')
const detectQuestion = ref('')
const detectResult = ref<{ detectedTags: string[]; matchedKeywords: Record<string, string[]> } | null>(null)

const svcForm = reactive<ServiceInfo>({ systemId: '', description: '' })
const elkForm = reactive<CentralLogService>({ appName: '', description: '' })

const form = reactive<BusinessConfig>({
  businessCode: '', businessName: '', businessDescription: '',
  keywords: [], businessRulesMd: '', difyDatasetId: '',
  bizLogConfig: { enabled: false, bizName: '', indexPattern: '' },
  traceConfig: { enabled: false, services: [] },
  centralLogConfig: { enabled: false, services: [] },
  operateLogConfig: { enabled: false, bizId: '' },
  promptOverrides: { systemPromptSuffix: '' },
})

const keywordInput = ref('')

onMounted(loadConfigs)

async function loadConfigs() {
  loading.value = true
  try {
    const res = await fetchConfigs()
    configs.value = res.data.items ?? []
  } finally {
    loading.value = false
  }
}

const filteredConfigs = () => configs.value.filter(c => {
  const matchText = !searchText.value ||
    c.businessName.includes(searchText.value) ||
    c.businessCode.includes(searchText.value)
  const matchStatus = !statusFilter.value ||
    (statusFilter.value === 'enabled' ? c.isEnabled : !c.isEnabled)
  return matchText && matchStatus
})

function resetForm() {
  Object.assign(form, {
    id: undefined, businessCode: '', businessName: '', businessDescription: '',
    keywords: [], businessRulesMd: '', difyDatasetId: '',
    bizLogConfig: { enabled: false, bizName: '', indexPattern: '' },
    traceConfig: { enabled: false, services: [] },
    centralLogConfig: { enabled: false, services: [] },
    operateLogConfig: { enabled: false, bizId: '' },
    promptOverrides: { systemPromptSuffix: '' },
  })
  Object.assign(svcForm, { systemId: '', description: '' })
  Object.assign(elkForm, { appName: '', description: '' })
}

function openCreate() {
  isEditing.value = false
  activeTab.value = 'basic'
  resetForm()
  drawerVisible.value = true
}

function openEdit(config: BusinessConfig) {
  isEditing.value = true
  activeTab.value = 'basic'
  const copy = JSON.parse(JSON.stringify(config)) as BusinessConfig
  copy.bizLogConfig = copy.bizLogConfig ?? { enabled: false, bizName: '', indexPattern: '' }
  copy.traceConfig = copy.traceConfig ?? { enabled: false, services: [] }
  copy.traceConfig.services = copy.traceConfig.services ?? []
  copy.centralLogConfig = copy.centralLogConfig ?? { enabled: false, services: [] }
  copy.centralLogConfig.services = copy.centralLogConfig.services ?? []
  copy.operateLogConfig = copy.operateLogConfig ?? { enabled: false, bizId: '' }
  copy.promptOverrides = copy.promptOverrides ?? { systemPromptSuffix: '' }
  Object.assign(form, copy)
  Object.assign(svcForm, { systemId: '', description: '' })
  Object.assign(elkForm, { appName: '', description: '' })
  drawerVisible.value = true
}

async function save() {
  if (!form.businessCode || !form.businessName) {
    ElMessage.warning('业务标识和名称为必填项'); return
  }
  // 开启标准插件时校验必填配置（与后端 BusinessConfigController.validatePlugins 一致）
  const pluginErr = validatePlugins()
  if (pluginErr) { ElMessage.warning(pluginErr); return }
  try {
    if (isEditing.value) {
      await updateConfig(form.businessCode, form)
    } else {
      await createConfig(form)
    }
    ElMessage.success('保存成功')
    drawerVisible.value = false
    loadConfigs()
  } catch (e: unknown) {
    const msg = (e as { response?: { data?: { error?: string } } }).response?.data?.error ?? '保存失败'
    ElMessage.error(msg)
  }
}

async function toggleEnable(config: BusinessConfig) {
  const action = config.isEnabled ? '禁用' : '启用'
  await ElMessageBox.confirm(`确认${action} [${config.businessName}]？`, '确认', { type: 'warning' })
  if (config.isEnabled) {
    await disableConfig(config.businessCode)
  } else {
    await updateConfig(config.businessCode, { isEnabled: true })
  }
  ElMessage.success(`${action}成功`)
  loadConfigs()
}

function addKeyword() {
  const k = keywordInput.value.trim()
  if (k && !form.keywords.includes(k)) form.keywords.push(k)
  keywordInput.value = ''
}
function removeKeyword(k: string) { form.keywords = form.keywords.filter(x => x !== k) }

function addService() {
  if (!svcForm.systemId) { ElMessage.warning('SystemId不能为空'); return }
  form.traceConfig!.services!.push({ ...svcForm })
  Object.assign(svcForm, { systemId: '', description: '' })
}
function removeService(idx: number) { form.traceConfig!.services!.splice(idx, 1) }

function addElkService() {
  if (!elkForm.appName) { ElMessage.warning('appName不能为空'); return }
  form.centralLogConfig!.services!.push({ ...elkForm })
  Object.assign(elkForm, { appName: '', description: '' })
}
function removeElkService(idx: number) { form.centralLogConfig!.services!.splice(idx, 1) }

async function doDetect() {
  if (!detectQuestion.value.trim()) return
  const res = await detectTags(detectQuestion.value)
  detectResult.value = res.data
}

/** 开启标准插件时校验必填配置；返回 null 表示通过，非空字符串为错误信息 */
function validatePlugins(): string | null {
  if (form.bizLogConfig?.enabled) {
    if (!form.bizLogConfig.bizName?.trim() || !form.bizLogConfig.indexPattern?.trim()) {
      return '启用业务日志时必须填写 bizName 和 indexPattern'
    }
  }
  if (form.traceConfig?.enabled) {
    if (!form.traceConfig.services?.length) {
      return '启用链路追踪时必须至少配置一个链路服务系统（traceConfig.services）'
    }
  }
  if (form.centralLogConfig?.enabled) {
    if (!form.centralLogConfig.services?.length) {
      return '启用集中式日志时必须至少配置一个 appName 系统（centralLogConfig.services）'
    }
  }
  if (form.operateLogConfig?.enabled) {
    if (!form.operateLogConfig.bizId?.trim()) {
      return '启用操作日志时必须填写业务ID（bizId）'
    }
  }
  return null
}
</script>

<template>
  <div>
    <div class="toolbar">
      <div style="display:flex;gap:12px;flex:1">
        <el-input v-model="searchText" placeholder="搜索业务名称/标识..." clearable style="width:240px" />
        <el-select v-model="statusFilter" placeholder="状态" clearable style="width:120px">
          <el-option label="已启用" value="enabled" />
          <el-option label="已禁用" value="disabled" />
        </el-select>
      </div>
      <el-button type="primary" @click="openCreate">+ 新增业务配置</el-button>
    </div>

    <el-table :data="filteredConfigs()" v-loading="loading" stripe border>
      <el-table-column label="业务名称" prop="businessName" />
      <el-table-column label="业务标识" prop="businessCode" width="140">
        <template #default="{ row }">
          <el-tag size="small">{{ row.businessCode }}</el-tag>
        </template>
      </el-table-column>
      <el-table-column label="业务日志索引" width="220">
        <template #default="{ row }">
          <span style="font-size:12px;color:var(--el-text-color-regular)">{{ row.bizLogConfig?.indexPattern || '—' }}</span>
        </template>
      </el-table-column>
      <el-table-column label="链路服务数" width="90">
        <template #default="{ row }">
          <el-tag type="info" size="small">{{ row.traceConfig?.services?.length ?? 0 }}</el-tag>
        </template>
      </el-table-column>
      <el-table-column label="状态" width="90">
        <template #default="{ row }">
          <el-tag :type="row.isEnabled ? 'success' : 'info'" size="small">
            {{ row.isEnabled ? '启用' : '禁用' }}
          </el-tag>
        </template>
      </el-table-column>
      <el-table-column label="操作" width="150">
        <template #default="{ row }">
          <el-button link type="primary" @click="openEdit(row)">编辑</el-button>
          <el-button link :type="row.isEnabled ? 'danger' : 'success'" @click="toggleEnable(row)">
            {{ row.isEnabled ? '禁用' : '启用' }}
          </el-button>
        </template>
      </el-table-column>
    </el-table>

    <!-- 业务标签识别测试 -->
    <el-card style="margin-top:20px">
      <template #header>业务标签识别测试</template>
      <el-input v-model="detectQuestion" placeholder="输入故障描述，测试能识别到哪些业务..." style="width:400px;margin-right:12px" />
      <el-button type="primary" @click="doDetect">识别</el-button>
      <div v-if="detectResult" style="margin-top:12px">
        <span>识别结果: </span>
        <el-tag v-for="tag in detectResult.detectedTags" :key="tag" style="margin-right:6px">{{ tag }}</el-tag>
        <div v-if="Object.keys(detectResult.matchedKeywords).length" style="margin-top:8px;font-size:13px;color:var(--el-text-color-regular)">
          <div v-for="(kws, tag) in detectResult.matchedKeywords" :key="tag">
            {{ tag }}: {{ kws.join('、') }}
          </div>
        </div>
      </div>
    </el-card>

    <!-- 业务配置抽屉 -->
    <el-drawer v-model="drawerVisible" :title="isEditing ? '编辑业务配置' : '新增业务配置'" size="700px">
      <el-tabs v-model="activeTab">

        <!-- Tab 1: 基本信息 -->
        <el-tab-pane label="基本信息" name="basic">
          <el-form label-width="120px" style="margin-top:16px">
            <el-form-item label="业务标识 *">
              <el-input v-model="form.businessCode" :disabled="isEditing" placeholder="如: coupon" />
            </el-form-item>
            <el-form-item label="业务名称 *">
              <el-input v-model="form.businessName" placeholder="如: 优惠券业务" />
            </el-form-item>
            <el-form-item label="业务描述">
              <el-input v-model="form.businessDescription" type="textarea" :rows="2" />
            </el-form-item>
            <el-form-item label="关键词">
              <div>
                <div style="display:flex;gap:8px;margin-bottom:8px">
                  <el-input v-model="keywordInput" placeholder="输入关键词后回车" style="width:200px"
                    @keyup.enter="addKeyword" />
                  <el-button @click="addKeyword">添加</el-button>
                </div>
                <el-tag v-for="k in form.keywords" :key="k" closable @close="removeKeyword(k)" style="margin:2px">{{ k }}</el-tag>
              </div>
            </el-form-item>
            <el-form-item label="知识库ID">
              <el-input v-model="form.difyDatasetId" placeholder="可选" />
            </el-form-item>
            <el-form-item label="业务规则文档">
              <el-input v-model="form.businessRulesMd" type="textarea" :rows="8"
                placeholder="Markdown格式，描述业务规则、错误码、排查要点..." />
            </el-form-item>
          </el-form>
        </el-tab-pane>

        <!-- Tab 2: 业务日志 -->
        <el-tab-pane label="业务日志" name="bizlog">
          <div style="margin:16px 0 8px;color:var(--el-text-color-regular);font-size:13px">
            业务日志接口地址全局统一，通过 bizName 和索引模式区分不同业务。
          </div>
          <el-form label-width="120px">
            <el-form-item label="启用业务日志">
              <el-switch v-model="form.bizLogConfig!.enabled"
                active-text="开启" inactive-text="关闭" />
              <span style="margin-left:12px;font-size:12px;color:var(--el-text-color-secondary)">关闭后调度层将硬拦截 biz_log 调用，不再发起请求</span>
            </el-form-item>
            <el-form-item label="业务名(bizName)">
              <el-input v-model="form.bizLogConfig!.bizName" placeholder="接入业务日志的定义的各业务的bizName如: coupon" />
            </el-form-item>
            <el-form-item label="索引模式">
              <el-input v-model="form.bizLogConfig!.indexPattern" placeholder="如: prod-biz-log-*coupon*" />
            </el-form-item>
          </el-form>
        </el-tab-pane>

        <!-- Tab 3: 链路追踪服务 -->
        <el-tab-pane label="链路追踪服务" name="trace">
          <div style="margin:16px 0 8px;color:var(--el-text-color-regular);font-size:13px">
            链路追踪接口地址全局统一，此处配置该业务涉及的系统列表，供 AI 分析链路时理解各系统职责。
          </div>
          <el-form label-width="120px" style="margin-bottom:12px">
            <el-form-item label="启用链路追踪">
              <el-switch v-model="form.traceConfig!.enabled"
                active-text="开启" inactive-text="关闭" />
              <span style="margin-left:12px;font-size:12px;color:var(--el-text-color-secondary)">关闭后调度层将硬拦截 trace 调用，不再发起请求</span>
            </el-form-item>
          </el-form>
          <el-table :data="form.traceConfig!.services" border size="small" style="margin-bottom:12px">
            <el-table-column label="SystemId" prop="systemId" width="260" />
            <el-table-column label="职责描述" prop="description" show-overflow-tooltip />
            <el-table-column label="" width="60">
              <template #default="{ $index }">
                <el-button link type="danger" size="small" @click="removeService($index)">删除</el-button>
              </template>
            </el-table-column>
          </el-table>
          <el-form label-width="90px" style="background:var(--el-fill-color-light);padding:12px;border-radius:6px">
            <div style="font-weight:500;margin-bottom:8px;font-size:13px">新增系统</div>
            <el-form-item label="SystemId *">
              <el-input v-model="svcForm.systemId" placeholder="如: park.service.mallcoo.cn" />
            </el-form-item>
            <el-form-item label="职责描述">
              <el-input v-model="svcForm.description" placeholder="该系统负责什么，何时关注它" />
            </el-form-item>
            <el-button type="primary" size="small" @click="addService">+ 添加</el-button>
          </el-form>
        </el-tab-pane>

        <!-- Tab 4: 集中式日志 -->
        <el-tab-pane label="集中式日志" name="elk">
          <div style="margin:16px 0 8px;color:var(--el-text-color-regular);font-size:13px">
            ELK 集中式日志接口地址全局统一，此处配置该业务涉及的系统 appName 列表，供 AI 检索日志时指定来源。
          </div>
          <el-form label-width="120px" style="margin-bottom:12px">
            <el-form-item label="启用集中式日志">
              <el-switch v-model="form.centralLogConfig!.enabled"
                active-text="开启" inactive-text="关闭" />
              <span style="margin-left:12px;font-size:12px;color:var(--el-text-color-secondary)">关闭后调度层将硬拦截 central_log 调用，不再发起请求</span>
            </el-form-item>
          </el-form>
          <el-table :data="form.centralLogConfig!.services" border size="small" style="margin-bottom:12px">
            <el-table-column label="appName" prop="appName" width="260" />
            <el-table-column label="职责描述" prop="description" show-overflow-tooltip />
            <el-table-column label="" width="60">
              <template #default="{ $index }">
                <el-button link type="danger" size="small" @click="removeElkService($index)">删除</el-button>
              </template>
            </el-table-column>
          </el-table>
          <el-form label-width="90px" style="background:var(--el-fill-color-light);padding:12px;border-radius:6px">
            <div style="font-weight:500;margin-bottom:8px;font-size:13px">新增系统</div>
            <el-form-item label="appName *">
              <el-input v-model="elkForm.appName" placeholder="log4j配置的appName,如:coupon-service" />
            </el-form-item>
            <el-form-item label="职责描述">
              <el-input v-model="elkForm.description" placeholder="该系统负责什么，何时关注它" />
            </el-form-item>
            <el-button type="primary" size="small" @click="addElkService">+ 添加</el-button>
          </el-form>
        </el-tab-pane>

        <!-- Tab 5: 操作日志 -->
        <el-tab-pane label="操作日志" name="operatelog">
          <div style="margin:16px 0 8px;color:var(--el-text-color-regular);font-size:13px">
            人工操作日志接口地址全局统一，通过业务ID（module）区分不同业务；默认关闭，需手动开启。
          </div>
          <el-form label-width="120px">
            <el-form-item label="启用操作日志">
              <el-switch v-model="form.operateLogConfig!.enabled"
                active-text="开启" inactive-text="关闭" />
              <span style="margin-left:12px;font-size:12px;color:var(--el-text-color-secondary)">关闭后调度层将硬拦截 operate_log 调用，不再发起请求</span>
            </el-form-item>
            <el-form-item label="业务ID(bizId)">
              <el-input v-model="form.operateLogConfig!.bizId" placeholder="操作日志的业务类型的ID" />
            </el-form-item>
          </el-form>
        </el-tab-pane>

        <!-- Tab 6: Prompt配置 -->
        <el-tab-pane label="Prompt配置" name="prompt">
          <el-form label-width="0" style="margin-top:16px">
            <div style="margin-bottom:6px;font-weight:500">系统提示词后缀</div>
            <div style="margin-bottom:8px;font-size:12px;color:var(--el-text-color-secondary)">追加到 Master System Prompt 末尾的业务专属说明（错误码、排查注意事项等）</div>
            <el-input v-model="form.promptOverrides!.systemPromptSuffix" type="textarea" :rows="8"
              placeholder="如：优惠券业务在节假日流量是平时的5倍，COUPON_LIMIT_EXCEEDED 表示超出发券上限..." />
          </el-form>
        </el-tab-pane>

      </el-tabs>

      <template #footer>
        <el-button @click="drawerVisible=false">取消</el-button>
        <el-button type="primary" @click="save">保存</el-button>
      </template>
    </el-drawer>
  </div>
</template>

<style scoped>
.toolbar { display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px; }
</style>

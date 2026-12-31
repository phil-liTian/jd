<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { fetchPlugins, createPlugin, updatePlugin, deletePlugin } from '../api'
import { useBusinessOptions } from '../composables/useBusinessOptions'

const { options: businessOptions, load: loadBusinessOptions } = useBusinessOptions()

interface ParamSpec {
  name: string
  description: string
  required: boolean
  type: string
}

interface ParsedOperation {
  name: string
  description: string
  method: string
  path: string
  fullUrl: string
}

interface ResponseSpec {
  successCodePath?: string
  successCodeValues?: string
  dataPath?: string
  errorMessagePath?: string
}

interface BusinessPlugin {
  id?: string
  pluginCode: string
  pluginName: string
  businessTag: string
  description: string
  // HTTP 调用（扁平字段）
  url: string
  method: string
  authType: string
  bearerToken?: string
  contentType?: string       // json | form | urlencoded
  timeoutSeconds?: number    // HTTP 超时秒数，默认 20
  requestTemplate?: string
  // 响应解析（可选）
  responseSpec?: ResponseSpec
  // 参数元数据
  params?: ParamSpec[]
  rawSchema?: string
  enabled: boolean
  createdAt?: string
  updatedAt?: string
}

const plugins = ref<BusinessPlugin[]>([])
const loading = ref(false)
const dialogVisible = ref(false)
const isEditing = ref(false)
const activeTab = ref('config')

const parsedOps = ref<ParsedOperation[]>([])
const selectedOp = ref<ParsedOperation | null>(null)
const parseError = ref('')

const newParam = reactive<ParamSpec>({ name: '', description: '', required: false, type: 'string' })

const form = reactive<BusinessPlugin>({
  pluginCode: '', pluginName: '', businessTag: '', description: '',
  url: '', method: 'POST', authType: 'cookie', bearerToken: '',
  contentType: 'json', timeoutSeconds: 20, requestTemplate: '',
  responseSpec: {},
  params: [],
  rawSchema: '', enabled: true,
})

onMounted(() => { loadPlugins(); loadBusinessOptions() })

async function loadPlugins() {
  loading.value = true
  try {
    const res = await fetchPlugins()
    plugins.value = res.data.items ?? []
  } finally {
    loading.value = false
  }
}

function resetForm() {
  Object.assign(form, {
    id: undefined,
    pluginCode: '', pluginName: '', businessTag: '', description: '',
    url: '', method: 'POST', authType: 'cookie', bearerToken: '',
    contentType: 'json', requestTemplate: '',
    responseSpec: {},
    params: [],
    rawSchema: '', enabled: true,
  })
  Object.assign(newParam, { name: '', description: '', required: false, type: 'string' })
  parsedOps.value = []
  selectedOp.value = null
  parseError.value = ''
  activeTab.value = 'config'
}

function openCreate() {
  isEditing.value = false
  resetForm()
  dialogVisible.value = true
}

function openEdit(p: BusinessPlugin) {
  isEditing.value = true
  const copy = JSON.parse(JSON.stringify(p)) as BusinessPlugin
  copy.url = copy.url ?? ''
  copy.method = copy.method ?? 'POST'
  copy.authType = copy.authType ?? 'cookie'
  copy.contentType = copy.contentType ?? 'json'
  copy.timeoutSeconds = copy.timeoutSeconds ?? 20
  copy.params = copy.params ?? []
  copy.responseSpec = copy.responseSpec ?? {}
  Object.assign(form, copy)
  Object.assign(newParam, { name: '', description: '', required: false, type: 'string' })
  parsedOps.value = []
  selectedOp.value = null
  parseError.value = ''
  if (form.rawSchema) parseSchema()
  activeTab.value = 'config'
  dialogVisible.value = true
}

function parseSchema() {
  parseError.value = ''
  parsedOps.value = []
  selectedOp.value = null
  if (!form.rawSchema?.trim()) { parseError.value = 'Schema 内容为空'; return }
  try {
    const schema = JSON.parse(form.rawSchema)
    const baseUrl = schema.servers?.[0]?.url?.replace(/\/$/, '') ?? ''
    const ops: ParsedOperation[] = []
    for (const [path, pathItem] of Object.entries(schema.paths ?? {})) {
      for (const [method, operation] of Object.entries(pathItem as Record<string, unknown>)) {
        if (!['get', 'post', 'put', 'delete', 'patch'].includes(method)) continue
        const op = operation as { operationId?: string; summary?: string; description?: string }
        ops.push({
          name: op.operationId ?? `${method.toUpperCase()} ${path}`,
          description: op.summary ?? op.description ?? '',
          method: method.toUpperCase(),
          path,
          fullUrl: baseUrl + path,
        })
      }
    }
    if (ops.length === 0) { parseError.value = '未在 Schema 中解析到任何接口操作'; return }
    parsedOps.value = ops
    ElMessage.success(`解析成功，共 ${ops.length} 个接口`)
    activeTab.value = 'tools'
  } catch (e) {
    parseError.value = 'JSON 解析失败：' + (e as Error).message
  }
}

function selectOperation(op: ParsedOperation) {
  selectedOp.value = op
  activeTab.value = 'config'

  try {
    const schema = JSON.parse(form.rawSchema ?? '')
    const pathItem = schema.paths?.[op.path] ?? {}
    const operation = pathItem[op.method.toLowerCase()] ?? {}

    // ---- 1. 解析 parameters[] ----
    const SYSTEM_PARAMS = ['mallid', 'mall_id', 'mp_session']   // 系统/鉴权参数，跳过
    const queryParts: string[] = []
    const extractedParams: ParamSpec[] = []

    for (const param of (operation.parameters ?? []) as Array<{
      name: string; in: string; required?: boolean; description?: string
      schema?: { type?: string }
    }>) {
      const nameLower = param.name.toLowerCase()
      if (param.in === 'cookie') continue                        // mp_session → authType=cookie
      if (SYSTEM_PARAMS.includes(nameLower)) {
        // 已知系统参数注入到 URL query string
        if (param.in === 'query') queryParts.push(`${param.name}=\${mallId}`)
        continue
      }
      if (param.in === 'query') {
        queryParts.push(`${param.name}=\${${param.name}}`)      // 其余 query param → pluginParams
      }
      extractedParams.push({
        name: param.name,
        description: param.description ?? (param.in === 'query' ? 'URL query 参数' : `${param.in} 参数`),
        required: param.required ?? false,
        type: param.schema?.type ?? 'string',
      })
    }

    // ---- 2. 自动推断 authType（cookie 参数 → cookie）----
    const hasCookieParam = (operation.parameters ?? []).some(
      (p: { in: string }) => p.in === 'cookie')
    if (hasCookieParam) form.authType = 'cookie'

    // ---- 3. 构建 URL（带 query string）----
    const qs = queryParts.length ? '?' + queryParts.join('&') : ''
    form.url = (op.fullUrl || op.path) + qs

    // ---- 4. 解析 requestBody：推断 contentType + 提取 body 参数 ----
    const rbContent: Record<string, unknown> = operation.requestBody?.content ?? {}
    const resolveRef = (ref: string): Record<string, unknown> => {
      const parts = ref.replace(/^#\//, '').split('/')
      // eslint-disable-next-line @typescript-eslint/no-explicit-any
      let node: any = schema
      for (const p of parts) node = node?.[p]
      return node ?? {}
    }

    const detectContentType = (keys: string[]) => {
      if (keys.includes('multipart/form-data'))                 return 'form'
      if (keys.includes('application/x-www-form-urlencoded')) return 'urlencoded'
      return 'json'
    }
    const ct = detectContentType(Object.keys(rbContent))
    form.method = op.method
    form.contentType = ct

    const mediaType = (rbContent['multipart/form-data']
      ?? rbContent['application/x-www-form-urlencoded']
      ?? rbContent['application/json']
      ?? Object.values(rbContent)[0] ?? {}) as Record<string, unknown>

    let bodySchema = (mediaType.schema ?? {}) as Record<string, unknown>
    if (bodySchema.$ref) bodySchema = resolveRef(bodySchema.$ref as string)

    if (bodySchema.properties) {
      // 显式 properties → 逐个提取
      const required: string[] = (bodySchema.required as string[]) ?? []
      for (const [name, prop] of Object.entries(bodySchema.properties as Record<string, Record<string, unknown>>)) {
        if (SYSTEM_PARAMS.includes(name.toLowerCase())) continue
        extractedParams.push({
          name,
          description: (prop.description as string) ?? '',
          required: required.includes(name),
          type: (prop.type as string) ?? 'string',
        })
      }
    } else if (bodySchema.additionalProperties) {
      // additionalProperties（动态 key）→ 从 examples 提取实际字段名
      const examples = (mediaType.examples ?? {}) as Record<string, { value?: Record<string, unknown> }>
      const seenKeys = new Set<string>()
      for (const ex of Object.values(examples)) {
        for (const key of Object.keys(ex.value ?? {})) {
          if (!SYSTEM_PARAMS.includes(key.toLowerCase()) && !seenKeys.has(key)) {
            seenKeys.add(key)
            extractedParams.push({ name: key, description: '', required: false, type: 'string' })
          }
        }
      }
    }

    if (extractedParams.length > 0) form.params = extractedParams

    // ---- 5. 解析 responses：用命名启发推断 responseSpec ----
    const SUCCESS_CODE_HINTS = ['code', 'errcode', 'errorcode', 'statuscode', 'm', 'ret', 'retcode', 'errno', 'resultcode']
    const DATA_HINTS        = ['data', 'd', 'result', 'results', 'records', 'list', 'items', 'content', 'payload', 'rows']
    const ERROR_MSG_HINTS   = ['message', 'msg', 'errmsg', 'errormessage', 'error', 'e', 'reason', 'errordesc', 'fail_msg', 'errorinfo']

    const respObj = (operation.responses?.['200'] ?? operation.responses?.['default'] ?? {}) as Record<string, unknown>
    const respContent = (respObj.content ?? {}) as Record<string, unknown>
    const respMediaType = (respContent['application/json'] ?? Object.values(respContent)[0] ?? {}) as Record<string, unknown>
    let respSchema = (respMediaType.schema ?? {}) as Record<string, unknown>
    if (respSchema.$ref) respSchema = resolveRef(respSchema.$ref as string)

    const respProps = respSchema.properties as Record<string, unknown> | undefined
    if (respProps) {
      const inferredSpec: ResponseSpec = {}
      for (const name of Object.keys(respProps)) {
        const nl = name.toLowerCase()
        if (!inferredSpec.successCodePath && SUCCESS_CODE_HINTS.includes(nl))  inferredSpec.successCodePath = name
        else if (!inferredSpec.dataPath && DATA_HINTS.includes(nl))            inferredSpec.dataPath = name
        else if (!inferredSpec.errorMessagePath && ERROR_MSG_HINTS.includes(nl)) inferredSpec.errorMessagePath = name
      }
      if (inferredSpec.successCodePath || inferredSpec.dataPath || inferredSpec.errorMessagePath) {
        form.responseSpec = inferredSpec
      }
    }

    const respHint = form.responseSpec?.successCodePath
      ? `，响应解析：successCode=${form.responseSpec.successCodePath}` +
        (form.responseSpec.dataPath ? ` data=${form.responseSpec.dataPath}` : '') +
        (form.responseSpec.errorMessagePath ? ` error=${form.responseSpec.errorMessagePath}` : '')
      : ''

    const hint = extractedParams.length > 0
      ? `已选择：${op.name}，自动填入 URL、Content-Type（${ct}）、${extractedParams.length} 个参数${respHint}`
      : `已选择：${op.name}，已填入 URL 和方法${respHint}`
    ElMessage.success(hint)
  } catch (e) {
    // schema 解析异常，只填 URL 和方法
    form.url = op.fullUrl || op.path
    form.method = op.method
    ElMessage.info(`已选择：${op.name}，已填入 URL 和方法`)
  }
}

function addParam() {
  if (!newParam.name.trim()) { ElMessage.warning('参数名不能为空'); return }
  form.params!.push({ ...newParam })
  Object.assign(newParam, { name: '', description: '', required: false, type: 'string' })
}
function removeParam(idx: number) { form.params!.splice(idx, 1) }

async function save() {
  if (!form.pluginCode || !form.pluginName) {
    ElMessage.warning('插件Code和名称为必填项'); return
  }
  if (!form.url) {
    ElMessage.warning('请求 URL 不能为空'); return
  }
  const payload = { ...form } as Record<string, unknown>
  try {
    if (isEditing.value) {
      await updatePlugin(form.pluginCode, payload)
    } else {
      await createPlugin(payload)
    }
    ElMessage.success('保存成功')
    dialogVisible.value = false
    loadPlugins()
  } catch (e: unknown) {
    const msg = (e as { response?: { data?: { error?: string } } }).response?.data?.error ?? '保存失败'
    ElMessage.error(msg)
  }
}

async function doDelete(p: BusinessPlugin) {
  await ElMessageBox.confirm(`确认删除插件 [${p.pluginName}]？此操作不可恢复。`, '确认', { type: 'warning' })
  await deletePlugin(p.pluginCode)
  ElMessage.success('已删除')
  loadPlugins()
}

async function toggleEnable(p: BusinessPlugin) {
  const action = p.enabled ? '禁用' : '启用'
  await ElMessageBox.confirm(`确认${action} [${p.pluginName}]？`, '确认', { type: 'warning' })
  await updatePlugin(p.pluginCode, { ...p, enabled: !p.enabled })
  ElMessage.success(`${action}成功`)
  loadPlugins()
}

const exampleSchema = `{
  "openapi": "3.0.0",
  "info": { "title": "车场绑定查询", "version": "1.0.0" },
  "servers": [{ "url": "https://m-t.mallcoo.cn" }],
  "paths": {
    "/api/park/UserQuery/GetUserBindCarInfo": {
      "post": {
        "operationId": "GetUserBindCarInfo",
        "summary": "查询用户绑车信息及无感支付签约状态",
        "requestBody": {
          "content": {
            "application/json": {
              "schema": {
                "type": "object",
                "properties": {
                  "MallID": { "type": "string" },
                  "PlateNo": { "type": "string" }
                },
                "required": ["MallID", "PlateNo"]
              }
            }
          }
        }
      }
    }
  }
}`
</script>

<template>
  <div>
    <div class="toolbar">
      <div style="font-size:13px;color:var(--el-text-color-regular)">
        专有插件是标准工具之外的业务专属扩展能力。通过直接配置 HTTP 接口，或粘贴 OpenAPI Schema 辅助填写。
      </div>
      <el-button type="primary" @click="openCreate">+ 新建插件</el-button>
    </div>

    <el-table :data="plugins" v-loading="loading" stripe border>
      <el-table-column label="插件Code" prop="pluginCode" width="240">
        <template #default="{ row }">
          <el-tag size="small" type="info">{{ row.pluginCode }}</el-tag>
        </template>
      </el-table-column>
      <el-table-column label="插件名称" prop="pluginName" width="160" />
      <el-table-column label="业务标识" prop="businessTag" width="100">
        <template #default="{ row }">
          <el-tag size="small">{{ row.businessTag || '—' }}</el-tag>
        </template>
      </el-table-column>
      <el-table-column label="能力描述" prop="description" show-overflow-tooltip />
      <el-table-column label="请求配置" width="220">
        <template #default="{ row }">
          <span style="font-size:12px;color:var(--el-text-color-regular)">
            <el-tag size="small" :type="row.method === 'GET' ? 'info' : 'warning'" style="margin-right:4px">{{ row.method || 'POST' }}</el-tag>
            <el-tag v-if="row.contentType && row.contentType !== 'json'" size="small" type="success" style="margin-right:4px">{{ row.contentType }}</el-tag>
            {{ row.url ? row.url.replace(/^https?:\/\/[^/]+/, '') : '—' }}
          </span>
        </template>
      </el-table-column>
      <el-table-column label="参数数" width="70">
        <template #default="{ row }">
          <el-tag type="info" size="small">{{ row.params?.length ?? 0 }}</el-tag>
        </template>
      </el-table-column>
      <el-table-column label="状态" width="80">
        <template #default="{ row }">
          <el-tag :type="row.enabled ? 'success' : 'info'" size="small">
            {{ row.enabled ? '启用' : '禁用' }}
          </el-tag>
        </template>
      </el-table-column>
      <el-table-column label="操作" width="160">
        <template #default="{ row }">
          <el-button link type="primary" @click="openEdit(row)">编辑</el-button>
          <el-button link :type="row.enabled ? 'warning' : 'success'" @click="toggleEnable(row)">
            {{ row.enabled ? '禁用' : '启用' }}
          </el-button>
          <el-button link type="danger" @click="doDelete(row)">删除</el-button>
        </template>
      </el-table-column>
    </el-table>

    <!-- 新建/编辑对话框 -->
    <el-dialog
      v-model="dialogVisible"
      :title="isEditing ? '编辑插件' : '新建插件'"
      width="860px"
      align-center
    >
      <!-- 基础信息 -->
      <div class="base-row">
        <el-form inline label-width="80px">
          <el-form-item label="插件Code *">
            <el-input v-model="form.pluginCode" :disabled="isEditing"
              placeholder="park-bind-info" style="width:220px" />
          </el-form-item>
          <el-form-item label="插件名称 *">
            <el-input v-model="form.pluginName" placeholder="如：绑车信息查询" style="width:180px" />
          </el-form-item>
          <el-form-item label="业务标识">
            <el-select v-model="form.businessTag" placeholder="选择业务" clearable filterable style="width:160px">
              <el-option v-for="b in businessOptions" :key="b.businessCode"
                         :label="b.businessName !== b.businessCode ? `${b.businessName} (${b.businessCode})` : b.businessCode"
                         :value="b.businessCode" />
            </el-select>
          </el-form-item>
        </el-form>
        <el-form label-width="80px">
          <el-form-item label="能力描述">
            <el-input v-model="form.description" type="textarea" :rows="2"
              placeholder="AI 在什么场景下应调用此插件，如：当用户反馈无感支付失败或绑定失败时调用" />
          </el-form-item>
        </el-form>
      </div>

      <el-tabs v-model="activeTab">

        <!-- Tab 1: 执行配置 -->
        <el-tab-pane label="执行配置" name="config">
          <el-form label-width="130px" style="margin-top:8px">

            <div class="section-title">鉴权方式</div>
            <el-form-item label="Authorization">
              <el-radio-group v-model="form.authType">
                <el-radio value="none">None</el-radio>
                <el-radio value="cookie">Cookie (mp_session)</el-radio>
                <el-radio value="bearer">Bearer Token</el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item v-if="form.authType === 'bearer'" label="Bearer Token">
              <el-input v-model="form.bearerToken" placeholder="sk-xxx" type="password" show-password />
            </el-form-item>

            <div class="section-title" style="margin-top:16px">请求配置</div>
            <el-form-item label="请求 URL *">
              <el-input v-model="form.url"
                placeholder="https://api.example.com/endpoint?mallID=${mallId}" />
              <div class="field-hint">URL 支持 <code>${mallId}</code> 变量插值，可将 mallId 注入 query string</div>
            </el-form-item>
            <el-form-item label="HTTP 方法">
              <el-radio-group v-model="form.method">
                <el-radio value="POST">POST</el-radio>
                <el-radio value="GET">GET</el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item v-if="form.method === 'POST'" label="Content-Type">
              <el-radio-group v-model="form.contentType">
                <el-radio value="json">JSON（application/json）</el-radio>
                <el-radio value="form">Form（multipart/form-data）</el-radio>
                <el-radio value="urlencoded">URLEncoded（x-www-form-urlencoded）</el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item label="超时（秒）">
              <el-input-number v-model="form.timeoutSeconds" :min="1" :max="120" :step="5" style="width:160px" />
              <span style="margin-left:8px;color:var(--el-text-color-secondary);font-size:13px">默认 20 秒，建议范围 5–120</span>
            </el-form-item>
            <el-form-item label="Request Template">
              <el-input
                v-model="form.requestTemplate"
                type="textarea" :rows="4"
                :placeholder="form.contentType === 'json' || form.method === 'GET'
                  ? '{&quot;MallID&quot;:&quot;${mallId}&quot;,&quot;PlateNo&quot;:&quot;${plateNo}&quot;}'
                  : '留空时直接将 pluginParams 作为表单字段发送'"
              />
              <div class="field-hint">
                <strong>系统自动注入：</strong><code>${mallId}</code> <code>${startTime}</code> <code>${endTime}</code>
                &nbsp;|&nbsp;
                <strong>业务参数（来自 pluginParams）：</strong>在下方「参数定义」中声明，如 <code>${plateNo}</code> <code>${userId}</code>
              </div>
            </el-form-item>

            <div class="section-title" style="margin-top:16px">响应解析（可选，留空则整体 JSON 直传 LLM）</div>
            <el-form-item label="成功码字段路径">
              <el-input v-model="form.responseSpec!.successCodePath" placeholder="如 m、code、data.status" />
              <div class="field-hint">接口返回 JSON 中表示业务成功/失败的字段路径（点分隔），如 <code>m</code></div>
            </el-form-item>
            <el-form-item label="成功码合法值">
              <el-input v-model="form.responseSpec!.successCodeValues" placeholder="如 1 或 0,200（逗号分隔多个值）" />
              <div class="field-hint">实际码不在此列表时视为业务失败，工具返回 blocked</div>
            </el-form-item>
            <el-form-item label="数据提取路径">
              <el-input v-model="form.responseSpec!.dataPath" placeholder="如 d、data.records、result（留空取整个响应）" />
              <div class="field-hint">成功时从此路径提取业务数据传给 LLM；支持对象和数组</div>
            </el-form-item>
            <el-form-item label="错误信息路径">
              <el-input v-model="form.responseSpec!.errorMessagePath" placeholder="如 e、message、data.errMsg" />
              <div class="field-hint">业务失败时从此路径提取错误描述，作为 blocked 原因告知 LLM</div>
            </el-form-item>
          </el-form>
        </el-tab-pane>

        <!-- Tab 2: 参数定义 -->
        <el-tab-pane name="params">
          <template #label>
            <span>
              参数定义
              <el-badge v-if="form.params?.length" :value="form.params.length" style="margin-left:4px" />
            </span>
          </template>
          <div class="section-desc">
            声明此插件通过 pluginParams 接收的业务参数。LLM 调用时会读取这些描述决定传什么值；
            必填参数缺失时工具自动返回 blocked，触发 ask_user 向运营补全。
          </div>
          <el-table :data="form.params" border size="small" style="margin-bottom:12px">
            <el-table-column label="参数名" prop="name" width="160" />
            <el-table-column label="描述" prop="description" show-overflow-tooltip />
            <el-table-column label="类型" prop="type" width="90" />
            <el-table-column label="必填" width="70">
              <template #default="{ row }">
                <el-tag :type="row.required ? 'danger' : 'info'" size="small">
                  {{ row.required ? '必填' : '可选' }}
                </el-tag>
              </template>
            </el-table-column>
            <el-table-column label="" width="60">
              <template #default="{ $index }">
                <el-button link type="danger" size="small" @click="removeParam($index)">删除</el-button>
              </template>
            </el-table-column>
          </el-table>
          <div class="add-param-form">
            <div style="font-weight:500;margin-bottom:8px;font-size:13px">添加参数</div>
            <el-form inline label-width="60px">
              <el-form-item label="参数名 *">
                <el-input v-model="newParam.name" placeholder="如 plateNo" style="width:140px" />
              </el-form-item>
              <el-form-item label="描述">
                <el-input v-model="newParam.description" placeholder="如：用户车牌号，必填" style="width:220px" />
              </el-form-item>
              <el-form-item label="类型">
                <el-select v-model="newParam.type" style="width:110px">
                  <el-option label="string" value="string" />
                  <el-option label="number" value="number" />
                  <el-option label="boolean" value="boolean" />
                </el-select>
              </el-form-item>
              <el-form-item label="必填">
                <el-switch v-model="newParam.required" />
              </el-form-item>
              <el-form-item>
                <el-button type="primary" size="small" @click="addParam">+ 添加</el-button>
              </el-form-item>
            </el-form>
          </div>
        </el-tab-pane>

        <!-- Tab 3: Schema（辅助填写） -->
        <el-tab-pane label="Schema（辅助）" name="schema">
          <div class="section-desc">
            粘贴 OpenAPI JSON Schema，解析后选择接口自动填入 URL 和方法。Schema 仅用于辅助填写，不参与运行时。
          </div>
          <div class="schema-header">
            <div style="display:flex;gap:8px">
              <el-button size="small" text type="primary" @click="form.rawSchema = exampleSchema; parseSchema()">示例</el-button>
              <el-button size="small" type="primary" @click="parseSchema">解析</el-button>
            </div>
          </div>
          <el-input
            v-model="form.rawSchema"
            type="textarea" :rows="14"
            placeholder='{"openapi":"3.0.0","servers":[{"url":"https://..."}],"paths":{...}}'
            class="schema-textarea"
          />
          <div v-if="parseError" class="parse-error">{{ parseError }}</div>
        </el-tab-pane>

        <!-- Tab 4: Available Tools -->
        <el-tab-pane name="tools">
          <template #label>
            <span>
              Available Tools
              <el-badge v-if="parsedOps.length" :value="parsedOps.length" style="margin-left:4px" />
            </span>
          </template>
          <div v-if="parsedOps.length === 0" class="empty-ops">
            请先在 Schema 页面粘贴 OpenAPI JSON 并点击「解析」
          </div>
          <el-table v-else :data="parsedOps" border size="small"
            :row-class-name="({ row }: { row: ParsedOperation }) => row === selectedOp ? 'selected-row' : ''">
            <el-table-column label="NAME" prop="name" width="220" show-overflow-tooltip />
            <el-table-column label="DESCRIPTION" prop="description" show-overflow-tooltip />
            <el-table-column label="METHOD" prop="method" width="80">
              <template #default="{ row }">
                <el-tag size="small" :type="row.method === 'GET' ? 'info' : 'warning'">{{ row.method }}</el-tag>
              </template>
            </el-table-column>
            <el-table-column label="PATH" prop="path" width="200" show-overflow-tooltip />
            <el-table-column label="" width="80">
              <template #default="{ row }">
                <el-button size="small" type="primary" link @click="selectOperation(row)">选用</el-button>
              </template>
            </el-table-column>
          </el-table>
        </el-tab-pane>

      </el-tabs>

      <template #footer>
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" @click="save">保存插件</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<style scoped>
.toolbar {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  margin-bottom: 16px;
  gap: 16px;
}
.base-row {
  background: var(--el-fill-color-light);
  border-radius: 6px;
  padding: 12px 12px 0;
  margin-bottom: 12px;
}
.section-title {
  font-size: 13px;
  font-weight: 600;
  color: var(--el-text-color-primary);
  margin-bottom: 8px;
  padding-bottom: 4px;
  border-bottom: 1px solid var(--el-border-color);
}
.section-desc {
  font-size: 13px;
  color: var(--el-text-color-regular);
  margin: 8px 0 12px;
}
.field-hint {
  font-size: 12px;
  color: var(--el-text-color-secondary);
  margin-top: 4px;
}
.field-hint code {
  background: var(--el-fill-color-light);
  padding: 1px 4px;
  border-radius: 3px;
  font-family: monospace;
  color: var(--el-text-color-regular);
  margin-right: 4px;
}
.add-param-form {
  background: var(--el-fill-color-light);
  border-radius: 6px;
  padding: 12px 12px 4px;
}
.schema-header {
  display: flex;
  justify-content: flex-end;
  margin-bottom: 8px;
}
.schema-textarea :deep(.el-textarea__inner) {
  font-family: 'Menlo', 'Monaco', 'Courier New', monospace;
  font-size: 12px;
  line-height: 1.6;
}
.parse-error {
  margin-top: 8px;
  color: #ef4444;
  font-size: 13px;
}
.empty-ops {
  padding: 40px;
  text-align: center;
  color: var(--el-text-color-secondary);
  font-size: 13px;
}
:deep(.selected-row) { background: var(--el-color-primary-light-9) !important; }
:deep(.selected-row td) { background: var(--el-color-primary-light-9) !important; }
</style>

import axios from 'axios'
import { useAuthStore } from '../stores/auth'

// nginx 在 /api/troubleshooting/ 做一层目录代理，剥前缀后转后端 /api/xxx：
//   /api/troubleshooting/api/auth/me → http://127.0.0.1:8080/api/auth/me
// 因此前端 baseURL = 目录代理前缀 + 后端 /api，所有环境统一，无需环境变量
const API_PREFIX = '/api/troubleshooting/api'

// 后端返回的 URL（如 sseUrl=/api/troubleshoot/events/xxx）补目录代理前缀
export function resolveApiUrl(url: string): string {
  return url.replace(/^\/api(?=\/|$)/, API_PREFIX)
}

const http = axios.create({
  baseURL: API_PREFIX,
  timeout: 30000,
  withCredentials: true, // 同源自动携带 mp_session cookie
})

// 请求拦截器：账号未绑商场时，用户手动输入的 mallId 通过 ?mallID= 注入业务请求
// 后端 CurrentUserResolver 优先取 URL mallID 参数
// 跳过：/auth/*（避免污染账号真实 mallId）、/audit（团队共享全量，不按商场隔离）
http.interceptors.request.use((config) => {
  const mallId = useAuthStore().effectiveMallId
  const url = config.url ?? ''
  if (mallId != null && !url.startsWith('/auth/') && !url.startsWith('/audit')) {
    config.params = { ...config.params, mallID: mallId }
  }
  return config
})

// 响应拦截器：mpuser LoginInterceptor 对未登录 XHR 返回 HTTP 200 + {m:1001|1002}（非 401、非重定向）
// 命中即视为鉴权失败，交由 auth store 跳 SSO 登录页
http.interceptors.response.use(
  (response) => {
    const data = response.data
    if (data && (data.m === 1001 || data.m === 1002)) {
      useAuthStore().handleAuthFailure()
      const err = new Error(data.e || '未登录')
      // 标记鉴权失败，供 doInit 与网络错误区分（网络错误无此标记）
      ;(err as Error & { authFailed?: boolean }).authFailed = true
      return Promise.reject(err)
    }
    return response
  },
  (error) => {
    if (error.response?.status === 401) {
      useAuthStore().handleAuthFailure()
    }
    return Promise.reject(error)
  }
)

// ---- Auth ----
export const fetchCurrentUser = () => http.get('/auth/me')

// ---- Troubleshoot ----
export const startTroubleshoot = (data: {
  question: string
  channelId?: string
  requestId?: string
  modelName?: string
  parentSessionId?: string
  images?: string[]
}) => http.post('/troubleshoot/start', data)

export const submitAnswer = (data: {
  taskId: string
  sessionId?: string
  answer: string
  channelId?: string
  images?: string[]
  modelName?: string
}) => http.post('/troubleshoot/answer', data)

/** 用户主动停止当前 ReAct Loop（SSE 保持，可继续追问） */
export const stopTroubleshoot = (data: {
  taskId: string
  sessionId?: string
  channelId?: string
}) => http.post('/troubleshoot/stop', data)

export const uploadImage = (file: File) => {
  const form = new FormData()
  form.append('file', file)
  return http.post('/troubleshoot/upload', form, {
    headers: { 'Content-Type': 'multipart/form-data' },
  })
}

export const submitFeedback = (data: {
  operationRecordId: string
  isPositive: boolean
  reason?: string
}) => http.post('/troubleshoot/feedback', data)

// ---- Faults ----
export const fetchFaults = (params: Record<string, unknown>) =>
  http.get('/faults', { params })

export const deprecateFault = (id: string) =>
  http.patch(`/faults/${id}/deprecate`)

// ---- Business Config ----
export const fetchConfigs = () => http.get('/config/business')
// 已启用业务轻量列表（{businessCode, businessName}），供业务下拉选择器使用
export const fetchEnabledBusinesses = () => http.get('/config/business/enabled').then(r => r.data)
export const createConfig = (data: Record<string, unknown>) =>
  http.post('/config/business', data)
export const updateConfig = (tag: string, data: Record<string, unknown>) =>
  http.put(`/config/business/${tag}`, data)
export const disableConfig = (tag: string) =>
  http.delete(`/config/business/${tag}`)
export const detectTags = (question: string) =>
  http.post('/config/business/detect', { question })

// ---- Chat Sessions (新会话/消息表) ----
export const listChatSessions = (params?: Record<string, unknown>) =>
  http.get('/chat/sessions', { params })

export const getChatMessages = (sessionId: string) =>
  http.get(`/chat/sessions/${sessionId}/messages`)

export const renameChatSession = (id: string, title: string) =>
  http.patch(`/chat/sessions/${id}`, { title })

export const deleteChatSession  = (id: string) => http.delete(`/chat/sessions/${id}`)

export const deleteChatMessage  = (id: string) => http.delete(`/chat/messages/${id}`)

// ---- Audit ----
export const fetchAuditLogs = (params: Record<string, unknown>) =>
  http.get('/audit', { params })

// ---- Replay Testing ----
export const fetchReplayFixtures = (params?: Record<string, unknown>) =>
  http.get('/replay/fixtures', { params })
export const fetchReplayFixture = (id: string) =>
  http.get(`/replay/fixtures/${id}`)
export const importReplayFixture = (data: Record<string, unknown>) =>
  http.post('/replay/fixtures/import', data)
export const importReplayFixtureFromRecord = (data: Record<string, unknown>) =>
  http.post('/replay/fixtures/import-from-record', data)
export const updateReplayFixture = (id: string, data: Record<string, unknown>) =>
  http.put(`/replay/fixtures/${id}`, data)
export const patchReplayFixtureStatus = (id: string, status: string) =>
  http.patch(`/replay/fixtures/${id}/status`, { status })
export const deleteReplayFixture = (id: string) =>
  http.delete(`/replay/fixtures/${id}`)
export const exportReplayFixture = (id: string) =>
  http.get(`/replay/fixtures/${id}/export`, { responseType: 'blob' })
export const replayFixtureSemi = (id: string) =>
  http.post(`/replay/fixtures/${id}/replay`)
export const fetchReplayImportCandidates = (params?: Record<string, unknown>) =>
  http.get('/replay/import-candidates', { params })

// ---- Plugins ----
export const fetchPlugins = () => http.get('/plugins')
export const createPlugin = (data: Record<string, unknown>) => http.post('/plugins', data)
export const updatePlugin = (code: string, data: Record<string, unknown>) =>
  http.put(`/plugins/${code}`, data)
export const deletePlugin = (code: string) => http.delete(`/plugins/${code}`)

// ---- Model Providers ----
export const fetchModelProviders = () => http.get('/model-providers')

// ---- User Preferences ----
export const fetchUserPreferences = () => http.get('/user/preferences').then(r => r.data)
export const updateUserPreferences = (p: { themeMode?: string; notificationEnabled?: boolean }) =>
  http.put('/user/preferences', p).then(r => r.data)

// ---- System Settings ----
export const fetchSystemSettings = () => http.get('/system/settings').then(r => r.data)
export const updateSystemSettings = (s: Record<string, any>) => http.put('/system/settings', s).then(r => r.data)

// ---- System Prompt（多模板：master_system_default / tools_guide_default，key 不传默认主模板） ----
export const fetchSystemPrompt = (key?: string) =>
  http.get('/system/prompt', { params: key ? { key } : undefined }).then(r => r.data)
export const updateSystemPrompt = (content: string, key?: string) =>
  http.put('/system/prompt', { content }, { params: key ? { key } : undefined }).then(r => r.data)
export const resetSystemPrompt = (key?: string) =>
  http.post('/system/prompt/reset', null, { params: key ? { key } : undefined }).then(r => r.data)

// ---- Prompt Debug（调试台分段预览） ----
export interface PromptPreviewBusiness {
  businessCode: string
  businessName: string
  systemPromptSuffix: string
  businessRulesMd: string
  enabledSources: string[]
  disabledSources: string[]
  plugins: { pluginCode: string; pluginName: string; description: string }[]
}
export interface PromptPreview {
  master: { key: string; content: string; customized: boolean }
  toolsGuide: { key: string; content: string; customized: boolean }
  currentTimeSection: string
  mergedSuffix: string
  enabledSourcesSection: string
  pluginSection: string
  businesses: PromptPreviewBusiness[]
  finalPrompt: string
  finalChars: number
  suffixOverBudget: boolean
}
export const fetchPromptPreview = (businessTags: string[]) =>
  http.get('/system/prompt/preview', {
    params: businessTags.length ? { businessTags: businessTags.join(',') } : undefined,
  }).then(r => r.data as PromptPreview)

// ---- Circuit Recovery ----
export const fetchCircuitStatus = (params: {
  channelId: string
  businessTag: string
  toolType: string
}) => http.get('/system/circuit/status', { params }).then(r => r.data)

export const resetCircuit = (data: {
  channelId: string
  businessTag: string
  toolType: string
  reason?: string
}) => http.post('/system/circuit/reset', data).then(r => r.data)


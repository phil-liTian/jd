import { ref, computed } from 'vue'
import { defineStore } from 'pinia'
import { useRoute } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import {
  listChatSessions, getChatMessages, renameChatSession, deleteChatSession,
} from '../api'

// 会话历史记录（与后端 mc_chat_session 对应，仅承载 UI 列表所需字段）
export interface HistoryRecord {
  id: string
  title: string
  faultCategory: string
  confidenceScore: number
  status: string
  createdAt: string
  updatedAt: string
  agentFeedback?: string  // 'good' | 'bad'，历史消息还原反馈状态用
}

// localStorage 持久化的会话快照键（TroubleshootView 的 save/restore 共用）
export const STORAGE_KEY = 'mc_chat_v4'

/**
 * 聊天区重置器：store 在 fetch **之前**回调，由 TroubleshootView 注册。
 * 职责：disconnect 旧 SSE / 清 taskId/sessionId/sseUrl/state/messages / router.replace(?id=)。
 * 必须在取数前执行，否则切换 A→B 时 A 的 SSE 仍连、taskId 仍指 A，B 视图追问会发到 A。
 */
type ChatResetter = (record: HistoryRecord) => void
/** 聊天区加载器：store 拉到历史消息后回调，由 TroubleshootView 注册。仅负责渲染 msgs。 */
type ChatLoader = (record: HistoryRecord, msgs: any[]) => void
/** 新建会话处理器：由 TroubleshootView 注册，负责 reset 聊天区为空白新会话 */
type NewChatHandler = () => void

/**
 * 会话历史共享 store（singleton）。
 *
 * 设计边界：
 * - 只管「会话列表 + activeHistId + openHist 取数+竞态保护 + 增删改查」。
 * - 聊天区状态（messages/taskId/sseUrl/state）归 TroubleshootView；
 *   store 通过 registerChatLoader / registerNewChatHandler 解耦「点列表项 → 聊天区 reset/render」。
 * - AppSidebar 与 TroubleshootView 共享同一 store 实例，跨组件点击历史项能触发聊天区加载。
 */
export const useChatSessionsStore = defineStore('chat-sessions', () => {
  const route = useRoute()

  // ─── 列表状态 ────────────────────────────────────
  const histRecords = ref<HistoryRecord[]>([])
  const activeHistId = ref<string | null>(null)
  // 竞态保护用 openHist 内的 per-call 局部常量 myId，不再用共享 ref（共享 ref 会被后续调用覆盖，守卫失效）

  // sidebar 折叠 / 历史分组展开（AppSidebar 消费）
  const collapsed = ref(false)
  const histOpen = ref(true)

  // 重命名弹窗（列表项菜单触发，弹窗本体由 AppSidebar 挂载，store 只持状态）
  const renameDialog = ref({ visible: false, id: '', title: '' })

  // ─── 聊天区 reset/load/new 回调（TroubleshootView onMounted 注册） ───
  const chatResetter = ref<ChatResetter | null>(null)
  const chatLoader = ref<ChatLoader | null>(null)
  const newChatHandler = ref<NewChatHandler | null>(null)
  function registerChatResetter(fn: ChatResetter)  { chatResetter.value = fn }
  function registerChatLoader(fn: ChatLoader)  { chatLoader.value = fn }
  function registerNewChatHandler(fn: NewChatHandler) { newChatHandler.value = fn }

  // ─── 分组（今天/昨天/一周内/30天内） ────────────────
  const groupedHist = computed(() => {
    const now = new Date()
    const today = new Date(now); today.setHours(0, 0, 0, 0)
    const yest = new Date(today); yest.setDate(today.getDate() - 1)
    const week = new Date(today); week.setDate(today.getDate() - 7)
    const month = new Date(today); month.setDate(today.getDate() - 30)

    const t: HistoryRecord[] = [], y: HistoryRecord[] = [],
          w: HistoryRecord[] = [], m: HistoryRecord[] = []

    for (const r of histRecords.value) {
      const d = new Date(r.updatedAt || r.createdAt)
      if (d >= today)      t.push(r)
      else if (d >= yest)  y.push(r)
      else if (d >= week)  w.push(r)
      else if (d >= month) m.push(r)
      // 超过 30 天不显示
    }
    const groups: { label: string; items: HistoryRecord[] }[] = []
    if (t.length) groups.push({ label: '今天',   items: t })
    if (y.length) groups.push({ label: '昨天',   items: y })
    if (w.length) groups.push({ label: '一周内', items: w })
    if (m.length) groups.push({ label: '30天内', items: m })
    return groups
  })

  // ─── 拉取列表 ────────────────────────────────────
  async function loadSessions() {
    try {
      const res = await listChatSessions({ page: 0, size: 60 })
      const items = res.data?.items ?? []
      histRecords.value = items.map((r: any) => ({
        id: r.id,
        title: r.title ?? '未命名',
        faultCategory: r.faultCategory ?? '',
        confidenceScore: r.confidenceScore ?? 0,
        status: r.status ?? '',
        agentFeedback: r.agentFeedback ?? '',
        createdAt: r.createdAt ?? '',
        updatedAt: r.updatedAt ?? '',
      }))
    } catch (e) {
      console.warn('load sessions failed', e)
    }
  }

  // ─── 打开历史会话 ────────────────────────────────
  // 顺序：先 reset（断开旧 SSE / 清 taskId/sessionId/sseUrl/state/messages / router.replace）→
  //      再 fetch（含 per-call myId 竞态保护）→ 再 chatLoader 渲染。
  // reset 必须在 fetch 之前，否则切 A→B 时 A 的 SSE 仍连、taskId 仍指 A，B 视图追问会发到 A。
  function openHist(record: HistoryRecord) {
    activeHistId.value = record.id
    // per-call 局部快照：永不被后续 openHist 调用覆盖，保证守卫有效
    const myId = record.id
    // 先 reset 聊天区（点击即断 SSE，不等取数返回）
    chatResetter.value?.(record)
    getChatMessages(record.id).then(res => {
      // 竞态保护：激活会话已变（用户切到别的会话）则丢弃本次陈旧响应
      if (activeHistId.value !== myId) return
      const msgs: any[] = res.data ?? []
      chatLoader.value?.(record, msgs)
    }).catch(() => {
      if (activeHistId.value !== myId) return
      // 取数失败：交回 chatLoader 用 title 兜底（传空 msgs，由 loader 决定兜底渲染）
      chatLoader.value?.(record, [])
    })
  }

  // ─── 请求新建会话 ────────────────────────────────
  // 由 AppSidebar「新建对话」按钮调用；具体 reset 由注册的 newChatHandler 完成。
  function requestNewChat() {
    newChatHandler.value?.()
  }

  // ─── 删除会话 ────────────────────────────────────
  // onDeleteActive：删除的恰是当前激活会话时，调用方需重置聊天区（newChat）
  async function deleteSession(
    record: HistoryRecord,
    onDeleteActive?: () => void,
  ) {
    try {
      await ElMessageBox.confirm(
        `确认删除该会话？\n"${record.title.slice(0, 40)}..."`,
        '删除确认',
        { type: 'warning', confirmButtonText: '删除', cancelButtonText: '取消',
          confirmButtonClass: 'el-button--danger' },
      )
    } catch { return }
    try {
      await deleteChatSession(record.id)
      histRecords.value = histRecords.value.filter(r => r.id !== record.id)
      if (activeHistId.value === record.id && onDeleteActive) onDeleteActive()
      ElMessage.success('已删除')
    } catch { ElMessage.error('删除失败') }
  }

  // ─── 重命名 ──────────────────────────────────────
  function startRename(record: HistoryRecord) {
    renameDialog.value = { visible: true, id: record.id, title: record.title }
  }

  async function confirmRename() {
    const { id, title } = renameDialog.value
    if (!title.trim()) return
    try {
      await renameChatSession(id, title.trim())
      const r = histRecords.value.find(x => x.id === id)
      if (r) r.title = title.trim()
      renameDialog.value.visible = false
      ElMessage.success('已重命名')
    } catch { ElMessage.error('重命名失败') }
  }

  // ─── URL ?id= 探测（restore 优先级判断用） ──────────
  function urlId(): string | undefined {
    return route.query.id as string | undefined
  }

  return {
    // state
    histRecords,
    activeHistId,
    collapsed,
    histOpen,
    renameDialog,
    groupedHist,
    // chat-loader 注册
    registerChatResetter,
    registerChatLoader,
    registerNewChatHandler,
    // methods
    loadSessions,
    openHist,
    requestNewChat,
    deleteSession,
    startRename,
    confirmRename,
    urlId,
  }
})

// ─── 向后兼容：旧 composable 名 ────────────────────────
// T8 调用方仍可能 import { useChatSessions }，转发到 store，避免破坏未迁移处。
export const useChatSessions = useChatSessionsStore

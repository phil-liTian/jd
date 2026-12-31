<script setup lang="ts">
import { ref, computed, watch, nextTick, onMounted, onUnmounted } from 'vue'
import { storeToRefs } from 'pinia'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import {
  ArrowDown, ArrowUp, CaretBottom, CaretRight, Delete,
  Paperclip, CircleCheckFilled,
  Remove, CircleCloseFilled, Loading, VideoPause,
  Edit, Fold, Expand, Clock, MoreFilled
} from '@element-plus/icons-vue'
import UserAvatar from '../components/UserAvatar.vue'
import ConclusionCard from '../components/ConclusionCard.vue'
import AskUserCard from '../components/AskUserCard.vue'
import { marked } from 'marked'
// breaks:true 将单个 \n 转为 <br>，让 ask_user 提问等含换行的纯文本正确换行展示
marked.setOptions({ gfm: true, breaks: true })
import { useSse, type SseEvent } from '../composables/useSse'
import { useChatSessionsStore, STORAGE_KEY, type HistoryRecord } from '../composables/useChatSessions'
import { startTroubleshoot, submitAnswer, stopTroubleshoot, uploadImage, submitFeedback,
         deleteChatMessage, fetchModelProviders, resolveApiUrl } from '../api'
import { useAuthStore } from '../stores/auth'

const auth   = useAuthStore()
const router = useRouter()
const route  = useRoute()

interface ModelProvider { code: string; name: string; models: string[] }
const modelProviders = ref<ModelProvider[]>([])
const selectedModel  = ref('')
const selectedModelLabel = computed(() => {
  for (const p of modelProviders.value) {
    const m = p.models.find(m => `${p.code}:${m}` === selectedModel.value)
    if (m) return `${p.name} / ${m}`
  }
  return selectedModel.value || '选择模型'
})

// ─── Types ─────────────────────────────────────────────────
interface PlanSource {
  source: string; businessTag: string
  status: 'waiting' | 'running' | 'success' | 'no_data' | 'error'; summary: string
}
interface ReasoningStep { type: string; label: string; detail: string; planSources?: PlanSource[] }
interface ConclusionData { faultCategory: string; confidenceScore: number; operationRecordId: string }
interface ChatMsg {
  id: number; role: 'user' | 'assistant'
  text: string; images?: string[]
  dbId?: string          // MongoDB message ID（从历史加载时有值，用于删除/刷新）
  reasoning: ReasoningStep[]; reasoningOpen: boolean
  conclusion?: ConclusionData; streaming: boolean; ts: number
  feedback?: 'positive' | 'negative'  // 点赞/点踩状态（互斥）
  isAskUser?: boolean  // ask_user 提问消息（推理中暂停向用户收集参数），无操作栏、与上文推理紧凑显示
}

// ─── Chat State ────────────────────────────────────────────
const messages    = ref<ChatMsg[]>([])
const inputText   = ref('')
const pendingImgs = ref<string[]>([])
const uploading   = ref(false)
const taskId      = ref('')
const sessionId   = ref('')
const sseUrl      = ref('')   // 完整 SSE URL（含 sessionId/channelId），用于重连
const chatBody    = ref<HTMLElement>()
let counter = 0, streamId = -1

type S = 'idle' | 'streaming' | 'ask_user' | 'waiting'
const state       = ref<S>('idle')
const askUserHint = ref<{ inputType: string; options: string[] } | null>(null)
const hasMessages  = computed(() => messages.value.length > 0)
/** 当前仍在等待回答的 ask_user 消息 id（仅最新一条可点快捷回复） */
const activeAskUserMsgId = computed(() => {
  if (state.value !== 'ask_user') return null
  for (let i = messages.value.length - 1; i >= 0; i--) {
    if (messages.value[i].isAskUser) return messages.value[i].id
  }
  return null
})

// ─── 会话历史（共享 store） ────────────────────────────────
// 列表 / 激活高亮 / 加载-重命名-删除 / openHist 取数+竞态保护均在 store；
// 聊天区状态（messages/taskId/sseUrl/state）仍归本组件，故 save/restore/newChat 留在此处。
// 通过 registerChatLoader / registerNewChatHandler 把「点历史项 → 聊天区 reset+渲染」解耦给 store。
const sessions = useChatSessionsStore()
// state 用 storeToRefs 解构保持响应式（ref）；方法直接从 store 取（actions 无需 ref 包装）
const { histRecords, activeHistId, collapsed, histOpen, groupedHist, renameDialog } = storeToRefs(sessions)
const { loadSessions, openHist, startRename, confirmRename, deleteSession } = sessions

// 历史项右键菜单：重命名 / 删除（委托 store action）
function handleHistMenu(cmd: string, r: HistoryRecord) {
  if (cmd === 'rename') startRename(r)
  else if (cmd === 'delete') deleteSession(r)
}

// 消息 hover 高亮
const hoveredMsgId = ref<number | null>(null)
const placeholder = computed(() => {
  if (state.value === 'streaming') return 'AI 正在分析中...'
  if (state.value === 'ask_user')  return '回答 AI 的问题，Enter 发送'
  if (state.value === 'waiting')   return '继续提问，Enter 发送...'
  return '描述业务故障，Enter 发送...'
})
const canSend = computed(() =>
  state.value !== 'streaming' &&
  inputText.value.trim().length > 0
)
/** streaming 时右侧为可点停止键；其余状态走发送 */
const actionIcon = computed(() => state.value === 'streaming' ? VideoPause : ArrowUp)
const actionDisabled = computed(() =>
  state.value === 'streaming' ? false : !canSend.value
)
const curMsg = () => messages.value.find(m => m.id === streamId)

// ─── SSE ───────────────────────────────────────────────────
const { connected, connect, disconnect } = useSse(handleEvent)

function handleEvent(ev: SseEvent) {
  const p   = ev.payload as Record<string, unknown>
  const cur = curMsg()
  switch (ev.eventType) {
    case 'MEMORY_LOAD':  addStep(cur, ev.eventType, '加载知识库', ev.message); break
    case 'LOOP_ROUND':   addStep(cur, ev.eventType, `第 ${p ?? ''} 轮推理`, ''); break
    case 'TEXT_DELTA':
      // 用户已点停止（streamId 清空）后忽略迟到增量，避免覆盖「已停止」文案
      if (cur && state.value === 'streaming') cur.text = (cur.text ?? '') + ((p.delta as string) ?? '')
      break
    case 'THOUGHT':
      if (cur && state.value === 'streaming') cur.text = ''  // 中间轮 token 归推理面板，清空流式区
      addStep(cur, ev.eventType, '推理过程', (p.thought as string) ?? ev.message); break
    case 'PLAN': {
      if (state.value !== 'streaming') break
      const srcs = ev.payload as unknown as Array<Record<string,string>>
      addStep(cur, 'PLAN', `并行查询 ${srcs.length} 个数据源`, '', srcs.map(s => ({
        source: s.source??'', businessTag: s.businessTag??'', status: 'waiting', summary:'',
      }))); break
    }
    case 'SUB_AGENT_RUNNING': {
      const plan = [...(cur?.reasoning??[])].reverse().find(r=>r.type==='PLAN')
      const e = plan?.planSources?.find(s=>s.source===p.source as string)
      if (e) e.status = 'running'; break
    }
    case 'SUB_AGENT_COMPLETE': {
      const plan = [...(cur?.reasoning??[])].reverse().find(r=>r.type==='PLAN')
      const e = plan?.planSources?.find(s=>s.source===p.source as string)
      if (e) {
        const sc = p.statusCode as string
        e.status = sc==='success'?'success': sc==='no_data'?'no_data':'error'
        e.summary = (p.summary as string)??''
      }; break
    }
    case 'OBSERVATION': addStep(cur, ev.eventType, `${p.tool??''} 查询结果`, (p.summary as string)??''); break
    case 'CONFLICTS': {
      // 交叉验证结果：payload 为冲突描述列表，追加为推理步骤展示
      const list = Array.isArray(ev.payload) ? (ev.payload as string[]) : []
      addStep(cur, 'CONFLICTS', '交叉验证', list.length ? list.join('\n') : '无冲突')
      break
    }
    case 'ASK_USER': {
      if (cur) { cur.streaming=false; cur.reasoningOpen=false; streamId=-1 }
      messages.value.push({ id:counter++, role:'assistant',
        text:(p.question as string)??ev.message,
        reasoning:[], reasoningOpen:false, streaming:false, ts:Date.now(), isAskUser:true })
      askUserHint.value = { inputType:(p.inputType as string)??'text', options:(p.options as string[])??[] }
      state.value = 'ask_user'; break
    }
    case 'CONCLUSION': {
      // 已停止时忽略迟到结论，避免覆盖「已停止生成」
      if (state.value !== 'streaming') break
      if (cur) {
        // TEXT_DELTA 已实时流式写入 cur.text；conclusionText 作为兜底
        if (!cur.text) cur.text = (p.conclusionText as string) ?? ev.message
        cur.conclusion = {
          faultCategory: (p.faultCategory as string) ?? '未知分类',
          confidenceScore: (p.confidenceScore as number) ?? 0,
          operationRecordId: (p.operationRecordId as string) ?? '',
        }
        cur.streaming = false; cur.reasoningOpen = false; streamId = -1
      }; break
    }
    case 'IDLE':
      state.value = 'waiting'
      loadHist()   // 刷新列表，拿到最新 faultCategory / updatedAt
      break
    case 'STALLED': case 'ERROR':
      if (cur) {
        // 用户停止可能已乐观写过文案，保留已有内容，仅空气泡时用服务端 message
        if (!cur.text) cur.text = ev.message
        cur.streaming = false
        streamId = -1
      }
      state.value = taskId.value ? 'waiting' : 'idle'
      // ERROR 后不主动断开 SSE：错误是可恢复的，保持连接让用户可直接重试
      // STALLED 同理，由组件卸载或用户新建对话时触发 disconnect()
      break
  }
  scrollBottom(); save()
}
function addStep(msg:ChatMsg|undefined, type:string, label:string, detail:string, planSources?:PlanSource[]) {
  if (!msg) return
  msg.reasoning.push({ type, label, detail, planSources })
}

// ─── Send ──────────────────────────────────────────────────
async function send() {
  const text = inputText.value.trim()
  const imgs = [...pendingImgs.value]
  if (!text) { ElMessage.warning('请输入问题描述'); return }
  if (state.value === 'streaming') return

  pushUser(text, imgs)
  inputText.value=''; pendingImgs.value=[]; askUserHint.value=null

  if (state.value === 'ask_user') {
    state.value='streaming'; pushAi()
    await submitAnswer({ taskId:taskId.value, sessionId:sessionId.value, answer:text })
  } else if (state.value === 'idle') {
    // 续聊历史时 parentSessionId = activeHistId，否则为新会话
    const parentId = activeHistId.value ?? undefined
    activeHistId.value = null        // 清除历史高亮
    state.value = 'streaming'
    try {
      const res = await startTroubleshoot({
        question: text, modelName: selectedModel.value,
        ...(imgs.length ? { images: imgs } : {}),
        ...(parentId ? { parentSessionId: parentId } : {}),
      })
      taskId.value = res.data.taskId; sessionId.value = res.data.sessionId
      // 使用真实写入的 chatSessionId（续聊时=parentId，新建时=taskId）
      const chatSid = parentId ?? res.data.taskId
      // 乐观更新 histRecords（移到今天 or 新增）
      const now = new Date().toISOString()
      const existing = histRecords.value.find(r => r.id === chatSid)
      if (existing) {
        existing.updatedAt = now
        histRecords.value = [existing, ...histRecords.value.filter(r => r.id !== chatSid)]
      } else {
        histRecords.value.unshift({ id: chatSid, title: text.slice(0,50), faultCategory: '', confidenceScore: 0, status: 'ongoing', createdAt: now, updatedAt: now })
      }
      activeHistId.value = chatSid
      router.replace('/troubleshoot?id=' + chatSid)
      pushAi(); sseUrl.value = res.data.sseUrl; connect(resolveApiUrl(res.data.sseUrl))
    } catch { state.value = 'idle'; ElMessage.error('启动失败，请重试') }
  } else if (state.value === 'waiting') {
    state.value='streaming'; pushAi()
    try {
      // SSE 断开时先重连（使用完整 URL，含 sessionId/channelId），再提交；
      // 必须套 resolveApiUrl 把 /api/... 改写为 /api/troubleshooting/api/... 以匹配代理规则，否则 404
      if (!connected.value && sseUrl.value) {
        try { await connect(resolveApiUrl(sseUrl.value)) }
        catch {
          messages.value.pop(); state.value='waiting'
          ElMessage.warning('连接已断开，请刷新页面重试')
          return
        }
      }
      const res = await submitAnswer({ taskId:taskId.value, sessionId:sessionId.value, answer:text, images:imgs, modelName: selectedModel.value })
      // 服务端告知 SSE 已断开（sink 不存在且无法重建）→ 恢复状态让用户重试
      if (res?.data?.success === false) {
        messages.value.pop(); state.value='waiting'
        ElMessage.warning(res.data.message || '发送失败，SSE 连接已断开，请刷新重试')
      }
    } catch { messages.value.pop(); state.value='waiting'; ElMessage.error('发送失败，请重试') }
  }
}
async function quickReply(opt: string) { inputText.value=opt; await send() }
function onEnter(e:KeyboardEvent) {
  if (e.shiftKey) return
  e.preventDefault()
  if (state.value === 'streaming') return
  send()
}

/** 用户点击停止：通知后端取消 Loop，乐观收尾 UI（SSE ERROR+IDLE 会再次对齐） */
async function stopGeneration() {
  if (state.value !== 'streaming') return
  const tid = taskId.value
  if (tid) {
    try {
      await stopTroubleshoot({ taskId: tid, sessionId: sessionId.value || undefined })
    } catch {
      // 网络失败仍做本地收尾，避免按钮卡死；后端可能仍在跑，用户可刷新
      ElMessage.warning('停止请求失败，请稍后重试')
    }
  }
  const cur = curMsg()
  if (cur) {
    if (!cur.text) cur.text = '已停止生成'
    else if (!cur.text.includes('已停止')) cur.text += '\n\n（已停止生成）'
    cur.streaming = false
    streamId = -1
  }
  state.value = tid ? 'waiting' : 'idle'
  save()
}

function onActionClick() {
  if (state.value === 'streaming') stopGeneration()
  else send()
}
function pushUser(text:string, imgs:string[]) {
  messages.value.push({ id:counter++, role:'user', text,
    images:imgs.length?imgs:undefined, reasoning:[], reasoningOpen:false, streaming:false, ts:Date.now() })
  scrollBottom()
}
function pushAi() {
  const m:ChatMsg = { id:counter++, role:'assistant', text:'',
    reasoning:[], reasoningOpen:true, streaming:true, ts:Date.now() }
  messages.value.push(m); streamId=m.id; scrollBottom()
}

// ─── History ───────────────────────────────────────────────
function newChat() {
  disconnect(); messages.value=[]; taskId.value=''; sessionId.value=''; sseUrl.value=''
  state.value='idle'; askUserHint.value=null; activeHistId.value=null
  localStorage.removeItem(STORAGE_KEY)
  router.replace('/troubleshoot')
}

// 拉取会话列表（IDLE 后刷新 / onMounted 初始化均调用）
async function loadHist() { await loadSessions() }

// ─── 消息删除 / 刷新 ──────────────────────────────────
async function deleteMsg(msg: ChatMsg) {
  if (msg.dbId) {
    try { await deleteChatMessage(msg.dbId) } catch { /* 静默失败，UI 仍删除 */ }
  }
  messages.value = messages.value.filter(m => m.id !== msg.id)
}

/** 刷新（重新回答）：删除该 AI 消息，自动重发前一条用户问题 */
async function refreshMsg(msg: ChatMsg) {
  const idx = messages.value.findIndex(m => m.id === msg.id)
  if (idx < 0) return
  // 找前一条用户消息
  const prevUser = [...messages.value].slice(0, idx).reverse().find(m => m.role === 'user')
  if (!prevUser) return

  await deleteMsg(msg)
  // 预填输入框，触发重新发送
  inputText.value = prevUser.text
  pendingImgs.value = prevUser.images ? [...prevUser.images] : []
  await send()
}

// ─── Persistence ───────────────────────────────────────────
// STORAGE_KEY 由 useChatSessions 导出，save/restore 共用；activeHistId 同为 composable 的共享 ref
function save() {
  if (!messages.value.length) return
  try {
    localStorage.setItem(STORAGE_KEY, JSON.stringify({
      messages: messages.value.map(m=>({...m, streaming:false, reasoningOpen:false})),
      taskId:taskId.value, sessionId:sessionId.value, sseUrl:sseUrl.value,
      sessionState: state.value==='streaming'?'waiting':state.value,
      model: selectedModel.value,
      activeHistId: activeHistId.value,
    }))
  } catch {}
}
function restore(): boolean {
  const urlId = route.query.id as string | undefined
  try {
    const raw = localStorage.getItem(STORAGE_KEY)
    if (!raw) return false
    const d = JSON.parse(raw)
    if (!d.messages?.length) return false
    // If URL has id, only restore from cache when it matches (avoids loading a different session)
    if (urlId && d.activeHistId !== urlId) return false
    messages.value = d.messages.map((m:any)=>({...m, id:counter++, streaming:false, reasoningOpen:false}))
    taskId.value=d.taskId??''; sessionId.value=d.sessionId??''; sseUrl.value=d.sseUrl??''
    state.value=d.sessionState??'idle'
    if (d.model) selectedModel.value=d.model
    if (d.activeHistId) activeHistId.value=d.activeHistId
    return true
  } catch { localStorage.removeItem(STORAGE_KEY); return false }
}
watch(messages, save, { deep:true })

// ─── Misc ──────────────────────────────────────────────────
async function handleUpload(file:File) {
  uploading.value=true
  try { const r=await uploadImage(file); if(r.data.url) pendingImgs.value.push(r.data.url) }
  catch { ElMessage.error('图片上传失败') } finally { uploading.value=false }
  return false
}
// ─── Feedback dialog ──────────────────────────────────
const feedbackDialog = ref({ visible: false, operationRecordId: '' })
const feedbackReason = ref('')

async function doFeedback(msg: ChatMsg, positive: boolean) {
  if (!msg.conclusion) return
  const newState: 'positive' | 'negative' = positive ? 'positive' : 'negative'
  if (msg.feedback === newState) return  // 已选中，不重复提交
  // 无 operationRecordId（旧数据）→ 仅本地记录，不调 API
  if (!msg.conclusion.operationRecordId) {
    msg.feedback = newState
    ElMessage.success('感谢反馈！')
    return
  }
  if (!positive) {
    feedbackDialog.value = { visible: true, operationRecordId: msg.conclusion.operationRecordId }
    feedbackReason.value = ''
    return
  }
  try {
    await submitFeedback({ operationRecordId: msg.conclusion.operationRecordId, isPositive: true })
    msg.feedback = 'positive'
    ElMessage.success('感谢反馈！')
  } catch { ElMessage.error('提交失败') }
}

async function submitNegativeFeedback() {
  try {
    await submitFeedback({
      operationRecordId: feedbackDialog.value.operationRecordId,
      isPositive: false,
      reason: feedbackReason.value,
    })
    const msg = messages.value.find(m => m.conclusion?.operationRecordId === feedbackDialog.value.operationRecordId)
    if (msg) msg.feedback = 'negative'
    ElMessage.success('已记录！')
  } catch { ElMessage.error('提交失败') }
  feedbackDialog.value.visible = false
}
function scrollBottom() { nextTick(()=>{ if(chatBody.value) chatBody.value.scrollTop=chatBody.value.scrollHeight }) }
function srcIcon(s:string) {
  return ({waiting:null,running:Loading,success:CircleCheckFilled,no_data:Remove,error:CircleCloseFilled} as any)[s]
}
function srcClass(s:string) {
  return ({waiting:'src-wait',running:'src-run',success:'src-ok',no_data:'src-empty',error:'src-err'} as any)[s]??''
}
function fmtTime(iso:string) {
  if (!iso) return ''
  const d=new Date(iso), now=new Date()
  const h=String(d.getHours()).padStart(2,'0'), m=String(d.getMinutes()).padStart(2,'0')
  const sameDay = d.toDateString()===now.toDateString()
  return sameDay ? `${h}:${m}` : `${d.getMonth()+1}/${d.getDate()} ${h}:${m}`
}

onMounted(async () => {
  // 注册聊天区 resetter：store.openHist 在 fetch 之前回调，断开旧 SSE + 清聊天态 + URL 同步。
  // 必须在取数前执行，否则切 A→B 时 A 的 SSE 仍连、taskId 仍指 A，B 视图追问会发到 A。
  sessions.registerChatResetter((record) => {
    disconnect()
    taskId.value = ''; sessionId.value = ''; sseUrl.value = ''
    state.value = 'idle'; askUserHint.value = null
    messages.value = []
    router.replace('/troubleshoot?id=' + record.id)
  })
  // 注册聊天区加载器：store.openHist 取到消息后回调此函数，负责渲染历史消息（含 conclusion/feedback 还原）；
  // msgs 为空（历史空或取数失败）时用 title 兜底一条用户消息。
  sessions.registerChatLoader((rec, msgs) => {
    if (msgs.length) {
      messages.value = msgs.map((m:any) => ({
        id: counter++, role: m.role,
        text: m.text ?? '',
        dbId: m.id,
        images: m.images?.length ? m.images : undefined,
        reasoning: [], reasoningOpen: false, streaming: false,
        ts: new Date(m.createdAt).getTime(),
        conclusion: (m.isConclusion || m.conclusion) ? {
          faultCategory: m.faultCategory ?? rec.faultCategory ?? '',
          confidenceScore: m.confidenceScore ?? rec.confidenceScore ?? 0,
          operationRecordId: m.operationRecordId ?? '',
        } : undefined,
        feedback: (m.isConclusion || m.conclusion)
          ? (rec.agentFeedback === 'good' ? 'positive' : rec.agentFeedback === 'bad' ? 'negative' : undefined)
          : undefined,
      }))
    } else {
      messages.value = [{ id:counter++, role:'user', text:rec.title,
        reasoning:[], reasoningOpen:false, streaming:false, ts:new Date(rec.createdAt).getTime() }]
    }
    scrollBottom()
  })
  // 注册新建会话处理器：AppSidebar「新建对话」按钮触发
  sessions.registerNewChatHandler(() => newChat())

  const restored = restore()
  // 拉取模型供应商列表，未从历史恢复时用接口返回的 default 初始化
  try {
    const { data } = await fetchModelProviders()
    modelProviders.value = data.providers ?? []
    if (!selectedModel.value) selectedModel.value = data.default ?? ''
  } catch (e) {
    console.warn('fetchModelProviders failed', e)
  }
  // 页面切走再回来时 SSE 已断开，提前重连避免再次发消息时的竞态
  if (restored && sseUrl.value && taskId.value) connect(resolveApiUrl(sseUrl.value))
  await loadHist()
  const urlId = route.query.id as string | undefined
  if (urlId && !restored) {
    // Only load from API if not already restored from cache (handles mid-stream refresh)
    const found = histRecords.value.find(r => r.id === urlId)
    const dummy: HistoryRecord = found ?? { id: urlId, title: '', faultCategory: '', confidenceScore: 0, status: '', createdAt: '', updatedAt: '' }
    sessions.openHist(dummy)
  } else if (restored && activeHistId.value) {
    // Validate that the restored session still exists (handles external deletion, e.g. from RecordsView)
    const exists = histRecords.value.some(r => r.id === activeHistId.value)
    if (!exists) newChat()
  }
  scrollBottom()
})
onUnmounted(disconnect)

function openImg(url: string) { window.open(url) }

// SSE 断线时：若仍在 streaming 状态，自动退出并显示提示，用户可直接继续追问触发重连
watch(connected, (val) => {
  if (!val && state.value === 'streaming') {
    const cur = curMsg()
    if (cur) { cur.text = '连接中断，请重新发送消息继续对话'; cur.streaming = false; streamId = -1 }
    state.value = 'waiting'
  }
})
</script>

<template>
  <div class="page">

    <!-- ═══════════════ 左侧边栏 ═══════════════ -->
    <aside :class="['sidebar', collapsed && 'collapsed']">

      <!-- Logo + 折叠 -->
      <div class="sb-top">
        <div v-if="!collapsed" class="logo">
          <span>排障助手</span>
        </div>
        <el-tooltip :content="collapsed?'展开':'收起'" placement="right">
          <el-button :icon="collapsed?Expand:Fold" text circle size="small" @click="collapsed=!collapsed" />
        </el-tooltip>
      </div>

      <!-- 新建对话 -->
      <div class="sb-new">
        <el-tooltip content="新建对话" placement="right" :disabled="!collapsed">
          <el-button
            :class="['new-btn', collapsed&&'new-mini']"
            :icon="Edit"
            @click="newChat"
          ><span v-if="!collapsed">新建对话</span></el-button>
        </el-tooltip>
      </div>

      <!-- 历史会话（可折叠 tab，撑满剩余空间并滚动） -->
      <div v-if="!collapsed" class="sb-hist-wrap">
        <button class="hist-tab" @click="histOpen=!histOpen">
          <el-icon :size="12"><Clock /></el-icon>
          <span>历史会话</span>
          <el-icon :size="11" class="tab-caret"><component :is="histOpen?CaretBottom:CaretRight" /></el-icon>
        </button>
        <div v-show="histOpen" class="hist-scroll">
          <template v-for="g in groupedHist" :key="g.label">
            <div class="hist-group">
              <span class="group-label">{{ g.label }}</span>
              <div v-for="r in g.items" :key="r.id"
                :class="['hist-item', activeHistId===r.id&&'is-active']"
                @click="openHist(r)">
                <span class="hi-title">{{ r.title.slice(0,22) }}</span>
                <span class="hi-right">
                  <el-dropdown trigger="click" @command="(cmd:string)=>handleHistMenu(cmd,r)" @click.stop>
                    <button class="more-btn" @click.stop>
                      <el-icon :size="14"><MoreFilled /></el-icon>
                    </button>
                    <template #dropdown>
                      <el-dropdown-menu>
                        <el-dropdown-item :icon="Edit" command="rename">重命名</el-dropdown-item>
                        <el-dropdown-item :icon="Delete" command="delete" style="color:#ef4444">删除</el-dropdown-item>
                      </el-dropdown-menu>
                    </template>
                  </el-dropdown>
                </span>
              </div>
            </div>
          </template>
          <div v-if="!groupedHist.length" class="hist-empty">
            暂无历史记录
          </div>
        </div>
      </div>
      <div v-else style="flex:1" />

      <!-- 底部用户信息：设置/退出登录统一走 UserAvatar（mallId 已移至设置弹窗） -->
      <div :class="['sb-footer', collapsed&&'sb-footer-mini']">
        <UserAvatar v-if="!collapsed" />
      </div>

    </aside>

    <!-- ═══════════════ 主区域 ═══════════════ -->
    <div class="main">

      <!-- 顶部栏 -->
      <header class="topbar">
        <div class="tl">
          <el-dropdown trigger="click" @command="(v:string)=>selectedModel=v">
            <div class="model-pill">
              {{ selectedModelLabel }}
              <el-icon :size="12"><ArrowDown /></el-icon>
            </div>
            <template #dropdown>
              <el-dropdown-menu>
                <template v-for="(p, gi) in modelProviders" :key="p.code">
                  <el-dropdown-item disabled :divided="gi>0" class="model-group-title">{{ p.name }}</el-dropdown-item>
                  <el-dropdown-item v-for="m in p.models" :key="p.code+':'+m" :command="p.code+':'+m">
                    <span :class="selectedModel===p.code+':'+m&&'sel-model'">{{ m }}</span>
                  </el-dropdown-item>
                </template>
              </el-dropdown-menu>
            </template>
          </el-dropdown>
        </div>
        <nav class="tr">
          <router-link to="/records" class="nav-a">历史记录</router-link>
          <router-link to="/faults"  class="nav-a">故障库</router-link>
          <router-link to="/config"  class="nav-a">配置管理</router-link>
          <router-link to="/plugins" class="nav-a">插件管理</router-link>
          <router-link to="/audit"   class="nav-a">审计日志</router-link>
          <router-link to="/replay"  class="nav-a">回放测试</router-link>
          <span :class="['dot', connected?'online':'offline']" />
        </nav>
      </header>

      <!-- ── 空状态：居中 ── -->
      <div v-if="!hasMessages" class="empty-wrap">
        <div class="welcome">
          <h1 class="w-title">你好，我是猫酷业务排障助手</h1>
          <p class="w-sub">描述业务故障，我帮你快速定位原因</p>
        </div>
        <div class="input-center">
          <div class="input-card">
            <!-- 图片预览 -->
            <div v-if="pendingImgs.length" class="pimgs">
              <div v-for="(u,i) in pendingImgs" :key="i" class="pimg-w">
                <img :src="u" class="pimg" /><button class="pimg-rm" @click="pendingImgs.splice(i,1)">×</button>
              </div>
            </div>
            <el-input v-model="inputText" type="textarea" :rows="2"
              :autosize="{minRows:2,maxRows:8}"
              :placeholder="placeholder"
              @keydown.enter="onEnter"
              class="chat-ta" />
            <div class="input-foot">
              <el-upload :show-file-list="false" accept="image/*" :before-upload="(f:File)=>handleUpload(f)">
                <el-tooltip content="上传图片" placement="top">
                  <el-button :icon="Paperclip" text size="default" :loading="uploading" />
                </el-tooltip>
              </el-upload>
              <span class="hint-text">Shift+Enter 换行 · Enter 发送</span>
              <el-button :type="state==='streaming' ? 'danger' : 'primary'"
                :icon="actionIcon" circle size="default"
                :disabled="actionDisabled" @click="onActionClick"
                :title="state==='streaming' ? '停止生成' : '发送'" />
            </div>
          </div>
        </div>
      </div>

      <!-- ── 有消息：滚动 + 底部固定输入 ── -->
      <template v-else>
        <div ref="chatBody" class="chat-scroll">
          <div class="chat-inner">

            <!-- 消息列表 -->
            <div v-for="msg in messages" :key="msg.id" :class="['row', msg.role, msg.isAskUser && 'is-ask']">

              <!-- 用户气泡 -->
              <template v-if="msg.role==='user'">
                <div class="bbl user-bbl">
                  <p v-if="msg.text" class="bbl-text">{{ msg.text }}</p>
                  <div v-if="msg.images?.length" class="bbl-imgs">
                    <img v-for="(u,i) in msg.images" :key="i" :src="u" class="bbl-img" @click="openImg(u)" />
                  </div>
                </div>
              </template>

              <!-- AI 气泡（无图标，气泡撑满全宽） -->
              <template v-else>
                <div class="bbl ai-bbl"
                  @mouseenter="hoveredMsgId=msg.id"
                  @mouseleave="hoveredMsgId=null">

                  <!-- 推理折叠 -->
                  <div v-if="msg.reasoning.length" class="reasoning">
                    <div class="r-hd" @click="msg.reasoningOpen=!msg.reasoningOpen">
                      <el-icon :size="10"><component :is="msg.reasoningOpen?CaretBottom:CaretRight" /></el-icon>
                      <span class="r-label">
                        {{ msg.streaming ? '正在分析...' : `分析过程（${msg.reasoning.length} 步）` }}
                      </span>
                      <span v-if="msg.streaming" class="pulse">●</span>
                    </div>
                    <div v-show="msg.reasoningOpen" class="r-body">
                      <div v-for="(step,i) in msg.reasoning" :key="i" class="r-step">
                        <div class="r-step-label">{{ step.label }}</div>
                        <template v-if="step.type==='PLAN'">
                          <div class="plan-list">
                            <div v-for="src in step.planSources" :key="src.source" :class="['plan-src',srcClass(src.status)]">
                              <el-icon v-if="src.status==='running'" :size="11" class="spin"><Loading /></el-icon>
                              <el-icon v-else-if="src.status==='success'" :size="11" color="#22c55e"><CircleCheckFilled /></el-icon>
                              <el-icon v-else-if="src.status==='error'" :size="11" color="#ef4444"><CircleCloseFilled /></el-icon>
                              <el-icon v-else-if="src.status==='no_data'" :size="11" color="#9ca3af"><Remove /></el-icon>
                              <span v-else class="wait-dot">·</span>
                              <span class="src-name">{{ src.source }}</span>
                              <span class="src-tag">{{ src.businessTag }}</span>
                              <span class="src-sum">
                                <template v-if="src.status==='running'">查询中...</template>
                                <template v-else-if="src.status!=='waiting'">{{ src.summary||src.status }}</template>
                              </span>
                            </div>
                          </div>
                        </template>
                        <div v-else-if="step.type==='CONFLICTS'" class="r-conflicts">
                          <div v-for="(c,i) in step.detail.split('\n')" :key="i" class="r-conflict">⚠ {{ c }}</div>
                        </div>
                        <div v-else-if="step.detail" class="r-detail">{{ step.detail }}</div>
                      </div>
                    </div>
                  </div>
                  <div v-else-if="msg.streaming && !msg.text" class="thinking"><span class="dots">···</span></div>

                  <!-- ask_user 提问卡 -->
                  <AskUserCard
                    v-if="msg.isAskUser && msg.text"
                    :question="msg.text"
                    :input-type="msg.id === activeAskUserMsgId ? askUserHint?.inputType : undefined"
                    :options="msg.id === activeAskUserMsgId ? askUserHint?.options : undefined"
                    :active="msg.id === activeAskUserMsgId"
                    @reply="quickReply"
                  />
                  <!-- 结论卡 -->
                  <ConclusionCard
                    v-else-if="msg.conclusion && msg.text"
                    :text="msg.text"
                    :fault-category="msg.conclusion.faultCategory"
                    :confidence-score="msg.conclusion.confidenceScore"
                    :feedback="msg.feedback"
                    :show-hover-acts="hoveredMsgId === msg.id"
                    @feedback="(pos) => doFeedback(msg, pos)"
                    @refresh="refreshMsg(msg)"
                    @delete="deleteMsg(msg)"
                  />
                  <!-- 流式中 / 普通回复：Markdown 气泡 -->
                  <div v-else-if="msg.text" class="answer">
                    <div class="answer-md" v-html="marked(msg.text)" />
                  </div>

                </div>
              </template>
            </div>

          </div>
        </div>

        <!-- 底部输入框 -->
        <div class="input-bottom">
          <div class="input-wrap">
            <!-- 快捷回复 -->
            <div v-if="askUserHint&&askUserHint.inputType!=='text'" class="quick-r">
              <template v-if="askUserHint.inputType==='confirm'">
                <el-button size="small" type="primary" round @click="quickReply('是')">是</el-button>
                <el-button size="small" round @click="quickReply('否')">否</el-button>
              </template>
              <template v-else>
                <el-button v-for="opt in askUserHint.options" :key="opt" size="small" round @click="quickReply(opt)">{{ opt }}</el-button>
              </template>
            </div>
            <!-- 图片预览 -->
            <div v-if="pendingImgs.length" class="pimgs">
              <div v-for="(u,i) in pendingImgs" :key="i" class="pimg-w">
                <img :src="u" class="pimg" /><button class="pimg-rm" @click="pendingImgs.splice(i,1)">×</button>
              </div>
            </div>
            <!-- 输入卡片 -->
            <div class="input-card">
              <el-input v-model="inputText" type="textarea" :rows="2"
                :autosize="{minRows:2,maxRows:8}"
                :placeholder="placeholder"
                @keydown.enter="onEnter"
                class="chat-ta" />
              <div class="input-foot">
                <el-upload :show-file-list="false" accept="image/*" :before-upload="(f:File)=>handleUpload(f)">
                  <el-tooltip content="上传图片" placement="top">
                    <el-button :icon="Paperclip" text size="default" :loading="uploading" />
                  </el-tooltip>
                </el-upload>
                <span class="hint-text">Shift+Enter 换行 · Enter 发送</span>
                <el-button :type="state==='streaming' ? 'danger' : 'primary'"
                  :icon="actionIcon" circle size="default"
                  :disabled="actionDisabled" @click="onActionClick"
                  :title="state==='streaming' ? '停止生成' : '发送'" />
              </div>
            </div>
          </div>
        </div>

      </template>

    </div><!-- /main -->
  </div><!-- /page -->

  <!-- 重命名弹窗 -->
  <el-dialog v-model="renameDialog.visible" title="重命名会话" width="380px" :append-to-body="true">
    <el-input v-model="renameDialog.title" placeholder="输入新名称" maxlength="80" show-word-limit
              @keydown.enter="confirmRename" autofocus />
    <template #footer>
      <el-button @click="renameDialog.visible=false">取消</el-button>
      <el-button type="primary" @click="confirmRename">确认</el-button>
    </template>
  </el-dialog>

  <!-- 点踩原因弹窗 -->
  <el-dialog v-model="feedbackDialog.visible" title="反馈有误" width="420px" :append-to-body="true">
    <p style="margin:0 0 12px;font-size:13px;color:var(--el-text-color-regular)">请描述回答中哪里有误（可选）</p>
    <el-input v-model="feedbackReason" type="textarea" :rows="3" placeholder="例如：诊断方向错误、遗漏关键步骤..." maxlength="500" show-word-limit />
    <template #footer>
      <el-button @click="feedbackDialog.visible=false">取消</el-button>
      <el-button type="primary" @click="submitNegativeFeedback">提交反馈</el-button>
    </template>
  </el-dialog>

</template>

<!-- InputBox 是内联复用的输入卡片，仅用于空状态 -->
<!-- 为简洁起见，空状态直接内联重复输入卡片 -->

<style scoped>
/* ─── 全局 ────────────────────────────────────────── */
.page { display:flex; height:100%; background:var(--el-bg-color); overflow:hidden; font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',sans-serif; }

/* ─── 侧边栏 ──────────────────────────────────────── */
.sidebar {
  width:260px; min-width:260px; flex-shrink:0;
  background:var(--el-bg-color-page); border-right:1px solid var(--el-border-color);
  display:flex; flex-direction:column;
  transition:width .22s, min-width .22s; overflow:hidden;
}
.sidebar.collapsed { width:56px; min-width:56px; }

.sb-top { display:flex; align-items:center; justify-content:space-between; padding:18px 14px 12px; flex-shrink:0; }
.logo   { display:flex; align-items:center; gap:8px; font-size:15px; font-weight:700; color:var(--el-text-color-primary); white-space:nowrap; }

.sb-new { padding:4px 10px 8px; flex-shrink:0; }
.new-btn {
  width:100%; justify-content:flex-start; gap:8px;
  background:var(--el-bg-color); border:1px solid var(--el-border-color); border-radius:8px;
  color:var(--el-text-color-regular); font-weight:500; padding:9px 12px; transition:background .12s;
}
.new-btn:hover { background:var(--el-fill-color-light) !important; border-color:var(--el-border-color-light) !important; }
.new-mini { width:36px; padding:9px; justify-content:center; }

.sb-hist-wrap { flex:1; display:flex; flex-direction:column; min-height:0; overflow:hidden; }
.hist-tab {
  display:flex; align-items:center; gap:6px;
  padding:6px 12px; background:none; border:none; cursor:pointer; width:100%;
  font-size:11px; font-weight:600; color:var(--el-text-color-secondary); text-transform:uppercase; letter-spacing:.5px;
  flex-shrink:0;
}
.hist-tab:hover { color:var(--el-text-color-regular); }
.tab-caret { margin-left:auto; }
.hist-scroll { flex:1; overflow-y:auto; overflow-x:hidden; padding:0 6px 8px; }
.hist-group  { margin-bottom:6px; }
.group-label { display:block; font-size:11px; color:var(--el-text-color-secondary); padding:4px 8px 2px; }
.hist-item   { display:flex; align-items:center; padding:7px 10px; border-radius:7px; cursor:pointer; transition:background .12s; }
.hist-item:hover { background:var(--el-fill-color-light); }
.is-active   { background:var(--el-color-primary-light-9) !important; }
.hi-title    { font-size:14px; color:var(--el-text-color-regular); flex:1; overflow:hidden; text-overflow:ellipsis; white-space:nowrap; }
.hi-right  { display:flex; align-items:center; flex-shrink:0; margin-left:6px; opacity:0; transition:opacity .12s; }
.hist-item:hover .hi-right { opacity:1; }
.is-active .hi-right        { opacity:1; }
.more-btn  {
  background:none; border:none; cursor:pointer; padding:2px 4px; border-radius:4px;
  color:var(--el-text-color-secondary); display:flex; align-items:center; line-height:1;
}
.more-btn:hover { background:var(--el-border-color); color:var(--el-text-color-regular); }
.hist-empty  { font-size:12px; color:var(--el-text-color-secondary); text-align:center; padding:20px 0; }

.sb-footer { border-top:1px solid var(--el-border-color); padding:12px; display:flex; align-items:center; gap:6px; flex-shrink:0; }
.sb-footer-mini { border-top:1px solid var(--el-border-color); padding:12px; display:flex; justify-content:center; flex-shrink:0; }

/* ─── 主区域 ──────────────────────────────────────── */
.main { flex:1; min-width:0; display:flex; flex-direction:column; overflow:hidden; background:var(--el-bg-color); }

.topbar { height:48px; flex-shrink:0; display:flex; align-items:center; justify-content:space-between; padding:0 20px; border-bottom:1px solid var(--el-border-color); }
.tl,.tr  { display:flex; align-items:center; gap:6px; }
.model-pill {
  display:flex; align-items:center; gap:5px; padding:5px 12px;
  border:1px solid var(--el-border-color); border-radius:20px; cursor:pointer;
  font-size:13px; color:var(--el-text-color-regular); background:var(--el-bg-color); transition:background .12s;
}
.model-pill:hover { background:var(--el-fill-color-light); }
.sel-model { font-weight:600; color:#2563eb; }
.model-group-title { font-size:11px; color:var(--el-text-color-secondary); font-weight:600; cursor:default !important; }
.nav-a { font-size:13px; color:var(--el-text-color-regular); text-decoration:none; padding:4px 10px; border-radius:6px; transition:color .12s, background .12s; }
.nav-a:hover, .nav-a.router-link-active { color:#2563eb; background:var(--el-color-primary-light-9); }
.dot { width:7px; height:7px; border-radius:50%; display:inline-block; }
.dot.online  { background:#22c55e; }
.dot.offline { background:#d1d5db; }

/* ─── 空状态 ──────────────────────────────────────── */
.empty-wrap {
  flex:1; display:flex; flex-direction:column; align-items:center; justify-content:center;
  gap:36px; padding:0 24px 60px; overflow:hidden;
}
.welcome    { text-align:center; }
.w-title    { font-size:24px; font-weight:600; color:var(--el-text-color-primary); margin:0 0 8px; }
.w-sub      { font-size:15px; color:var(--el-text-color-regular); margin:0; }
.input-center { width:100%; max-width:720px; }

/* ─── 聊天滚动区 ─────────────────────────────────── */
.chat-scroll { flex:1; overflow-y:auto; min-height:0; }
.chat-inner  { max-width:800px; margin:0 auto; padding:32px 24px 16px; display:flex; flex-direction:column; gap:24px; }

/* ─── 消息气泡 ────────────────────────────────────── */
.row { display:flex; align-items:flex-start; }
.row.user { flex-direction:row-reverse; }
.row.assistant { flex-direction:column; }
/* ask_user 提问紧贴上文推理消息，抵消 chat-inner gap，避免视觉上隔一大块 */
.row.assistant.is-ask { margin-top: -16px; }

.bbl { border-radius:16px; padding:8px 16px; font-size:16px; line-height:1.75; word-break:break-word; }
.user-bbl { background:var(--el-color-primary-light-9); color:var(--el-text-color-primary); border:1px solid var(--el-border-color); border-bottom-right-radius:4px; max-width:70%; align-self:flex-end; }
.ai-bbl   { padding:4px 0; width:100%; }
.bbl-text { margin:0; white-space:pre-wrap; }
.bbl-imgs { display:flex; flex-wrap:wrap; gap:6px; margin-top:10px; }
.bbl-img  { width:90px; height:90px; object-fit:cover; border-radius:8px; cursor:pointer; }

/* ─── 推理区 ──────────────────────────────────────── */
.reasoning { margin-bottom:4px; padding-bottom:2px; }
/* 推理为气泡末尾元素（text 空，如推理后紧跟 ask_user 新消息）时去残留间距 */
.reasoning:last-child { margin-bottom:0; padding-bottom:0; }
.r-hd      { display:flex; align-items:center; gap:5px; cursor:pointer; padding:2px 0; user-select:none; }
.r-label   { font-size:12px; color:var(--el-text-color-regular); font-weight:500; }
.pulse     { color:#3b82f6; animation:blink 1s infinite; font-size:10px; margin-left:4px; }
@keyframes blink { 0%,100%{opacity:1}50%{opacity:0} }
.r-body    { margin-top:10px; display:flex; flex-direction:column; gap:10px; }
.r-step    { font-size:12px; }
.r-step-label { font-weight:500; color:var(--el-text-color-regular); margin-bottom:5px; }
.r-detail  { color:var(--el-text-color-regular); background:var(--el-fill-color-light); border-radius:6px; padding:8px 10px; font-family:ui-monospace,monospace; font-size:11px; white-space:pre-wrap; max-height:150px; overflow-y:auto; }
.r-conflicts { display:flex; flex-direction:column; gap:4px; margin-bottom:5px; }
.r-conflict { color:#b45309; background:#fef3c7; border:1px solid #fde68a; border-radius:6px; padding:6px 10px; font-size:11px; }

.plan-list { display:flex; flex-direction:column; gap:4px; }
.plan-src  { display:flex; align-items:center; gap:8px; padding:6px 10px; border-radius:6px; font-size:12px; background:var(--el-fill-color-light); }
.plan-src.src-ok    { background:#f0fdf4; }
.plan-src.src-err   { background:#fef2f2; }
.plan-src.src-run   { background:#fffbeb; }
.plan-src.src-empty { background:var(--el-fill-color-light); }
.src-name { font-weight:600; font-family:ui-monospace,monospace; color:#0369a1; width:96px; flex-shrink:0; }
.src-tag  { color:var(--el-text-color-secondary); width:64px; flex-shrink:0; }
.src-sum  { flex:1; overflow:hidden; text-overflow:ellipsis; white-space:nowrap; color:var(--el-text-color-regular); }
.wait-dot { color:var(--el-text-color-secondary); font-size:16px; }
.spin     { animation:spin 1s linear infinite; }
@keyframes spin { to{transform:rotate(360deg)} }

.thinking { padding:4px 0; color:var(--el-text-color-secondary); }
.dots     { font-size:22px; letter-spacing:8px; animation:pulse-anim 1.2s infinite; }
@keyframes pulse-anim { 0%,100%{opacity:.3}50%{opacity:1} }

/* ─── 结论 ────────────────────────────────────────── */
.answer    { padding-top:0; }
.c-tags    { display:flex; gap:6px; margin-top:6px; flex-wrap:wrap; }
.answer-md { font-size:16px; line-height:1.85; color:var(--el-text-color-primary); }
.answer-md :deep(h2) { font-size:16px; font-weight:600; margin:14px 0 6px; }
.answer-md :deep(h3) { font-size:15px; font-weight:600; margin:10px 0 4px; }
.answer-md :deep(ul) { padding-left:20px; margin:6px 0; }
.answer-md :deep(p)  { margin:5px 0; }
.answer-md :deep(code) { background:var(--el-fill-color-light); padding:1px 6px; border-radius:4px; font-size:12px; font-family:ui-monospace,monospace; }
.answer-md :deep(pre) { background:var(--el-fill-color-light); padding:12px; border-radius:8px; overflow-x:auto; margin:8px 0; }

/* 统一操作栏：始终占位，不引起布局抖动 */
.msg-action-bar {
  display:flex; align-items:center; gap:2px; margin-top:8px; min-height:28px;
}
.act-btn {
  display:flex; align-items:center; justify-content:center;
  background:none; border:none; cursor:pointer;
  border-radius:6px; padding:4px 6px;
  font-size:14px; color:var(--el-text-color-secondary); transition:color .12s, background .12s;
}
.act-btn:hover { background:var(--el-fill-color-light); color:var(--el-text-color-regular); }
.fb-btn { font-size:15px; }
.act-sep { width:1px; height:14px; background:var(--el-border-color); margin:0 4px; flex-shrink:0; }
/* 反馈图标默认灰色，激活时高亮（互斥，最多亮一个） */
.fb-btn { color:var(--el-text-color-secondary); }
.fb-like-on    { color:#22c55e !important; background:#f0fdf4 !important; }
.fb-dislike-on { color:#ef4444 !important; background:#fef2f2 !important; }
/* 刷新/删除默认不可见，hover 时显示（opacity 保持布局不变） */
.hover-act { opacity:0; pointer-events:none; transition:opacity .15s; }
.hover-act.act-visible { opacity:1; pointer-events:auto; }
.ai-bbl:hover .hover-act { opacity:1; pointer-events:auto; }

/* ─── 输入区 ──────────────────────────────────────── */
.input-bottom { flex-shrink:0; padding:12px 20px 20px; background:var(--el-bg-color); }
.input-wrap   { max-width:800px; margin:0 auto; }
.quick-r   { display:flex; gap:8px; flex-wrap:wrap; margin-bottom:10px; }
.pimgs     { display:flex; gap:8px; flex-wrap:wrap; margin-bottom:10px; }
.pimg-w    { position:relative; }
.pimg      { width:56px; height:56px; object-fit:cover; border-radius:8px; border:1px solid var(--el-border-color); }
.pimg-rm   { position:absolute; top:-6px; right:-6px; width:18px; height:18px; border-radius:50%; background:#ef4444; color:#fff; border:none; font-size:11px; cursor:pointer; display:flex; align-items:center; justify-content:center; padding:0; }

.input-card {
  background:var(--el-bg-color); border:1.5px solid var(--el-border-color); border-radius:14px;
  padding:14px 16px 10px; box-shadow:0 2px 10px rgba(0,0,0,.06);
  transition:border-color .15s, box-shadow .15s;
}
.input-card:focus-within { border-color:#2563eb; box-shadow:0 0 0 3px rgba(37,99,235,.1); }

/* 同样用于空状态内联 */
.input-center .input-card { /* same styles */ }

.chat-ta { display:block; }
.chat-ta :deep(.el-textarea__inner) {
  border:none !important; box-shadow:none !important;
  background:transparent; resize:none; padding:0;
  font-size:15px; line-height:1.65; max-height:200px; min-height:48px;
}

.input-foot  { display:flex; align-items:center; gap:8px; margin-top:10px; }
.hint-text   { flex:1; font-size:11px; color:var(--el-text-color-placeholder); text-align:center; }
</style>

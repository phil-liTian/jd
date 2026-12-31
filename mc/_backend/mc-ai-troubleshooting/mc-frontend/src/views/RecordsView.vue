<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Delete, ChatDotRound, ArrowDown, ArrowRight, Loading } from '@element-plus/icons-vue'
import { marked } from 'marked'
import { listChatSessions, getChatMessages, deleteChatSession } from '../api'
import { FAULT_CATEGORY_OPTIONS, faultLabel, faultTagType as faultColor } from '../utils/faultCategory'

const router = useRouter()

interface Session {
  id: string; title: string; faultCategory: string
  confidenceScore: number; agentFeedback: string
  status: string; createdAt: string
}
interface Message {
  id: string; sessionId: string; role: string; text: string
  images?: string[]; seq: number; isConclusion: boolean
  faultCategory?: string; confidenceScore?: number; createdAt: string
}

const sessions   = ref<Session[]>([])
const total      = ref(0)
const loading    = ref(false)
const page       = ref(1)
const pageSize   = 20
const expandedId = ref<string | null>(null)
const msgMap     = ref<Record<string, Message[]>>({})
const msgLoading = ref(false)

const filters = ref({ faultCategory: '', agentFeedback: '', confidenceMin: '', confidenceMax: '' })
const dateRange = ref<[Date, Date] | null>(null)

onMounted(load)

async function load() {
  loading.value = true
  try {
    const params: Record<string, unknown> = { page: page.value - 1, size: pageSize }
    if (filters.value.faultCategory) params.faultCategory = filters.value.faultCategory
    if (filters.value.agentFeedback)  params.agentFeedback  = filters.value.agentFeedback
    if (filters.value.confidenceMin)  params.confidenceMin  = Number(filters.value.confidenceMin)
    if (filters.value.confidenceMax)  params.confidenceMax  = Number(filters.value.confidenceMax)
    if (dateRange.value) {
      params.startDate = dateRange.value[0].toISOString()
      params.endDate   = dateRange.value[1].toISOString()
    }
    const res = await listChatSessions(params)
    sessions.value = res.data?.items ?? []
    total.value    = res.data?.total ?? 0
  } finally { loading.value = false }
}

async function toggleExpand(s: Session) {
  if (expandedId.value === s.id) { expandedId.value = null; return }
  expandedId.value = s.id
  if (msgMap.value[s.id]) return  // already loaded
  msgLoading.value = true
  try {
    const res = await getChatMessages(s.id)
    msgMap.value[s.id] = res.data ?? []
  } catch { msgMap.value[s.id] = [] }
  finally { msgLoading.value = false }
}

async function del(s: Session, e: Event) {
  e.stopPropagation()
  try {
    await ElMessageBox.confirm(
      `确认删除该会话？\n"${s.title.slice(0, 40)}..."`,
      '删除确认', { type:'warning', confirmButtonText:'删除', cancelButtonText:'取消',
                   confirmButtonClass:'el-button--danger' }
    )
  } catch { return }
  try {
    await deleteChatSession(s.id)
    sessions.value = sessions.value.filter(x => x.id !== s.id); total.value--
    if (expandedId.value === s.id) expandedId.value = null
    delete msgMap.value[s.id]
    // 同步清理 TroubleshootView 的 localStorage 缓存，防止跳转后仍显示已删除消息
    try {
      const raw = localStorage.getItem('mc_chat_v4')
      if (raw) {
        const d = JSON.parse(raw)
        if (d.activeHistId === s.id) localStorage.removeItem('mc_chat_v4')
      }
    } catch {}
    ElMessage.success('已删除')
  } catch { ElMessage.error('删除失败') }
}

function goChat(s: Session) { router.push('/troubleshoot?id=' + s.id) }

async function copyId(id: string, label: string) {
  try {
    await navigator.clipboard.writeText(id)
    ElMessage.success(label + '已复制')
  } catch {
    ElMessage.error('复制失败')
  }
}

function reset() { filters.value = { faultCategory:'', agentFeedback:'', confidenceMin:'', confidenceMax:'' }; dateRange.value = null; page.value=1; load() }

function fmt(t: string) {
  if (!t) return '-'
  const d = new Date(t)
  return `${d.getFullYear()}-${String(d.getMonth()+1).padStart(2,'0')}-${String(d.getDate()).padStart(2,'0')} ${String(d.getHours()).padStart(2,'0')}:${String(d.getMinutes()).padStart(2,'0')}`
}
</script>

<template>
  <div>

    <!-- 筛选栏（与故障库、配置管理风格一致） -->
    <el-card style="margin-bottom:16px">
      <el-form inline>
        <el-form-item label="故障类型">
          <el-select v-model="filters.faultCategory" clearable placeholder="全部" style="width:130px">
            <el-option v-for="c in FAULT_CATEGORY_OPTIONS" :key="c.value" :label="c.label" :value="c.value" />
          </el-select>
        </el-form-item>
        <el-form-item label="反馈">
          <el-select v-model="filters.agentFeedback" clearable placeholder="全部" style="width:120px">
            <el-option label="👍 准确" value="good" />
            <el-option label="👎 有误" value="bad"  />
          </el-select>
        </el-form-item>
        <el-form-item label="时间范围">
          <el-date-picker v-model="dateRange" type="daterange"
            start-placeholder="开始日期" end-placeholder="结束日期"
            value-format="YYYY-MM-DDTHH:mm:ssZ" style="width:260px" />
        </el-form-item>
        <el-form-item label="置信度区间">
          <el-input v-model="filters.confidenceMin" placeholder="最低 0" style="width:70px" />
          <span style="margin:0 6px;color:var(--el-text-color-secondary)">—</span>
          <el-input v-model="filters.confidenceMax" placeholder="最高 100" style="width:80px" />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="page=1;load()">查询</el-button>
          <el-button @click="reset">重置</el-button>
        </el-form-item>
      </el-form>
    </el-card>

    <!-- 会话列表 -->
    <div v-loading="loading">
      <div v-if="!sessions.length && !loading" style="text-align:center;padding:60px 0;color:var(--el-text-color-secondary)">
        <el-icon :size="40" color="#d1d5db"><ChatDotRound /></el-icon>
        <p style="margin:12px 0 0;font-size:14px">暂无历史记录</p>
      </div>

      <el-card v-for="s in sessions" :key="s.id"
        style="margin-bottom:12px" shadow="hover">
        <!-- 卡片头部 -->
        <div style="display:flex;align-items:flex-start;gap:10px;cursor:pointer" @click="toggleExpand(s)">
          <el-icon :size="12" style="flex-shrink:0;margin-top:4px;color:var(--el-text-color-secondary)">
            <component :is="expandedId===s.id ? ArrowDown : ArrowRight" />
          </el-icon>
          <div style="flex:1;min-width:0">
            <div style="font-size:14px;font-weight:500;color:var(--el-text-color-primary);margin-bottom:6px;line-height:1.5">{{ s.title }}</div>
            <div style="display:flex;align-items:center;gap:8px;flex-wrap:wrap">
              <span class="rid" @click.stop="copyId(s.id, '会话ID')" title="点击复制会话ID">会话ID: {{ s.id.slice(0,8) }}…</span>
              <el-tag v-if="s.faultCategory" :type="faultColor(s.faultCategory)" size="small" round>
                {{ faultLabel(s.faultCategory) }}
              </el-tag>
              <el-tag v-if="s.confidenceScore" type="success" size="small" round>
                置信度 {{ s.confidenceScore }}%
              </el-tag>
              <el-tag v-if="s.agentFeedback==='good'" type="success" size="small" round>👍 准确</el-tag>
              <el-tag v-if="s.agentFeedback==='bad'"  type="danger"  size="small" round>👎 有误</el-tag>
              <span style="font-size:12px;color:var(--el-text-color-secondary);margin-left:auto">{{ fmt(s.createdAt) }}</span>
            </div>
          </div>
          <div style="display:flex;align-items:center;gap:4px;flex-shrink:0" @click.stop>
            <el-tooltip content="继续对话" placement="top">
              <el-button :icon="ChatDotRound" text size="small" @click.stop="goChat(s)" />
            </el-tooltip>
            <el-tooltip content="删除" placement="top">
              <el-button :icon="Delete" text size="small" style="color:var(--el-text-color-secondary)"
                @click.stop="del(s,$event)" />
            </el-tooltip>
          </div>
        </div>

        <!-- 展开的对话消息 -->
        <div v-if="expandedId===s.id" style="margin-top:12px;padding-top:12px;border-top:1px solid var(--el-border-color-light)">
          <div v-if="msgLoading && !msgMap[s.id]" style="color:var(--el-text-color-secondary);font-size:13px;display:flex;align-items:center;gap:6px">
            <el-icon class="spin"><Loading /></el-icon> 加载中...
          </div>
          <template v-else>
            <div v-for="(m, i) in (msgMap[s.id]??[])" :key="i"
              :style="{ marginBottom: i < (msgMap[s.id]??[]).length-1 ? '12px' : '0' }">
              <div v-if="m.role==='user'">
                <div style="font-size:11px;font-weight:600;color:var(--el-text-color-secondary);text-transform:uppercase;letter-spacing:.5px;margin-bottom:3px">问题</div>
                <div style="font-size:14px;color:var(--el-text-color-regular);line-height:1.7;white-space:pre-wrap">{{ m.text }}</div>
                <div class="rid" @click.stop="copyId(m.id, '消息ID')" title="点击复制消息ID">消息ID: {{ m.id.slice(0,8) }}…</div>
              </div>
              <div v-else>
                <div style="font-size:11px;font-weight:600;color:#2563eb;text-transform:uppercase;letter-spacing:.5px;margin-bottom:3px">回答</div>
                <div class="conv-md" v-html="marked(m.text||'')" />
                <div v-if="m.isConclusion && m.faultCategory" style="display:flex;gap:6px;margin-top:8px;flex-wrap:wrap">
                  <el-tag :type="faultColor(m.faultCategory)" size="small" round>{{ faultLabel(m.faultCategory) }}</el-tag>
                  <el-tag v-if="m.confidenceScore" type="success" size="small" round>置信度 {{ m.confidenceScore }}%</el-tag>
                </div>
                <div class="rid" @click.stop="copyId(m.id, '消息ID')" title="点击复制消息ID">消息ID: {{ m.id.slice(0,8) }}…</div>
              </div>
            </div>
            <div v-if="!(msgMap[s.id]??[]).length" style="color:var(--el-text-color-secondary);font-size:13px">暂无消息记录</div>
          </template>
        </div>
      </el-card>
    </div>

    <el-pagination v-if="total>pageSize"
      v-model:current-page="page" :page-size="pageSize" :total="total"
      layout="total, prev, pager, next" style="margin-top:16px"
      @current-change="load" />
  </div>
</template>

<style scoped>
.spin { animation:spin 1s linear infinite; }
@keyframes spin { to{transform:rotate(360deg)} }
.conv-md { font-size:14px; line-height:1.8; color:var(--el-text-color-primary); }
.conv-md :deep(h2) { font-size:15px; font-weight:600; margin:10px 0 4px; }
.conv-md :deep(h3) { font-size:14px; font-weight:600; margin:8px 0 4px; }
.conv-md :deep(ul) { padding-left:18px; margin:4px 0; }
.conv-md :deep(p)  { margin:3px 0; }
.rid { font-size:11px; color:var(--el-text-color-secondary); cursor:pointer; margin-top:4px; user-select:none; }
.rid:hover { color:#2563eb; }
.conv-md :deep(code){ background:var(--el-fill-color-light); padding:1px 5px; border-radius:4px; font-size:12px; font-family:ui-monospace,monospace; }
</style>

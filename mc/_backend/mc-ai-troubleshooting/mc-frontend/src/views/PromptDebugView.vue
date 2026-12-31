<script setup lang="ts">
import { computed, onMounted, ref, watch } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { CaretRight, Refresh, VideoPause } from '@element-plus/icons-vue'
import { useBusinessOptions } from '../composables/useBusinessOptions'
import { useSse, type SseEvent } from '../composables/useSse'
import {
  fetchPromptPreview, type PromptPreview, type PromptPreviewBusiness,
  fetchSystemPrompt, updateSystemPrompt, resetSystemPrompt,
  updateConfig, startTroubleshoot, submitAnswer, stopTroubleshoot, resolveApiUrl,
} from '../api'

const KEY_MASTER = 'master_system_default'
const KEY_TOOLS = 'tools_guide_default'

// ─── 业务选择 + 预览 ───────────────────────────────────────
const { options: bizOptions, load: loadBiz } = useBusinessOptions()
const selectedTags = ref<string[]>([])
const preview = ref<PromptPreview | null>(null)
const previewLoading = ref(false)

async function refreshPreview() {
  previewLoading.value = true
  try {
    preview.value = await fetchPromptPreview(selectedTags.value)
    syncEditorsFromPreview()
  } catch { ElMessage.error('预览加载失败') }
  finally { previewLoading.value = false }
}
watch(selectedTags, refreshPreview)

// ─── 左侧编辑器 ────────────────────────────────────────────
const editorTab = ref('master')
const masterContent = ref('')
const masterCustomized = ref(false)
const toolsContent = ref('')
const toolsCustomized = ref(false)
const saving = ref(false)

// 业务配置编辑（按业务切换）
const editBizCode = ref('')
const bizSuffix = ref('')
const bizRules = ref('')
const curBiz = computed<PromptPreviewBusiness | undefined>(
  () => preview.value?.businesses.find(b => b.businessCode === editBizCode.value))

function syncEditorsFromPreview() {
  const p = preview.value
  if (!p) return
  masterContent.value = p.master.content
  masterCustomized.value = p.master.customized
  toolsContent.value = p.toolsGuide.content
  toolsCustomized.value = p.toolsGuide.customized
  if (!editBizCode.value || !p.businesses.some(b => b.businessCode === editBizCode.value)) {
    editBizCode.value = p.businesses[0]?.businessCode ?? ''
  }
  syncBizEditor()
}
function syncBizEditor() {
  bizSuffix.value = curBiz.value?.systemPromptSuffix ?? ''
  bizRules.value = curBiz.value?.businessRulesMd ?? ''
}
watch(editBizCode, syncBizEditor)

async function saveTemplate(key: string) {
  const content = key === KEY_MASTER ? masterContent.value : toolsContent.value
  if (!content.trim()) { ElMessage.warning('提示词不能为空'); return }
  saving.value = true
  try {
    await updateSystemPrompt(content, key)
    ElMessage.success('已保存（新会话生效）')
    await refreshPreview()
  } catch { ElMessage.error('保存失败') }
  finally { saving.value = false }
}
async function resetTemplate(key: string) {
  try {
    await ElMessageBox.confirm('将丢弃运行时编辑，重灌打包内置的默认提示词。确定？', '恢复默认', { type: 'warning' })
  } catch { return }
  saving.value = true
  try {
    const r = await resetSystemPrompt(key)
    if (key === KEY_MASTER) { masterContent.value = r.content; masterCustomized.value = false }
    else { toolsContent.value = r.content; toolsCustomized.value = false }
    ElMessage.success('已恢复默认')
    await refreshPreview()
  } catch { ElMessage.error('恢复失败') }
  finally { saving.value = false }
}
async function saveBiz() {
  if (!editBizCode.value) return
  saving.value = true
  try {
    await updateConfig(editBizCode.value, {
      promptOverrides: { systemPromptSuffix: bizSuffix.value },
      businessRulesMd: bizRules.value,
    })
    ElMessage.success('业务配置已保存（新会话生效）')
    await refreshPreview()
  } catch { ElMessage.error('保存失败') }
  finally { saving.value = false }
}

// ─── 右侧：试跑 ────────────────────────────────────────────
type RunState = 'idle' | 'streaming' | 'ask_user' | 'waiting'
interface RunStep { type: string; label: string; detail: string }
const rightTab = ref('preview')
const runState = ref<RunState>('idle')
const runQuestion = ref('')
const runSteps = ref<RunStep[]>([])
const runConclusion = ref('')
const runMeta = ref<{ faultCategory: string; confidenceScore: number } | null>(null)
const runTaskId = ref('')
const runSessionId = ref('')
const stepsBody = ref<HTMLElement>()

const { connect, disconnect } = useSse(handleRunEvent)

function addRun(type: string, label: string, detail = '') {
  runSteps.value.push({ type, label, detail })
  requestAnimationFrame(() => stepsBody.value?.scrollTo({ top: stepsBody.value.scrollHeight }))
}

function handleRunEvent(ev: SseEvent) {
  const p = ev.payload as Record<string, unknown>
  switch (ev.eventType) {
    case 'MEMORY_LOAD': addRun(ev.eventType, '加载知识库', ev.message); break
    case 'LOOP_ROUND': addRun(ev.eventType, `第 ${p ?? ''} 轮推理`); break
    case 'THOUGHT': addRun(ev.eventType, '推理过程', (p.thought as string) ?? ev.message); break
    case 'TEXT_DELTA':
      if (runState.value === 'streaming') runConclusion.value += (p.delta as string) ?? ''
      break
    case 'SUB_AGENT_START':
    case 'SUB_AGENT_RUNNING':
      addRun('TOOL', `查询 ${p.source ?? p.tool ?? ''}`, (p.businessTag as string) ?? ''); break
    case 'SUB_AGENT_COMPLETE':
      addRun('TOOL_DONE', `${p.source ?? ''} → ${p.statusCode ?? ''}`, (p.summary as string) ?? ''); break
    case 'OBSERVATION': addRun(ev.eventType, `${p.tool ?? ''} 查询结果`, (p.summary as string) ?? ''); break
    case 'CONFLICTS':
      addRun(ev.eventType, '交叉验证',
        Array.isArray(ev.payload) ? (ev.payload as string[]).join('\n') : '无冲突'); break
    case 'ASK_USER':
      addRun(ev.eventType, 'AI 提问', (p.question as string) ?? ev.message)
      runState.value = 'ask_user'; break
    case 'CONCLUSION':
      if (!runConclusion.value) runConclusion.value = (p.conclusionText as string) ?? ev.message
      runMeta.value = {
        faultCategory: (p.faultCategory as string) ?? '未知分类',
        confidenceScore: (p.confidenceScore as number) ?? 0,
      }; break
    case 'IDLE': runState.value = 'waiting'; break
    case 'STALLED': case 'ERROR':
      addRun(ev.eventType, ev.eventType === 'ERROR' ? '错误' : '停滞', ev.message)
      runState.value = runTaskId.value ? 'waiting' : 'idle'
      break
  }
}

async function startRun() {
  const q = runQuestion.value.trim()
  if (!q) { ElMessage.warning('请输入试跑问题'); return }
  if (runState.value === 'streaming') return

  if (runState.value === 'ask_user' || runState.value === 'waiting') {
    // 追问/回答提问复用当前会话
    addRun('USER', '运营输入', q)
    runQuestion.value = ''
    runState.value = 'streaming'
    try { await submitAnswer({ taskId: runTaskId.value, sessionId: runSessionId.value, answer: q }) }
    catch { runState.value = 'waiting'; ElMessage.error('提交失败') }
    return
  }

  // 新试跑：清空时间线
  runSteps.value = []; runConclusion.value = ''; runMeta.value = null
  runState.value = 'streaming'
  addRun('USER', '试跑问题', q)
  try {
    const res = await startTroubleshoot({ question: q })
    runTaskId.value = res.data.taskId
    runSessionId.value = res.data.sessionId
    await connect(resolveApiUrl(res.data.sseUrl))
  } catch {
    runState.value = 'idle'
    ElMessage.error('试跑启动失败')
  }
}

async function stopRun() {
  if (!runTaskId.value) return
  try { await stopTroubleshoot({ taskId: runTaskId.value, sessionId: runSessionId.value }) } catch { /* 忽略 */ }
  runState.value = 'waiting'
}

function resetRun() {
  disconnect()
  runTaskId.value = ''; runSessionId.value = ''
  runSteps.value = []; runConclusion.value = ''; runMeta.value = null
  runState.value = 'idle'
}

const runPlaceholder = computed(() => {
  if (runState.value === 'ask_user') return '回答 AI 的提问，Enter 发送'
  if (runState.value === 'waiting') return '继续追问，Enter 发送'
  return '输入典型业务问题试跑，验证提示词引导效果'
})

onMounted(async () => {
  await loadBiz()
  await refreshPreview()
})
</script>

<template>
  <div class="pd-page">
    <div class="pd-toolbar">
      <span class="pd-title">提示词调试台</span>
      <el-select v-model="selectedTags" multiple filterable collapse-tags collapse-tags-tooltip
                 placeholder="选择业务（可多选）" class="pd-biz-select" size="default">
        <el-option v-for="o in bizOptions" :key="o.businessCode"
                   :label="`${o.businessName} (${o.businessCode})`" :value="o.businessCode" />
      </el-select>
      <el-button :icon="Refresh" :loading="previewLoading" @click="refreshPreview">刷新预览</el-button>
      <div class="pd-stats" v-if="preview">
        <el-tag size="small" type="info">合成 {{ preview.finalChars }} 字</el-tag>
        <el-tag v-if="preview.suffixOverBudget" size="small" type="warning">业务后缀超预算</el-tag>
      </div>
    </div>

    <div class="pd-body">
      <!-- 左侧编辑区 -->
      <div class="pd-left">
        <el-tabs v-model="editorTab">
          <el-tab-pane name="master">
            <template #label>基础提示词 <el-tag v-if="masterCustomized" size="small">已自定义</el-tag></template>
            <el-input v-model="masterContent" type="textarea" :rows="24" class="pd-editor"
                      placeholder="排障主 Agent 系统提示词（Markdown）" />
            <div class="pd-actions">
              <el-button type="primary" :loading="saving" @click="saveTemplate(KEY_MASTER)">保存</el-button>
              <el-button @click="resetTemplate(KEY_MASTER)">恢复默认</el-button>
            </div>
          </el-tab-pane>

          <el-tab-pane name="tools">
            <template #label>工具使用说明 <el-tag v-if="toolsCustomized" size="small">已自定义</el-tag></template>
            <el-input v-model="toolsContent" type="textarea" :rows="24" class="pd-editor"
                      placeholder="query_data_sources 的 sources 取值 / sourceParams 结构 / 时间窗口行为说明" />
            <div class="pd-actions">
              <el-button type="primary" :loading="saving" @click="saveTemplate(KEY_TOOLS)">保存</el-button>
              <el-button @click="resetTemplate(KEY_TOOLS)">恢复默认</el-button>
            </div>
          </el-tab-pane>

          <el-tab-pane name="biz" label="业务配置">
            <template v-if="preview?.businesses.length">
              <el-select v-model="editBizCode" class="pd-biz-edit-select">
                <el-option v-for="b in preview.businesses" :key="b.businessCode"
                           :label="`${b.businessName} (${b.businessCode})`" :value="b.businessCode" />
              </el-select>
              <div class="pd-field-label">业务专属提示词后缀（注入系统提示词 {prompt_suffix}）</div>
              <el-input v-model="bizSuffix" type="textarea" :rows="8" class="pd-editor"
                        placeholder="追加到系统提示词的业务专属指令" />
              <div class="pd-field-label">业务规则文档（注入用户消息记忆层，超 2000 字按问题关键词裁剪）</div>
              <el-input v-model="bizRules" type="textarea" :rows="12" class="pd-editor"
                        placeholder="业务规则 Markdown，## 分节" />
              <div class="pd-actions">
                <el-button type="primary" :loading="saving" @click="saveBiz">保存业务配置</el-button>
                <span v-if="curBiz" class="pd-hint">
                  已启用源：{{ curBiz.enabledSources.join('、') || '无' }}
                  <template v-if="curBiz.plugins.length">
                    ｜插件：{{ curBiz.plugins.map(p => p.pluginCode).join('、') }}
                  </template>
                </span>
              </div>
            </template>
            <el-empty v-else description="先在顶部选择业务" :image-size="80" />
          </el-tab-pane>
        </el-tabs>
      </div>

      <!-- 右侧：合成预览 / 试跑 -->
      <div class="pd-right">
        <el-tabs v-model="rightTab">
          <el-tab-pane name="preview" label="合成预览">
            <template v-if="preview">
              <el-collapse class="pd-segments">
                <el-collapse-item title="当前时间节（系统自动注入）" name="time">
                  <pre class="pd-pre">{{ preview.currentTimeSection.trim() || '（空）' }}</pre>
                </el-collapse-item>
                <el-collapse-item title="业务后缀（{prompt_suffix} 替换结果）" name="suffix">
                  <pre class="pd-pre">{{ preview.mergedSuffix.trim() || '（未选业务或无后缀）' }}</pre>
                </el-collapse-item>
                <el-collapse-item title="启用数据源清单（系统自动生成）" name="sources">
                  <pre class="pd-pre">{{ preview.enabledSourcesSection.trim() || '（未选业务）' }}</pre>
                </el-collapse-item>
                <el-collapse-item title="业务专有插件清单（系统自动生成）" name="plugins">
                  <pre class="pd-pre">{{ preview.pluginSection.trim() || '（无插件）' }}</pre>
                </el-collapse-item>
              </el-collapse>
              <div class="pd-field-label">最终系统提示词（喂给 LLM 的完整内容）</div>
              <pre class="pd-pre pd-final">{{ preview.finalPrompt }}</pre>
            </template>
            <el-empty v-else description="加载中..." :image-size="80" />
          </el-tab-pane>

          <el-tab-pane name="run" label="试跑验证">
            <div class="pd-run">
              <div ref="stepsBody" class="pd-run-steps">
                <el-empty v-if="!runSteps.length" description="输入问题开始试跑，观察提示词引导下的推理路径" :image-size="80" />
                <div v-for="(s, i) in runSteps" :key="i" :class="['pd-step', 'pd-step-' + s.type.toLowerCase()]">
                  <span class="pd-step-label">{{ s.label }}</span>
                  <div v-if="s.detail" class="pd-step-detail">{{ s.detail }}</div>
                </div>
                <div v-if="runConclusion" class="pd-conclusion">
                  <div class="pd-conclusion-head">
                    结论
                    <template v-if="runMeta">
                      <el-tag size="small">{{ runMeta.faultCategory }}</el-tag>
                      <el-tag size="small" type="info">置信度 {{ runMeta.confidenceScore }}</el-tag>
                    </template>
                  </div>
                  <pre class="pd-pre">{{ runConclusion }}</pre>
                </div>
              </div>
              <div class="pd-run-input">
                <el-input v-model="runQuestion" :placeholder="runPlaceholder"
                          :disabled="runState === 'streaming'" @keyup.enter="startRun" />
                <el-button v-if="runState === 'streaming'" :icon="VideoPause" @click="stopRun">停止</el-button>
                <el-button v-else type="primary" :icon="CaretRight" @click="startRun">
                  {{ runState === 'idle' ? '试跑' : '发送' }}
                </el-button>
                <el-button v-if="runTaskId" @click="resetRun">重置</el-button>
              </div>
              <div class="pd-run-note">试跑走真实排障链路（真实查询外部数据源并写入会话/审计记录）；提示词保存后对新试跑生效。</div>
            </div>
          </el-tab-pane>
        </el-tabs>
      </div>
    </div>
  </div>
</template>

<style scoped>
.pd-page { display: flex; flex-direction: column; gap: 12px; height: 100%; }
.pd-toolbar { display: flex; align-items: center; gap: 12px; flex-shrink: 0; }
.pd-title { font-size: 15px; font-weight: 600; color: var(--el-text-color-primary); }
.pd-biz-select { width: 320px; }
.pd-stats { display: flex; gap: 6px; margin-left: auto; }

.pd-body { flex: 1; display: flex; gap: 16px; min-height: 0; }
.pd-left, .pd-right {
  flex: 1; min-width: 0; background: var(--el-bg-color);
  border: 1px solid var(--el-border-color); border-radius: 10px; padding: 4px 16px 16px;
  overflow-y: auto;
}

.pd-editor :deep(textarea) {
  font-family: 'JetBrains Mono', Consolas, monospace; font-size: 12.5px; line-height: 1.55;
}
.pd-actions { margin-top: 10px; display: flex; align-items: center; gap: 8px; }
.pd-hint { font-size: 12px; color: var(--el-text-color-secondary); }
.pd-field-label { font-size: 12.5px; font-weight: 600; color: var(--el-text-color-regular); margin: 12px 0 6px; }
.pd-biz-edit-select { width: 100%; margin-top: 4px; }

.pd-segments { margin-bottom: 4px; }
.pd-pre {
  margin: 0; white-space: pre-wrap; word-break: break-word;
  font-family: 'JetBrains Mono', Consolas, monospace; font-size: 12px; line-height: 1.55;
  color: var(--el-text-color-primary);
  background: var(--el-bg-color-page); border-radius: 6px; padding: 10px;
}
.pd-final { max-height: 480px; overflow-y: auto; }

.pd-run { display: flex; flex-direction: column; gap: 10px; height: 100%; }
.pd-run-steps { flex: 1; min-height: 320px; max-height: 560px; overflow-y: auto; display: flex; flex-direction: column; gap: 8px; }
.pd-step { border-left: 3px solid var(--el-border-color); padding: 4px 10px; }
.pd-step-user { border-left-color: var(--el-color-primary); }
.pd-step-ask_user { border-left-color: var(--el-color-warning); }
.pd-step-error, .pd-step-stalled { border-left-color: var(--el-color-danger); }
.pd-step-tool_done, .pd-step-observation { border-left-color: var(--el-color-success); }
.pd-step-label { font-size: 12.5px; font-weight: 600; color: var(--el-text-color-primary); }
.pd-step-detail {
  font-size: 12px; color: var(--el-text-color-regular);
  white-space: pre-wrap; word-break: break-word; margin-top: 2px;
}
.pd-conclusion { border: 1px solid var(--el-color-success-light-5); border-radius: 8px; padding: 10px; }
.pd-conclusion-head { display: flex; align-items: center; gap: 8px; font-size: 13px; font-weight: 600; margin-bottom: 8px; }
.pd-run-input { display: flex; gap: 8px; flex-shrink: 0; }
.pd-run-note { font-size: 12px; color: var(--el-text-color-secondary); }
</style>

<script setup lang="ts">
import { computed } from 'vue'
import {
  CircleCheckFilled, WarningFilled, InfoFilled, Delete, RefreshRight,
} from '@element-plus/icons-vue'
import { marked } from 'marked'
import { parseConclusionSections } from '../utils/parseConclusionSections'
import { faultLabel, faultTagType } from '../utils/faultCategory'

const props = defineProps<{
  text: string
  faultCategory: string
  confidenceScore: number
  feedback?: 'positive' | 'negative'
  showHoverActs?: boolean
}>()

defineEmits<{
  feedback: [positive: boolean]
  refresh: []
  delete: []
}>()

marked.setOptions({ gfm: true, breaks: true })

const sections = computed(() => parseConclusionSections(props.text))

const bannerTone = computed(() => {
  const t = faultTagType(props.faultCategory)
  if (t === 'success') return 'ok'
  if (t === 'warning') return 'warn'
  if (t === 'danger') return 'danger'
  if (t === '') return 'data'
  return 'info'
})

const bannerIcon = computed(() => {
  if (bannerTone.value === 'ok') return CircleCheckFilled
  if (bannerTone.value === 'warn' || bannerTone.value === 'danger') return WarningFilled
  return InfoFilled
})

const bannerTitle = computed(() => {
  const cat = faultLabel(props.faultCategory) || '未知分类'
  const headline = sections.value?.headline
  return headline ? `${headline} · ${cat}` : `排障结论 · ${cat}`
})

const sectionRows = computed(() => {
  const s = sections.value
  if (!s) return []
  return [
    { key: 'consultation', title: '咨询事项', body: s.consultation },
    { key: 'phenomenon', title: '现象', body: s.phenomenon },
    { key: 'judgment', title: '判定', body: s.judgment },
    { key: 'evidence', title: '依据', body: s.evidence },
    { key: 'suggestion', title: '建议', body: s.suggestion },
  ].filter(r => r.body)
})

function md(html: string) {
  return marked.parse(html) as string
}
</script>

<template>
  <!-- 结论始终用业务卡片壳，与用户气泡（蓝底描边）明显区分 -->
  <div class="biz-card conclusion-card">
    <div :class="['card-banner', `tone-${bannerTone}`]">
      <el-icon :size="18"><component :is="bannerIcon" /></el-icon>
      <span class="banner-title">{{ bannerTitle }}</span>
    </div>
    <div class="card-meta">置信度 {{ confidenceScore }}%</div>

    <template v-if="sectionRows.length">
      <div v-if="sections?.preamble" class="card-preamble" v-html="md(sections.preamble)" />
      <div
        v-for="(row, idx) in sectionRows"
        :key="row.key"
        :class="['card-section', (idx > 0 || sections?.preamble) && 'with-divider']"
      >
        <div class="sec-title">{{ row.title }}</div>
        <div class="sec-body" v-html="md(row.body!)" />
      </div>
    </template>
    <div v-else class="card-section card-fallback-body" v-html="md(text)" />

    <div class="card-footer">
      <div class="footer-acts">
        <el-tooltip content="准确" placement="top">
          <button
            type="button"
            :class="['act-btn', 'fb-btn', feedback === 'positive' && 'fb-like-on']"
            @click="$emit('feedback', true)"
          >
            <svg viewBox="0 0 24 24" width="15" height="15" fill="currentColor">
              <path d="M1 21h4V9H1v12zm22-11c0-1.1-.9-2-2-2h-6.31l.95-4.57.03-.32c0-.41-.17-.79-.44-1.06L14.17 1 7.59 7.59C7.22 7.95 7 8.45 7 9v10c0 1.1.9 2 2 2h9c.83 0 1.54-.5 1.84-1.22l3.02-7.05c.09-.23.14-.47.14-.73v-2z"/>
            </svg>
          </button>
        </el-tooltip>
        <el-tooltip content="有误" placement="top">
          <button
            type="button"
            :class="['act-btn', 'fb-btn', feedback === 'negative' && 'fb-dislike-on']"
            @click="$emit('feedback', false)"
          >
            <svg viewBox="0 0 24 24" width="15" height="15" fill="currentColor">
              <path d="M15 3H6c-.83 0-1.54.5-1.84 1.22l-3.02 7.05c-.09.23-.14.47-.14.73v2c0 1.1.9 2 2 2h6.31l-.95 4.57-.03.32c0 .41.17.79.44 1.06L9.83 23l6.59-6.59c.36-.36.58-.86.58-1.41V5c0-1.1-.9-2-2-2zm4 0v12h4V3h-4z"/>
            </svg>
          </button>
        </el-tooltip>
        <span class="act-sep" />
        <el-tooltip content="重新回答" placement="top">
          <button
            type="button"
            :class="['act-btn', 'hover-act', showHoverActs && 'act-visible']"
            @click="$emit('refresh')"
          >
            <el-icon :size="13"><RefreshRight /></el-icon>
          </button>
        </el-tooltip>
        <el-tooltip content="删除" placement="top">
          <button
            type="button"
            :class="['act-btn', 'hover-act', showHoverActs && 'act-visible']"
            @click="$emit('delete')"
          >
            <el-icon :size="13"><Delete /></el-icon>
          </button>
        </el-tooltip>
      </div>
    </div>
  </div>
</template>

<style scoped>
.biz-card {
  background: var(--el-bg-color);
  border: 1px solid var(--el-border-color);
  border-radius: 12px;
  overflow: hidden;
  margin-top: 4px;
  box-shadow: 0 1px 2px rgba(16, 24, 40, 0.04);
  max-width: 100%;
}
.card-banner {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 12px 16px;
  font-size: 15px;
  font-weight: 600;
}
.tone-ok { background: #e8f8ef; color: #067647; }
.tone-warn { background: #fff7e8; color: #b54708; }
.tone-danger { background: #fef3f2; color: #b42318; }
.tone-data { background: #eff4ff; color: #3538cd; }
.tone-info { background: var(--el-fill-color-light); color: var(--el-text-color-regular); }
html.dark .tone-ok { background: rgba(34, 197, 94, 0.15); color: #86efac; }
html.dark .tone-warn { background: rgba(245, 158, 11, 0.15); color: #fcd34d; }
html.dark .tone-danger { background: rgba(239, 68, 68, 0.15); color: #fca5a5; }
html.dark .tone-data { background: rgba(99, 102, 241, 0.15); color: #a5b4fc; }

.card-meta {
  padding: 8px 16px 0;
  font-size: 13px;
  color: var(--el-text-color-secondary);
}
.card-preamble {
  padding: 10px 16px 0;
  font-size: 13px;
  line-height: 1.6;
  color: var(--el-text-color-secondary);
}
.card-preamble :deep(p) { margin: 0 0 4px; }
.card-section { padding: 12px 16px; }
.card-section.with-divider { border-top: 1px solid var(--el-border-color-extra-light); }
.sec-title {
  font-size: 14px;
  font-weight: 600;
  color: var(--el-text-color-primary);
  margin-bottom: 6px;
}
.sec-body,
.card-fallback-body {
  font-size: 14px;
  line-height: 1.7;
  color: var(--el-text-color-regular);
}
.sec-body :deep(p),
.card-fallback-body :deep(p) { margin: 0 0 4px; }
.sec-body :deep(ul),
.card-fallback-body :deep(ul) { margin: 4px 0; padding-left: 18px; }
.sec-body :deep(table),
.card-fallback-body :deep(table) {
  width: 100%;
  border-collapse: collapse;
  margin: 4px 0 2px;
  font-size: 13px;
}
.sec-body :deep(th),
.sec-body :deep(td),
.card-fallback-body :deep(th),
.card-fallback-body :deep(td) {
  border: 1px solid var(--el-border-color-lighter);
  padding: 6px 10px;
  text-align: left;
  vertical-align: top;
}
.sec-body :deep(th),
.card-fallback-body :deep(th) {
  background: var(--el-fill-color-light);
  font-weight: 600;
  color: var(--el-text-color-primary);
}

.card-footer {
  border-top: 1px solid var(--el-border-color-extra-light);
  padding: 10px 12px;
}
.footer-acts {
  display: flex;
  align-items: center;
  gap: 2px;
  min-height: 28px;
}
.act-btn {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  width: 28px;
  height: 28px;
  border: none;
  background: transparent;
  border-radius: 6px;
  color: var(--el-text-color-secondary);
  cursor: pointer;
}
.act-btn:hover { background: var(--el-fill-color-light); color: var(--el-text-color-primary); }
.fb-like-on { color: #22c55e !important; }
.fb-dislike-on { color: #ef4444 !important; }
.act-sep { width: 1px; height: 14px; background: var(--el-border-color-lighter); margin: 0 4px; }
.hover-act { opacity: 0; pointer-events: none; transition: opacity .15s; }
.hover-act.act-visible { opacity: 1; pointer-events: auto; }
</style>

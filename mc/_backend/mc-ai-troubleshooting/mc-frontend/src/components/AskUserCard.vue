<script setup lang="ts">
import { ChatDotRound } from '@element-plus/icons-vue'

defineProps<{
  question: string
  inputType?: string
  options?: string[]
  /** 当前是否仍在等待用户回答（显示快捷按钮） */
  active?: boolean
}>()

defineEmits<{
  reply: [text: string]
}>()
</script>

<template>
  <div class="biz-card ask-card">
    <div class="card-banner tone-ask">
      <el-icon :size="18"><ChatDotRound /></el-icon>
      <span class="banner-title">需要补充信息</span>
    </div>
    <div class="card-body">
      <div class="question">{{ question }}</div>
    </div>
    <div class="card-footer">
      <template v-if="active && inputType === 'confirm'">
        <button type="button" class="cta-btn primary" @click="$emit('reply', '是')">是</button>
        <button type="button" class="cta-btn" @click="$emit('reply', '否')">否</button>
      </template>
      <template v-else-if="active && options?.length">
        <button
          v-for="opt in options"
          :key="opt"
          type="button"
          class="cta-btn"
          @click="$emit('reply', opt)"
        >{{ opt }}</button>
      </template>
      <p v-else class="footer-hint">请在下方输入框回复后继续排查</p>
    </div>
  </div>
</template>

<style scoped>
.biz-card {
  background: var(--el-bg-color);
  border: 1px solid var(--el-border-color-lighter);
  border-radius: 12px;
  overflow: hidden;
  margin-top: 4px;
}
.card-banner {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 12px 16px;
  font-size: 15px;
  font-weight: 600;
}
.tone-ask {
  background: #eff4ff;
  color: #3538cd;
}
html.dark .tone-ask {
  background: rgba(99, 102, 241, 0.18);
  color: #a5b4fc;
}
.card-body { padding: 14px 16px; }
.question {
  font-size: 15px;
  line-height: 1.7;
  color: var(--el-text-color-primary);
  white-space: pre-wrap;
  word-break: break-word;
}
.card-footer {
  border-top: 1px solid var(--el-border-color-extra-light);
  padding: 12px 16px;
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
  align-items: center;
}
.cta-btn {
  min-width: 72px;
  padding: 8px 16px;
  border-radius: 8px;
  border: 1px solid var(--el-color-danger-light-5);
  background: var(--el-bg-color);
  color: var(--el-color-danger);
  font-size: 14px;
  cursor: pointer;
  transition: background .15s, border-color .15s;
}
.cta-btn:hover {
  background: var(--el-color-danger-light-9);
  border-color: var(--el-color-danger);
}
.cta-btn.primary {
  background: var(--el-color-danger);
  color: #fff;
  border-color: var(--el-color-danger);
}
.cta-btn.primary:hover { opacity: 0.9; }
.footer-hint {
  margin: 0;
  font-size: 13px;
  color: var(--el-text-color-secondary);
}
</style>

<script setup lang="ts">
import { computed } from 'vue'

/** 已手动粘贴 mp_session 但仍未登录 → 提示可能过期 */
const hasMpSessionCookie = computed(() =>
  document.cookie.split(';').some(c => c.trim().startsWith('mp_session='))
)

const pageOrigin = window.location.origin

function reload() {
  location.reload()
}
</script>

<template>
  <div class="dev-auth-guide">
    <div class="guide-card">
      <h2 class="guide-title">本地开发登录</h2>
      <p class="guide-desc">
        localhost 无法自动获得 <code>.mallcoo.cn</code> 域的 SSO cookie，请按以下步骤手动配置：
      </p>
      <ol class="guide-steps">
        <li>
          浏览器打开
          <a href="https://mp-t.mallcoo.cn" target="_blank" rel="noopener">https://mp-t.mallcoo.cn</a>
          ，完成 passport 登录
        </li>
        <li>DevTools → Application → Cookies → 复制 <code>mp_session</code> 的值</li>
        <li>
          回到本页（<code>{{ pageOrigin }}</code>），在同域名 Cookies 下新增：
          <code>mp_session</code>（Path=<code>/</code>，不设 Domain）
        </li>
        <li>点击下方按钮刷新，或按 F5</li>
      </ol>
      <p v-if="hasMpSessionCookie" class="guide-warn">
        检测到已设置 mp_session 但仍未登录，cookie 可能已过期，请从 mp-t 重新复制。
      </p>
      <el-button type="primary" @click="reload">刷新重试</el-button>
    </div>
  </div>
</template>

<style scoped>
.dev-auth-guide {
  flex: 1;
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 24px;
}
.guide-card {
  max-width: 560px;
  padding: 32px 40px;
  background: var(--el-bg-color);
  border: 1px solid var(--el-border-color);
  border-radius: 10px;
}
.guide-title {
  font-size: 18px;
  font-weight: 600;
  color: var(--el-text-color-primary);
  margin: 0 0 12px;
}
.guide-desc {
  font-size: 14px;
  color: var(--el-text-color-regular);
  margin: 0 0 16px;
  line-height: 1.6;
}
.guide-steps {
  margin: 0 0 20px;
  padding-left: 20px;
  font-size: 14px;
  color: var(--el-text-color-regular);
  line-height: 1.8;
}
.guide-steps a {
  color: #1d4ed8;
}
.guide-warn {
  font-size: 13px;
  color: #b45309;
  margin: 0 0 16px;
  padding: 8px 12px;
  background: #fffbeb;
  border-radius: 6px;
  border: 1px solid #fde68a;
}
.guide-card code {
  font-size: 12px;
  padding: 1px 4px;
  background: var(--el-fill-color-light);
  border-radius: 4px;
}
</style>

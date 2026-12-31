<script setup lang="ts">
import { ref, computed, onMounted, watch, provide, defineAsyncComponent } from 'vue'
import { useRoute } from 'vue-router'
import { useAuthStore } from './stores/auth'
import { useThemeStore } from './stores/theme'
import { isLocalDev } from './utils/devEnv'
import UserAvatar from './components/UserAvatar.vue'
import SettingsDialog from './components/SettingsDialog.vue'

const DevAuthGuide = import.meta.env.DEV
  ? defineAsyncComponent(() => import('./components/DevAuthGuide.vue'))
  : null

const route = useRoute()
const auth = useAuthStore()
const theme = useThemeStore()

// 设置弹窗（居中 el-dialog）。openSettings 经 provide 给 UserAvatar（顶部 header 与排障页侧边栏两处复用）
const dialogOpen = ref(false)
const dialogTab = ref('general')
const openSettings = (tab = 'general') => {
  dialogTab.value = tab
  dialogOpen.value = true
}
provide('openSettings', openSettings)

// 排障页自己管全屏布局（含内置侧边栏），App.vue 不插入 header
const isFullscreen = computed(() => route.path === '/troubleshoot')

const showDevAuthGuide = computed(
  () => isLocalDev() && !auth.isLoggedIn() && !auth.backendError
)

// auth 已在路由守卫里 init；登录就绪后用后端偏好校准主题
onMounted(() => { theme.initFromServer() })
watch(() => auth.isLoggedIn(), (logged) => { if (logged) theme.initFromServer() })
</script>

<template>
  <div class="app-root">
    <!-- 非排障页：顶部轻量 header（导航 + 头像下拉） -->
    <header v-if="auth.isLoggedIn() && !isFullscreen" class="slim-header">
      <div class="slim-left">
        <span class="slim-logo">排障助手</span>
        <nav class="slim-nav">
          <router-link to="/troubleshoot">排障问答</router-link>
          <router-link to="/records">历史记录</router-link>
          <router-link to="/faults">故障库</router-link>
          <router-link to="/config">配置管理</router-link>
          <router-link to="/plugins">插件管理</router-link>
          <router-link to="/audit">审计日志</router-link>
          <router-link to="/replay">回放测试</router-link>
          <router-link to="/prompt-debug">提示词调试</router-link>
        </nav>
      </div>
      <div class="slim-right">
        <UserAvatar />
      </div>
    </header>

    <main :class="['app-main', isFullscreen && 'fullscreen']">
      <div v-if="auth.backendError" class="backend-down">
        <div class="backend-down-card">
          <div class="backend-down-title">后端服务不可用</div>
          <div class="backend-down-desc">无法连接后端接口，请确认后端已启动（默认 8080）后刷新页面。</div>
        </div>
      </div>
      <component :is="DevAuthGuide" v-else-if="showDevAuthGuide" />
      <router-view v-else />
    </main>

    <SettingsDialog v-model:open="dialogOpen" :tab="dialogTab" />
  </div>
</template>

<style scoped>
.app-root {
  height: 100vh;
  display: flex;
  flex-direction: column;
  background: var(--el-bg-color-page);
}

.slim-header {
  height: 48px;
  background: var(--el-bg-color);
  border-bottom: 1px solid var(--el-border-color);
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 0 20px;
  flex-shrink: 0;
}
.slim-left  { display: flex; align-items: center; gap: 24px; }
.slim-logo  { font-size: 14px; font-weight: 600; color: var(--el-text-color-primary); }
.slim-nav   { display: flex; gap: 4px; }
.slim-nav a {
  color: var(--el-text-color-regular);
  text-decoration: none;
  font-size: 13px;
  padding: 4px 10px;
  border-radius: 6px;
  transition: color .15s, background .15s;
}
.slim-nav a:hover, .slim-nav a.router-link-active {
  color: #1d4ed8;
  background: var(--el-color-primary-light-9);
}
.slim-right { display: flex; align-items: center; gap: 8px; }

.app-main { flex: 1; overflow-y: auto; padding: 20px 24px; }
.app-main.fullscreen { padding: 0; overflow: hidden; }

.backend-down { flex: 1; display: flex; align-items: center; justify-content: center; }
.backend-down-card {
  text-align: center; padding: 32px 40px;
  background: var(--el-bg-color); border: 1px solid var(--el-border-color); border-radius: 10px;
}
.backend-down-title { font-size: 16px; font-weight: 600; color: #b91c1c; margin-bottom: 8px; }
.backend-down-desc { font-size: 13px; color: var(--el-text-color-regular); }
</style>

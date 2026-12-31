import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from './stores/auth'
import { isLocalDev } from './utils/devEnv'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    { path: '/', redirect: '/troubleshoot' },
    { path: '/troubleshoot', component: () => import('./views/TroubleshootView.vue') },
    { path: '/config', component: () => import('./views/ConfigView.vue') },
    { path: '/plugins', component: () => import('./views/PluginView.vue') },
    { path: '/records', component: () => import('./views/RecordsView.vue') },
    { path: '/faults', component: () => import('./views/FaultsView.vue') },
    { path: '/audit', component: () => import('./views/AuditView.vue') },
    { path: '/replay', component: () => import('./views/ReplayView.vue') },
    { path: '/prompt-debug', component: () => import('./views/PromptDebugView.vue') },
  ]
})

router.beforeEach(async () => {
  const auth = useAuthStore()
  await auth.init()
  if (auth.isLoggedIn()) return true
  if (auth.backendError) return true
  if (isLocalDev()) return true
  return false
})

export default router

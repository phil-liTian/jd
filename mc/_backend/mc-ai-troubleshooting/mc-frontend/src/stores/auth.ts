import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import { fetchCurrentUser } from '../api'
import { isLocalDev } from '../utils/devEnv'

/** MP SSO 登录地址，由前端 Vite env 注入（.env.development/.env.staging/.env.production） */
const SSO_LOGIN = import.meta.env.VITE_LOGIN || ''

/** 当前登录运营人员（来自 GET /api/auth/me） */
export interface CurrentUser {
  id: string
  name: string
  realName: string
  /** 账号绑定的商场ID，未绑定时为 null（需引导用户手动输入） */
  mallId: number | null
  mallIdList?: number[]
  avatar?: string
}

const USER_KEY = 'mc_auth_user'
const MALL_KEY = 'mc_mall_id'

function restoreUser(): CurrentUser | null {
  try {
    const s = localStorage.getItem(USER_KEY)
    return s ? JSON.parse(s) as CurrentUser : null
  } catch {
    return null
  }
}

/** 用户手动输入的商场ID（账号未绑商场时引导输入，存 localStorage 跨会话复用） */
function restoreMallId(): number | null {
  const s = localStorage.getItem(MALL_KEY)
  if (!s) return null
  const n = Number(s)
  return Number.isFinite(n) && n > 0 ? n : null
}

export const useAuthStore = defineStore('auth', () => {
  const currentUser = ref<CurrentUser | null>(restoreUser())
  const manualMallId = ref<number | null>(restoreMallId())
  // 后端不可用（网络错误）标记：true 时不跳 SSO，放行让页面显示提示
  const backendError = ref(false)

  let initPromise: Promise<void> | null = null

  /** 生效的 mallId：手动输入优先，其次账号绑定；两者皆无则 null（需引导输入） */
  const effectiveMallId = computed<number | null>(
    () => manualMallId.value ?? currentUser.value?.mallId ?? null
  )

  /** 已登录但 mallId 缺失：必须引导用户输入（排障/插件调用都依赖 mallId） */
  const needMallId = computed(
    () => currentUser.value !== null && effectiveMallId.value == null
  )

  async function doInit() {
    try {
      const res = await fetchCurrentUser()
      currentUser.value = res.data
      localStorage.setItem(USER_KEY, JSON.stringify(res.data))
      backendError.value = false
    } catch (e) {
      // 鉴权失败（1001/1002）：响应拦截器已调 handleAuthFailure（localhost 不跳 SSO）
      // 网络错误/后端不可用：标记状态，不跳转，让页面渲染并提示，避免白屏
      const authFailed = (e as Error & { authFailed?: boolean }).authFailed === true
      if (!authFailed) backendError.value = true
    }
  }

  /** 应用启动/路由守卫调用，幂等 */
  function init() {
    if (!initPromise) initPromise = doInit()
    return initPromise
  }

  /** 用户手动设置商场ID（账号未绑商场时引导输入） */
  function setMallId(id: number) {
    manualMallId.value = id
    localStorage.setItem(MALL_KEY, String(id))
  }

  /** 清除手动设置的商场ID（恢复使用账号绑定值或缺失） */
  function clearMallId() {
    manualMallId.value = null
    localStorage.removeItem(MALL_KEY)
  }

  /** 鉴权失败：清用户；localhost DEV 不跳 SSO（由 DevAuthGuide 引导手动粘 cookie） */
  function handleAuthFailure() {
    currentUser.value = null
    localStorage.removeItem(USER_KEY)
    if (isLocalDev()) return
    redirectToSso()
  }

  /** 跳 SSO 登录页，登录后回调回当前页（与 mp.sms 一致：/Login?callbackUrl=） */
  function redirectToSso() {
    if (!SSO_LOGIN) return
    location.href = `${SSO_LOGIN}/Login?callbackUrl=${encodeURIComponent(location.href)}`
  }

  /** 退出登录：跳 SSO 登出页（/LoginOut），由其登出后回调重建 mp_session */
  function logout() {
    currentUser.value = null
    manualMallId.value = null
    localStorage.removeItem(USER_KEY)
    localStorage.removeItem(MALL_KEY)
    if (!SSO_LOGIN) return
    location.href = `${SSO_LOGIN}/LoginOut`
  }

  function isLoggedIn() { return !!currentUser.value }

  /** 展示用姓名：优先 realName，其次 name */
  function displayName() {
    const u = currentUser.value
    if (!u) return ''
    return u.realName || u.name || u.id
  }

  return {
    currentUser, backendError, manualMallId, effectiveMallId, needMallId,
    init, logout, handleAuthFailure, setMallId, clearMallId, isLoggedIn, displayName,
  }
})

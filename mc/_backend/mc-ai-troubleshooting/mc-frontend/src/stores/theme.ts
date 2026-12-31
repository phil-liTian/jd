import { defineStore } from 'pinia'
import { ref } from 'vue'
import { fetchUserPreferences, updateUserPreferences } from '../api'

export type ThemeMode = 'light' | 'dark'

export const useThemeStore = defineStore('theme', () => {
  const mode = ref<ThemeMode>('light')

  const apply = (m: ThemeMode) => {
    mode.value = m
    document.documentElement.classList.toggle('dark', m === 'dark')
    localStorage.setItem('mc_theme', m)
  }

  /** 启动时即时应用 localStorage，避免闪烁；登录后用 initFromServer 校准 */
  const initFromLocal = () => {
    const saved = (localStorage.getItem('mc_theme') as ThemeMode) || 'light'
    apply(saved)
  }

  /** 从后端偏好校准（覆盖 localStorage） */
  const initFromServer = async () => {
    try {
      const p = await fetchUserPreferences()
      if (p?.themeMode) apply(p.themeMode as ThemeMode)
    } catch { /* 后端不可用时保持 local */ }
  }

  const toggle = async () => {
    const next: ThemeMode = mode.value === 'dark' ? 'light' : 'dark'
    apply(next)
    try { await updateUserPreferences({ themeMode: next }) } catch { /* 离线仍生效 */ }
  }

  return { mode, initFromLocal, initFromServer, toggle }
})

/** 当前页面是否在 localhost / 127.0.0.1 */
export function isLocalhost(): boolean {
  const host = location.hostname
  return host === 'localhost' || host === '127.0.0.1'
}

/** Vite DEV 模式 + localhost（本地 npm run dev） */
export function isLocalDev(): boolean {
  return import.meta.env.DEV && isLocalhost()
}

/**
 * 将后台菜单 url 转为 vue-router location（对齐 MF3/base menu-nav）。
 */
export function toRouterLocation(
  url: string,
  menuIdentify: string
): { path: string; query: Record<string, string> } | null {
  if (!url || !menuIdentify) return null

  const identify = menuIdentify.replace(/\/$/, '')
  if (!url.includes(identify)) return null

  const [rawPath, queryString] = url.split('?')
  let pathname = rawPath

  try {
    if (/^https?:\/\//i.test(rawPath)) {
      pathname = new URL(rawPath).pathname
    }
  } catch {
    // keep rawPath
  }

  let path = pathname
  if (path.startsWith(identify)) {
    path = path.slice(identify.length) || '/'
  }
  if (!path.startsWith('/')) {
    path = `/${path}`
  }

  const query = queryString
    ? Object.fromEntries(new URLSearchParams(queryString).entries())
    : {}

  return { path, query }
}

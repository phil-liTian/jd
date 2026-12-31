/**
 * 线上 base 若误把 publicPath 写死成 http://localhost:5173/，
 * CSS/JS async chunk 会按该前缀加载（不走 MF manifest 改写）。
 *
 * 例外：5173 是 base_component 的 <mp-layout> WC，绝不能被改写成 /a/mf/。
 */
const BAD_PREFIXES = ['http://localhost:5173/', 'http://127.0.0.1:5173/', '//localhost:5173/']

function isLocalBaseRemote(): boolean {
  const remote = String(import.meta.env.VITE_MF_BASE_REMOTE || '')
  return /localhost:\d+|127\.0\.0\.1:\d+/.test(remote)
}

function resolveGoodPrefix(): string {
  return `${typeof location !== 'undefined' ? location.origin : ''}/a/mf/`
}

function resolveManifestPublicPath(manifestUrl: string): string {
  const base = typeof location !== 'undefined' ? location.href : 'http://localhost/'
  const absolute = new URL(String(manifestUrl), base)
  if (typeof location !== 'undefined' && absolute.hostname === location.hostname) {
    return `${location.origin}${absolute.pathname.replace(/[^/]*$/, '')}`
  }
  if (typeof location !== 'undefined' && location.protocol === 'https:' && absolute.protocol === 'http:') {
    absolute.protocol = 'https:'
  }
  return absolute.href.replace(/[^/]*$/, '')
}

function normalizePublicPath(path: string): string {
  return path.endsWith('/') ? path : `${path}/`
}

function needsPublicPathRewrite(publicPath: string | undefined, manifestUrl: string): boolean {
  if (!publicPath) return true
  if (publicPath.includes('localhost') || publicPath.includes('127.0.0.1')) return true
  return normalizePublicPath(publicPath) !== normalizePublicPath(resolveManifestPublicPath(manifestUrl))
}

export function rewriteBadPublicPathUrl(url: string): string {
  if (!url || isLocalBaseRemote()) return url
  if (/:\/\/(?:localhost|127\.0\.0\.1):5173\/index\.js(?:\?|$)/.test(url)) {
    return url
  }
  for (const bad of BAD_PREFIXES) {
    if (url.startsWith(bad)) {
      return resolveGoodPrefix() + url.slice(bad.length)
    }
  }
  if (typeof location !== 'undefined' && location.protocol === 'https:' && url.startsWith('http://')) {
    try {
      const parsed = new URL(url)
      if (parsed.hostname === location.hostname) {
        return url.replace(/^http:/, 'https:')
      }
    } catch {
      /* ignore malformed url */
    }
  }
  return url
}

export function installBadPublicPathRewrite() {
  if (typeof window === 'undefined' || (window as any).__mfBadPublicPathPatched) return
  ;(window as any).__mfBadPublicPathPatched = true

  const patchProp = (proto: object, prop: 'href' | 'src') => {
    const desc = Object.getOwnPropertyDescriptor(proto, prop)
    if (!desc?.set || !desc.get) return
    Object.defineProperty(proto, prop, {
      configurable: true,
      enumerable: desc.enumerable,
      get() {
        return desc.get!.call(this)
      },
      set(value: string) {
        desc.set!.call(this, rewriteBadPublicPathUrl(String(value ?? '')))
      }
    })
  }

  patchProp(HTMLLinkElement.prototype, 'href')
  patchProp(HTMLScriptElement.prototype, 'src')

  const rawSetAttribute = Element.prototype.setAttribute
  Element.prototype.setAttribute = function (name: string, value: string) {
    if ((name === 'href' || name === 'src') && typeof value === 'string') {
      value = rewriteBadPublicPathUrl(value)
    }
    return rawSetAttribute.call(this, name, value)
  }
}

export default function fixBaseManifestPublicPath() {
  installBadPublicPathRewrite()

  return {
    name: 'fix-base-manifest-public-path',
    apply() {
      return {
        fetch(url: string, init?: RequestInit) {
          return fetch(url, init).then(async (res) => {
            if (!res.ok || !String(url).includes('mf-manifest')) {
              return res
            }
            if (isLocalBaseRemote()) {
              return res
            }
            try {
              const json = await res.clone().json()
              const publicPath = json?.metaData?.publicPath as string | undefined

              if (!json?.metaData || !needsPublicPathRewrite(publicPath, String(url))) {
                return res
              }

              json.metaData.publicPath = resolveManifestPublicPath(String(url))

              return new Response(JSON.stringify(json), {
                status: res.status,
                statusText: res.statusText,
                headers: { 'Content-Type': 'application/json' }
              })
            } catch {
              return res
            }
          })
        }
      }
    }
  }
}

/**
 * 预注册 <mp-layout>，供 bootstrap 在 base/Layout 挂载前调用。
 *
 * 远程 base/Layout（/a/mf）走 mpres CDN 清单注入 WC 时，dev 下可能出现
 * script onload 不回调、ready 永远 false；此处用 whenDefined 兜底。
 * 与 metacrm 本地 5175+5173 方案互补：只起 crm.client 时走 CDN 清单即可。
 */
const TAG = 'mp-layout'

// 走环境变量，dev 用相对路径（经 Vite 代理避免 CORS），prod/test 用完整 URL；
// 未配置时回退到原硬编码逻辑，保证旧环境不受影响。
const MANIFEST_URL =
  import.meta.env.VITE_MPRES_MANIFEST ||
  (import.meta.env.DEV
    ? '/api/mpres/manifest'
    : 'https://paascrm.mallcoo.cn/api/mpres/manifest')

// 与 MANIFEST_URL 互斥且优先：配了它就直连该脚本，不拉 CDN 清单。
// 本地联调 mp-layout（5173）时必须走这条，否则清单会先注册 <mp-layout>，
// 基座的 loadMpLayout 检测到已注册直接短路，本地 WC 永不生效。
const SCRIPT_URL = import.meta.env.VITE_MP_LAYOUT_SCRIPT || ''

const WAIT_MS = 20_000

type ManifestPayload = {
  styles?: string[]
  headScripts?: string[]
  bodyScripts?: string[]
}

let loading: Promise<void> | null = null

function isRegistered(): boolean {
  return typeof customElements !== 'undefined' && !!customElements.get(TAG)
}

function waitForTag(): Promise<void> {
  if (isRegistered()) return Promise.resolve()
  return Promise.race([
    customElements.whenDefined(TAG).then(() => undefined),
    new Promise<void>((_, reject) => {
      setTimeout(
        () => reject(new Error(`[mp-layout] 等待 <${TAG}> 注册超时（${WAIT_MS}ms）`)),
        WAIT_MS
      )
    })
  ])
}

function injectStyles(urls: string[]): void {
  for (const href of urls) {
    if (document.querySelector(`link[rel="stylesheet"][href="${href}"]`)) continue
    const link = document.createElement('link')
    link.rel = 'stylesheet'
    link.href = href
    document.head.appendChild(link)
  }
}

function loadScript(src: string, target: ParentNode): Promise<void> {
  const exists = Array.from(document.scripts).some(
    (script) => script.getAttribute('src') === src || script.src === src
  )
  if (exists) return waitForTag()

  return new Promise((resolve, reject) => {
    const script = document.createElement('script')
    script.src = src
    script.async = false
    script.dataset.mpLayout = '1'
    script.onload = () => {
      waitForTag().then(resolve).catch(reject)
    }
    script.onerror = () => reject(new Error(`[mp-layout] 脚本加载失败: ${src}`))
    target.appendChild(script)
  })
}

async function loadFromManifest(url: string): Promise<void> {
  const response = await fetch(url, { cache: 'no-cache' })
  if (!response.ok) {
    throw new Error(`[mp-layout] CDN 清单响应异常: ${response.status}`)
  }

  const json = (await response.json()) as { data?: ManifestPayload } & ManifestPayload
  const payload = json.data ?? json

  injectStyles(payload.styles ?? [])

  for (const src of payload.headScripts ?? []) {
    await loadScript(src, document.head)
  }

  const bodyTarget = document.body || document.head
  for (const src of payload.bodyScripts ?? []) {
    await loadScript(src, bodyTarget)
  }

  await waitForTag()
}

export function ensureMpLayoutReady(): Promise<void> {
  if (isRegistered()) return Promise.resolve()
  if (!loading) {
    const load = SCRIPT_URL
      ? loadScript(SCRIPT_URL, document.head)
      : loadFromManifest(MANIFEST_URL)
    loading = load.catch((err) => {
      loading = null
      throw err
    })
  }
  return loading
}

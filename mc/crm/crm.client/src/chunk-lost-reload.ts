/**
 * 发版/热部署会整体替换静态文件目录：旧会话（已打开的标签页、旧缓存的入口）仍引用
 * 的异步 JS chunk（路由懒加载、MF remote）已不在线上，触发懒加载时 404，页面卡死
 * 白屏，用户只能自己强刷。
 *
 * 本模块检测此类「旧资源丢失」后自动刷新一次页面拉取新版本，把强刷从用户手里收回来。
 * 防刷新风暴：60 秒内最多自动刷新一次（sessionStorage 记录），若刷新后仍失败
 * （说明不是发版导致，多为网络/部署故障），不再循环刷新。
 */

let installed = false

const RELOAD_MARK_KEY = '__chunk_lost_reload_at'
const RELOAD_INTERVAL_MS = 60_000

function recentlyReloaded(): boolean {
    try {
        const at = Number(sessionStorage.getItem(RELOAD_MARK_KEY) || 0)
        return at > 0 && Date.now() - at < RELOAD_INTERVAL_MS
    } catch {
        return false
    }
}

function markReloaded(): void {
    try {
        sessionStorage.setItem(RELOAD_MARK_KEY, String(Date.now()))
    } catch {
        /* sessionStorage 不可用时只是失去防风暴保护，不影响刷新 */
    }
}

/**
 * 命中发版丢 chunk 的典型报错文案（Vite/webpack 动态 import 失败、
 * 以及 Safari/Firefox 对 module script 加载失败的表述）
 */
export function isChunkLoadError(err: unknown): boolean {
    const msg = String((err as Error)?.message || err || '')
    return /Failed to fetch dynamically imported module|error loading dynamically imported module|Importing a module script failed|ChunkLoadError|Loading chunk [\w-]+ failed/i.test(msg)
}

/** 检测到旧资源丢失时自动刷新一次；60 秒内已刷新过则只告警不再刷新 */
export function reloadForChunkLost(reason: string): void {
    if (recentlyReloaded()) {
        console.warn('[clyconfig] 资源加载失败但刚刷新过，不再自动刷新：', reason)
        return
    }
    console.warn('[clyconfig] 检测到发布新版后的旧资源加载失败，自动刷新页面：', reason)
    markReloaded()
    location.reload()
}

/**
 * 装载全局监听。须在入口最早执行（main.ts 的同步阶段），才能兜住应用启动链自身的失败：
 * 1. `vite:preloadError`：Vite 的 __vitePreload 包装的所有懒加载失败都会派发到 window；
 * 2. unhandledrejection / error 兜底：未走 __vitePreload 的裸动态 import（如 MF remote）。
 */
export function installChunkLostReload(): void {
    if (installed) return
    installed = true

    window.addEventListener('vite:preloadError', (event) => {
        event.preventDefault()
        reloadForChunkLost('vite:preloadError')
    })

    window.addEventListener('unhandledrejection', (event) => {
        if (isChunkLoadError(event.reason)) {
            reloadForChunkLost(`unhandledrejection: ${String(event.reason)}`)
        }
    })

    window.addEventListener(
        'error',
        (event) => {
            if (event.error && isChunkLoadError(event.error)) {
                reloadForChunkLost(`error: ${String(event.error)}`)
            }
        },
        true
    )
}

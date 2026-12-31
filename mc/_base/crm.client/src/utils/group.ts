/**
 * 当前集团上下文（groupId）工具
 *
 * 外层基座（paascrm）是集团级页面：用户进入任意页面时，浏览器地址栏已带集团参数，形如
 *   https://paascrm.mallcoo.cn/a/clyconfig/plan/loyalty/list?lang=zh-CN&groupId=3
 * 子应用路由为 history 模式（base `/a/clyconfig`），基座不重写 query，
 * 因此直接读浏览器地址栏（location.search）即可定位当前集团。
 *
 * 业务口径：链接里带集团就定位链接中的集团；链接里没有集团则不给数据（不跳默认集团、不兜底成全部集团）。
 */

/** 从浏览器地址栏解析当前集团 ID；无参数或非法（非正整数）时返回 null */
export function getCurrentGroupId(): number | null {
  const raw = new URLSearchParams(window.location.search).get('groupId')
  if (!raw) {
    return null
  }
  const value = Number(raw)
  return Number.isInteger(value) && value > 0 ? value : null
}

/** 当前集团 ID 的字符串形式（用于与路由 query 比对、拼接跳转链接） */
export function getCurrentGroupIdText(): string | null {
  const groupId = getCurrentGroupId()
  return groupId === null ? null : String(groupId)
}

/** 集团切换监听安装标记（防止重复包装 history 方法） */
const GROUP_WATCHER_FLAG = '__crmGroupWatcherInstalled'

/**
 * 安装集团切换监听：页面运行期间浏览器地址栏的 groupId 与页面加载时不同，
 * 即整页刷新（location.reload），保证页面数据与当前集团一致。
 *
 * 背景：基座（paascrm）发现用户无当前集团权限、或切换集团时，会通过
 * history.replaceState 静默改写地址栏（不触发 popstate），而页面只在 onMounted
 * 加载一次数据，必须整页刷新才能让所有按集团过滤的数据随之更新。
 *
 * 覆盖三类来源：
 * - history.pushState（站内导航，正常情况下 groupId 不变，不刷新）
 * - history.replaceState（基座回退/切换集团的主路径）
 * - popstate（浏览器前进/后退）
 *
 * 约束：
 * - 幂等：重复安装不重复包装
 * - 地址栏没有 groupId（集团参数缺失）时不刷新不拦截，保持旧行为
 * - 只监听不纠正 URL，刷新始终基于地址栏现状
 */
export function installGroupChangeWatcher(): void {
  if (typeof window === 'undefined') return
  if ((window as any)[GROUP_WATCHER_FLAG]) return
  ;(window as any)[GROUP_WATCHER_FLAG] = true

  // 页面加载时的集团作为基线，后续与之比对
  const baselineGroupId = getCurrentGroupId()

  const reloadIfGroupChanged = () => {
    const currentGroupId = getCurrentGroupId()
    // 地址栏集团缺失或不变时维持现状
    if (currentGroupId === null || currentGroupId === baselineGroupId) return
    window.location.reload()
  }

  // 包装 history 写方法：调用原方法比对前后集团，变化才刷新
  const wrapHistoryMethod = (method: 'pushState' | 'replaceState') => {
    const raw = window.history[method]
    window.history[method] = function (this: History, ...args: Parameters<History['pushState']>) {
      const result = raw.apply(this, args)
      reloadIfGroupChanged()
      return result
    }
  }
  wrapHistoryMethod('pushState')
  wrapHistoryMethod('replaceState')

  window.addEventListener('popstate', reloadIfGroupChanged)
}

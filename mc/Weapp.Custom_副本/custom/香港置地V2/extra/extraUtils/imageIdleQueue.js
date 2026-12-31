/**
 * 图片空闲预加载队列
 *
 * 背景：mc-image 懒加载后，视口外的图片不下载。开发者工具测试时希望
 * "空闲时"（滚动停止 800ms 后）把等待中的图片按距离视口远近逐个预加载，
 * 提升滚动时的出图速度。
 *
 * 机制：
 * 1. mc-image 懒加载实例注册到 waiters（含组件引用 + 取消函数）
 * 2. 页面滚动时重置 idleTimer，停止滚动 800ms 后触发 flush
 * 3. flush 时按距视口距离排序，逐个 doLoad（间隔 50ms 避免突发并发）
 * 4. IntersectionObserver 先触发的实例自动从队列移除（不重复加载）
 *
 * 极简实现：模块级数组，页面唯一、组件生命周期自注册自清理。
 */

const IDLE_DELAY = 800 // 滚动停止后等待时长
const FLUSH_INTERVAL = 50 // 逐张加载间隔

const waiters = []
let idleTimer = null
let flushing = false

/* 注册一个等待中的 mc-image 实例，返回取消函数
 * getter: 返回 { comp, getRect }，comp 为组件实例，getRect 返回距视口距离 */
export function addImageWaiter (comp, getDistance) {
  const waiter = { comp, getDistance, cancelled: false }
  waiters.push(waiter)
  scheduleIdleFlush()
  return () => {
    waiter.cancelled = true
    const idx = waiters.indexOf(waiter)
    if (idx > -1) waiters.splice(idx, 1)
  }
}

/* 通知队列：有新的 waiter 加入，重新计时 */
function scheduleIdleFlush () {
  if (idleTimer) clearTimeout(idleTimer)
  idleTimer = setTimeout(() => {
    idleTimer = null
    flush()
  }, IDLE_DELAY)
}

/* 页面滚动手动触发重置计时（home 页面 onPageScroll 调用） */
export function notifyScroll () {
  if (waiters.length === 0) return
  scheduleIdleFlush()
}

/* 调试接口：返回当前队列状态（测试用） */
export function getQueueStatus () {
  return {
    waiters: waiters.length,
    flushing,
    hasIdleTimer: !!idleTimer,
  }
}

/* 空闲批量预加载：按距离排序，逐个触发 */
function flush () {
  if (flushing || waiters.length === 0) return
  flushing = true

  // 异步收集距离，排序后逐个加载
  const active = waiters.filter(w => !w.cancelled && w.comp._pendingSrc)
  if (active.length === 0) {
    flushing = false
    return
  }

  Promise.all(active.map(w => {
    return w.getDistance().then(dist => ({ waiter: w, dist })).catch(() => ({ waiter: w, dist: Infinity }))
  })).then(items => {
    items.sort((a, b) => a.dist - b.dist)
    let i = 0
    function next () {
      if (i >= items.length) {
        flushing = false
        return
      }
      const { waiter } = items[i++]
      if (!waiter.cancelled && waiter.comp._pendingSrc && !waiter.comp.data.localSrc) {
        waiter.comp.doLoad(waiter.comp._pendingSrc)
      }
      setTimeout(next, FLUSH_INTERVAL)
    }
    next()
  }).catch(() => {
    flushing = false
  })
}

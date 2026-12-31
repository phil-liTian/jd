/**
 * 首页下拉刷新 → homeV2 楼层组件数据刷新 的事件总线
 *
 * 背景：homeV2 楼层组件（wbc-home-*）通过 template 挂载，页面 onPullDownRefresh
 * （平台 initPageData 注入）只刷新 pageJson 模板数据，组件实例不重建、attached
 * 不会重跑。页面包装 onPullDownRefresh 时调 emitHomeRefresh()，组件通过
 * homeRefreshBehavior 订阅后重拉各自数据。
 *
 * 极简实现：模块级数组，页面唯一、组件生命周期自注册自清理，无跨页面串扰。
 */

const listeners = []

/* 订阅刷新事件，返回退订函数（组件 detached 时调用） */
export function onHomeRefresh (callback) {
  listeners.push(callback)
  return () => {
    const idx = listeners.indexOf(callback)
    if (idx > -1) listeners.splice(idx, 1)
  }
}

/* 广播刷新（页面 onPullDownRefresh 调用）；单个组件异常不影响其他组件 */
export function emitHomeRefresh () {
  listeners.slice().forEach(callback => {
    try {
      callback()
    } catch (e) {
      // eslint-disable-next-line no-console
      console.log('homeRefresh callback error', e)
    }
  })
}

import { onHomeRefresh } from '../../extraUtils/homeRefreshBus'

/**
 * homeV2 楼层组件统一的下拉刷新订阅：
 * attached 时订阅页面刷新广播（homeRefreshBus），收到后调 this.load() 重拉数据；
 * detached 时自动退订。挂载本 Behavior 的组件只需保证 methods 里存在 load()。
 *
 * 与组件自身 lifetimes 合并执行（小程序 Behavior 生命周期为追加非覆盖），
 * 组件自己的 attached 逻辑不受影响。
 */
export default Behavior({
  lifetimes: {
    attached () {
      this._offHomeRefresh = onHomeRefresh(() => {
        this.load && this.load()
      })
    },
    detached () {
      this._offHomeRefresh && this._offHomeRefresh()
      this._offHomeRefresh = null
    },
  },
})

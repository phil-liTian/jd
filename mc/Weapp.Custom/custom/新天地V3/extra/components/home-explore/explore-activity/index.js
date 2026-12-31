import { getHomeConfig } from '../../../apis/config'
import commonBehavior from '../../commonBehavior'
import { prefetchActivity, resolveActivityCid } from '../prefetch'

Component({
  behaviors: [commonBehavior],
  properties: {
    // 当前业态：social / office / life
    tabType: {
      type: String,
      value: 'social',
      observer (val) {
        // 业态切换时重新加载（按业态缓存，切回已取过的业态不会重复请求）
        if (this._initDone && val) this._loadData()
      },
    },
  },
  data: {
    // 活动卡片列表（由接口动态填充后传给 activity-item）
    list: [],
    // 当前生效的活动分类ID（从配置中心读取，供后续跳转使用）
    activityCid: '-1',
  },
  lifetimes: {
    attached () {
      this._loadData()
      this._initDone = true
    },
  },
  methods: {
    // 挂载/业态变更时取数：复用 prefetchActivity 的 memoized promise。
    // 因父组件用 <view hidden> 切换显隐（实例不销毁），挂载只发生一次 →
    // 切回已访问过的 tab 时直接复用已有 data，不再重复请求。
    _loadData () {
      const tabType = this.data.tabType
      // 尽早设置 activityCid（供父组件 onMoreTap 在列表加载完成前使用）；
      // getHomeConfig 命中 isSavePromise 缓存，不产生额外请求
      getHomeConfig().then(cfg => {
        this.setData({ activityCid: resolveActivityCid(cfg, tabType) })
      })
      this._loadPromise = prefetchActivity(tabType).then(
        ({ list, activityCid }) => {
          this.setData({ list, activityCid })
          // 通知父组件内容已就绪，重新量取高度维持 min-height
          this.triggerEvent('dataload')
        }
      )
      return this._loadPromise
    },
  },
})

import { goRoutePage } from '../../../../utils/route/route.js'
import commonBehavior from '../../commonBehavior'
import { prefetchService } from '../prefetch'

Component({
  behaviors: [commonBehavior],
  data: {
    // hero：首卡（大卡），用 topImage（未配置 topImage 时为 null，全部按小卡展示）；
    // list：小卡扁平数组，flex 自动撑开排列
    // 每项：image 底图，topImage 首卡大图，serviceName 标签文字，id 跳转/详情用
    hero: null,
    list: [],
  },
  lifetimes: {
    // 复用 prefetchService 的 memoized promise。
    // 因父组件用 <view hidden> 切换显隐（实例不销毁），挂载只发生一次 →
    // 切回已访问过的 tab 时直接复用已有 data，不再重复请求。
    attached () {
      this._loadData()
    },
  },
  methods: {
    // 拉取服务列表，拆分为 hero 首卡 + 小卡扁平数组（复用 prefetchService 的 memoized promise）。
    // 下拉刷新时由父组件 home-explore.refresh() 调 clearAllCache 后再调此方法。
    _loadData () {
      this._loadPromise = prefetchService().then(({ hero, list }) => {
        this.setData({ hero, list })
        // 通知父组件内容已就绪，重新量取高度维持 min-height
        this.triggerEvent('dataload')
      })
      return this._loadPromise
    },
    // 卡片点击：跳转到服务列表页 /a/content/{mallId}/service/index?serviceId={serviceId}
    // 传入 serviceId 用于定位到具体分类
    onImageTap (e) {
      const { serviceid } = e.currentTarget.dataset

      const mallId =
        (getApp() && getApp().globalData && getApp().globalData.mallId) || ''
      if (serviceid) {
        goRoutePage(`a/content/${mallId}/service/index?serviceId=${serviceid}`)
        return
      }
      this.triggerEvent('cardtap', { row: 0, col: 0, serviceId: serviceid })
    },
  },
})

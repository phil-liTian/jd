import commonBehavior from '../../commonBehavior'
import { prefetchShop } from '../prefetch'

Component({
  behaviors: [commonBehavior],
  properties: {
    // 业务类型：food=美食 / brand=品牌
    // 两者共用同一接口（同 shopType=2），通过 shopTypeNot 区分：
    //   - food  -> shopTypeNot=false  返回项属于「美食」集合
    //   - brand -> shopTypeNot=true 返回项属于「品牌」集合
    type: {
      type: String,
      value: 'food',
      observer (val) {
        if (this._initDone && val) this._loadList()
      },
    },
  },
  data: {
    // 渲染到 shop-card 的数据：{ image, title, shopId, hasDiscount, openingTime }
    list: [],
  },

  ready () {
    this._loadList()
    this._initDone = true
  },
  methods: {
    // 根据 type 调接口；复用 prefetchShop 的 memoized promise。
    // 因父组件用 <view hidden> 切换显隐（实例不销毁），挂载只发生一次 →
    // 切回已访问过的 tab 时直接复用已有 data，不再重复请求。
    _loadList () {
      this._loadPromise = prefetchShop(this.data.type).then(list => {
        this.setData({ list })
        // 通知父组件内容已就绪，重新量取高度维持 min-height
        this.triggerEvent('dataload')
      })
      return this._loadPromise
    },
  },
})

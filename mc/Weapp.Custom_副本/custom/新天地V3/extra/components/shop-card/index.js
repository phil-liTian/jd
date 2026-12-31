import { goRoutePage } from '../../../utils/route/route.js'
import { getPageUrl } from '../../extraUtils/extraUtils'
import commonBehavior from '../commonBehavior'

// 店铺详情 URL：pre/next 模板来源 Mall/utils/route/routeConfig.js → shop 数组
//   rule: '/a\/home\/\d*\/shop\/detail'  →  pre='home', next='shop/detail'
//   query 参数名取该条目 meta.businessSrcKey: 'id'
const SHOP_DETAIL_FIELD = 'shopId'

Component({
  behaviors: [commonBehavior],
  properties: {
    // 业务对象：{ image, title, shopId, hasDiscount, openingTime, link }
    // 必传：item.image、item.title 用于渲染
    // 可选：item.shopId 用于跳店铺详情；item.link 用于其他场景
    item: { type: Object, value: null },
  },
  data: {},
  methods: {
    onTap () {
      const item = this.data.item || {}
      const shopId = item[SHOP_DETAIL_FIELD]
      if (!shopId) return
      const { detailUrl } = getPageUrl([
        { name: 'detail', pre: 'home', next: `shop/detail?id=${shopId}` },
      ])
      goRoutePage(detailUrl)
    },
  },
})
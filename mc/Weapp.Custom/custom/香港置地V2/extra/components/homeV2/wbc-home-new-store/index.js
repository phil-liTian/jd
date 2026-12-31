import commonBehavior from '../../commonBehavior'
import homeRefreshBehavior from '../homeRefreshBehavior'
import { getHomeConfig, HOME_KEYS } from '../../../apis/homeConfig'
import { getShop } from '../../../apis/shop'
import { toArray } from '../../../extraUtils/customComponentConfig'
import { ROUTES, DEFAULTS, NEW_STORE_ICONS } from '../../../config/homeConstants'

Component({
  behaviors: [commonBehavior, homeRefreshBehavior],

  data: {
    show: false,
    list: [],
    moreUrl: ROUTES.shopList,
    icons: NEW_STORE_ICONS,
  },

  lifetimes: {
    attached () {
      this.load()
    },
  },

  methods: {
    /* 配置驱动渲染；首次 attached 与下拉刷新广播（homeRefreshBehavior）共用 */
    load () {
      return getHomeConfig()
        .then(config => {
          const c = config[HOME_KEYS.newStore] || {}
          const cards = this.normalizeList(c.cardList)
          if (!cards.length) return
          return this.fillShopInfo(cards).then(list => {
            if (!list.length) return
            this.setData({ show: true, list })
          })
        })
        .catch(() => {})
    },
    normalizeList (list) {
      return toArray(list)
        .map((item, idx) => ({
          image: item.image || '',
          // select-shop 缺省多选返回数组，显式单选返回数字，两种都要兼容
          shopId: Array.isArray(item.shop) ? item.shop[0] : item.shop,
          title: item.title || '',
          subTitle: item.subTitle || '',
          sort: Number(item.sort) || 0,
          idx,
        }))
        .filter(item => item.image && item.shopId)
        .sort((a, b) => (a.sort - b.sort) || (a.idx - b.idx))
        .slice(0, DEFAULTS.maxCardCount)
    },

    /**
     * 补商户名/简介，顺带过滤失效商户。
     *
     * 两类失败要区别对待：
     *   接口通但商户为空 → 商户已下架，自动标识「已失效」并隐藏，C 端不展示该卡片
     *   接口本身失败     → 网络抖动，保留卡片按配置文案渲染，
     *                      否则一次抖动会让整个模块集体消失
     */
    fillShopInfo (cards) {
      return Promise.all(
        cards.map(card =>
          getShop(card.shopId)
            .then(res => {
              const shop = res && res.d
              if (!shop) {
                // 商户失效：自动标识并隐藏，C 端不展示该卡片
                return null
              }
              return {
                ...card,
                title: card.title || shop.Name || '',
                subTitle: card.subTitle || shop.Desc || '',
                url: `${ROUTES.shopDetail}?id=${card.shopId}`,
              }
            })
            .catch(() => ({
              ...card,
              url: `${ROUTES.shopDetail}?id=${card.shopId}`,
            }))
        )
      ).then(list => list.filter(Boolean))
    },
  },
})

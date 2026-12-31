import commonBehavior from '../../commonBehavior'
import homeRefreshBehavior from '../homeRefreshBehavior'
import { getHomeConfig, HOME_KEYS } from '../../../apis/homeConfig'
import { extractLinkUrl, toArray } from '../../../extraUtils/customComponentConfig'
import { ROUTES, DEFAULTS, WEST_BUND_ICONS } from '../../../config/homeConstants'

Component({
  behaviors: [commonBehavior, homeRefreshBehavior],

  data: {
    show: false,
    list: [],
    moreUrl: ROUTES.westBundList,
    icons: WEST_BUND_ICONS,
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
          const c = config[HOME_KEYS.westBund] || {}
          const list = this.normalizeList(c.cardList)
          if (!list.length) return
          this.setData({ show: true, list })
        })
        .catch(() => {})
    },
    /**
     * 首页只用 cardConfig（图片 + 标题 + 副标题 + 跳转）。
     * 超出 5 张直接截断：后台已限制，这里只防脏数据。
     * isExternal 不在 C 端分支处理 —— goRoutePage 会按 url 形态自动选
     * webview / navigateToMiniProgram，该开关在 B 端起提示作用。
     */
    normalizeList (list) {
      return toArray(list)
        .map((item, idx) => {
          const card = item.cardConfig || {}
          return {
            image: card.image || '',
            title: card.title || '',
            subTitle: card.subTitle || '',
            url: extractLinkUrl(card.contentUrl),
            idx,
          }
        })
        .filter(item => item.image)
        .slice(0, DEFAULTS.maxCardCount)
    },
  },
})

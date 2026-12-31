import { getHomeConfig, HOME_KEYS } from '../../../extra/apis/homeConfig'
import { extractLinkUrl, toArray } from '../../../extra/extraUtils/customComponentConfig'

const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')

Page(
  master.build({
    data: {
      list: [],
      loaded: false,
      navHeight: 0,
    },

    onLoad () {
      const { statusBarHeight = 20 } = getApp().globalData || {}
      this.setData({ navHeight: statusBarHeight + 44 })

      getHomeConfig()
        .then(config => {
          const c = config[HOME_KEYS.westBund] || {}
          this.setData({ list: this.normalizeList(c.cardList), loaded: true })
        })
        .catch(() => {
          this.setData({ loaded: true })
        })
    },

    onShareAppMessage () {
      return { path: common.getShareUrl(`${this.domain}a/home/${getApp().globalData.mallId}`) }
    },

    /* 列表页取 listConfig（列表图片 + 列表简介），标题与跳转仍来自 cardConfig */
    normalizeList (list) {
      return toArray(list)
        .map((item, idx) => {
          const card = item.cardConfig || {}
          const row = item.listConfig || {}
          return {
            image: row.image || card.image || '',
            summary: row.summary || '',
            title: card.title || '',
            url: extractLinkUrl(card.contentUrl),
            idx,
          }
        })
        .filter(item => item.image)
    },

    onItemTap (e) {
      const { url } = e.currentTarget.dataset
      if (!url) return
      common.goRoutePage(url)
    },
  })
)

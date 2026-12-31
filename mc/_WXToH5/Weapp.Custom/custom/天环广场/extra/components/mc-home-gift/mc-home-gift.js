const common = require('../../../utils/common.js')
import myBehavior from '../commonBehavior.js'
const { getHomeConfig } = require('../../apis/commonConfig')
import { thousandSeparator } from '../../extraUtils/extraUtils'

Component({
  behaviors: [myBehavior],
  data: {
    showComponent: false,
    giftList: [],
    hasMore: false,
    giftTitle: 'HOT潮兑好礼',
    giftMoreUrl: '',
    showScrollbar: false,
    scrollProgress: 0,
    thumbWidthPercent: 100,
    thumbTranslateMax: 0,
  },
  lifetimes: {
    ready () {
      this._getConfig()
      this._getgiftTypes()
    },
  },
  methods: {
    _getConfig () {
      getHomeConfig().then(cfg => {
        const update = {}
        if (cfg.gifttitle) update.giftTitle = cfg.gifttitle
        if (cfg.giftmoreurl) update.giftMoreUrl = cfg.giftmoreurl.Url
        if (Object.keys(update).length) this.setData(update)
      }).catch(err => {
        console.warn('[mc-home-gift] 配置读取失败', err)
      })
    },

    _getgiftTypes () {
      const params = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/TH/giftType`, params, {
        successCallback: res => {
          const list = res.d.data
          if (list && list.length > 0) {
            this._getgiftList(list[0].typeId)
          }
        },
      })
    },

    _getgiftList (typeId) {
      const params = {
        MallID: getApp().globalData.mallId,
        id: typeId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/TH/giftList`, params, {
        successCallback: res => {
          const list = res.d.data
          if (!list || list.length === 0) {
            this.setData({ showComponent: false })
            return
          }

          const hasMore = list.length > 10
          const showList = hasMore ? list.slice(0, 10) : list
          for (const item of showList) {
            item.payBonus = thousandSeparator(item.payBonus)
            item.giftPhoto = common.formatImgUrl(item.giftPhoto, 340, 340, 1, 100, 'png')
            item.url = `${getApp().globalData.domain}a/gift/${getApp().globalData.mallId}/detail?gid=${item.giftId}`
          }
          this.setData({ giftList: showList, showComponent: true, hasMore })
          this._setDefaultMoreUrl()
          this.checkOverflow()
        },
      })
    },

    _setDefaultMoreUrl () {
      if (!this.data.giftMoreUrl) {
        const url = `${getApp().globalData.domain}a/gift/${getApp().globalData.mallId}`
        this.setData({ giftMoreUrl: url })
      }
    },

    checkOverflow () {
      setTimeout(() => {
        const query = this.createSelectorQuery()
        query.select('.gift-scroll').boundingClientRect()
        query.select('.gift-scroll-content').boundingClientRect()
        query.exec(([container, content]) => {
          if (container && content) {
            this._containerWidth = container.width
            this._contentWidth = content.width
            const thumbWidthPercent = content.width > 0
              ? (container.width / content.width) * 100
              : 100
            const thumbTranslateMax = thumbWidthPercent < 100
              ? ((100 - thumbWidthPercent) / thumbWidthPercent) * 100
              : 0
            this.setData({
              showScrollbar: content.width > container.width,
              thumbWidthPercent,
              thumbTranslateMax,
            })
          }
        })
      }, 300)
    },

    onScroll (e) {
      const { scrollLeft, scrollWidth } = e.detail
      const clientWidth = this._containerWidth || 0
      const maxScroll = scrollWidth - clientWidth
      if (maxScroll > 0) {
        this.setData({
          scrollProgress: scrollLeft / maxScroll,
        })
      }
    },

    gotoPage (e) {
      const { url } = e.currentTarget.dataset
      common.goRoutePage(url)
    },

    goToMore () {
      if (this.data.giftMoreUrl) {
        common.goRoutePage(this.data.giftMoreUrl)
      }
    },
  },
})

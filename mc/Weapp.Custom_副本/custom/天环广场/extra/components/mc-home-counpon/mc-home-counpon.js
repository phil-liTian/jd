const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
import myBehavior from '../commonBehavior.js'
const { getHomeConfig } = require('../../apis/commonConfig')

Component({
  behaviors: [myBehavior],
  data: {
    showComponent: false,
    counponList: [],
    hasMore: false,
    couponTitle: '超型福利券',
    couponMoreUrl: '',
    showScrollbar: false,
    scrollProgress: 0,
    thumbWidthPercent: 100,
    thumbTranslateMax: 0,
  },
  lifetimes: {
    ready () {
      this._getConfig()
      this._getCounponList()
    },
  },
  methods: {
    _getConfig () {
      getHomeConfig().then(cfg => {
        const update = {}
        if (cfg.coupontitle) update.couponTitle = cfg.coupontitle
        if (cfg.couponmoreurl) update.couponMoreUrl = cfg.couponmoreurl.Url
        if (Object.keys(update).length) this.setData(update)
      }).catch(err => {
        console.warn('[mc-home-counpon] 配置读取失败', err)
      })
    },

    _getCounponList () {
      const { mallId, domain } = getApp().globalData
      const preferentialParams = { MallID: mallId }
      const proIndexParams = {
        MallID: mallId,
        Type: '2',
        dataType: 0,
        orderField: 1,
        pageIndex: 1,
        pageSize: 200,
      }

      Promise.all([
        common.invokeAPI(`${domain}api/customv3/TH/preferentialList`, preferentialParams),
        common.invokeAPI(`${api.ApiRootUrl_Hui_Promotion}GetProIndexList`, proIndexParams),
      ]).then(([prefRes, proRes]) => {
        const list = prefRes.d.data
        if (!list || list.length === 0) {
          this.setData({ showComponent: false })
          return
        }

        // 根据 GetProIndexList 返回的优惠 ID 集合过滤,不在列表中的不显示
        const proList = (proRes.d && proRes.d.PromotionModelList) || []
        const validIds = new Set(proList.map(item => item.ID))
        const filteredList = list.filter(item => validIds.has(item.preferentialId))

        if (filteredList.length === 0) {
          this.setData({ showComponent: false })
          return
        }

        const hasMore = filteredList.length > 4
        const showList = hasMore ? filteredList.slice(0, 10) : filteredList
        for (const item of showList) {
          item.preferentialImg = common.formatImgUrl(item.preferentialSmallImg || item.preferentialImg, 100, 100, 0, 100, '_raw')
          item.startTime = common.dateFormat(item.startTime, 'yyyy.MM.dd')
          item.endTime = common.dateFormat(item.endTime, 'yyyy.MM.dd')
          // 年份取后两位，拼成 26.02.06-26.03.06 紧凑格式
          item.timeRange = `${item.startTime.slice(2)}-${item.endTime.slice(2)}`
          item.url = `${domain}a/hui/${mallId}/promotion/detail?id=${item.preferentialId}`
        }
        this.setData({ counponList: showList, showComponent: true, hasMore })
        this.checkOverflow()
      }).catch(err => {
        console.warn('[mc-home-counpon] 券列表获取失败', err)
        this.setData({ showComponent: false })
      })
    },

    checkOverflow () {
      setTimeout(() => {
        const query = this.createSelectorQuery()
        query.select('.coupon-scroll').boundingClientRect()
        query.select('.coupon-scroll-content').boundingClientRect()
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

    goToMore () {
      if (this.data.couponMoreUrl) {
        common.goRoutePage(this.data.couponMoreUrl)
      }
    },

  },
})

const common = require('../../../../utils/common.js')
const { getMemberRaidersCard } = require('../../../../extra/apis/user/index')
const { getCenterConfig } = require('../../../../extra/apis/commonConfig')

Component({
  options: {
    addGlobalClass: true,
  },
  properties: {
    currentCardLevel: {
      type: [Number, String],
      value: null,
    },
  },
  observers: {
    'currentCardLevel' (val) {
      if (val == null) return
      if (this._centerConfig) {
        this._renderByLevel(val)
      } else if (this._configLoading) {
        this._pendingLevel = val
      }
    },
  },
  data: {
    upgradeGifts: [],
    showScrollbar: false,
    scrollProgress: 0,
    thumbWidthPercent: 100,
    thumbTranslateMax: 0,
    scrollLeft: 0,
  },
  lifetimes: {
    ready () {
      console.log('%c [mc-upgrade-gift] ready ===>', 'font-size:20px;color:#5c5c;', 'isLogin:', common.isLogin())
      if (common.isLogin()) {
        this.init()
      }
    },
  },
  methods: {
    init () {
      this._configLoading = true
      Promise.all([getMemberRaidersCard(), getCenterConfig()])
        .then(([cardRes, cfg]) => {
          this._centerConfig = cfg || {}
          this._configLoading = false
          if (cardRes.m !== 1) {
            return
          }
          const cardData = cardRes.d
          const allLevels = cardData.MemberCardConfigList || []
          const currentConfigId = cardData.MenberCardConfigID
          const currentItem = allLevels.find(item => item.ID === currentConfigId)
          const currentCardLevel = currentItem ? currentItem.CardLevel : null
          if (currentCardLevel == null) {
            return
          }

          const targetLevel = this.data.currentCardLevel != null
            ? this.data.currentCardLevel
            : currentCardLevel
          this._renderByLevel(targetLevel)

          if (this._pendingLevel != null) {
            this._renderByLevel(this._pendingLevel)
            this._pendingLevel = null
          }
        })
        .catch(err => {
          this._configLoading = false
          console.warn('[mc-upgrade-gift] init failed', err)
        })
    },

    _renderByLevel (cardLevel) {
      if (cardLevel == null) return
      const cfg = this._centerConfig
      if (!cfg) return
      let gifts = []
      for (let i = 1; i <= 4; i++) {
        const level = parseInt(cfg[`cardLevel${i}`])
        if (level === parseInt(cardLevel)) {
          const list = cfg[`upgradeGiftList${i}`]
          if (Array.isArray(list) && list.length > 0) {
            gifts = list.slice().sort((a, b) => (a.sort || 0) - (b.sort || 0))
          }
          break
        }
      }
      this.setData({
        upgradeGifts: gifts,
        showScrollbar: gifts.length > 3,
        scrollProgress: 0,
        scrollLeft: 0,
      }, () => {
        if (gifts.length > 0) this.checkOverflow()
        else this._containerWidth = 0
      })
    },

    checkOverflow () {
      setTimeout(() => {
        const query = this.createSelectorQuery()
        query.select('.gift-scroll').boundingClientRect()
        query.exec(([container]) => {
          if (!container) {
            console.log('%c [mc-upgrade-gift] checkOverflow 容器不存在 ===>', 'font-size:20px;color:#5c5c;')
            return
          }

          // 手动计算内容宽度: 22(padding) + (255 + 16) × n - 16(last) + 22(spacer)
          const itemWidth = 255
          const itemMargin = 16
          const padding = 22
          const itemCount = this.data.upgradeGifts.length
          const contentWidth = padding + (itemWidth + itemMargin) * itemCount - itemMargin + padding

          // 计算可滚动距离和滑块宽度
          const scrollableWidth = contentWidth - container.width
          const showScrollbar = scrollableWidth > 0

          // thumbWidthPercent: 滑块宽度占轨道宽度的百分比
          const thumbWidthPercent = contentWidth > 0
            ? Math.min(100, (container.width / contentWidth) * 100)
            : 100

          // thumbTranslateMax: 滑块最大移动距离（相对于自身宽度的百分比）
          const thumbTranslateMax = thumbWidthPercent < 100
            ? ((100 - thumbWidthPercent) / thumbWidthPercent) * 100
            : 0

          console.log('%c [mc-upgrade-gift] checkOverflow 计算结果 ===>', 'font-size:20px;color:#5c5c;', {
            containerWidth: container.width,
            contentWidth,
            scrollableWidth,
            showScrollbar,
            thumbWidthPercent,
            thumbTranslateMax,
            'gifts.length': itemCount,
          })

          this._containerWidth = container.width
          this._scrollableWidth = scrollableWidth

          this.setData({
            showScrollbar: itemCount > 3 && showScrollbar,
            thumbWidthPercent,
            thumbTranslateMax,
          })
        })
      }, 300)
    },

    onGiftScroll (e) {
      const { scrollLeft, scrollWidth } = e.detail
      const clientWidth = this._containerWidth || 0
      const maxScroll = scrollWidth - clientWidth
      if (maxScroll > 0) {
        this.setData({ scrollProgress: scrollLeft / maxScroll })
      }
    },

    onGiftTap (e) {
      const { link } = e.currentTarget.dataset
      if (!link) return
      common.goRoutePage(link)
    },
  },
})

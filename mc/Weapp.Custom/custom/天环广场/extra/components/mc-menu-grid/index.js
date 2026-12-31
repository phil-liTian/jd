const common = require('../../../utils/common.js')

Component({
  options: {
    addGlobalClass: true,
  },
  properties: {
    data: {
      type: Object,
      value: {},
      observer(newVal) {
        if (newVal && newVal.RevealEffect === 2) {
          this.calcThumbSize()
          if (newVal.rows) {
            this.checkOverflow()
          }
        }
      },
    },
  },
  data: {
    showScrollbar: false,
    scrollProgress: 0,
    thumbWidthPercent: 100,
    thumbTranslateMax: 0,
  },
  lifetimes: {
    attached() {
      if (this.data.data.RevealEffect === 2) {
        this.calcThumbSize()
        this.checkOverflow()
      }
    },
  },
  methods: {
    calcThumbSize() {
      const { IndexMenuStyle = 5, MenuItemList = [] } = this.data.data
      const total = MenuItemList.length
      if (total <= 0) return
      const thumbWidthPercent = (IndexMenuStyle / total) * 100
      const thumbTranslateMax = thumbWidthPercent < 100
        ? ((100 - thumbWidthPercent) / thumbWidthPercent) * 100
        : 0
      this.setData({ thumbWidthPercent, thumbTranslateMax })
    },
    checkOverflow() {
      setTimeout(() => {
        const query = this.createSelectorQuery()
        query.select('.scroll-wrap').boundingClientRect()
        query.select('.scroll-content').boundingClientRect()
        query.exec(([container, content]) => {
          if (container && content) {
            this._containerWidth = container.width
            this._contentWidth = content.width
            this.setData({
              showScrollbar: content.width > container.width,
            })
          }
        })
      }, 300)
    },
    onScroll(e) {
      const { scrollLeft, scrollWidth } = e.detail
      const clientWidth = this._containerWidth || 0
      const maxScroll = scrollWidth - clientWidth
      if (maxScroll > 0) {
        this.setData({
          scrollProgress: scrollLeft / maxScroll,
        })
      }
    },
    onIconTap(e) {
      const { url, eventarg } = e.currentTarget.dataset
      if (eventarg) {
        try {
          common.saAddEventArg(e.currentTarget.dataset)
        } catch (ex) {}
      }
      if (url) {
        common.goRoutePage(url)
      }
    },
  },
})

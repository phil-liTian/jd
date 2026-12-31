const baseBehavior = require('../../../utils/behavior/baseBehavior.js')
const route = require('../../../utils/route/route.js')
const common = require('../../../utils/common.js')

Component({
  behaviors: [baseBehavior],
  properties: {
    config: { type: Object, value: {} },
    ua_page: { type: String, value: '' },
    idx: { type: Number, value: 0 },
  },
  data: {
    visibleMenus: [],
    showMore: false,
    moreOpen: false,
  },
  observers: {
    'config.MenuItemList': function (items) {
      const menus = items || []
      this.setData({
        visibleMenus: menus.length > 5 ? menus.slice(0, 4) : menus,
        showMore: menus.length > 5,
        moreOpen: false,
      })
    },
  },
  methods: {
    gotoPage (e) {
      this.closeMore()
      route.goRoutePage(e.currentTarget.dataset.url, undefined, false, true)
    },
    openMore () {
      this.setData({ moreOpen: true })
    },
    closeMore () {
      this.setData({ moreOpen: false })
    },
    stopMove () {
      return false
    },
    setNewTip (e) {
      const { taroption, showtipnew } = e.currentTarget.dataset
      if (taroption === 220 && showtipnew) {
        common.invokeAPI(`${getApp().globalData.domain}api/goldpark/Member/SetNewTip`, {
          MallId: getApp().globalData.mallId,
        }, {
          successCallback () { return undefined },
          errorCallback () { return undefined },
        })
      }
    },
  },
})

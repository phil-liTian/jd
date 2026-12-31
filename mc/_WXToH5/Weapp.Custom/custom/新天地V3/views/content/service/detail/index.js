const master = require('../../../../utils/app/master.js')
import { getItemDetail } from '../../../../extra/apis/service'

Page(
  master.build({
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      contentHeight: 0,
      headBackgroundValue: '',
      detail: {},
    },

    getWindowRatio () {
      const { windowWidth } = wx.getWindowInfo ? wx.getWindowInfo() : wx.getSystemInfoSync()
      return windowWidth / 750
    },

    onLoad (options) {
      const logoUrl = 'https://i1.mallcoo.cn/sp_mall/80b2o177-c740-4b6b-b69b-3029aa5c7d52.png'
      const statusBarHeight = getApp().globalData.statusBarHeight || 0
      const navbarHeight = statusBarHeight + 44
      const logoHeightPx = 72 * this.getWindowRatio()
      const posY = statusBarHeight + (navbarHeight - statusBarHeight - logoHeightPx) / 2
      this.setData({
        navigationBarHeight: navbarHeight,
        headBackgroundValue: `#ffff url(${logoUrl}) no-repeat center ${posY}px/248rpx 72rpx`,
      })

      const { windowHeight } = wx.getWindowInfo ? wx.getWindowInfo() : wx.getSystemInfoSync()
      const contentHeight = windowHeight - navbarHeight
      this.setData({ contentHeight })

      const id = options && options.id ? parseInt(options.id, 10) : 0
      if (id) {
        this.loadDetail(id)
      }
    },

    async loadDetail (id) {
      const res = await getItemDetail({ itemId: id })
      if (!res || !res.d || !res.d.data) return
      this.setData({ detail: res.d.data })
    },

    onBack () {
      wx.navigateBack()
    },
  })
)

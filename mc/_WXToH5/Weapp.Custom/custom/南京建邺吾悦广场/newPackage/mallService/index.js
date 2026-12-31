const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
import { getMallService } from '../../extra/apis/mallService/mallService'
const headBarHeight = getApp().globalData.statusBarHeight + 44
const scrollHeight = getApp().globalData.windowHeight
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      scrollHeight: scrollHeight,
      headBarHeight: headBarHeight,
      mallServices: null,
    },
    onLoad: function() {
      this.getMallService()
    },
    onReady: function() {},
    async getMallService() {
      const data = {
        MallId: getApp().globalData.mallId,
      }
      wx.showLoading({
        title: '内容加载',
      })
      const res = await getMallService(data).finally(() => {
        wx.hideLoading()
      })
      if (Array.isArray(res?.d)) {
        res.d.map(service => {
          service.photo = common.formatImgUrl(service.photo)
        })
        this.setData({
          mallServices: res.d,
        })
      }
    },
    goRoute(e) {
      const { link } = e.currentTarget.dataset
      common.goRoutePage(link)
    },
  }),
)

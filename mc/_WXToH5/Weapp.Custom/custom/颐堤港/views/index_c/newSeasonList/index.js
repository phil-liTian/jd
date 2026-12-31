const master = require('../../../utils/app/master.js')
import { getProductList } from '../shopGetData'

Page(master.build({
  data: {
    indicatorDots: false,
    currentDot: 0,
    vertical: false,
    autoplay: false,
    interval: 2000,
    duration: 500,
    navTop: getApp().globalData.statusBarHeight + 10,
  },
  onLoad: function () {
    this.getList()
  },
  getList () {
    getProductList.call(this, {type: 2, pageSize: 10})
  },
  swiperhandle (e) {
    this.setData({
      currentDot: e.detail.current,
    })
    // console.log(e, e.detail.current, this, '改变')
  },
}))

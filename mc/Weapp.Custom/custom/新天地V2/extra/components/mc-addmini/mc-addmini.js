// components/mc-swiper/mc-swiper.js
import common from '../../../utils/common.js'
const add_mini_cookie = '_add_mini'

Component({
  /**
   * 组件的属性列表
   */
  properties: {},

  /**
   * 组件的初始数据
   */
  data: {
    showMiniTip: false,
    top: getApp().globalData.statusBarHeight
  },

  /**
   * 组件的方法列表
   */
  methods: {
    closeMiniTip() {
      this.setData({ showMiniTip: false })
      common.setCookie(add_mini_cookie, 'itiandi')
    },
  },

  ready() {
    if (!(common.getCookie(add_mini_cookie) && !common.isNullOrEmpty(add_mini_cookie))) {
      this.setData({
        showMiniTip: true,
      })
    }
  },
})

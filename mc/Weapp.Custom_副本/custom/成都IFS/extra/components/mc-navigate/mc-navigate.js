const common = require('../../../utils/common.js')
const app = getApp()
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    // 导航类型
    type: {
      type: String,
      value: 'back',
    },
    // 按钮文字
    text: {
      type: String,
      value: '返回',
    },
    // 按钮文字颜色 black黑色，blue蓝色，white白色
    textColor: {
      type: String,
      value: 'black',
    },
    // 按钮跳转路径
    url: {
      type: String,
      value: '',
    },
    //背景颜色，默认不传，bgblack为黑色
    bgColor:{
      type: String,
      value: '',
    }
  },
  /**
   * 组件的初始数据
   */
  data: {
    homeUrl: app.globalData.homePageUrl,
  },
  /**
   * 组件的生命周期
   */
  lifetimes: {
    attached: function() {
      // 在组件实例进入页面节点树时执行
    },
    detached: function() {
      // 在组件实例被从页面节点树移除时执行
    },
    ready: function() {},
  },
  /**
   * 组件的方法列表
   */
  methods: {
    // 返回上一页
    handleBack() {
      const pages = getCurrentPages()
      if (pages?.length > 1) {
        wx.navigateBack()
      } else {
        common.goRoutePage(this.data.homeUrl, 'reLaunch')
      }
    },

    // 跳转页面
    gotoPage(e) {
      common.goRoutePage(e.currentTarget.dataset.url)
    },
  },
})

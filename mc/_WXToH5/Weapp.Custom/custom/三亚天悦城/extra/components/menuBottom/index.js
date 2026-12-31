const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
const app = getApp()

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    curmenu: {
      type: String,
      value: '',
      observer: function (newVal) {
        console.log('newVal', newVal)
        this.setData({
          curmenu: newVal,
        })
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    curmenu:1,
    bottomdata: [
      {
        name: '首页',
        url: `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}`,
      },
      {
        name: '品牌',
        url: `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/shop/list`,
      },
      {
        name: '活动',
        url: `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/promotion/index`,
      },
      {
        name: '我的',
        url: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/center`,
      },
    ],
  },

  attached () { },

  /**
   * 组件的方法列表
   */
  methods: {
    // 地址跳转
    golink (e){
      let idx = e.currentTarget.dataset.index
      if(this.data.curmenu == idx) return
      let url = e.currentTarget.dataset.url
      common.goRoutePage(url)
    },
  },
})

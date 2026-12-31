// components/mc-swiper/mc-swiper.js
const baseBehavior = require('../../utils/behavior/baseBehavior.js')
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    data: {
      type: JSON,
      value: null,
    },
    ua_page: {
      type: String,
      value: '',
    },
    idx: {
      type: Number,
      value: 0,
    },
  },

  /**
   * 组件混入
   */
  behaviors: [baseBehavior],

  /**
   * 组件的初始数据
   */
  data: {
    currentIdex: '',
  },
  ready() {
    this.setData({
      mallId: getApp().globalData.mallId,
    })
  },

  /**
   * 组件的方法列表
   */
  methods: {
    swiperChange(e) {
      this.setData({
        currentIdex: e.detail.current,
      })
    },
    gotoPage: function(e) {
      console.log(JSON.stringify(e.currentTarget))
      var route = require('../../utils/route/route.js')
      route.goRoutePage(e.currentTarget.dataset.url)
    },
  },
})

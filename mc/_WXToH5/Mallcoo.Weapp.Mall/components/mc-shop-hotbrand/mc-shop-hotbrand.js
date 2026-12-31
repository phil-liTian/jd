// components/mc-popshare.js
const common = require('../../utils/common.js')

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    //外部传入数据
    hotitemsData: {
      type: Object,
      value: {},
      observer: function(val) {
        this.setData({
          hotitemObj: val,
        })
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    hotitemObj: {},
    imageWidth: 0,
  },

  /**
   * 组件的方法列表
   */
  methods: {
    gotoPage: function(e) {
      const url = e.currentTarget.dataset.url
      common.goRoutePage(url)
    },
    imageLoad: function(e) {
      //获取图片的原始宽度和高度
      let originalWidth = e.detail.width
      this.setData({
        imageWidth: originalWidth,
      })
    },
  },
})

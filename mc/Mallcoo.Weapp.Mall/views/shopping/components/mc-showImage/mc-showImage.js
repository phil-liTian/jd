// views/shopping/components/mc-showImage.js
const common = require('../../../../utils/common.js')
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    popshow: {
      type: Object,
      value: false,
      observer: function (val) {
        this.setData({
          showPopData: val
        })
      }
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    showPopData: {}
  },

  /**
   * 组件的方法列表
   */
  methods: {
    closeQrSharePop: function () {
      this.triggerEvent('cancleImage')
    },
  }
})

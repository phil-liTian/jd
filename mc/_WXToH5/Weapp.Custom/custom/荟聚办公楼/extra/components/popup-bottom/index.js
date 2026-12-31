const common = require('../../../utils/common.js')
const app = getApp()

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    showPopup:{
      type:Boolean,
      value:false,
      // observer: function(newVal) {
      //   console.log('newVal',newVal)
      //   this.setData({
      //     _isShow: newVal,
      //   })
      // }
    },
    style:{
      type:String,
      value:''
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    _isShow:false
  },

  attached () {
  },

  /**
   * 组件的方法列表
   */
  methods: {
    hidePopup () {
      // this.setData({
      //   _isShow:false
      // })
      this.triggerEvent('closePopup')
    },
    stopPageScroll() {
      return
    }
  }
})
const common = require('../../../utils/common.js')

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    showPopup: {
      type: Boolean,
      value: false,
    },
    style: {
      type: String,
      value: '',
    },
    title: {
      type: String,
      value: '',
    },
    confirmTxt:{
      type: String,
      value: '确定',
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    _isShow: false,
  },

  attached() { },

  /**
   * 组件的方法列表
   */
  methods: {
    hidePopup() {
      // this.setData({
      //   _isShow:false
      // })
      this.triggerEvent('closePopup')
    },
    goPage() {
      this.triggerEvent('bindConfirm')
      // this.hidePopup()
    },
    stopPageScroll() {
      return
    },
  },
})

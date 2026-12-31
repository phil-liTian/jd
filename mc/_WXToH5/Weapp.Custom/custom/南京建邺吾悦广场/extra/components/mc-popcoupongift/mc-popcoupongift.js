// components/mc-popgift/mc-popgift.js
const { getTomorrow } = require('../../../extra/extraUtils/extraUtils')
const common = require('../../../utils/common.js')
Component({
  /**
   * 组件的属性列表
   */
  options: {
    multipleSlots: true, // 在组件定义时的选项中启用多slot支持
  },
  properties: {
    showPopCouponGift: {
      //显示弹窗
      type: Boolean,
      value: false,
      observer(value) {
        if (value) {
          const now = new Date().getTime()
          const tomorrow = getTomorrow()
          const tomorrowNum = new Date(tomorrow).getTime()

          common.setCookie('bigMemberPopUp', true, (tomorrowNum - now) / (24 * 60 * 60 * 1000))
        }
      },
    },
    hiddenMask: {
      //是否隐藏蒙层
      type: Boolean,
      value: false,
    },
    isCustomCloseFun: {
      type: Boolean,
      valse: false,
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    isChecked: true,
  },

  /**
   * 组件的方法列表
   */
  methods: {
    closePopGift: function() {
      var self = this
      if (self.properties.isCustomCloseFun) {
        self.triggerEvent('btnCustomClose')
      } else {
        self.setData({
          showPopCouponGift: false,
        })
      }
    },
    activeEvent: function() {
      this.triggerEvent('btnevent')
    },
    stopPageScroll() {
      return
    },
  },
})

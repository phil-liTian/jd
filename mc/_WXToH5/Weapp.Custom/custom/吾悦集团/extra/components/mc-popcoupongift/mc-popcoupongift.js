// components/mc-popgift/mc-popgift.js
Component({
  /**
   * 组件的属性列表
   */
  options: {
    multipleSlots: true // 在组件定义时的选项中启用多slot支持
  },
  properties: {
    showPopCouponGift: { //显示弹窗
      type: Boolean,
      value: true
    },
    hiddenMask: { //是否隐藏蒙层
      type: Boolean,
      value: false
    },
    isCustomCloseFun: {
      type: Boolean,
      valse: false
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    isChecked :true
  },

  /**
   * 组件的方法列表
   */
  methods: {
    closePopGift: function() {
      var self = this;
      if (self.data.isCustomCloseFun) {
        self.triggerEvent('btnCustomClose');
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
    }
  }
})
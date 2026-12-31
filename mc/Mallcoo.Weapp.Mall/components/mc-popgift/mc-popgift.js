// components/mc-popgift/mc-popgift.js
Component({
  /**
   * 组件的属性列表
   */
  options: {
    multipleSlots: true // 在组件定义时的选项中启用多slot支持
  },
  properties: {
    isCustomSlot: {
      type: Boolean,
      value: false
    },
    popgiftImgUrl: {
      type: String,
      value: 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/gift_deault.png',
    },
    showPopGift: { //显示弹窗
      type: Boolean,
      value: false
    },
    describeText: { //描述信息
      type: String,
      value: ''
    },
    hiddenMask: { //是否隐藏蒙层
      type: Boolean,
      value: false
    },
    btnText: { //按钮文案
      type: String,
      value: '',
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
          showPopGift: false,
        })
      }
    },
    activeEvent: function() {
      this.triggerEvent('btnevent')
    },
    stopPageScroll() {
      return
    },
  }
})
// components/mc-pop/mc-pop.js

const app = getApp();

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    isShow: {
      type: Boolean,
      value: true,

      observer: function(newVal) {
        this.setData({
          _isShow: newVal,
          _bottom: (!newVal ? "-100%" : "0px")
        })
      }
    },
    title: {
      type: String,
      value: "提示标题"
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    _isShow: false,
    _bottom: "-100%",
    ispopshow: true,
    showMask: true,
  },

  /**
   * 组件的方法列表
   */
  methods: {
    //关闭弹框
    closepal() {
      this.setData({
        _isShow: false,
        _bottom: "-100%",
        isShow: false
      });
      this.triggerEvent('close')
    },
  }
})
// components/mc-poppay/mc-poppay.js

Component({
  options: {
    multipleSlots: true, // 在组件定义时的选项中启用多slot支持
  },
  /**
   * 组件的属性列表
   */
  properties: {
    maxHeight: {
      type: Boolean,
      value: true,
    },
    showClose: {
      type: Boolean,
      value: true,
    },
    isShow: {
      type: Boolean,
      value: false,

      observer: function(newVal) {
        this.setData({
          _isShow: newVal,
          _bottom: !newVal ? '-100%' : '0px',
        })
      },
    },
    title: {
      type: String,
      value: '提示标题',
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    _isShow: false,
    _bottom: '-100%',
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
        _bottom: '-100%',
        _isShow: false,
      })
      this.triggerEvent('closePopup', false)
    },
  },
})

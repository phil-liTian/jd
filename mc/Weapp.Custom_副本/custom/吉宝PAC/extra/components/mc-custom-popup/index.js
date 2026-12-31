Component({
  options: {
    multipleSlots: true,
  },
  /**
   * 组件的属性列表
   */
  properties: {
    background: {
      type: String,
    },
    width: {
      type: String,
      value: 'calc(100% - 164rpx)',
    },
    bottom: {
      type: String,
      value: 'center',
    },
    text: {
      type: String,
    },
    confirmBtnText: {
      type: String,
      value: '知道了',
    },
    cancelBtnText: {
      type: String,
    },
    cancelBtnText2: {
      type: String,
    },
    isShow: {
      type: Boolean,
      value: true,
      immediate: true,
      observer: function(newVal) {
        this.setData({
          _isShow: newVal,
          _bottom: !newVal ? '-100%' : this.getBottom(),
        })
      },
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
  ready() {
    const { isShow } = this.properties
    this.setData({
      _isShow: isShow,
      _bottom: !isShow ? '-100%' : this.getBottom(),
    })
  },
  /**
   * 组件的方法列表
   */
  methods: {
    loop() {
      return
    },
    getBottom() {
      const { bottom } = this.properties
      if (bottom === 'center') {
        return '0;right:0;top:0;left:0;margin: auto;'
      }
      return bottom
    },
    //关闭弹框
    closepal() {
      this.setData({
        _isShow: false,
        _bottom: '-100%',
      })
    },
    maskTap() {
      this.triggerEvent('cancelHandler')
    },
    confirmHandler() {
      this.triggerEvent('confirmHandler')
    },
    cancelHandler() {
      this.triggerEvent('cancelHandler')
    },
  },
})

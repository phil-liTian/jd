Component({
  /**
   * 组件的属性列表
   */
  properties: {
    show: {
      type: Boolean,
      value: false,
      observer: function(val) {
        this.setData({
          _show: val,
        })
        if (this.data._show) {
          setTimeout(() => {
            this.setData({
              fadeOut: true,
            })
            setTimeout(() => {
              this.triggerEvent('closecallback')
            }, 1500)
          }, 5000)
        }
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    top: getApp().globalData.statusBarHeight,
    _show: false,
  },
  /**
   * 组件的方法列表
   */
  methods: {
    fadeOut: false,
  },
  ready() {
    //5s后自动关闭
    
  },
})

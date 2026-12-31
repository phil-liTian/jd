Component({
  /**
   * 组件的属性列表
   */
  properties: {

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
    handleChoosePlate() {
      if (wx.chooseLicensePlate) {
        wx.chooseLicensePlate({
          success: (res) => {
            this.triggerEvent('select', { plateNumber: res.plateNumber })
          },
          fail: (res) => {
            wx.showToast({
              icon: 'none',
              title: res.errMsg || '获取车牌号失败'
            })
          }
        })
      } else {
        wx.showModal({
          title: '提示',
          content: '当前微信版本过低，无法使用该功能，请升级到最新微信版本后重试。',
          showCancel: false,
        })
      }
    }
  }
})

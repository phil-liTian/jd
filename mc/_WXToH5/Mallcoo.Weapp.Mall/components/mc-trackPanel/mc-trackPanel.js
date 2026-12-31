// const common = require('../../utils/common.js')
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    visible: {
      type: Boolean,
      value: false,
      observer(newVal) {
        this.setData({
          _visible: newVal
        })
        if (newVal) {
          wx.setStorage({
            key: 'trackPanelVisible',
            data: true
          })
        }
      }
    },
    mrk: {
      type: String,
      value: '',
      observer(newVal) {
        this.setData({
          _mrk: newVal
        })
      }
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    _visible: false,
    _mrk: ''
  },

  pageLifetimes: {
    show: function() {
      this.setData({
        _visible: Boolean(wx.getStorageSync('trackPanelVisible')) || false
      })
    },
  },

  /**
   * 组件的方法列表
   */
  methods: {
    // 关闭当前页面的弹窗
    handleCloseCurr() {
      this.triggerEvent("CloseCurrTrackPanel");
      this.setData({
        _visible: false
      })
    },
    
    // 关闭全局页面的弹窗
    handleCloseGlobal() {
      this.handleCloseCurr()
      wx.showToast({
        title: '已禁用页面埋点提醒',
        icon: 'none'
      })
      wx.setStorage({
        key: 'trackPanelVisible',
        data: false
      })
    },

    // 复制
    handleCopy(e) {
      const { text } = e.currentTarget.dataset
      wx.setClipboardData({
        data: text,
        success(res) {
          wx.showToast({
            title: '已复制到剪切板',
            icon: 'none'
          })
        }
      })
    }
  }
})

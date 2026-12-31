// components/mc-richtext/html2wxml.js
var common = require('../../utils/common.js')

Component({
  externalClasses: ['rt-class'],

  /**
   * 组件的属性列表
   */
  properties: {
    // 渲染文本内容
    text: {
      type: String,
      value: '',
      observer: function(val) {
        val = this.getfilterText(val)
        if (val !== '') {
          this.setData({
            content: val,
          })
        }
      },
    },
    // 开启文本加载loading
    loading: {
      type: Boolean,
      value: false,
    }, // 开启文本加载loading
    containerStyle: {
      type: String,
      value: '',
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    content: '',
    isCopyLink: false,
    isLazyLoad: true,
    isSelectable: true,
    isScrollTable: true,
  },

  /**
   * 组件的方法列表
   */
  methods: {
    getfilterText(str) {
      // 修复style属性无法生效的bug
      // eslint-disable-next-line no-useless-escape
      str = str.replace(/style=[\\ \/=]+\"(.*?)[\\ \/=]\"/gi, 'style="$1"')
      return str
    },
    handleLinkTap: function(e) {
      let { href, track_action } = e.detail
      if (track_action) {
        try {
          const d = JSON.parse(track_action.replace(/'/g, '"'))
          common.saAddEventArg(d)
        } catch (ex) {}
      }
      if (href) {
        if (href.indexOf('tel:') != -1) {
          wx.makePhoneCall({
            phoneNumber: href.replace(/tel:/g, ''),
            success: function() {
              console.log('成功拨打电话')
            },
          })
        } else {
          common.goRoutePage(href)
        }
      }
    },
    handleLoad() {
      if (this.data.loading) {
        wx.showLoading({
          title: '加载中',
          mask: true,
        })
      }
    },
    handleReady() {
      if (this.data.loading) {
        wx.hideLoading()
      }
    },
    handleError() {
      console.log('mp-html error!!!')
    },
  },
})

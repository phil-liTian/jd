// components/mc-head/mc-head.js

Component({
  options: {
    addGlobalClass: true,
  },
  externalClasses: ['my-class'],
  properties: {
    // tab当前索引值
    tabcurrent: {
      type: Number,
      value: 0,
      observer: function (value) {
        this.setData({
          tabcurrent: value,
        })
      },
    },
    // 页面tab的个数，存在只有1个tab的情况
    tabnums: {
      type: Number,
      value: 0,
      observer: function (value) {
        this.setData({
          tabnums: value,
        })
      },
    },
    // 当前是否是主题列表界面
    isthemetab: {
      type: Boolean,
      value: false,
      observer: function (value) {
        this.setData({
          isthemetab: value,
        })
      },
    },
    // 当前是否是模板列表界面
    istemplatetab: {
      type: Boolean,
      value: false,
      observer: function (value) {
        this.setData({
          istemplatetab: value,
        })
      },
    },
    // 当前是否是模板详情界面
    isdetailtab: {
      type: Boolean,
      value: false,
      observer: function (value) {
        this.setData({
          isdetailtab: value,
        })
      },
    },
    // 是否是单模板主题
    isonetemplate: {
      type: Boolean,
      value: false,
      observer: function (value) {
        this.setData({
          isonetemplate: value,
        })
      },
    },
    // 是否是从h5返回的，h5返回点击返回键直接跳回上一个页面
    ish5back: {
      type: Boolean,
      value: false,
      observer: function (value) {
        this.setData({
          ish5back: value,
        })
      },
    },
    // 标题
    title: {
      type: String,
      value: '',
    },
    backgroundValue: {
      type: String,
      value: 'rgba(255,255,255,1)',
      observer: function (value) {
        let navBarOpacity = value.match(/(\d\.\d+)/)
        this.setData({
          backgroundValue: value,
          navBarOpacity: navBarOpacity && navBarOpacity[0],
        })
      },
    },
    // 当显示返回键和主页键时背景颜色
    capsuletype: {
      type: String,
      value: 'dark',
    },
    // 返回主页链接
    homeurl: {
      type: String,
      value: '',
    },
    // 返回delta
    backdelta: {
      type: Number,
      value: '',
    },

    // 返回链接
    backurl: {
      type: String,
      value: '',
    },

    // 只显示back键，点击不做跳转，一般配合headBackEvent事件一起使用
    backshow: {
      type: Boolean,
      value: false,
    },
  },

  data: {
    statusBarHeight: getApp().globalData.statusBarHeight,
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    homeUrl: getApp().globalData.homePageUrl,
  },

  methods: {
    /**
     * 返回首页
     */
    backHome: function () {
      var that = this
      const common = require('../../../utils/common.js')
      common.goRoutePage(that.data.homeUrl, 'reLaunch')
    },

    /**
     * 返回之前的某个页面
     */
    back: function () {
      var that = this
      // 只控制一个页面的内容显示隐藏
      if (that.data.backshow) {
        that.triggerEvent('headBackEvent') // back事件
        return
      }
      const common = require('../../../utils/common.js')
      // 返回某个地址
      if (that.data.backurl) {
        // wx.reLaunch({
        //   url: that.data.backurl,
        // })
        common.goRoutePage(that.data.backurl, 'reLaunch')
        return
      }

      // 返回某一级
      let tabcurrent = that.data.tabcurrent
      let tabnums = that.data.tabnums
      let isthemetab = that.data.isthemetab
      let istemplatetab = that.data.istemplatetab
      let isdetailtab = that.data.isdetailtab
      let isonetemplate = that.data.isonetemplate
      let ish5back = that.data.ish5back
      if (that.data.backdelta) {
        // 仅限于下单流程
        if(!ish5back){
          // 如果是tabcurrent 在1到5之间 且不止一个tab时
          if (tabcurrent > 0 && tabcurrent < 5 && tabnums !== 1) {
            // 返回上一个tab
            tabcurrent = tabcurrent - 1
            that.triggerEvent('mytabEvent', tabcurrent)
            return
          } else {
            if (tabcurrent == 0) {
              // 如果目前是模板列表则返回主题列表
              if (isonetemplate) {
                if (!isthemetab) {
                  this.triggerEvent('clicktheme')
                  return
                }
              } else {
                if (isdetailtab) {
                  this.triggerEvent('clicktemplate')
                  return
                } else {
                  if (istemplatetab) {
                    this.triggerEvent('clicktheme')
                    return
                  }
                }
              }
            }
          }
        }
        
        // 内部强制规定，如果是当前页面是第一页，回退功能将不会回到上一页，将会重置到首页
        if (getCurrentPages().length === 1) { // 说明当前是第一页
          common.goRoutePage(that.data.homeUrl, 'reLaunch')
        } else {
          wx.navigateBack({
            delta: that.data.backdelta,
          })
        }
        return
      }
    },
    // 点击主题tab
    clicktheme (e) {
      this.triggerEvent('clicktheme', e)
    },
    // 点击模板tab
    clicktemplate (e) {
      this.triggerEvent('clicktemplate', e)
    },
    stopPageScroll () {
      return
    },
  },
})
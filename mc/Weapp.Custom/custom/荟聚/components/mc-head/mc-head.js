// components/mc-head/mc-head.js

Component({
  options: {
    addGlobalClass: true,
  },
  externalClasses: ["my-class"],
  properties: {
    //标题
    title: {
      type: String,
      value: "",
    },
    backgroundValue: {
      type: String,
      value: "",
      // rgba(255,255,255,1)
      observer: function(value) {
        let navBarOpacity = value.match(/(\d\.\d+)/)
        this.setData({
          backgroundValue: value,
          navBarOpacity: navBarOpacity && navBarOpacity[0],
        })
      },
    },
    //当显示返回键和主页键时背景颜色
    capsuletype: {
      type: String,
      value: "dark",
    },
    //返回主页链接
    homeurl: {
      type: String,
      value: "",
    },
    //返回delta
    backdelta: {
      type: Number,
      value: "",
    },

    //返回链接
    backurl: {
      type: String,
      value: "",
    },

    //只显示back键，点击不做跳转，一般配合headBackEvent事件一起使用
    backshow: {
      type: Boolean,
      value: false,
    },
  },

  data: {
    statusBarHeight: getApp().globalData.statusBarHeight,
    navigationBarHeight: getApp().globalData.statusBarHeight + 44,
    homeUrl: getApp().globalData.homePageUrl,
    showBreathLight: false,
    chatPageDelta: 0,
  },

  lifetimes: {
    attached() {
      this.setData({
        homeUrl: getApp().globalData.homePageUrl,
      })
      this._checkChatPageDebounced = this._debounce(
        this._checkChatPage.bind(this),
        300,
      )
      this._checkChatPageDebounced()
    },
  },

  pageLifetimes: {
    show() {
      this.setData({
        homeUrl: getApp().globalData.homePageUrl,
      })
      this._checkChatPageDebounced && this._checkChatPageDebounced()
    },
  },

  methods: {
    _debounce(fn, delay) {
      let timer = null
      return function(...args) {
        clearTimeout(timer)
        timer = setTimeout(() => fn.apply(this, args), delay)
      }
    },

    _checkChatPage() {
      const pages = getCurrentPages()
      const currentIndex = pages.length - 1
      const currentPage = pages[currentIndex]
      // 当前页为 identity 页时不展示呼吸灯
      if (currentPage && currentPage.route && currentPage.route.includes('pages/identity')) {
        this.setData({ showBreathLight: false, chatPageDelta: 0 })
        return
      }
      const chatIndex = pages.findIndex(
        p => p.route && p.route.includes("consumeAssistant2.0/pages/chat/chat"),
      )
      if (chatIndex !== -1 && chatIndex !== currentIndex) {
        this.setData({
          showBreathLight: true,
          chatPageDelta: currentIndex - chatIndex,
        })
      } else {
        this.setData({ showBreathLight: false, chatPageDelta: 0 })
      }
    },

    /**
     * 返回首页
     */
    backHome: function() {
      var that = this
      const common = require("../../utils/common.js")
      common.goRoutePage(that.data.homeUrl, "reLaunch")
    },

    /**
     * 返回之前的某个页面
     */
    back: function() {
      var that = this

      //只控制一个页面的内容显示隐藏
      if (that.data.backshow) {
        that.triggerEvent("headBackEvent") //back事件
        return
      }
      const common = require("../../utils/common.js")
      //返回某个地址
      if (that.data.backurl) {
        // wx.reLaunch({
        //   url: that.data.backurl,
        // })
        common.goRoutePage(that.data.backurl, "reLaunch")
        return
      }

      //返回某一级
      if (that.data.backdelta) {
        //内部强制规定，如果是当前页面是第一页，回退功能将不会回到上一页，将会重置到首页
        if (getCurrentPages().length == 1) {
          //说明当前是第一页
          common.goRoutePage(that.data.homeUrl, "reLaunch")
        } else {
          wx.navigateBack({
            delta: that.data.backdelta,
          })
        }
        return
      }
    },
    stopPageScroll() {
      return
    },
    backToChat() {
      wx.navigateBack({ delta: this.data.chatPageDelta })
    },
  },
})

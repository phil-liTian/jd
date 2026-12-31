// components/mc-head/mc-head.js

Component({
  options: {
    addGlobalClass: true,
  },
  externalClasses: ['my-class'],
  properties: {
    //标题
    title: {
      type: String,
      value: '',
      // title 可能在挂载后才异步设置，需要重新计算默认 logo 背景
      observer: function () {
        this.updateDefaultBackground()
      },
    },
    backgroundValue: {
      type: String,
      value: '',
      // rgba(255,255,255,1)
      observer: function (value) {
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
      value: 'dark',
    },
    //返回主页链接
    homeurl: {
      type: String,
      value: '',
    },
    //返回delta
    backdelta: {
      type: Number,
      value: '',
    },

    //返回链接
    backurl: {
      type: String,
      value: '',
    },

    //只显示back键，点击不做跳转，一般配合headBackEvent事件一起使用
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

  lifetimes: {
    attached () {
      this.setData({
        homeUrl: getApp().globalData.homePageUrl,
      })
      this.updateDefaultBackground()
    },
  },

  pageLifetimes: {
    show () {
      this.setData({
        homeUrl: getApp().globalData.homePageUrl,
      })
    },
  },

  methods: {
    /**
     * 计算并设置默认 logo 背景
     * title 有值时不显示 logo；仅在外部未传入 backgroundValue 时生效
     * 注意：title 可能在挂载后才异步设置，故通过 observer 触发重算
     */
    updateDefaultBackground () {
      // 外部已显式传入背景时，不覆盖
      if (this.data.backgroundValue) return

      const ratio = this.getWindowRatio()
      const statusBarHeight = getApp().globalData.statusBarHeight || 0
      const navbarHeight = statusBarHeight + 44
      const logoHeightPx = 72 * ratio
      const logoWidthPx = 248 * ratio
      const posY = statusBarHeight + (navbarHeight - statusBarHeight - logoHeightPx) / 2
      const logoUrl = this.data.title ? '' : 'https://i1.mallcoo.cn/sp_mall/80b2o177-c740-4b6b-b69b-3029aa5c7d52.png'
      const defaultBackground = `#ffff url(${logoUrl}) no-repeat center ${posY}px/${logoWidthPx}px ${logoHeightPx}px`

      this.setData({
        backgroundValueLocal: defaultBackground,
      })
    },

    /**
     * 返回首页
     */
    backHome: function () {
      var that = this
      const common = require('../../utils/common.js')
      common.goRoutePage(that.data.homeUrl, 'reLaunch')
    },

    /**
     * 返回之前的某个页面
     */
    back: function () {
      var that = this

      //只控制一个页面的内容显示隐藏
      if (that.data.backshow) {
        that.triggerEvent('headBackEvent') //back事件
        return
      }
      const common = require('../../utils/common.js')
      //返回某个地址
      if (that.data.backurl) {
        // wx.reLaunch({
        //   url: that.data.backurl,
        // })
        common.goRoutePage(that.data.backurl, 'reLaunch')
        return
      }

      //返回某一级
      if (that.data.backdelta) {
        //内部强制规定，如果是当前页面是第一页，回退功能将不会回到上一页，将会重置到首页
        if (getCurrentPages().length == 1) { //说明当前是第一页
          common.goRoutePage(that.data.homeUrl, 'reLaunch')
        } else {
          wx.navigateBack({
            delta: that.data.backdelta,
          })
        }
        return
      }
    },
    // 获取 px/rpx 换算比例（750rpx=屏幕宽度）
    getWindowRatio () {
      if (this.windowRatio) return this.windowRatio
      const windowWidth = wx.getWindowInfo().windowWidth
      this.windowRatio = windowWidth / 750
      return this.windowRatio
    },

    stopPageScroll () {
      return
    },
  },
})
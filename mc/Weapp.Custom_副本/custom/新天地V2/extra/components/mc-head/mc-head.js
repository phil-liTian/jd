// components/mc-head/mc-head.js
const app = getApp()
const common = require('../../../utils/common.js')

Component({
  options: {
    addGlobalClass: true,
  },
  externalClasses: ['my-class'],
  properties: {
    position: {
      type: String,
    },
    //标题
    title: {
      type: String,
      value: '',
    },
    backgroundValue: {
      type: String,
      value: 'rgba(255,255,255,1)',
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
      value: 'dark',
    },
    //返回主页链接
    homeurl: {
      type: String,
      value: '',
    },
    backgroundValue: {
      type: String,
      value: 'rgba(255,255,255,1)',
      observer: function(value) {
        let navBarOpacity = value.match(/(\d\.\d+)/)
        this.setData({
          backgroundValue: value,
          navBarOpacity: navBarOpacity && navBarOpacity[0],
        })
      },
    },
    //返回自定义主页链接
    indexurl: {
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
    statusBarHeight: app.globalData.statusBarHeight,
    navigationBarHeight: app.globalData.statusBarHeight + 44,
    homeUrl: app.globalData.homePageUrl,
  },

  methods: {
    /**
     * 返回首页
     */
    backHome: function() {
      var that = this
      common.goRoutePage(that.data.homeUrl, 'reLaunch')
    },

    /**
     * 返回之前的某个页面
     */
    back: function() {
      var that = this

      //只控制一个页面的内容显示隐藏
      if (that.data.backshow) {
        that.triggerEvent('headBackEvent') //back事件
        return
      }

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
        if (getCurrentPages().length == 1) {
          //说明当前是第一页
          let url = that.data.indexurl || that.data.homeUrl
          common.goRoutePage(url, 'reLaunch')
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
  },
})

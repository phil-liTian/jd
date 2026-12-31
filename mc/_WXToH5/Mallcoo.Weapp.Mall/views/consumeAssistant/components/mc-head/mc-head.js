// components/mc-head/mc-head.js
const common = require('../../../../utils/common.js')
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
    },
    chatConnection: {
      type: Boolean,
      value: true,
    },
    backgroundValue: {
      type: String,
      value: '',
      // rgba(255,255,255,1)
      observer: function(value) {
        let navBarOpacity = value.match(/(\d\.\d+)/)
        this.setData({
          backgroundValue: value,
          navBarOpacity: navBarOpacity && navBarOpacity[0],
        })
      },
    },
    unread: {
      type: Boolean,
      value: false,
      // rgba(255,255,255,1)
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
    displayStatus: {
      type: Boolean,
      value: true,
    },
    colorStyle: {
      type: Number,
      value: 1,
    },
    headerObj: {
      type: Object,
      value: {},
    },
  },

  data: {
    statusBarHeight: getApp().globalData.statusBarHeight,
    navigationBarHeight: getApp().globalData.statusBarHeight + 44,
    homeUrl: getApp().globalData.homePageUrl,
    capsObj: {
      capsuleLeft: 0,
      capsuleRight: 0,
      capsuleTop: 0,
      capsuleBottom: 0,
      capsuleWidth: 0,
      capsuleHeight: 0,
    },
    isLogin: false,
  },
  ready() {
    const res = wx.getMenuButtonBoundingClientRect()
    console.log(res)
    this.setData({
      capsObj: {
        capsuleLeft: res.left,
        capsuleRight: res.right,
        capsuleTop: res.top,
        capsuleBottom: res.bottom,
        capsuleWidth: res.width,
        capsuleHeight: res.height,
      },
      isLogin: common.isLogin(),
    })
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
      const common = require('../../../../utils/common.js')
      //返回某个地址
      if (that.data.backurl) {
        // wx.reLaunch({
        //   url: that.data.backurl,
        // })
        common.goRoutePage(that.data.backurl, 'reLaunch')
        return
      }
      // 返回某一级
      if (that.data.backdelta) {
        // 内部强制规定，如果是当前页面是第一页，回退功能将不会回到上一页，将会重置到首页
        if (getCurrentPages().length == 1) {
          // 说明当前是第一页
          common.goRoutePage(that.data.homeUrl, 'reLaunch')
        } else {
          wx.navigateBack({
            delta: that.data.backdelta,
          })
        }
        return
      }
    },
    showChatBox() {
      this.triggerEvent('showChatBox')
    },
    stopPageScroll() {
      return
    },
  },
})

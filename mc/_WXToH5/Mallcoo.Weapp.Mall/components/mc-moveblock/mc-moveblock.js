// components/component-mc-blocktool.js
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    hasShowGohome: { //是否存在首页按钮
      type: Boolean,
      value: false
    },
    hasShowRefresh: { //是否存在刷新按钮
      type: Boolean,
      value: false
    },
    hasShowGotop: { //是否存在返回顶部按钮
      type: Boolean,
      value: true
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    dWidth: 0, //滑块宽度
    dHeight: 0, //滑块高度
    dSide: 5,  //滑块距离窗口边框的边距
    dBottom: 128,  //滑块距离底部的初始距离
    dLeft: 0,  //滑块距离屏幕左侧的位置
    dTop: 0,  //滑块距离屏幕顶部的位置
    dX: 0, //滑块内部点击时的x坐标
    dY: 0,  //滑块内部点击时的y坐标
    hasTouch: false, //是否在触摸滑块
    hasPageFixed: false, //页面是否固定,
    hasHiddenGotop: true,  //是否显示返回顶部按钮,
  },

  /**
   * 组件的方法列表
   */
  methods: {
    //滑块设置初始值
    blockInit() {
      wx.createSelectorQuery().in(this).select('.mc-block-list').boundingClientRect((rect) => {
        var left = wx.getSystemInfoSync().windowWidth - rect.width - this.data.dSide
        var top = wx.getSystemInfoSync().windowHeight - rect.height - this.data.dBottom

        this.setData({
          dWidth: rect.width,
          dHeight: rect.height,
          dLeft: left,
          dTop: top,
        })
      }).exec()
    },
    //监控页面滚动高度
    pageScrollListen() {
      wx.createSelectorQuery().selectViewport().scrollOffset((res) => {
        if (res.scrollTop >= 200) {
          this.setData({
            hasHiddenGotop: false
          })
        } else {
          this.setData({
            hasHiddenGotop: true
          })
        }

        //更新高度
        wx.createSelectorQuery().in(this).select('.mc-block-list').boundingClientRect((rect) => {
          this.setData({
            dWidth: rect.width,
            dHeight: rect.height,
          })
        }).exec()

        //滑块贴底
        if (this.data.dTop + this.data.dHeight + this.data.dSide >= wx.getSystemInfoSync().windowHeight || (this.data.dTop + this.data.dHeight + this.data.dSide + 50 == wx.getSystemInfoSync().windowHeight && this.data.dLeft != this.data.dSide && this.data.dLeft != wx.getSystemInfoSync().windowWidth - this.data.dSide - this.data.dWidth)) {
          this.setData({
            dTop: wx.getSystemInfoSync().windowHeight - this.data.dHeight - this.data.dSide
          })
        }

      }).exec()
    },
    //返回首页
    goHomePage() {
      wx.reLaunch({
        url: './newIndex',
      })
    },
    //返回刷新页面
    refreshPage() {
    },
    //返回顶部
    scrollToTop() {
      wx.pageScrollTo({
        scrollTop: 0,
        duration: 0
      })
    },
    stopPageScroll() { return },
    blockTouchStart(e) {
      this.setData({
        hasTouch: true,
        dX: e.changedTouches[0].clientX - e.currentTarget.offsetLeft,
        dY: e.changedTouches[0].clientY - e.currentTarget.offsetTop
      })
    },
    blockTouchMove(e) {
      var x, y
      var cX = e.changedTouches[0].clientX
      var cY = e.changedTouches[0].clientY

      if (cX >= wx.getSystemInfoSync().windowWidth - this.data.dWidth - this.data.dSide) {
        x = wx.getSystemInfoSync().windowWidth - this.data.dWidth - this.data.dSide
      } else if (cX <= this.data.dSide + this.data.dX) {
        x = this.data.dSide
      } else {
        x = cX - this.data.dX
      }

      if (cY >= wx.getSystemInfoSync().windowHeight - this.data.dHeight - this.data.dSide) {
        y = wx.getSystemInfoSync().windowHeight - this.data.dHeight - this.data.dSide
      } else if (cY <= this.data.dSide + this.data.dY) {
        y = this.data.dSide
      } else {
        y = cY - this.data.dY
      }

      this.setData({
        hasPageFixed: true,
        dLeft: x,
        dTop: y
      })
    },
    blockTouchEnd(e) {
      //初始默认值
      var x = this.data.dLeft
      var y = this.data.dTop

      //中线x坐标
      var o = this.data.dLeft + this.data.dWidth / 2

      //上下左右吸附阈值
      var t = this.data.dHeight / 2 + this.data.dSide
      var b = wx.getSystemInfoSync().windowHeight - this.data.dHeight * 1.5 - this.data.dSide
      var l = this.data.dWidth / 2 + this.data.dSide
      var r = wx.getSystemInfoSync().windowWidth - this.data.dWidth / 2 - this.data.dSide

      if (this.data.dLeft <= l) {
        x = this.data.dSide
      } else if (this.data.dLeft + this.data.dWidth >= r) {
        x = wx.getSystemInfoSync().windowWidth - this.data.dWidth - this.data.dSide
      } else {
        if (this.data.dTop < t) {
          y = this.data.dSide
        } else if (this.data.dTop >= b) {
          y = wx.getSystemInfoSync().windowHeight - this.data.dHeight - this.data.dSide
        } else {//非阈值区域只考虑左右吸附
          if (o <= wx.getSystemInfoSync().windowWidth / 2) {
            x = this.data.dSide
          } else {
            x = wx.getSystemInfoSync().windowWidth - this.data.dWidth - this.data.dSide
          }
        }
      }

      this.setData({
        hasTouch: false,
        hasPageFixed: false,
        dLeft: x,
        dTop: y
      })
    },
  },
  /**
   * 在组件在视图层布局完成后执行
   */
  ready() {
    //设置初始位置
    this.blockInit()
  }
})

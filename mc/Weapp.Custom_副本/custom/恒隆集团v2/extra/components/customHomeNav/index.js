import commonBehavior from '../commonBehavior'
Component({
  behaviors: [commonBehavior],
  properties: {
    currentMallInfo: {
      type: Object,
    },
  },
  data: {
    ...(function () {
      const {statusBarHeight, mallId, domain} = getApp().globalData
      const {top,height} = wx.getMenuButtonBoundingClientRect()
      console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', top ,height)
      return {
        navLeftHeight: height + (top - statusBarHeight) * 2,
        floatTop: `calc(${top + height /2}px - 38rpx)`,
        statusBarHeight,
        showStickBlock: false,
        chooseMallUrl: `${domain}a/home/${mallId}/chooseMall/index`,
      }
    })(),
  },
  methods: {
    scrollChange (scrollTop) {
      const {statusBarHeight,showStickBlock} = this.data
      const top = statusBarHeight + 44
      if(top < scrollTop && !showStickBlock) {
        this.setData({
          showStickBlock: true,
        })
      }
      if(top >= scrollTop && showStickBlock) {
        this.setData({
          showStickBlock: false,
        })
      }
    },
  },
})

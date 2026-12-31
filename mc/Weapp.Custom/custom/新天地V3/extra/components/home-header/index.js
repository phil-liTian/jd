import commonBehavior from '../commonBehavior'

// 读取状态栏 + 微信胶囊位置，用于让 location-wrap 中心与微信胶囊中心对齐
function getMenuInfo () {
  const app = getApp && getApp()
  const statusBarHeight = (app && app.globalData && app.globalData.statusBarHeight) || 0
  let menuTop = 0
  let menuHeight = 32 // 兜底 px
  if (typeof wx !== 'undefined' && wx.getMenuButtonBoundingClientRect) {
    const info = wx.getMenuButtonBoundingClientRect()
    if (info && info.height) {
      menuTop = info.top
      menuHeight = info.height
    }
  }
  return { statusBarHeight, menuTop, menuHeight }
}

Component({
  behaviors: [commonBehavior],
  properties: {
    locationName: { type: String, value: '' },
  },
  data: {
    // 动态高度 / 定位值（wxml 用内联 style 绑定）
    headerHeight: 0,
    locationTop: 0,
  },
  lifetimes: {
    attached () {
      this.applyMenuInfo()
    },
  },
  methods: {
    applyMenuInfo () {
      const { menuHeight, menuTop } = getMenuInfo()
      // 顶部 header 总高 = statusBarHeight + menuHeight + 12(底部留白)
      // 父级 statusBarHeight 直接从 globalData 拿，避免内联计算
      const app = getApp && getApp()
      const statusBarHeight = (app && app.globalData && app.globalData.statusBarHeight) || 0
      const headerHeight = statusBarHeight + menuHeight + 12
      // location-wrap 高度 26px（52rpx / 2），让中心与微信胶囊中心对齐：
      //   微信胶囊中心 = menuTop + menuHeight/2
      //   location-wrap 中心 = locationTop + locationHeight/2
      //   => locationTop = menuTop + (menuHeight - locationHeight) / 2
      const locationHeight = 26
      const locationTop = menuTop + (menuHeight - locationHeight) / 2
      this.setData({ headerHeight, locationTop })
    },
    onTapLocation () {
      // 打开前再算一次样式，应对不同设备 / 屏幕旋转
      this.applyMenuInfo()
      // 弹窗已拆出到 home-community-popup（顶层 mask 避免父级 z-index 失效）
      // 这里只负责通知 page 打开弹窗
      this.triggerEvent('opencommunity')
    },
  },
})
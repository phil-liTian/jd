const { getHomeConfig } = require('../../../extra/apis/commonConfig')
const app = getApp()

Component({
  options: {
    addGlobalClass: true,
  },
  properties: {},
  data: {
    statusBarHeight: app.globalData.statusBarHeight,
    navBarHeight: 44,
    logoUrl: '',
  },
  lifetimes: {
    attached () {
      const { statusBarHeight } = app.globalData
      const { top, height } = wx.getMenuButtonBoundingClientRect()
      const navBarHeight = height + (top - statusBarHeight) * 2
      this.setData({ statusBarHeight, navBarHeight })
      this.getLogoConfig()
    },
  },
  methods: {
    getLogoConfig () {
      getHomeConfig().then(cfg => {
        if (cfg.logo) {
          this.setData({ logoUrl: cfg.logo })
        }
      }).catch(err => {
        console.warn('[mc-home-logo] 配置读取失败', err)
      })
    },
  },
})

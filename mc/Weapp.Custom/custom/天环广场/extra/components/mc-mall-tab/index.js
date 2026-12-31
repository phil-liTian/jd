const common = require('../../../utils/common.js')
const { getHomeConfig } = require('../../apis/commonConfig')

Component({
  options: {
    addGlobalClass: true,
  },
  properties: {},
  data: {
    show: false,
    tabs: [],
    currentIndex: 0,
    tabWidth: 375,
    activeTabBgs: [
      'https://i1.mallcoo.cn/sp_mall/8fa1f9fc-934b-4900-8bcd-e75b9994c9e7.png',
      'https://i1.mallcoo.cn/sp_mall/8ce3yf2c-7793-4a30-8ba2-7ad5cf9981cb.png',
    ],
  },
  lifetimes: {
    attached () {
      this._getConfig()
    },
  },
  methods: {
    _getConfig () {
      getHomeConfig().then(cfg => {
        console.log('%c ===>', 'font-size:20px;color:#5c5c;', 'malltabshow:', cfg.malltabshow, 'malltabs:', cfg.malltabs)
        if (String(cfg.malltabshow) !== '1') {
          console.log('%c ===>', 'font-size:20px;color:#5c5c;', 'mall-tab hide, malltabshow:', cfg.malltabshow)
          this.setData({ show: false })
          return
        }
        const tabList = cfg.malltabs
        if (!Array.isArray(tabList) || tabList.length === 0) return
        this.initTabs(tabList)
      }).catch(err => {
        console.warn('[mc-mall-tab] 配置读取失败', err)
      })
    },

    initTabs (tabList) {
      const tabs = tabList.map((item, i) => ({
        mallId: String(item.mallid),
        name: item.name,
        activeBg: this.data.activeTabBgs[i] || this.data.activeTabBgs[0],
      }))
      if (tabs.length <= 1) return

      const currentMallId = String(getApp().globalData.mallId)
      const currentIdx = tabs.findIndex(t => t.mallId === currentMallId)
      console.log('%c ===>', 'font-size:20px;color:#5c5c;', 'mall-tab show, tabs:', tabs)
      this.setData({
        show: true,
        tabs,
        currentIndex: currentIdx >= 0 ? currentIdx : 0,
        tabWidth: tabs.length <= 2 ? Math.floor(750 / tabs.length) : 0,
      })
    },

    onTabTap (e) {
      const { index, mallId } = e.currentTarget.dataset
      if (index === this.data.currentIndex) return
      this.setData({ currentIndex: index })
      this.triggerEvent('change', {
        index,
        mallId,
        tab: this.data.tabs[index],
      })
      const app = getApp()
      const homeUrl = `${getApp().globalData.domain}a/home/${mallId}`
      if (mallId && String(mallId) !== String(app.globalData.mallId)) {
        app.setMallId(mallId)
        console.log('%c ===>', 'font-size:20px;color:#5c5c;', app.globalData.mallId)
        common.switchMall()
        common.setCookie('selectMallId', mallId)
        common.goRoutePage(homeUrl, 'reLaunch')
      }
    },
  },
})

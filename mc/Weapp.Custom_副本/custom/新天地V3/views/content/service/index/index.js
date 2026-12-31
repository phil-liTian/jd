const master = require('../../../../utils/app/master.js')
import { getCategoryList } from '../../../../extra/apis/service'
const common = require('../../../../utils/common.js')

Page(
  master.build({
    data: {
      activeTab: 0,
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      headBackgroundValue: '',
      scrollHeight: 0,
      tabs: [],
      cardGroups: [],
    },

    // rpx 转 px 比例（屏幕宽度 / 750）
    getWindowRatio () {
      const { windowWidth } = wx.getWindowInfo ? wx.getWindowInfo() : wx.getSystemInfoSync()
      return windowWidth / 750
    },

    onLoad (options) {
      const logoUrl = 'https://i1.mallcoo.cn/sp_mall/80b2o177-c740-4b6b-b69b-3029aa5c7d52.png'
      const statusBarHeight = getApp().globalData.statusBarHeight || 0
      const navbarHeight = statusBarHeight + 44
      const logoHeightPx = 72 * this.getWindowRatio() // 72rpx 转 px
      const posY = statusBarHeight + (navbarHeight - statusBarHeight - logoHeightPx) / 2
      const { safeArea } = wx.getWindowInfo ? wx.getWindowInfo() : wx.getSystemInfoSync()
      const ratio = this.getWindowRatio()
      // 底部导航栏内容区高度（不含 safe area）：20+36+6+36+20 = 118rpx
      const bottomBarContentHeight = Math.round(118 * ratio)
      // scroll-view 可用高度 = safeArea.bottom（内容底边）- 导航栏 - 底部导航栏内容区
      const scrollHeight = safeArea.bottom - navbarHeight - bottomBarContentHeight
      this.setData({
        navigationBarHeight: navbarHeight,
        scrollHeight,
        headBackgroundValue: `#ffff url(${logoUrl}) no-repeat center ${posY}px/248rpx 72rpx`,
      })
      // 接收 explore-service 传入的 serviceId，用于定位到具体分类
      this._targetServiceId = options && options.serviceId ? parseInt(options.serviceId, 10) : 0
      this.getCategoryListData()
    },

    async getCategoryListData () {
      const res = await getCategoryList()
      if (!res || !res.d || !res.d.data) return
      const list = res.d.data

      const tabs = list.map((item, index) => ({
        id: index,
        label: item.categoryName,
        marginTop: index === 0 ? 46 : 28,
      }))

      const { domain, mallId } = getApp().globalData
      const cardGroups = list.map(item =>
        (item.items || []).map(sub => ({
          itemId: sub.id,
          label: sub.itemName,
          src: sub.thumbnailImage ? common.formatImgUrl(sub.thumbnailImage, 254, 254, 0, 100, '_raw') : '',
          detailUrl: `${domain}a/content/${mallId}/service/detail?id=${sub.id}`,
        }))
      )

      // 根据 explore-service 传入的 serviceId 定位到对应分类
      let activeTab = 0
      if (this._targetServiceId) {
        const matchIndex = list.findIndex(item => item.id === this._targetServiceId)
        if (matchIndex >= 0) {
          activeTab = matchIndex
        }
        this._targetServiceId = 0
      }

      this.setData({ tabs, cardGroups, activeTab })
    },

    onShow () {
      // 页面显示
    },

    // 切换左侧分类
    onTabTap (e) {
      const id = parseInt(e.currentTarget.dataset.id, 10)
      this.setData({ activeTab: id })
    },

    // 点击卡片，跳转服务详情页
    gotoPage (e) {
      const url = e.currentTarget.dataset.url
      if (!url) return
      common.goRoutePage(url)
    },
  })
)

const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')

// 停车页 tab code → 页面埋点 mark 映射（每个 tab 独立页面事件）
const tabPageMrk = {
  1: '5e1171', // OneXintiandi-停车缴费-车牌缴费
  2: 'ef11a8', // OneXintiandi-停车缴费-找停车场
  3: '8da122', // OneXintiandi-停车缴费-社区巴士
  4: '0d3fa9', // OneXintiandi-停车缴费-船运信息
}

Page(
  master.build({
    data: {
      activeTab: 1,
      parkId: 0,
      plate: '',
      carInputType: 0,
      mode: '',
      tabNavStyle: '',
      tabs: [], // 接口返回的 Tab 配置（含 Code/Name/IsShow）
      kingKong: [], // 接口返回的金刚位配置（含 Photo/Url）
      activityBanners: [], // 接口返回的活动 Banner 配置（含 Image/Link）
      busContent: '', // 社区巴士富文本内容
      currentPageLoad: false,
      curEnv: false,
      headTitle: '',
      mcOpendID: '',
      showBottomBar: true,
    },
    onLoad (options) {
      this.setData(
        {
          activeTab: options.tab ? +options.tab : 1,
          parkId: options.pid ? +options.pid : 0,
          plate: options.plate ? options.plate : '',
          carInputType: options.carInputType ? +options.carInputType : '',
          mode: options.mode || '',
          curEnv: this.data.env,
          mcOpendID: options.MCOpendID ? options.MCOpendID : '',
        },
        () => {
          this.setData({
            tabNavStyle: `top: ${getApp().globalData.statusBarHeight + 44}px;`,
            currentPageLoad: true,
          })
        }
      )

      this._loadHomeConfig()
      this._loadBusConfig()
      this._loadActivityBanners()
      this._reportPageView()
    },

    onShow () {
      this._reportPageView()
    },

    /**
     * 页面埋点：按当前 activeTab 上报对应 tab 的页面事件
     * Mall 标准 park route 无 meta.mrk，master.js 不会自动上报，需手动 saSetPageData
     */
    _reportPageView () {
      const mrk = tabPageMrk[this.data.activeTab]
      if (mrk) common.saSetPageData({ curentpage: mrk })
    },

    /**
     * 调用 host-api GetCommunityBusConfig 获取社区巴士富文本配置
     */
    _loadBusConfig () {
      const mallID = getApp().globalData.mallId
      const domain = getApp().globalData.domain
      common.invokeAPI(
        `${domain}api/customv3/XTD/GetCommunityBusConfig`,
        { MallID: mallID },
        {
          method: 'POST',
          successCallback: res => {
            const d = (res && res.d) || res || {}
            const data = d.data || d
            let content = ''
            if (data && typeof data === 'string') {
              try {
                const parsed = JSON.parse(data)
                content = (parsed && parsed.Content) || ''
              } catch (e) {
                content = data
              }
            } else if (data && data.Content) {
              content = data.Content
            }
            this.setData({ busContent: content })
          },
          errorCallback: () => {},
        }
      )
    },

    /**
     * 调用 host-api GetParkHomeComponent 获取 Tab 菜单和金刚位配置
     */
    _loadHomeConfig () {
      const mallID = getApp().globalData.mallId
      const domain = getApp().globalData.domain
      common.invokeAPI(
        `${domain}api/customv3/XTD/GetParkHomeComponent`,
        { MallID: mallID },
        {
          method: 'POST',
          successCallback: res => {
            // customv3/XTD 接口为 CustomV3ApiRes 格式，业务数据在 res.d.data
            const d = (res && res.d) || res || {}
            const data = d.data || d
            const rawTabs = Array.isArray(data.Tabs) ? data.Tabs : []
            const rawKingKong = Array.isArray(data.KingKong)
              ? data.KingKong
              : []

            // IsShow 为 false 的过滤掉
            const tabs = rawTabs
              .filter(t => t.IsShow !== false)
              .map(t => ({
                code: t.Code,
                name: t.Name,
              }))

            const kingKong = rawKingKong.map(k => ({
              photo: k.Photo || '',
              url: k.Url || '',
              name: k.Name || '',
            }))

            // 若接口无配置则使用默认 4 个 Tab，保证 tab2/tab3 可跳转
            const finalTabs = tabs.length > 0
              ? tabs
              : [
                  { code: 1, name: '车牌缴费' },
                  { code: 2, name: '找停车场' },
                  { code: 3, name: '社区巴士' },
                  { code: 4, name: '船运信息' },
                ]

            // 若当前 activeTab 不在新的 tabs 中，自动切换到第一个
            const validCodes = finalTabs.map(t => t.code)
            const activeTab = validCodes.includes(this.data.activeTab)
              ? this.data.activeTab
              : finalTabs[0].code
            const activeTabData =
              finalTabs.find(t => t.code === activeTab) || finalTabs[0]

            this.setData({
              tabs: finalTabs,
              kingKong,
              activeTab,
              headTitle: activeTabData.name,
            })
          },
          errorCallback: () => {},
        }
      )
    },

    /**
     * 调用 host-api GetParkActivityBannerList 获取活动引导栏位列表
     */
    _loadActivityBanners () {
      const mallID = getApp().globalData.mallId
      const domain = getApp().globalData.domain
      common.invokeAPI(
        `${domain}api/customv3/XTD/Park/GetParkActivityBannerList`,
        { MallID: mallID },
        {
          method: 'POST',
          successCallback: res => {
            const d = (res && res.d) || res || {}
            const data = d.data || d
            const rawBanners = Array.isArray(data) ? data : []
            const activityBanners = rawBanners
              .filter(b => b.image)
              .map(b => ({
                image: b.image || '',
                link: b.link || '',
              }))
            this.setData({ activityBanners })
          },
          errorCallback: () => {},
        }
      )
    },

    onTabChange (e) {
      const { code, name } = e.currentTarget.dataset
      if (+code === this.data.activeTab) return
      this.setData({ activeTab: +code, headTitle: name })
      this._reportPageView()
    },

    onShareAppMessage () {
      const mallId = getApp().globalData.mallId
      const domain = getApp().globalData.domain
      const tab = this.data.activeTab
      const title = this.data.headTitle || '停车服务'
      // 分享链接携带当前 tab，接收方 onLoad 解析 options.tab 后自动定位到对应 tab
      const shareUrl = `${domain}a/parking/${mallId}?tab=${tab}`
      return {
        title,
        path: common.getShareUrl(shareUrl),
      }
    },

    onShareTimeline () {
      return {
        title: this.data.headTitle || '停车服务',
        query: `tab=${this.data.activeTab}`,
      }
    },

    onKeyboardShow () {
      this.setData({ showBottomBar: false })
    },

    onKeyboardHide () {
      this.setData({ showBottomBar: true })
    },

    onPullDownRefresh () {
      const parkingPay = this.selectComponent('#parkingPay')
      if (parkingPay && parkingPay.initList) {
        parkingPay.initList()
      }
      setTimeout(() => {
        wx.stopPullDownRefresh()
      }, 1000)
    },

    onPageScroll (e) {
      const parkingPay = this.selectComponent('#parkingPay')
      if (parkingPay && parkingPay.pageScroll) {
        parkingPay.pageScroll(e)
      }
    },
  })
)

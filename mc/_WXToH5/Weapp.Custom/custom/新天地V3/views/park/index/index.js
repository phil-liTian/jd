const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')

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
      currentPageLoad: false,
      curEnv: false,
      headTitle: '',
      mcOpendID: '',
    },
    onLoad (options) {
      this.setData(
        {
          activeTab: options.tab ? +options.tab : 1,
          parkId: options.pid ? +options.pid : 0,
          plate: options.plate ? options.plate : '',
          carInputType: options.carInputType ? +options.carInputType : '',
          mode: options.mode ? +options.mode : '',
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
            const data = res && res.d ? res.d : res || {}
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
            }))

            // 若接口无配置则使用默认 4 个 Tab
            const finalTabs =
              tabs.length > 0 ? tabs : [{ code: 1, name: '车牌缴费' }]

            // const finalTabs = [
            //   { code: 1, name: '车牌缴费' },
            //   { code: 2, name: '找停车场' },
            //   { code: 3, name: '社区巴士' },
            //   { code: 4, name: '船运信息' },
            // ]

            // 若当前 activeTab 不在新的 tabs 中，自动切换到第一个
            const validCodes = finalTabs.map(t => t.code)
            const activeTab = validCodes.includes(this.data.activeTab)
              ? this.data.activeTab
              : finalTabs[0].code

            this.setData({
              tabs: finalTabs,
              kingKong,
              activeTab,
              headTitle: finalTabs[0].name,
            })
          },
          errorCallback: () => {},
        }
      )
    },

    onTabChange (e) {
      const { code, name } = e.currentTarget.dataset
      if (+code === this.data.activeTab) return
      this.setData({ activeTab: +code, headTitle: name })
    },
  })
)

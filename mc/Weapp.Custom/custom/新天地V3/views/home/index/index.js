const common = require('../../../utils/common.js')
const initPageData = require('../../../utils/page/initPageData.js')
const master = require('../../../utils/app/master.js')

// 首页支持的业态 tabType 白名单，与 home-tab 及各业务组件内的判断保持一致
const VALID_TAB_TYPES = ['social', 'office', 'life']
const DEFAULT_TAB_TYPE = 'social'

Page(
  master.build({

    data: {
      cardBgStyle: 'background:#ffffff url(https://i1.mallcoo.cn/sp_mall/8db1r32b-b49c-4650-9959-6f9521036d51.png); background-size: 100% auto; background-repeat: no-repeat;',
      isFirstIn: true, //是否首次进入
      pageUrl: '', // 当前页 H5 URL，用于底部导航高亮
      // 业态 tab 状态，初始默认社交
      tabType: 'social',
      ua_page:'home',
      pageJson: [],
      mainClass: 'wrap wrap_v2',
      mainStyle: '',
      menuBottom: '',
      fAdBottom: '',
      bottomMenuHeight: '',
      isOpenCheckIn: false, //会员消息相关
      syncErrCode: 0, //开卡失败状态
      isNotFillFieldForReCreateMallCard: false, //重新开卡时，是否不需要填写会员开卡字段
      codeJson: {
        barCodeUrl: '', //会员卡条形码
        qrCodeUrl: '', //会员卡二维码
        cardNo: '', //卡号
        cardTitle: '', //卡标题
        codeHide: true, //是否隐藏,
        qrCodeStyle: `margin-top:${(getApp().globalData.statusBarHeight + 44) / 2}px`,
      },
      urlJson: {}, //跳转地址集合
      giftHide: false, //礼包是否关闭
      giftMemerberHide: false, //完善个人资料是否关闭
      countdown: '刷新', //刷新倒计时
      intervalStarted: false, //倒计时是否开始
      ref: true, //是否可以刷新会员卡信息
      cardNo: '',
      setTimeInterval: '',
      //测试绑定手机号码
      isShowPhone: false,
      nearby: {}, //距离最近的一个商场对象
      isShowModal: false, //距离弹窗
      popShow: false, //弹窗广告的切换
      longImgPageIndex: 1, //长图的pageIndex
      isAddminiShow: false,
      pageTitle: '',
      loadPageData:{},
      setListInterval:'',
      qrCodeShowLoading: false,
      isShowDistributionInfo:false,
      IsGrayTheme: '',
      //微信模板消息数据配置
      subscribeMessageConfig: [
        {
          msgkey: 203,
          template: null,
        },{
          msgkey: 204,
          template: null,
        },{
          msgkey: 503,
          template: null,
        },
      ],
      needRenderLoginTemps: false,
      renderData: {},
      hasReqCoupon: false,
      pageKey: 'home',
      // 首页新手引导是否展示
      showGuide: false,
      // 选择社区弹窗显示状态（由 home-header opencommunity 事件控制）
      communityPopupShow: false,
      // 传给 home-header / home-community-popup 的 location 信息
      locationIcon: 'https://i1.mallcoo.cn/sp_mall/80b6tbb4-fad7-4eb3-960a-bdf072d47953.png',
      locationName: '上海新天地',
    },

    onReady: function () {
      // 页面初次渲染完成
      this._tryShowGuide()
    },
    // 首页新手引导：仅首次进入展示，用本地存储标记
    _tryShowGuide () {
      const GUIDE_KEY = 'xtd_home_guide_shown'
      try {
        if (wx.getStorageSync(GUIDE_KEY)) return
      } catch (e) {}
      // 仅在默认社交业态下展示（高亮组件均在 social 业态）
      if (this.data.tabType !== 'social') return
      // 延时等待各组件渲染完成后再展示，确保位置查询准确
      setTimeout(() => {
        this.setData({ showGuide: true })
      }, 600)
    },
    // 引导关闭：写入标记，后续不再展示
    onGuideClose () {
      this.setData({ showGuide: false })
      try {
        wx.setStorageSync('xtd_home_guide_shown', true)
      } catch (e) {}
    },
    // home-header 点击 location：打开 community 弹窗（弹窗组件已上提到 page 顶层）
    onOpenCommunity () {
      this.setData({ communityPopupShow: true })
    },
    // 弹窗关闭（点 mask 或返回）
    onCommunityClose () {
      this.setData({ communityPopupShow: false })
    },
    // 弹窗内选中社区项：上抛 citychange，业务层决定是否需要后续动作
    onCommunityCityChange (e) {
      const { name } = e.detail || {}
      // 预留：未来可基于 e.detail.id 切换 mallId
      // const { id, name } = e.detail || {}
      this.setData({
        communityPopupShow: false,
        locationName: name || this.data.locationName,
      })
    },
    // 会员卡级变化：黑金卡(CardLevel=4)时切换页面背景图
    onCardLevelChange (e) {
      const { cardLevelNum } = e.detail || {}
      const bgImg = cardLevelNum === 4
        ? 'https://i1.mallcoo.cn/sp_mall/8ab2zf3d-dab2-4e0c-a5ce-5d51c97faf1e.png'
        : 'https://i1.mallcoo.cn/sp_mall/8db1r32b-b49c-4650-9959-6f9521036d51.png'
      this.setData({
        cardBgStyle: `background:${cardLevelNum === 4 ? '' : '#ffffff'} url(${bgImg}); background-size: 100% auto; background-repeat: no-repeat;`,
      })
    },
    // 业态 tab 切换：只更新 tabType，各组件内部自行处理业态数据
    onTabChange (e) {
      const { tabType: type } = e.detail
      if (!type) return
      this.setData({ tabType: type })
    },
    // 新店推荐「更多」点击
    onNewShopsMore () {
      console.log('[home] new-shops more tap')
    },
    onShow: function (options) {
      var obj = wx.getLaunchOptionsSync()
      // 二次进入时若外部带来合法 tabType（如分享卡片/场景参数的 query）则切换业态，否则保持用户当前选择
      const query = (options && options.query) || {}
      const tabType = query.tabType ? this._resolveTabType(query.tabType) : ''
      const nextData = { scene: obj.scene }
      if (tabType) nextData.tabType = tabType
      this.setData(nextData)
      if (this.data.isFirstIn) {
        return
      }
      this.pageUrl = getApp().globalData.homePageUrl
      this.setData({ pageUrl: this.pageUrl })
      initPageData.setPage(this)
      let mallid = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallid) && getApp().globalData.isGroup) {
        console.log(mallid)
        getApp().setMallId(mallid)
        common.switchMall()
      }
      this.initUrl()

      if (common.isLogin()) {
        this.getUserAndMallCard()
        this.renderLoginTemps(this.data.renderData)
      }
      wx.onAppShow((result) => {
        console.log('wx.onAppShow——Ticket：')
        console.log(result)
      })
    },
    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      this.setData({
        isFirstIn: true,
      })
      clearInterval(this.data.setListInterval)
    },
    onHide: function () {
      clearInterval(this.data.setListInterval)
    },
    autologinCallback: function () {
      if (this.data.needRenderLoginTemps && common.isLogin()) {
        this.getUserAndMallCard()
        this.renderLoginTemps(this.data.renderData)
        this.setData({
          isLogin:true,
        })
      }
    },
    onLoad: function (options) {
      this.pageUrl = getApp().globalData.homePageUrl
      // 支持外部通过 URL 参数 tabType 直达指定业态（social / office / life），
      // 传值合法则直接以该业态加载，未传或不匹配则保持默认业态
      const tabType = this._resolveTabType(options && options.tabType)
      this.setData({ pageUrl: this.pageUrl, tabType })
      initPageData.setPage(this)
      let mallid = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallid) && getApp().globalData.isGroup) {
        console.log(mallid)
        getApp().setMallId(mallid)
        common.switchMall()
      }
      this.initUrl()
      let loadPageData = {
        PageType: 1,
        Platform:11,
        AppId: getApp().globalData.appId,
      }
      this.setData({
        loadPageData: loadPageData,
      })
      this.loadPageData(this.getLeftMenuData)
    },
    // 解析 URL 传入的 tabType：命中白名单则返回，否则回退默认值
    _resolveTabType (rawTabType) {
      if (!rawTabType) return DEFAULT_TAB_TYPE
      let tabType = rawTabType
      try {
        tabType = decodeURIComponent(rawTabType)
      } catch (e) {
        // 非法编码，按原值判断
      }
      tabType = String(tabType).trim()
      return VALID_TAB_TYPES.indexOf(tabType) > -1 ? tabType : DEFAULT_TAB_TYPE
    },
    onShareAppMessage: function () {
      return {
        path: common.getShareUrl(`${this.domain}a/home/${getApp().globalData.mallId}`),
      }
    },
    onReachBottom () {
      this.reachBottom()
    },
    onPullDownRefresh (check) {
      // 并发保护：上一次下拉刷新尚未收尾时，直接停止动画并返回，避免重复请求与卡死
      if (this._pullDownInFlight) {
        wx.stopPullDownRefresh()
        return
      }
      this._pullDownInFlight = true

      // loadPageData 仅在成功时回调 reloadCallback，失败/超时/网络异常/token失效跳转时均不回调，
      // 会导致 wx.stopPullDownRefresh 永不执行、下拉动画一直转圈（卡死）。
      // 这里用幂等 finish + 兜底计时器保证动画与 loading 必停。
      let finished = false
      const finish = () => {
        if (finished) return
        finished = true
        clearTimeout(this._pullDownSafetyTimer)
        this._pullDownInFlight = false
        // hideLoading 幂等，兜住 loadPageData 未 hide 的场景（如请求 hang 住、token 跳转）
        wx.hideLoading()
        wx.stopPullDownRefresh({
          // 用箭头函数保留 this 指向 page（原 function 写法会丢失 this，导致 selectComponent 失效）
          complete: () => {
            // 下拉刷新Ad
            if (check) {
              try {
                this.selectComponent('#mcPopAd').setSetting()
                this.selectComponent('#mcPopAd').maskADClose()
              } catch (e) {
                //
              }
            }
            try {
              this.selectComponent('#mcPopAd').check(check)
              //切换商场弹窗广告的处理
              this.selectComponent('#mcFloatAd').check(check)
            } catch (error) {
              //
            }
          },
        })
      }

      // 兜底超时：请求异常时 loadPageData 不会回调，靠这里强制收尾，避免动画卡死
      this._pullDownSafetyTimer = setTimeout(finish, 10000)

      this.loadPageData(() => {
        // 刷新各 home-* 组件数据（节流）
        try {
          this._refreshHomeComponents()
        } finally {
          finish()
        }
      })
    },
    // 下拉刷新时统一调用各 home-* 组件的数据加载方法（节流防重复刷新）
    _refreshHomeComponents () {
      if (this._refreshing) return
      this._refreshing = true
      const tabType = this.data.tabType
      // 全业态组件：始终刷新
      this._callCompMethod('#home-banner', '_loadImages', tabType)
      this._callCompMethod('#guide-member-card', '_loadUserInfo')
      this._callCompMethod('#home-bottom-bar', '_initBottomBar')
      this._callCompMethod('#home-float', '_initFloatList')
      // 社交业态
      if (tabType === 'social') {
        this._callCompMethod('#guide-new-shops', '_loadShops')
        this._callCompMethod('#guide-member-zone', '_loadData')
        this._callCompMethod('#guide-explore', 'refresh')
      }
      // 办公业态
      if (tabType === 'office') {
        this._callCompMethod('#home-office-services', '_initServices')
        this._callCompMethod('#home-member-zone-office', '_loadData')
        this._callCompMethod('#home-news', '_loadNews')
        this._callCompMethod('#home-commute', '_loadGifts')
        this._callCompMethod('#home-explore-office', 'refresh')
      }
      // 生活业态
      if (tabType === 'life') {
        this._callCompMethod('#home-office-services-life', '_initServices')
        this._callCompMethod('#home-project-overview', '_loadProjects')
        this._callCompMethod('#home-exclusive-service', '_loadServices')
        this._callCompMethod('#home-member-zone-life', '_loadData')
        this._callCompMethod('#home-explore-life', 'refresh')
      }
      // 节流：2s 后解锁，防止频繁下拉重复刷新
      setTimeout(() => { this._refreshing = false }, 2000)
    },
    // 安全调用组件方法：组件可能因 wx:if 未挂载
    _callCompMethod (selector, method, ...args) {
      try {
        const comp = this.selectComponent(selector)
        if (comp && typeof comp[method] === 'function') {
          comp[method](...args)
        }
      } catch (e) {
        // 组件未挂载或方法不存在，静默忽略
      }
    },
    getLeftMenuData () {
      console.log(this.data.pageJson)
      return
      common.invokeAPI(
        `${getApp().globalData.domain}a/liteapp/api/lapp/GetMallSidebar`,
        {
          MallID: getApp().globalData.mallId,
        }, {
          successCallback (res) {
            console.log(res)
          },
        }
      )
    },
  })
)

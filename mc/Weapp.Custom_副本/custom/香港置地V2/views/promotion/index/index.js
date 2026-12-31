// views/promotion/activity/index.js
import { ROUTES } from '../../../extra/config/homeConstants'
import { debounce, throttle } from '../../../extra/extraUtils/extraUtils'
import { getUnreadMsgCount } from '../../../extra/apis/user'

const common = require('../../../utils/common.js')

const $SiteDomain = 'a/hui/'
const $SiteDomain_Res = 'https://res.mallcoo.net/'
const app = getApp()
const master = require('../../../utils/app/master.js')
const api = require('../../../utils/config/api.js')
const { getPromotionIndexConfig } = require('../../../extra/apis/config.js')
// 会话缓存 + 本地缓存，按环境和当前商场隔离；进入后仍读取接口更新。
const promotionConfigCache = {}
const BELL_ICON = 'https://i1.mallcoo.cn/sp_mall/81ff7b23-6335-47fb-805d-411dc7fbded3.png'

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      pageTitle: '', // 标题
      type: 1, // 页面类型：1:activity, 2:promotion
      bannerUrl: '', // 顶部图片URL
      cateData: {}, // 分类按钮数据
      hasCurrentData: true, // 正常优惠是否还可加载数据,
      hasShowLastData: false, // 由 GetListIndex.IsLookBackShow 控制，配置返回前不加载往期
      loading: true, // 是否开启加载状态
      loadText: '', //加载提醒文案
      pageSize: 10,
      pageIndex: 1,
      hasLoadingText: true, //显示加载提示文案
      hasNoDataText: false, //显示无数据文案
      listStyleType: '', //模板类型
      listClassName: '', //模板样式名
      currentData: [], //当前正常数据
      currentColA: [], //瀑布流-左列
      currentColB: [], //瀑布流-右列
      hasLoadedActivityList: false, //至少完成过一次列表请求，避免首屏闪现空态
      isActivityListRefreshing: false,
      activityResultsMinHeight: 0,
      lastData: [], //往期数据
      lastColA: [],
      lastColB: [],
      lastPageIndex: 1,
      hasLastData: true,
      hasLoadedLastData: false,
      lastLoading: false,
      isopenDatePick: false,
      timeType: 0,
      myActivity: '', //我的活动
      recommendData: {}, //推荐位
      calendarBgImg: 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/actipic.png', //活动日历背景图
      couponRecordsURL: '',
      triggred: false,
      mark: '',
      locateid:0,
      // ===== Figma「04 Event」24006:49792 =====
      statusBarHeight: 0, // 透明导航占位（与 mc-head 口径一致：状态栏 + 44px）
      navTitle: '西岸中環', // 设计稿 Frame 1739327444 白色标题
      isLogin: false, // 登录态
      unreadCount: 0, // 铃铛未读角标（与首页 wbc-home-header 同口径）
      userName: '', // 会员昵称
      greetName: '朋友', // 设计稿「Hi Stuart，」占位，登录后取昵称
      guestGreeting: '',
      showAllEntry: false, // 设计稿「所有 ›」整组 opacity: 0，默认不展示
      allEntryText: '所有',
      sectionTitle: '活动',
      discoverTitle: '发现活动',
      greetingSuffix: '在这里发现西岸新鲜事',
      searchPlaceholder: '搜索活动',
      searchKeyword: '',
      searchFocused: false,
      scrollIntoView: '',
      isFilterSticky: false,
      dateFilterText: '所有时间', // 时间筛选文案（设计稿示例「9月16日」）
      // ===== ① 首屏氛围轮播（设计稿「首屏banner」，写死假数据待后端确认接口） =====
      veilLogo: '', // 设计稿 _图层_1 白色 logo（105×49pt），待设计导出切图
      veilTitle1: '', // 首行（左缩进 85pt）
      veilTitle2: '', // 次行（右缩进 94pt）
      veilList: [],
      veilCurrent: 0,
      veilSwiperCurrent: 0, // 仅用于主动切换 swiper，不在 change 回调中回写
      veilVisible: true,
      veilVideoError: false,
      veilVideoReady: false,
      veilConfigError: false,
      veilMediaLoading: true,
      veilMediaError: false,
      // 沿用首页 wbc-media 的加载 / 失败占位图，不改动共用组件。
      veilVideoLoadingSrc: '/views/promotion/index/assets/veil-video-loading.png',
      veilVideoErrorSrc: 'https://i1.mallcoo.cn/sp_mall/86e6mb24-d0a1-44b8-9c02-516336da54e1.png',
      // ===== ② 活动大卡轮播（设计稿 Frame 1739327928 大卡，写死假数据待后端确认接口） =====
      heroCurrent: 0,
      bannerList: [
        // {
        //   imgUrl: 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/placehold_750x340.png',
        //   tag: '活动',
        //   location: '西岸社区｜网球馆',
        //   title: '西岸混双网球联赛',
        //   sponsorAvatar: 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png',
        //   sponsorName: '发起方',
        //   url: '',
        // },
        // {
        //   imgUrl: 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/placehold_750x340.png',
        //   tag: '活动',
        //   location: '西岸艺术中心',
        //   title: '蓬皮杜艺术展',
        //   sponsorAvatar: 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png',
        //   sponsorName: '发起方',
        //   url: '',
        // },
        // {
        //   imgUrl: 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/placehold_750x340.png',
        //   tag: '活动',
        //   location: '春日西岸',
        //   title: '樱花季市集',
        //   sponsorAvatar: 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png',
        //   sponsorName: '发起方',
        //   url: '',
        // },
      ],
      // ===== ⑥ 标签筛选 chips =====
      cateActiveLabel: '',
      cateList: [],
      promotionConfigLoaded: false,
      bellIcon: BELL_ICON,
      tabbarPageUrl: ROUTES.activityList,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.mallId = getApp().globalData.mallId
      const cacheKey = `${getApp().globalData.domain || ''}_${this.mallId}`
      let cachedConfig = promotionConfigCache[cacheKey]
      if (!cachedConfig) {
        try {
          cachedConfig = wx.getStorageSync(`promotion_index_media_${cacheKey}`)
        } catch {
          // 忽略此处异常，继续后续流程
        }
      }
      if (cachedConfig && typeof cachedConfig === 'object' && !Array.isArray(cachedConfig)) {
        this.applyPromotionIndexConfig(cachedConfig)
      }
      // 当前文件是 Page，不支持组件 lifetimes.attached，使用页面 onLoad 读取配置。
      this.loadPromotionIndexConfig()
    },

    loadPromotionIndexConfig: function () {
      if (this._promotionConfigLoading) return
      this._promotionConfigLoading = true
      var that = this
      var mallId = that.mallId
      getPromotionIndexConfig(mallId)
        .then(function (config) {
          that._promotionConfigLoading = false
          if (that._veilUnloaded) return
          var configKeys = config && typeof config === 'object' ? Object.keys(config) : []
          if (!configKeys.length) {
            if (!that.data.promotionConfigLoaded) that.setVeilData({ veilConfigError: true })
            return
          }
          const cacheKey = `${getApp().globalData.domain || ''}_${mallId}`
          promotionConfigCache[cacheKey] = config
          try {
            wx.setStorageSync(`promotion_index_media_${cacheKey}`, config)
          } catch {
            // 忽略此处异常，继续后续流程
          }
          that.applyPromotionIndexConfig(config)
        })
        .catch(function () {
          that._promotionConfigLoading = false
          if (that._veilUnloaded) return
          if (!that.data.promotionConfigLoaded) that.setVeilData({ veilConfigError: true })
        })
    },

    applyPromotionIndexConfig: function (config) {
      if (!config || typeof config !== 'object') return

      var nextData = {}
      let categoryChanged = false
      if (!this._actSelLabelOptionsLoaded && Array.isArray(config.cateList)) {
        const cateList = config.cateList
          .filter(item => item && typeof item.name === 'string' && item.name.trim())
          .map((item, index) => {
            const name = item.name.trim()
            return {
              id: item.id == null ? `category-${index}` : String(item.id),
              Name: name,
              Label: name === '所有' || name === '全部' ? '' : name,
            }
          })
        const activeCategory = cateList.find(item => item.Label === this.data.cateActiveLabel)
          || cateList.find(item => item.Label === '') || cateList[0]
        nextData.cateList = cateList
        nextData.cateActiveLabel = activeCategory ? activeCategory.Label : ''
        categoryChanged = nextData.cateActiveLabel !== this.data.cateActiveLabel
        if (categoryChanged) {
          this._currentDataRequestId = (this._currentDataRequestId || 0) + 1
          nextData.pageIndex = 1
          nextData.hasCurrentData = true
        }
      }
      var textKeys = [
        'navTitle',
        'allEntryText',
        'sectionTitle',
        'veilTitle1',
        'veilTitle2',
        // 'discoverTitle',
        // 'greetingSuffix',
        // 'searchPlaceholder',
      ]
      textKeys.forEach(function (key) {
        if (typeof config[key] === 'string' && config[key]) nextData[key] = config[key]
      })

      if (Object.prototype.hasOwnProperty.call(config, 'showAllEntry')) {
        nextData.showAllEntry = config.showAllEntry === true || config.showAllEntry === 1 || config.showAllEntry === '1'
      }

      var veilLogo = this.formatImage(config.veilLogo, 105, 49)
      if (veilLogo) nextData.veilLogo = veilLogo

      var veilList = this.normalizeVeilList(config.veilList, config.veilVideo)
      if (JSON.stringify(veilList) !== JSON.stringify(this.data.veilList)) {
        this.pauseVeilVideo()
        this._veilVideoEnded = false
        nextData.veilList = veilList
        nextData.veilCurrent = 0
        nextData.veilSwiperCurrent = 0
        nextData.veilVideoError = false
        nextData.veilVideoReady = false
      }

      var bannerList = this.normalizeBannerList(config.bannerList)
      if (bannerList.length) {
        nextData.bannerList = bannerList
        nextData.heroCurrent = 0
      }

      nextData.promotionConfigLoaded = true
      nextData.veilConfigError = false
      this.setVeilData(nextData, () => {
        this.playVeilVideo()
        if (categoryChanged) this.getCurrentData({ replaceCurrentData: true, silent: true })
      })
    },

    getConfigImageUrl: function (value) {
      if (typeof value === 'string') return value
      if (!value || typeof value !== 'object') return ''
      return value.url || value.Url || value.image || value.imgUrl || ''
    },

    formatImage: function (value, width, height) {
      var src = this.getConfigImageUrl(value)
      if (!src) return ''

      // 配置中心图片会附带上传预览参数，formatImgUrl 只接收原始图片路径。
      src = src.split('?')[0]
      if (!/^https?:\/\//.test(src) && !/^\/\//.test(src)) {
        src = src.replace(/^\/+/, '')
      }
      return common.formatImgUrl(src, width, height, 1, 100, '_raw')
    },

    getConfigLinkUrl: function (value) {
      if (typeof value === 'string') return value
      if (!value || typeof value !== 'object') return ''
      return value.Url || value.url || value.Path || value.path || ''
    },

    formatVideoUrl: function (value) {
      var src = this.getConfigLinkUrl(Array.isArray(value) ? value[0] : value)
      if (typeof src !== 'string') return ''
      src = src.trim()
      if (!src || /^https?:\/\//i.test(src)) return src
      if (src.indexOf('//') === 0) return `https:${src}`

      // 与 wbc-media 使用相同的视频 CDN 和分段资源路径规则，保留查询参数。
      var suffixIndex = src.search(/[?#]/)
      var path = suffixIndex === -1 ? src : src.slice(0, suffixIndex)
      var suffix = suffixIndex === -1 ? '' : src.slice(suffixIndex)
      path = path.replace(/^\/+/, '')
      if (path.indexOf('sp_mall/') === 0) {
        path = path.replace(/\//g, '').replace(/^sp_mall/, 'sp_mall/')
      }
      var domain = getApp().globalData.domain || ''
      var isTest = !domain || domain.indexOf('m-t.mallcoo.cn') !== -1
      return `https://${isTest ? 'v1-t' : 'v1'}.mallcoo.net/${path}${suffix}`
    },

    normalizeVeilList: function (list, veilVideo) {
      const videoUrl = this.formatVideoUrl(veilVideo)
      const imageList = (Array.isArray(list) ? list : [])
        .map((item) => {
          item = item || {}
          return {
            imgUrl: this.formatImage(item.imgUrl, 393, 650),
            videoUrl: '',
            url: this.getConfigLinkUrl(item.link || item.url),
          }
        })
        .filter(function (item) {
          return Boolean(item.imgUrl)
        })
      // 视频由独立字段配置；有值时新增首项，不占用图片轮播项。
      return videoUrl ? [{ imgUrl: '', videoUrl, url: '' }, ...imageList] : imageList
    },

    setVeilData: function (nextData, callback) {
      const state = { ...this.data, ...nextData }
      const item = state.veilList[state.veilCurrent]
      const imageStatus = item && this._veilImageStatus && this._veilImageStatus[item.imgUrl]
      let loading = false
      let error = false
      if (!state.promotionConfigLoaded) {
        error = state.veilConfigError
        loading = !error
      } else if (item && item.videoUrl) {
        error = state.veilVideoError
        loading = !state.veilVideoReady && !error
      } else if (item && item.imgUrl) {
        error = imageStatus === 'error'
        loading = imageStatus !== 'ready' && !error
      }
      this.setData({ ...nextData, veilMediaLoading: loading, veilMediaError: error }, callback)
    },

    onVeilImageLoad: function (e) {
      this.onVeilImageStateChange(e, 'ready')
    },

    onVeilImageError: function (e) {
      this.onVeilImageStateChange(e, 'error')
    },

    onVeilImageStateChange: function (e, status) {
      if (this._veilUnloaded) return
      const index = Number(e.currentTarget.dataset.index)
      const item = this.data.veilList[index]
      if (!item || item.imgUrl !== e.detail.src) return
      this._veilImageStatus = this._veilImageStatus || {}
      this._veilImageStatus[item.imgUrl] = status
      if (index === this.data.veilCurrent) this.setVeilData({})
    },

    normalizeBannerList: function (list) {
      var that = this
      if (!Array.isArray(list)) return []
      return list
        .map(function (item) {
          item = item || {}
          return {
            imgUrl: that.formatImage(item.imgUrl, 336, 484),
            tag: item.tag || '',
            location: item.location || '',
            title: item.title || '',
            url: that.getConfigLinkUrl(item.link || item.url),
          }
        })
        .filter(function (item) {
          return Boolean(item.imgUrl)
        })
    },

    onShow: function () {
      this._veilUnloaded = false
      const nextData = { veilVisible: true, veilVideoError: false }
      if (this.data.veilVideoError) nextData.veilVideoReady = false
      this.setVeilData(nextData, () => this.playVeilVideo())
      this.loadPromotionIndexConfig()
      var pageType = Number(this.options.t) || this.data.type || 1
      this.setData({
        type: pageType,
        mark: pageType == 1 ? 'wsk_home/activity/index|activity' : 'wsk_home/promotion/index|promotion',
      })
      // 设计稿首屏图顶到屏幕最上沿（全局 navigationStyle: custom）：
      // 滚动容器高度由样式 .promo-scroll(height:100%) 撑满，顶部只需状态栏高度给透明导航定位
      let myActivity = `${this.domain + $SiteDomain + this.mallId}/activity/SignUpRecord`
      this.setData({
        statusBarHeight: getApp().globalData.statusBarHeight,
        myActivity: myActivity,
        couponRecordsURL: `${this.domain}a/hui/${this.mallId}/promotion/prizelist`,
        isLogin: common.isLogin(),
        guestGreeting: this.getTimeGreeting(),
        dateFilterText: this.data.timeType === 6 && this.data.selectedDateText ? this.data.selectedDateText : '所有时间',
      })
      this.loadUserHead()
      this.loadUnreadCount()
      if (pageType == 2) {
        this.getRecommend()
      }
      this.getInitData()
    },

    onHide: function () {
      this.pauseVeilVideo()
      this.setData({ veilVisible: false })
    },

    onUnload: function () {
      this._veilUnloaded = true
      this._currentDataRequestId = (this._currentDataRequestId || 0) + 1
      this._lastDataRequestId = (this._lastDataRequestId || 0) + 1
      this.pauseVeilVideo()
    },

    getTimeGreeting: function () {
      var hour = new Date().getHours()
      if (hour < 6) return '凌晨好'
      if (hour < 9) return '早上好'
      if (hour < 12) return '上午好'
      if (hour < 14) return '中午好'
      if (hour < 18) return '下午好'
      return '晚上好'
    },

    onBellTap: function () {
      if (!this.data.isLogin) return
      const { domain, mallId } = getApp().globalData
      common.goRoutePage(`${domain}a/user/${mallId}/Notice/List`, 'navigateTo')
    },

    /**
     * 消息中心2.0未读数：铃铛角标数据源（与首页 wbc-home-header 同口径）
     */
    loadUnreadCount: function () {
      var that = this
      if (!common.isLogin()) {
        that.setData({ unreadCount: 0 })
        return
      }
      getUnreadMsgCount()
        .then(function (res) {
          var d = res && res.d
          var count = Number((d && d.count) || 0)
          that.setData({ unreadCount: count })
        })
        .catch(function () {})
    },

    /**
     * 已登录时拉取会员昵称（设计稿「Hi Stuart，」）
     * 参考 Mall/views/user/info/index.js 的 GetUserAndMallcardSetting 解析口径
     */
    loadUserHead: function () {
      var that = this
      if (!common.isLogin()) {
        that.setData({ isLogin: false, userName: '', greetName: '朋友' })
        return
      }
      common.invokeAPI(`${api.ApiRootUrl_User}user/GetUserAndMallcardSetting`, { MallID: that.mallId }, {
        successCallback: function (res) {
          if (res && res.m == 1 && res.d) {
            that.setData({
              isLogin: true,
              userName: res.d.NickName || '',
              greetName: res.d.NickName || '朋友',
            })
          }
        },
      })
    },

    /**
     * 问候区点击：已登录不操作（后续可接会员页），未登录去授权
     */
    onHeaderTap: function () {
      if (!this.data.isLogin) {
        common.goAuthPage(this.pageUrl)
        return
      }
      // 已登录：后续如需跳会员中心，挂 this.domain+'a/personal/'+this.mallId+'/...'
    },

    focusSearch: function () {
      // Yvette提去掉吸顶效果：搜索仅聚焦，不再自动滚动到筛选区
      this.setData({ searchFocused: true })
      /*
      if (this.data.isFilterSticky) {
        this.setData({ searchFocused: true })
        return
      }

      this.setData({
        searchFocused: true,
        scrollIntoView: '',
      }, function () {
        wx.nextTick(function () {
          this.setData({ scrollIntoView: 'promo-filter-sticky' })
        }.bind(this))
      })
      */
    },

    onSearchInput: function (e) {
      var keyword = (e.detail.value || '').trim()
      // 输入一变化就作废上一关键词的在途请求，防止防抖期间旧结果回写造成闪动
      this._currentDataRequestId = (this._currentDataRequestId || 0) + 1
      this._currentDataPending = true
      if (this._currentDataLoadingVisible) {
        wx.hideLoading()
        this._currentDataLoadingVisible = false
      }
      this.setData({ searchKeyword: keyword })
      this.searchActivitiesDebounced()
    },

    onSearchBlur: function () {
      this.setData({ searchFocused: false })
    },

    searchActivitiesDebounced: debounce(function () {
      this.searchActivities()
    }, 300),

    searchActivities: function () {
      this.setData({
        pageIndex: 1,
        hasCurrentData: true,
        loading: false,
        hasLoadingText: false,
      }, function () {
        this.getCurrentData({
          replaceCurrentData: true,
          silent: true,
        })
      })
    },

    /**
     * 标签 chip 点击：通过 ActSelLabel 重新请求活动列表
     */
    onTapCate: function (e) {
      var label = e.currentTarget.dataset.label
      if (typeof label === 'undefined' || label == this.data.cateActiveLabel) return
      // 保留旧卡片到新结果返回，作废上一分类的当前/往期请求。
      this._currentDataPending = true
      this._lastDataPending = false
      const requestId = (this._currentDataRequestId || 0) + 1
      this._currentDataRequestId = requestId
      this._lastDataRequestId = (this._lastDataRequestId || 0) + 1
      this.setData({
        cateActiveLabel: label,
        isActivityListRefreshing: true,
        pageIndex: 1,
        hasCurrentData: true,
        loading: false,
        hasLoadingText: false,
        lastLoading: false,
      }, function () {
        const query = this.createSelectorQuery()
        query.select('.promo-scroll').boundingClientRect()
        query.select('.promo-activity-results').boundingClientRect()
        query.exec(rects => {
          if (requestId !== this._currentDataRequestId) return
          const viewport = rects && rects[0]
          const results = rects && rects[1]
          // 新列表较短时也不能让 scroll-view 因内容高度收缩而自动调整 scrollTop。
          const minHeight = viewport && results ? Math.max(0, Math.ceil(viewport.top + viewport.height - results.top)) : this.data.activityResultsMinHeight
          this.setData({ activityResultsMinHeight: minHeight }, () => {
            this.getCurrentData({ replaceCurrentData: true, silent: true })
          })
        })
      })
    },

    /**
     * 点击活动卡片进入活动详情
     */
    goBannerDetail: function (e) {
      var url = e.currentTarget.dataset.url
      if (url) common.goRoutePage(url)
    },

    /**
     * 轮播右下圆形箭头：切换到下一张，末张循环到首张
     */
    showNextHero: function () {
      var bannerLength = this.data.bannerList.length
      if (bannerLength <= 1) return

      this.setData({
        heroCurrent: (this.data.heroCurrent + 1) % bannerLength,
      })
    },

    /**
     * 首屏氛围轮播页码变化
     */
    onVeilChange: function (e) {
      if (e.detail.current === this.data.veilCurrent) return
      this.pauseVeilVideo()
      // 切换只暂停 / 恢复视频，保留已显示首帧的状态，避免切回重复 loading。
      this.setVeilData({
        veilCurrent: e.detail.current,
        veilVideoError: false,
      }, () => this.playVeilVideo())
    },

    playVeilVideo: function () {
      wx.nextTick(() => {
        const { veilList, veilCurrent, veilVisible, veilVideoError } = this.data
        const item = veilList[veilCurrent]
        if (this._veilUnloaded || !veilVisible || veilVideoError || !item || !item.videoUrl) return
        const video = wx.createVideoContext(`promoVeilVideo-${veilCurrent}`, this)
        if (this._veilVideoEnded) {
          this._veilVideoEnded = false
          video.seek(0)
        }
        video.play()
      })
    },

    pauseVeilVideo: function () {
      const { veilList, veilCurrent } = this.data
      const item = veilList[veilCurrent]
      if (item && item.videoUrl) wx.createVideoContext(`promoVeilVideo-${veilCurrent}`, this).pause()
    },

    onVeilVideoLoaded: function (e) {
      if (Number(e.currentTarget.dataset.index) !== this.data.veilCurrent) return
      this.playVeilVideo()
    },

    onVeilVideoEnded: function (e) {
      const { veilList, veilCurrent, veilVisible, veilVideoError } = this.data
      const item = veilList[veilCurrent]
      if (this._veilUnloaded || !veilVisible || veilVideoError) return
      if (Number(e.currentTarget.dataset.index) !== veilCurrent || !item || !item.videoUrl || veilList.length <= 1) return
      // 视频播完才切换；下次轮播回来从头播放，不清空首帧加载状态。
      this._veilVideoEnded = true
      this.setData({ veilSwiperCurrent: (veilCurrent + 1) % veilList.length })
    },

    onVeilVideoError: function (e) {
      if (Number(e.currentTarget.dataset.index) !== this.data.veilCurrent) return
      this.setVeilData({ veilVideoError: true, veilVideoReady: false })
    },

    onVeilVideoTimeUpdate: function (e) {
      const { veilCurrent, veilVisible, veilVideoError, veilVideoReady } = this.data
      if (this._veilUnloaded || !veilVisible || veilVideoError || veilVideoReady) return
      if (Number(e.currentTarget.dataset.index) !== veilCurrent || !(e.detail.currentTime > 0)) return
      this.setVeilData({ veilVideoReady: true })
    },

    goConfigLink: function (e) {
      var url = e.currentTarget.dataset.url
      if (url) common.goRoutePage(url)
    },

    /**
     * 活动大卡轮播页码变化
     */
    onHeroChange: function (e) {
      this.setData({ heroCurrent: e.detail.current })
    },

    /**
     * 加载更多
     */
    loadMore: function () {
      if (this._currentDataPending || this._lastDataPending) return
      if (this.data.hasCurrentData) {
        this.getCurrentData()
      } else if (this.data.hasShowLastData) {
        this.getLastData()
      }
    },
    openCalendar () {
      if (!this.data.isLogin) {
        common.goAuthPage(this.pageUrl)
        return
      }
      this.setData({
        hiddenFilterBox: true,
        hiddenMask: true,
      })
      this.selectComponent('#canlender').showCalendar()
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {
      this.playVeilVideo()
      // Yvette提去掉吸顶效果
      // this.updateFilterStickyThreshold()
    },

    updateFilterStickyThreshold: function () {
      var query = wx.createSelectorQuery()
      query.select('.promo-scroll').boundingClientRect()
      query.select('.promo-filter-sticky').boundingClientRect()
      query.select('.promo-scroll').scrollOffset()
      query.exec((rects) => {
        var scrollRect = rects && rects[0]
        var stickyRect = rects && rects[1]
        var scrollOffset = rects && rects[2]
        if (!scrollRect || !stickyRect || !scrollOffset) return

        this._filterStickyThreshold =
          scrollOffset.scrollTop + stickyRect.top - scrollRect.top - this.data.statusBarHeight
      })
    },

    onPromoScroll: throttle(function (e) {
      // Yvette提去掉吸顶效果
      /*
      if (typeof this._filterStickyThreshold !== 'number') return

      var isFilterSticky = e.detail.scrollTop >= this._filterStickyThreshold - 1
      if (isFilterSticky === this.data.isFilterSticky) return
      this.setData({ isFilterSticky: isFilterSticky })
      */
    }, 50),

    //获取商场推荐位
    getRecommend: function () {
      var self = this
      var postData = {
        MallID: getApp().globalData.mallId,
        ModuleID: 7,
        moduleName: '优惠',
        subModuleName: '优惠列表',
        hasPrivateModule: true,
        RefID: '',
        SubModuleID: 71,
        photoWidth: 750,
        photoHeight: 200,
        AppId: getApp().globalData.appId,
      }
      common.invokeAPI(`${api.ApiRootUrl_Content}Recommend/GetRecommend`, postData, {
        successCallback: function (res) {
          if (res != null && res.d != null) {
            var imgUrl = common.formatImgUrl(res.d.Photo, 750, 200, 1, 80, 'jpg')
            res.d.Photo = imgUrl
            if (common.isNullOrEmpty(res.d.ResUrl)) {
              res.d.ResUrl = ''
            }
            self.setData({
              recommendData: res.d,
            })
          }
        },
      })
    },

    /**
     * 获取图片、分类数据、往期展示状态
     */
    getInitData: function () {
      var that = this

      var postData = {
        MallID: that.mallId,
        Type: that.data.type,
      }

      let calendarBgImg = this.data.calendarBgImg
      let locateid = this.data.locateid
      common.invokeAPI(`${api.ApiRootUrl_Hui_Promotion}GetListIndex`, postData, {
        successCallback: function (res) {
          if (res != null && res.d != null) {
            var result = res.d,
              bannerUrl = common.formatImgUrl(result.Photo, 750, 340, 1, 80, 'jpg'),
              len = result.FirstCategoryList.length,
              title = result.Title == null ? (that.data.type == 1 ? '活动列表' : '优惠列表') : result.Title
            locateid = that.data.type == 1 ? 4 : 3

            if (!common.isNullOrEmpty(result.CalendarBgImg)) {
              calendarBgImg = common.formatImgUrl(result.CalendarBgImg, 686, 110, 1, 80, '_raw')
            }
            if (result.IsHasIcon) {
              result.cateType = 'chart_ex'
              if (len < 5) {
                result.className = `col${len}`
              } else {
                result.className = 'col5'
              }
            } else {
              result.cateType = 'grid_ex'
              if (len <= 3) {
                result.className = `col${len}`
              } else if (len == 4) {
                result.className = 'col2'
              } else {
                result.className = 'col3'
              }
            }
            result.FirstCategoryList.forEach(function (item) {
              item.animtetype = `atime${parseInt(Math.random() * 9 + 1)}`
              item.TypeIconUrl = common.formatImgUrl(item.TypeIcon, 80, 80, 1, 80, '_raw', 4)
              item.hrefUrl =
                `${that.domain +
                $SiteDomain +
                that.mallId 
                }/promotion/list?cateID=${ 
                  item.ID 
                }&t=${ 
                  that.data.type 
                }&orderF=5&subCateID=-1` +
                '&isNew=true'
            })

            var len = result.FirstCategoryList.length

            if (result.cateType == 'chart_ex') {
              //图文类chart_e
              if (len >= 6) {
                result.maxLength = 6 //最多显示5个,如果超过5个，则第5个为'更多'
                var obj = {
                  TypeIconUrl: `${$SiteDomain_Res}2.0.0/smc_home/images/more.png`,
                  Name: '更多',
                  moreEvent: 'displayAllCateMenu',
                }
                result.FirstCategoryList.splice(4, 0, obj)
              }
            } else {
              //表格类 grid_ex
              if (len >= 7) {
                result.maxLength = 7 //最多显示6个,如果超过6个，则第6个为'更多'
                var obj = {
                  Name: '更多',
                  moreEvent: 'displayAllCateMenu',
                }
                result.FirstCategoryList.splice(5, 0, obj)
              }
            }

            that.setData({
              pageTitle: title,
              locateid,
              bannerUrl: bannerUrl,
              calendarBgImg: calendarBgImg,
              cateData: result,
              hasShowLastData: result.IsLookBackShow === true, // 与标准版一致，由接口开关控制往期
            })

            that.getCurrentData({ silent: true }) //首屏列表静默加载，不遮挡视频
          }
        },
        errorCallback: function () {
        },
      })
    },
    /**
     * 展开全部分类
     */

    displayAllCateMenu: function (e) {
      var i = e.currentTarget.dataset.idx
      this.data.cateData.maxLength = this.data.cateData.FirstCategoryList.length
      this.data.cateData.FirstCategoryList.splice(i, 1)
      var data = this.data.cateData

      this.setData({
        cateData: data,
      })
    },

    /**
     * 获取当前正常活动优惠数据
     */
    getCurrentData: function (options) {
      var that = this
      var requestOptions = options || {}
      var replaceCurrentData = requestOptions.replaceCurrentData === true
      var silent = requestOptions.silent === true
      var postData = {
        MallID: that.mallId,
        Type: that.data.type,
        shopID: null,
        CategoryID: -1,
        SubCategoryID: null,
        ActSelLabel: that.data.cateActiveLabel || null,
        pageIndex: that.data.pageIndex,
        pageSize: that.data.pageSize,
        orderField: 1,
        timeType: that.data.timeType,
        isNeedSign: null,
        dataType: 0,
        KeyWord: that.data.searchKeyword,
      }
      let timeType = this.data.timeType
      if (timeType == 6) {
        postData.timeType = timeType
        postData.StartDate = this.data.startDate
        postData.EndDate = this.data.endDate
      }

      if (!that.data.hasCurrentData) {
        if (that.data.hasShowLastData) that.getLastData()
        return false
      }

      that._currentDataPending = true
      that._lastDataPending = false
      var lastResetData = postData.pageIndex === 1 ? {
        lastData: [],
        lastColA: [],
        lastColB: [],
        lastPageIndex: 1,
        hasLastData: true,
        hasLoadedLastData: false,
        lastLoading: false,
      } : {}
      that.setData({
        loading: false,
        isActivityListRefreshing: true,
      })
      if (!silent) {
        wx.showLoading({
          mask: true,
          title: '加载中...',
        })
        that._currentDataLoadingVisible = true
      }
      var requestId = (that._currentDataRequestId || 0) + 1
      that._currentDataRequestId = requestId
      // 香港置地首页专属列表接口，无标签筛选时同时返回可选标签。
      common.invokeAPI(`${api.ApiRootUrl_Hui_Promotion}GetxgzdList`, postData, {
        method: 'POST',
        successCallback: function (res) {
          if (requestId !== that._currentDataRequestId) return
          that._currentDataPending = false
          if (!postData.ActSelLabel && res.d && Array.isArray(res.d.ActSelLabelOptions)) {
            that.applyActSelLabelOptions(res.d.ActSelLabelOptions)
          }
          if (!silent && that._currentDataLoadingVisible) {
            wx.hideLoading()
            that._currentDataLoadingVisible = false
          }
          if (res.d.PromotionModelList != null && res.d.PromotionModelList.length != 0) {
            var result = res.d.PromotionModelList //数据
            var styleType = 7 || res.d.PromotionDisplayStyle //后台配置样式
            // 香港置地V2：type 7 是瀑布流，但数据流仍复用 type 1（shoplist）的逐条图片尺寸接口
            var dataType = styleType === 7 ? 1 : styleType
            var displayClassName = that.typeToClassName(styleType)
            var currentData = replaceCurrentData ? [] : that.data.currentData
            var list = currentData.concat(that.formatResultData(result, dataType))
            var flag, loadTips

            if (result.length < that.data.pageSize) {
              flag = false
              loadTips = '以上为全部'
              that.setData({
                hasCurrentData: false,
              })
            } else {
              flag = true
              loadTips = '正在加载中'
            }

            if (that.data.hasCurrentData) {
              var pageIndex = ++that.data.pageIndex
            } else {
              var pageIndex = 1
              that.setData({
                pageIndex: pageIndex,
              })
            }

            that.setData({
              ...lastResetData,
              listStyleType: styleType,
              listClassName: displayClassName,
              currentData: list,
              ...that.getWaterfallData(list, false),
              hasLoadedActivityList: true,
              isActivityListRefreshing: false,
              pageIndex: pageIndex,
              loading: flag,
              hasLoadingText: true,
              loadText: loadTips,
              triggred: false,
            }, function () {
              if (!that.data.hasCurrentData && that.data.hasShowLastData) that.getLastData()
            })
          } else {
            var emptyData = {
              ...lastResetData,
              hasCurrentData: false,
              loading: false,
              hasLoadedActivityList: true,
              isActivityListRefreshing: false,
              hasLoadingText: !replaceCurrentData && that.data.currentData.length > 0,
              loadText: !replaceCurrentData && that.data.currentData.length > 0 ? '以上为全部' : '',
              triggred: false,
            }
            if (replaceCurrentData) {
              emptyData.currentData = []
              emptyData.currentColA = []
              emptyData.currentColB = []
              emptyData.lastData = []
            }
            that.setData(emptyData, function () {
              if (that.data.hasShowLastData) that.getLastData()
            })
          }
        },
        errorCallback: function () {
          if (requestId !== that._currentDataRequestId) return
          that._currentDataPending = false
          if (!silent && that._currentDataLoadingVisible) {
            wx.hideLoading()
            that._currentDataLoadingVisible = false
          }
          that.setData({
            loading: false,
            isActivityListRefreshing: false,
            triggred: false,
          })
        },
      })
    },

    applyActSelLabelOptions: function (options) {
      if (!Array.isArray(options)) return
      const labels = options
        .filter(label => typeof label === 'string' && label.trim())
        .map(label => label.trim())
        .filter((label, index, list) => label !== '所有' && label !== '全部' && list.indexOf(label) === index)
      this._actSelLabelOptionsLoaded = true
      this.setData({
        cateList: [{ id: 'all', Name: '所有', Label: '' }].concat(labels.map(label => ({
          id: `label-${label}`,
          Name: label,
          Label: label,
        }))),
      })
    },

    /**
     * 获取往期活动优惠数据
     */
    getLastData: function () {
      var that = this
      const { hasShowLastData, hasCurrentData, hasLastData, lastPageIndex, pageSize, timeType } = this.data
      if (!hasShowLastData || hasCurrentData || !hasLastData || this._currentDataPending || this._lastDataPending) return
      const currentRequestId = this._currentDataRequestId
      const requestId = (this._lastDataRequestId || 0) + 1
      this._lastDataRequestId = requestId
      this._lastDataPending = true
      var postData = {
        MallID: that.mallId,
        Type: that.data.type,
        shopID: null,
        pageIndex: lastPageIndex,
        pageSize: pageSize,
        dataType: 1,
        orderField: 5,
        CategoryID: -1,
        SubCategoryID: null,
        ActSelLabel: that.data.cateActiveLabel || null,
        timeType: timeType,
        isNeedSign: null,
        KeyWord: that.data.searchKeyword,
      }
      if (timeType == 6) {
        postData.StartDate = this.data.startDate
        postData.EndDate = this.data.endDate
      }
      that.setData({
        lastLoading: true,
      })

      common.invokeAPI(`${api.ApiRootUrl_Hui_Promotion}GetProIndexList`, postData, {
        successCallback: function (res) {
          if (currentRequestId !== that._currentDataRequestId || requestId !== that._lastDataRequestId) return
          that._lastDataPending = false
          const result = res && res.d && Array.isArray(res.d.PromotionModelList) ? res.d.PromotionModelList : []
          that.setData({
            lastData: that.data.lastData.concat(that.formatResultData(result, 1)),
            lastPageIndex: lastPageIndex + 1,
            hasLastData: result.length >= pageSize,
            hasLoadedLastData: true,
            lastLoading: false,
          }, function () {
            that.applyWaterfall('lastData')
          })
        },
        errorCallback: function () {
          if (currentRequestId !== that._currentDataRequestId || requestId !== that._lastDataRequestId) return
          that._lastDataPending = false
          that.setData({ lastLoading: false, hasLoadedLastData: true })
        },
      })
    },

    /**
     * typeToClassName
     */
    typeToClassName: function (type) {
      var className

      switch (type) {
      case 3:
      case 4:
        className = 'activeList_v2'
        break
      case 5:
        className = 'activeList_v3'
        break
      case 6:
        className = 'activeList_v4'
        break
      default:
        className = ''
        break
      }

      return className
    },

    /**
     * 字符串 hash，用于列表 key
     */
    hashElem: function (s) {
      if (!s) return ''
      var h = 0
      for (var i = 0; i < s.length; i++) {
        h = ((h << 5) - h + s.charCodeAt(i)) | 0
      }
      return `k${Math.abs(h)}`
    },

    /**
     * 按 Figma 设计稿把当前列表拆成左右两列（type 7 瀑布流模板）。
     * 设计稿规律：左列全部 248pt 高；右列第一张 198pt 高，其余 248pt 高。
     * 仅按奇偶分配到两列，保证滚动加载时位置稳定。
     * type 1 走原单列 shoplist 数据流，无需拆列。
     */
    applyWaterfall: function (listKey) {
      var isLastData = listKey === 'lastData'
      var type = this.data.listStyleType
      if (!isLastData && type !== 7) return
      this.setData(this.getWaterfallData(this.data[isLastData ? 'lastData' : 'currentData'], isLastData))
    },

    getWaterfallData: function (list, isLastData) {
      // 设计稿卡片基础尺寸（pt）：左列 172×248、右列首卡 172×198，按 2 倍图取数
      var CARD_W = 344
      var CARD_H_NORMAL = 496
      var CARD_H_FIRST_RIGHT = 396
      var colA = []
      var colB = []
      list.forEach(function (item, idx) {
        // 右列第一张（全局 idx=1）按 198pt 裁切，其余按 248pt 裁切
        var cardH = idx === 1 ? CARD_H_FIRST_RIGHT : CARD_H_NORMAL
        item.imgUrl = common.formatImgUrl(item.Photo, CARD_W, cardH, 1, 80, 'jpg')
        // wxml 用 padding-bottom 注入高度比，避免高度 race
        item._ratio = cardH / CARD_W
        if (idx % 2 === 0) {
          colA.push(item)
        } else {
          colB.push(item)
        }
      })
      return {
        [isLastData ? 'lastColA' : 'currentColA']: colA,
        [isLastData ? 'lastColB' : 'currentColB']: colB,
      }
    },

    /**
     * formatResultData
     */

    formatResultData: function (result, type) {
      var that = this
      result.forEach(function (item) {
        // 调整跳转链接
        if (that.data.type == 1) {
          if (item.Version == 2) {
            item.hrefUrl = `${that.domain + $SiteDomain + that.mallId}/activity/detailV2?id=${item.ID}`
          } else {
            item.hrefUrl = `${that.domain + $SiteDomain + that.mallId}/activity/detail?id=${item.ID}`
          }
        } else {
          item.hrefUrl = `${that.domain + $SiteDomain + that.mallId}/promotion/detail?id=${item.ID}`
        }
        if (item.Avatars && item.Avatars.length > 0) {
          for (var n in item.Avatars) {
            if (common.isNullOrEmpty(item.Avatars[n])) {
              item.Avatars[n] = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
            } else {
              if (item.Avatars[n].indexOf('http') == -1) {
                item.Avatars[n] = common.formatImgUrl(item.Avatars[n], 32, 32, 1, 80)
              }
            }
          }
        }

        //状态
        switch (item.Status) {
        case 1:
          item.tagName = '进行中'
          item.tagClassName = 'flag2'
          break
        case 2:
          item.tagName = '即将开始'
          item.tagClassName = 'flag1'
          break
        case 3:
          item.tagName = '已结束'
          item.tagClassName = 'flag3'
          break
        default:
          break
        }

        //图片大小
        switch (type) {
        case 1:
          item.imgUrl = common.formatImgUrl(item.Photo, 176, 175, 1, 80, 'jpg')
          break
        case 2:
        case 3:
        case 4:
        case 6:
          item.imgUrl = common.formatImgUrl(item.Photo, 750, 340, 1, 80, 'jpg')
          break
        case 5:
          item.imgUrl = common.formatImgUrl(item.Photo, 370, 230, 1, 80, 'jpg')
          break
        default:
          break
        }

        //活动时间
        item.Time = `${common.dateFormat(item.StartTime, 'yyyy.MM.dd')}-${common.dateFormat(item.EndTime, 'yyyy.MM.dd')}`
      })
      return result
    },

    getSelectData (e) {
      let date = e.detail.date ? common.dateFormat(e.detail.date, 'yyyy-MM-dd') : ''
      let dateParts = date.split('-')
      let dateText = date ? `${Number(dateParts[1])}月${Number(dateParts[2])}日` : ''
      let startDate = e.detail.date ? `${date} 00:00:00` : ''
      let endDate = e.detail.date ? `${date} 23:59:59` : ''
      this.setData({
        timeType: e.detail.date ? 6 : 0,
        startDate: startDate,
        endDate: endDate,
        currentData: [],
        currentColA: [],
        currentColB: [],
        lastData: [],
        pageIndex: 1,
        hasCurrentData: true,
        // 选中日期后回显在时间筛选条上
        dateFilterText: dateText || '所有时间',
        selectedDateText: dateText,
      })
      this.getCurrentData()
    },

    /**
     * 活动日历取消/关闭回调
     */
    resetBoxStatus: function () {
      // 保持选中状态，仅关闭弹层即可（activity-calendar 内部已处理）
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      let shareUrl = this.shareUrl
      return {
        title: this.data.pageTitle,
        path: shareUrl,
      }
    },
    onShareTimeline: function () {
      return {
        title: this.data.pageTitle,
      }
    },

    onRefresh: function () {
      this.setData({
        hasCurrentData: true,
        pageIndex: 1,
        currentData: [], //当前正常数据
        lastData: [], //往期数据
        triggred: true,
      })
      this.getInitData()
    },
  })
)

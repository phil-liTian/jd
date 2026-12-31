import master from '../../../utils/app/master'
import common from '../../../utils/common'
import {skinConfigs} from './theme'
import {getActivity} from '../../../extra/apis/xdActivity'
import {storeBehavior} from './store-behavior'
import {levelBehavior} from './level-behavior'
import {getPageUrl} from '../../../extra/extraUtils/extraUtils'
import {getUserAndMallCard2} from '../../../extra/apis/common'
Page(master.build({
  behaviors: [levelBehavior, storeBehavior],
  data: {
    ...getPageUrl([
      {
        pre: 'user',
        next: 'right/raiders',
        name: 'raiders',
      },
      {
        pre: 'custom',
        next: 'xdActivity/list',
        name: 'currentPage',
      },
      {
        pre: 'custom',
        next: 'xdActivity/detail',
        name: 'detail',
      },
    ]),

    // 顶部导航栏高度（statusBarHeight + 44），用于 store-section 高度计算避开导航栏
    navigationBarHeight: (getApp() && getApp().globalData && getApp().globalData.statusBarHeight
      ? getApp().globalData.statusBarHeight + 44
      : 44),

    // 9种皮肤的图片配置
    skinConfigs,

    elementImages: {
      // 搜索图标
      searchIcon: 'https://i1.mallcoo.cn/sp_mall/8961qc22-f9f8-4e3c-8cb3-481c99fdb4d0.png',
    },
    
   
    // 福利数据
    benefits: [
      
    ],
    
    // 规则文本
    rulesText: '',
    
    // 店铺分类
    categories: [
    ],
    // 当前选中的分类ID
    currentCategoryId: '',
    
    // 搜索相关
    searchKeyword: '',
    isSearching: false,
    
    // swiper相关
    currentSwiperIndex: 0, // 当前swiper索引
    activityLevels: [], // 活动等级数据
    currentLevelId: null, // 当前等级ID
    activityName: '', // 活动名称
    errorMessage: '', // 错误信息
    
    // Banner数据
    banners: [], // Banner图片列表
    
    // 业态弹窗

    // 模拟滚动条状态：show 是否可见，thumbHeight 滑块高度（rpx），thumbTop 滑块位置（rpx）
    rulesBar: {
      show: false,
      thumbHeight: 0,
      thumbTop: 0,
    },
    storeBar: {
      show: false,
      thumbHeight: 0,
      thumbTop: 0,
    },
    // 内部：缓存每个 scroll-view 的最新 scrollTop（px），用于延迟计算
    _lastScrollTop: {
      'rules-scroll-view': 0,
      'store-scroll-view': 0,
    },


  },
  // 使用模拟滚动条的 scroll-view key -> data key 映射
  _fakeBarKeyMap: {
    'rules-scroll-view': 'rulesBar',
    'store-scroll-view': 'storeBar',
  },

  /**
   * 计算并更新某个 scroll-view 的模拟滚动条状态
   * scrollTop / scrollHeight / offsetHeight 为 bindscroll event 字段（单位 px）
   */
  updateFakeScrollBar (scrollKey) {
    const dataKey = this._fakeBarKeyMap[scrollKey]
    if (!dataKey) return
    // 用 wrap(view) 的尺寸做"轨道"，用 scroll-view 自身高度做 viewport
    const query = wx.createSelectorQuery().in(this)
    query.select(`#${scrollKey}`).boundingClientRect()
    query.select(`#${scrollKey} > .scroll-content`).boundingClientRect()
    query.exec((rects) => {
      if (!rects || !rects[0] || !rects[1]) return
      const viewportHeight = rects[0].height
      const contentHeight = rects[1].height
      // 内容不足以滚动则隐藏滚动条
      if (contentHeight <= viewportHeight + 1) {
        if (this.data[dataKey].show) {
          this.setData({ [`${dataKey}.show`]: false })
        }
        return
      }
      const scrollTop = this.data._lastScrollTop?.[scrollKey] || 0
      const rpx2px = ((wx.getWindowInfo && wx.getWindowInfo().windowWidth) || wx.getSystemInfoSync().windowWidth || 750) / 750
      const viewportRpx = viewportHeight / rpx2px
      // thumb 高度 = viewport / content * viewport （不超过 viewport，最小 60rpx）
      let thumbHeight = Math.round((viewportHeight / contentHeight) * viewportRpx)
      if (thumbHeight < 60) thumbHeight = 60
      if (thumbHeight > viewportRpx) thumbHeight = viewportRpx
      // 滑块可移动范围（rpx）—— 轨道 = viewport 高度（不包含 wrap padding）
      const trackRange = viewportRpx - thumbHeight
      // 可滚动距离（rpx）
      const scrollableRpx = (contentHeight - viewportHeight) / rpx2px
      const scrollTopRpx = scrollTop / rpx2px
      // thumb 顶端位置 = 已滚距离 / 可滚动距离 * trackRange
      let thumbTop = 0
      if (scrollableRpx > 0 && trackRange > 0) {
        thumbTop = Math.round((scrollTopRpx / scrollableRpx) * trackRange)
        if (thumbTop < 0) thumbTop = 0
        if (thumbTop > trackRange) thumbTop = trackRange
      }
      const prev = this.data[dataKey]
      if (
        prev.show !== true ||
        prev.thumbHeight !== thumbHeight ||
        prev.thumbTop !== thumbTop
      ) {
        this.setData({
          [`${dataKey}.show`]: true,
          [`${dataKey}.thumbHeight`]: thumbHeight,
          [`${dataKey}.thumbTop`]: thumbTop,
        })
      }
    })
  },

  // 滚动事件：缓存最新 scrollTop（px），更新对应 scroll-view 的模拟滚动条
  onRulesScroll (e) {
    const scrollTop = e.detail.scrollTop || 0
    this.setData({ '_lastScrollTop.rules-scroll-view': scrollTop })
    this.updateFakeScrollBar('rules-scroll-view')
  },

  onStoreScroll (e) {
    const scrollTop = e.detail.scrollTop || 0
    this.setData({ '_lastScrollTop.store-scroll-view': scrollTop })
    this.updateFakeScrollBar('store-scroll-view')
  },

  getUserAndMallCard2 () {
    return getUserAndMallCard2().then(res => {
      this.setData({
        userInfo: res.d,
      })
    })
  },
  goAuthPage () {
    let pageUrl = this.pageUrl
    common.goAuthPage(pageUrl)
  },
  // 报名按钮点击：本地记录该活动已参与（按 options.id 隔离），并同步到 storage 以便下次进入恢复


  onLoad () {
    const activityId = this.options && this.options.id
    this.setData({
      isLogin: common.isLogin(),
      activityId,

    })
    // 初始化皮肤配置
    this.getActivity()
  },
  // 页面首次渲染完毕：主动测量两个 scroll-view 高度，初始化模拟滚动条
  onReady () {
    // 等待数据加载完成后再做一次
    this._initFakeScrollBarTimer = setTimeout(() => {
      this.updateFakeScrollBar('rules-scroll-view')
      this.updateFakeScrollBar('store-scroll-view')
    }, 300)
  },
  onUnload () {
    if (this._initFakeScrollBarTimer) {
      clearTimeout(this._initFakeScrollBarTimer)
      this._initFakeScrollBarTimer = null
    }
  },
  // 获取活动信息
  async getActivity () {
    try {
      if(common.isLogin()) {
        await this.getUserAndMallCard2()
      }
      const res = await getActivity({ id: this.options.id }) // 假设活动ID为1
      if (res.d.bizCode === 1) {
        const {CardTitle} = this.data.userInfo || {}
        const activityData = res.d.data
        // 更新页面数据
        this.setData({
          activityData,
          canReceive: !CardTitle || !activityData.CardTypeLimit?.length || activityData.CardTypeLimit.some(m => m.Title === CardTitle),
          // 更新Banner数据
          banners: activityData.Banners || [],
          // 更新活动名称
          activityName: activityData.Name || '',
          // 更新规则文本
          rulesText: activityData.Rule || this.data.rulesText,
          shareData: {
            ShareImage: activityData.ShareImage,
            ShareTitle: activityData.ShareTitle,
          },
          // 更新分类数据
          categories: activityData.Categories ?
            activityData.Categories.map(cat => ({
              name: cat.DisplayName || cat.Name,
              active: false,
              id: cat.Id,
            })) : this.data.categories,
          // 存储活动等级数据，并整合皮肤配置（只包含成就区域图片）。
          activityLevels: (activityData.Levels || []).map(level => ({
            ...level,
            BackgroundImage: level.BackgroundImage ? common.formatImgUrl( level.BackgroundImage) : '',
            skinConfig: skinConfigs[level.SkinIndex] || skinConfigs[1], // 默认使用皮肤1
            activityContent: null, // 初始化活动内容
            medalDetail: null, // 初始化勋章详情
          })),

        })
              
        // 根据NeedMedal字段找到第一个false的项，确定当前swiper位置
        if (activityData.Levels && activityData.Levels.length > 0) {
          this.determineCurrentSwiperIndex(activityData.Levels)
        }
              
        await this.refreshStoreList()
        
        // 数据加载完成后，重新计算模拟滚动条
        this._initFakeScrollBarTimer = setTimeout(() => {
          this.updateFakeScrollBar('rules-scroll-view')
          this.updateFakeScrollBar('store-scroll-view')
        }, 100)
      } else {
        console.error('获取活动数据失败:', res.msg)
        this.setData({
          errorMessage: res.d.msg || '获取活动数据失败',
        })
      }
    } catch (error) {
      console.error('获取活动数据异常:', error)
      this.setData({
        errorMessage: '获取活动数据异常',
      })
    }
  },
  
  
  // 组件分类切换事件处理
  onCategoryChange (e) {
    const {id  } = e.detail
    
    // 更新激活索引和指示器宽度
    this.setData({
      currentCategoryId: id || '',
    })
    
    // 刷新店铺列表
    this.refreshStoreList()
  },
  
 

  onSearchInput (e) {
    const searchKeyword = e.detail.value
    this.setData({
      searchKeyword,
    })
    
    // 搜索关键词变化时刷新列表
    this.refreshStoreList()
  },
  
  onScrollToLower () {
    this.loadMoreStores()
  },

 

  // 点击福利图片，跳转到详情页对应tab
  onBenefitClick (e) {
    const { index } = e.currentTarget.dataset
    this.gotoDetail(null, index)
  },



  gotoDetail (e, index = 0) {
    const {levelId} =  e?.currentTarget?.dataset || {}
    // 跳转到详情页，带上等级索引和tab索引参数
    common.goRoutePage(`${this.data.detailUrl}?id=${this.options.id}&medalId=${levelId || this.data.currentLevelId}&tabIndex=${index}&levelIndex=${this.data.currentSwiperIndex}`)
  },

  // 分享功能
  onShareAppMessage () {
    return {
      title: this.data.shareData.ShareTitle,
      imageUrl: this.data.shareData.ShareImage,
      path: this.getShareUrl(this.pageUrl || `${this.currentPageUrl}?id=${this.options.id}`),

    }
  },
  
  // 分享到朋友圈
  onShareTimeline () {
    return {
      title: this.data.shareData.ShareTitle,
      imageUrl: this.data.shareData.ShareImage,
      path: this.getShareUrl(this.pageUrl || `${this.currentPageUrl}?id=${this.options.id}`),

    }
  },

}))
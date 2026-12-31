// views/home/Shop/FavouriteList.js
import common from '../../../utils/common.js'
import api from '../../../utils/config/api.js'

const master = require('../../../utils/app/master.js')

Page(master.build({
  data: {
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    scrollHeight: (getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44),
    // 底部导航栏高度 188rpx ≈ 94px，tab 栏高度 92rpx ≈ 46px
    bottomBarHeight: 150,
    tabHeight: 0,
    // Tab 状态（默认品牌；可通过 onLoad options.t=activity 直接进入活动 tab）
    activeTab: 'brand',
    // 来源类型：'brand' | 'activity'，由路径参数 options.t 决定
    sourceType: 'brand',
    // 品牌列表
    list: [],
    loading: false,
    pageIndex: 1,
    pageSize: 20,
    // 活动列表
    activityList: [],
    activityLoading: false,
    activityPageIndex: 1,
    activityPageSize: 10,
    activityOver: false,
    // 回到顶部
    showBackTop: false,
  },

  /** 生命周期：接收路径参数，决定默认 tab 与是否提前预加载活动数据 */
  onLoad (options = {}) {
    const t = options.t
    // 仅识别 activity，其它（含 brand/缺省）一律视为品牌
    const sourceType = t === 'activity' ? 'activity' : 'brand'
    this.setData({ sourceType, activeTab: sourceType })
  },

  /** 滚动监听 - 控制回到顶部按钮显隐 */
  onPageScroll (e) {
    const scrollTop = e.detail
    const show = scrollTop > 100
    if (show !== this.data.showBackTop) {
      this.setData({ showBackTop: show })
    }
  },

  /** 回到顶部 */
  scrollToTop () {
    const { activeTab } = this.data
    if (activeTab === 'brand') {
      this.pullDownComponent && this.pullDownComponent.pullDownScrollTop()
    } else {
      this.pullDownActivityComponent && this.pullDownActivityComponent.pullDownScrollTop()
    }
    this.setData({ showBackTop: false })
  },

  /** Tab 切换 */
  onTabSwitch (e) {
    const { tab } = e.currentTarget.dataset
    if (tab === this.data.activeTab) return
    // 仅切换当前展示的 tab，不修改 sourceType（sourceType 只表示进入页面的来源）
    // 注意：mc-pull-refresh 是 wx:if 条件渲染，切换后需等视图更新（setData 回调）
    // 再 selectComponent，否则拿不到对应 tab 下的 pulldown 组件实例
    this.setData({ activeTab: tab }, () => {
      if (tab === 'activity') {
        // 切换到活动 tab 时，如果还没加载过数据则拉取
        if (this.data.activityList.length === 0) {
          this.initActivityPullDown()
          this.getActivityList()
        }
      } else if (tab === 'brand') {
        // 切换到品牌 tab 时，如果还没加载过数据则拉取
        this.pullDownComponent = this.selectComponent('#pulldown')
        if (this.data.list.length === 0) {
          this.getList()
        }
      }
    })
  },

  /** ======= 品牌列表逻辑 ======= */
  getList () {
    this.pullDownComponent && this.pullDownComponent.loadingStatus(1)
    const { pageIndex, pageSize } = this.data
    const postData = {
      mallid: getApp().globalData.mallId,
      pageIndex,
      pageSize,
    }
    common.invokeAPI(`${api.ApiRootUrl_Home}shop/GetFavouriteList`, postData, {
      successCallback: (res) => {
        const hasMap = res.d.HasMap
        const result = res.d.ShopList
        if (result && result.length > 0) {
          const list = this.data.list
          for (let i = 0; i < result.length; i++) {
            const item = result[i]
            item.imgUrl = common.formatImgUrl(item.Logo, 400, 400, 1, 100, '_raw')
            item.SubCommercialTypeName = common.isNullOrEmpty(item.SubCommercialTypeName) ? '' : item.SubCommercialTypeName
            item.AddressExt = common.isNullOrEmpty(item.AddressExt) ? '' : item.AddressExt
            if (hasMap && item.ShopMode !== 2) {
              item.showMap = true
              const floorID = item.FloorID === null ? 0 : item.FloorID
              item.mapURL = `${this.domain}a/map/${getApp().globalData.mallId}/shop/p0#p=p1&mode=shop&fid=${floorID}&searchType=3&searchVal=${item.ID}`
            }
            item.dataHref = `${this.domain}a/home/${getApp().globalData.mallId}/shop/detail?id=${item.ID}`
            list.push(item)
          }
          this.setData({
            list,
            pageIndex: pageIndex + 1,
          })
          this.pullDownComponent && this.pullDownComponent.loadingStatus(2, result.length === this.data.pageSize)
        } else {
          if (this.data.pageIndex === 1) {
            this.setData({ list: [] })
          }
          this.pullDownComponent && this.pullDownComponent.loadingStatus(0, this.data.pageIndex === 1)
        }
      },
      errorCallback: () => {
        this.pullDownComponent && this.pullDownComponent.loadingStatus(-1)
      },
    })
  },

  handleRefresh () {
    this.setData({ list: [], pageIndex: 1 })
    this.getList()
  },

  handleLoadMore () {
    this.getList()
  },

  /** ======= 活动列表逻辑 ======= */
  getActivityList () {
    if (this.data.activityOver) return
    this.setData({ activityLoading: true })
    this.pullDownActivityComponent && this.pullDownActivityComponent.loadingStatus(1)
    const { activityPageIndex, activityPageSize } = this.data
    const postData = {
      MallID: getApp().globalData.mallId,
      pageIndex: activityPageIndex,
      pageSize: activityPageSize,
    }
    common.invokeAPI(`${api.ApiRootUrl_Hui_Activity}GetFavoriteList`, postData, {
      successCallback: (res) => {
        const result = res.d
        const proList = result || []
        const activityList = this.data.activityList
        if (proList.length > 0) {
          for (let i = 0; i < proList.length; i++) {
            const item = proList[i]
            // 跳转链接
            item.href = item.Version === 2
              ? `${this.domain}a/hui/${getApp().globalData.mallId}/activity/detailV2?id=${item.ID}`
              : `${this.domain}a/hui/${getApp().globalData.mallId}/activity/detail?id=${item.ID}`
            // 图片
            item.Photo = common.formatImgUrl(item.HeadImage, 686, 300, 1, 100, '_raw')
            // 时间
            // item.captiontime = `${common.dateFormat(item.StartTime, 'yyyy.MM.dd')}-${common.dateFormat(item.EndTime, 'yyyy.MM.dd')}`
            // 状态
            if (item.Status === 1) {
              item.statusText = '招募中'
            } else if (item.Status === 2) {
              item.statusText = '即将开始'
            } else if (item.Status === 3) {
              item.statusText = '已结束'
            }
            // 标签（从 Tags 字段生成，交替颜色）
            const tagColors = ['pink', 'green', 'orange']
            item.tags = (item.Tags || []).map((tag, idx) => ({
              text: typeof tag === 'string' ? tag : tag.Name || '',
              type: tagColors[idx % tagColors.length],
            }))
            // 商场名称
            item.MallName = item.MallName || ''
            activityList.push(item)
          }
          this.setData({
            activityList,
            activityPageIndex: activityPageIndex + 1,
            activityLoading: false,
          })
          const hasMore = proList.length === this.data.activityPageSize
          this.pullDownActivityComponent && this.pullDownActivityComponent.loadingStatus(2, hasMore)
        } else {
          this.setData({
            activityLoading: false,
            activityOver: true,
          })
          this.pullDownActivityComponent && this.pullDownActivityComponent.loadingStatus(0, this.data.activityPageIndex === 1)
        }
      },
      errorCallback: () => {
        this.setData({ activityLoading: false })
        this.pullDownActivityComponent && this.pullDownActivityComponent.loadingStatus(-1)
      },
    })
  },

  initActivityPullDown () {
    this.pullDownActivityComponent = this.selectComponent('#pulldownActivity')
  },

  handleActivityRefresh () {
    this.setData({
      activityList: [],
      activityPageIndex: 1,
      activityOver: false,
    })
    this.getActivityList()
  },

  handleActivityLoadMore () {
    if (!this.data.activityLoading) {
      this.getActivityList()
    }
  },

  /** ======= 生命周期 ======= */
  onShow () {
    // 仅首次显示时按来源初始化，避免每次 onShow 都清空重载、覆盖用户已切换的 tab
    if (this._inited) return
    this._inited = true
    const { sourceType } = this.data
    if (sourceType === 'activity') {
      this.setData({
        activityList: [],
        activityPageIndex: 1,
        activityOver: false,
        activeTab: 'activity',
      })
      this.initActivityPullDown()
      this.getActivityList()
    } else {
      this.setData({
        list: [],
        pageIndex: 1,
        activeTab: 'brand',
      })
      this.pullDownComponent = this.selectComponent('#pulldown')
      this.getList()
    }
  },
}))
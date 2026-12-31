const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

const STATUS_META = {
  1: { text: '待支付', className: 'pending-pay' },
  2: { text: '待审核', className: 'pending-audit' },
  3: { text: '报名成功', className: 'success' },
  4: { text: '已取消', className: 'closed' },
  5: { text: '已退款', className: 'closed' },
}

Page(master.build({
  data: {
    navigationBarHeight: getApp().globalData.statusBarHeight + 44,
    modeTabs: [
      { name: '即将开始', value: 'upcoming' },
      { name: '活动记录', value: 'record' },
    ],
    activeMode: 'upcoming',
    upcomingFilterList: [
      { name: '全部', value: 'all', searchType: 0 },
      { name: '待支付', value: 'pending-pay', searchType: 1 },
      { name: '待审核', value: 'pending-audit', searchType: 2 },
      { name: '报名成功', value: 'success', searchType: 3 },
    ],
    recordFilterList: [
      { name: '全部', value: 'all', searchType: 0 },
      { name: '报名成功', value: 'success', searchType: 3 },
      { name: '已取消', value: 'canceled', searchType: 4 },
      { name: '已退款', value: 'refunded', searchType: 5 },
    ],
    sortList: [
      { name: '默认排序', value: 'default', orderField: 1 },
      { name: '活动时间升序', value: 'asc', orderField: 2 },
      { name: '活动时间降序', value: 'desc', orderField: 3 },
    ],
    filterVisible: false,
    appliedFilter: 'all',
    draftFilter: 'all',
    appliedSort: 'default',
    draftSort: 'default',
    searchType: 0,
    pageIndex: 1,
    pageSize: 10,
    over: false,
    loading: false,
    list: [],
    displayList: [],
    hasLoadingText: false,
    hasNoDataText: false,
    loadText: '',
    currentTime: '',
    setTimeInterval: null,
    timer: 0,
    timeDiff: 0,
    jifen: '',
  },

  onLoad () {
    this.setData({ jifen: getApp().globalData.jifen })
    this.getSignList()
  },

  getSignList () {
    if (this.data.over || this.data.loading) return

    this.setData({
      loading: true,
      loadText: '正在加载中...',
      hasLoadingText: true,
    })
    wx.showLoading({ mask: true, title: '加载中...' })

    const sortItem = this.data.sortList.find(item => item.value === this.data.appliedSort)
    const postData = {
      MallID: getApp().globalData.mallId,
      DataType: this.data.activeMode === 'upcoming' ? 1 : 2,
      SearchType: this.data.searchType,
      OrderField: sortItem ? sortItem.orderField : 1,
      PageIndex: this.data.pageIndex,
      PageSize: this.data.pageSize,
    }

    common.invokeAPI(`${api.ApiRootUrl_Hui_Activity}GetXGZDSignList`, postData, {
      successCallback: res => {
        const result = res && res.d && res.d.SignList ? res.d.SignList : []
        const over = result.length < this.data.pageSize
        let currentTime = this.data.currentTime
        let timeDiff = this.data.timeDiff

        if (result.length && !currentTime) {
          currentTime = result[0].CurrentTime
          timeDiff = Date.now() - +new Date(currentTime)
        }

        const normalizedList = result.map(item => this.normalizeItem(item))
        const list = this.data.list.concat(normalizedList)

        clearInterval(this.data.setTimeInterval)
        this.setData({
          list,
          pageIndex: this.data.pageIndex + 1,
          currentTime,
          timeDiff,
          timer: 0,
          over,
          loading: false,
          loadText: over ? '以上为全部' : '',
          hasLoadingText: over && list.length > 0,
        })
        this.refreshDisplayList()
        if (list.length) this.timeInterval()
        wx.hideLoading()

      },
      errorCallback: res => {
        this.setData({ loading: false, hasLoadingText: false })
        wx.hideLoading()
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e || res.errMsg || '加载失败',
        })
      },
    })
  },

  normalizeItem (item) {
    const statusMeta = STATUS_META[item.RecordStatus] || {
      text: '活动记录',
      className: 'closed',
    }
    const activityDate = item.ActivitySessionStartTime
    const href = item.Version === 2
      ? `${this.domain}a/hui/${getApp().globalData.mallId}/activity/SignUpDetail?id=${item.PromotionID}&oid=${item.OrderID}&sessionid=${item.SessionID}`
      : `${this.domain}a/hui/${getApp().globalData.mallId}/activity/Detail?id=${item.PromotionID}`

    return Object.assign({}, item, {
      Photo: common.formatImgUrl(item.Photo, 100, 100, 1, 80, 'jpg'),
      activityDateText: activityDate
        ? common.dateFormat(activityDate, 'yyyy年M月d日')
        : '',
      activityDateTimestamp: activityDate ? +new Date(activityDate) : 0,
      isConsumed: Boolean(
        item.IsConsumed ||
        item.IsVerify ||
        item.IsUsed ||
        item.ConsumeStatus === 1
      ),
      statusText: statusMeta.text,
      statusClass: statusMeta.className,
      href,
    })
  },

  refreshDisplayList () {
    const displayList = this.data.list
    this.setData({
      displayList,
      hasNoDataText: !this.data.loading && this.data.over && displayList.length === 0,
      hasLoadingText: this.data.over && displayList.length > 0,
    })
  },

  timeInterval () {
    clearInterval(this.data.setTimeInterval)
    const setTimeInterval = setInterval(() => this.countDown(), 1000)
    this.setData({ setTimeInterval })
  },

  countDown () {
    const list = this.data.list.slice()
    if (!list.length) return

    const timer = this.data.timer
    const currentTime = this.data.currentTime
    list.forEach(item => {
      if (common.isNullOrEmpty(item.ExpireTime)) return

      const expireTime = new Date(item.ExpireTime)
      const nowTime = new Date(currentTime)
      const difference = expireTime.getTime() - nowTime.getTime() - timer
      const minutes = Math.max(0, Math.floor((difference % (24 * 3600 * 1000)) / (60 * 1000)))
      const seconds = Math.max(0, Math.floor((difference % (60 * 1000)) / 1000))

      item.times = `${minutes}分${seconds}秒`
      if (minutes === 0 && seconds === 0 && item.RecordStatus === 1) {
        item.RecordStatus = 4
        item.statusText = STATUS_META[4].text
        item.statusClass = STATUS_META[4].className
      }
    })

    this.setData({ list, timer: timer + 1000 })
    this.refreshDisplayList()
  },

  onModeTap (e) {
    const activeMode = e.currentTarget.dataset.mode
    if (activeMode === this.data.activeMode) return

    this.setData({
      activeMode,
      searchType: 0,
      filterVisible: false,
      appliedFilter: 'all',
      draftFilter: 'all',
      appliedSort: 'default',
      draftSort: 'default',
      pageIndex: 1,
      over: false,
      list: [],
      displayList: [],
      hasLoadingText: false,
      hasNoDataText: false,
      currentTime: '',
      timer: 0,
    })
    clearInterval(this.data.setTimeInterval)
    this.getSignList()
  },

  toggleFilter () {
    const filterVisible = !this.data.filterVisible
    this.setData({
      filterVisible,
      draftFilter: filterVisible ? this.data.appliedFilter : this.data.draftFilter,
      draftSort: filterVisible ? this.data.appliedSort : this.data.draftSort,
    })
  },

  closeFilter () {
    this.setData({ filterVisible: false })
  },

  onFilterChipTap (e) {
    this.setData({ draftFilter: e.currentTarget.dataset.value })
  },

  onSortChipTap (e) {
    this.setData({ draftSort: e.currentTarget.dataset.value })
  },

  resetFilter () {
    this.setData({
      draftFilter: 'all',
      draftSort: 'default',
    })
  },

  confirmFilter () {
    const filterList = this.data.activeMode === 'upcoming'
      ? this.data.upcomingFilterList
      : this.data.recordFilterList
    const selectedFilter = filterList.find(item => item.value === this.data.draftFilter)
    const searchType = selectedFilter ? selectedFilter.searchType : 0

    this.setData({
      searchType,
      filterVisible: false,
      appliedFilter: this.data.draftFilter,
      appliedSort: this.data.draftSort,
      pageIndex: 1,
      over: false,
      list: [],
      displayList: [],
      hasLoadingText: false,
      hasNoDataText: false,
      currentTime: '',
      timer: 0,
    })
    clearInterval(this.data.setTimeInterval)
    this.getSignList()
  },

  onShow () {
    if (!this.data.list.length || !this.data.currentTime) return

    const dateNow = Date.now() - this.data.timeDiff
    const now = new Date(dateNow)
    const currentTime = `${now.toLocaleDateString()} ${now.getHours()}:${now.getMinutes()}:${now.getSeconds()}`
    this.setData({ currentTime })
    this.timeInterval()
  },

  onHide () {
    this.setData({ timer: 0 })
    clearInterval(this.data.setTimeInterval)
  },

  onUnload () {
    this.setData({ timer: 0 })
    clearInterval(this.data.setTimeInterval)
  },

  onPullDownRefresh () {
    wx.stopPullDownRefresh()
    if (this.data.loading) return

    clearInterval(this.data.setTimeInterval)
    this.setData({
      pageIndex: 1,
      over: false,
      list: [],
      displayList: [],
      hasLoadingText: false,
      hasNoDataText: false,
      currentTime: '',
      timer: 0,
    })
    this.getSignList()
  },

  onReachBottom () {
    this.getSignList()
  },
}))

// views/promotion/index/index.js
const common = require('../../../utils/common.js')
const { getPromotionConfig } = require('../../../extra/apis/commonConfig')

const $SiteDomain = 'a/hui/'
const $SiteDomain_Res = 'https://res.mallcoo.net/'
const app = getApp()
const master = require('../../../utils/app/master.js')
const api = require('../../../utils/config/api.js')

Page(
  master.build({
    data: {
      scrollHeight: '',
      pageTitle: '',
      type: 0,
      bannerUrl: '',
      cateList: [],
      currentTabIdx: 0,
      currentCateId: 0,
      hasCurrentData: true,
      hasShowLastData: true,
      loading: true,
      loadText: '',
      pageSize: 10,
      pageIndex: 1,
      hasLoadingText: true,
      listStyleType: '',
      currentData: [],
      lastData: [],
      timeType: 0,
      myActivity: '',
      calendarBgImg: 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/actipic.png',
      couponRecordsURL: '',
      triggred: false,
      mark: '',
      locateid: 0,
    },

    onLoad: function (options) {},

    onShow: function () {
      if (this.options.t) {
        this.setData({
          type: this.options.t,
          mark: this.options.t == 1 ? 'wsk_home/activity/index|activity' : 'wsk_home/promotion/index|promotion',
        })
      }
      const statusBarHeight = getApp().globalData.statusBarHeight || 0
      const tabBarH = 50
      this.setData({
        scrollHeight: getApp().globalData.windowHeight - statusBarHeight - 44,
        myActivity: `${this.domain + $SiteDomain + this.mallId}/activity/SignUpRecord`,
        couponRecordsURL: `${this.domain}a/hui/${this.mallId}/promotion/prizelist`,
      })
      this.getInitData()
    },

    loadMore: function () {
      if (!this.data.hasCurrentData) return
      this.setData({ pageIndex: this.data.pageIndex + 1 })
      this.renderList()
    },

    openCalendar () {
      if (!common.isLogin()) {
        common.goAuthPage(this.pageUrl)
        return
      }
      this.selectComponent('#canlender').showCalendar()
    },

    onReady: function () {},

    onTabChange: function (e) {
      const { index, cateId } = e.detail
      this.setData({
        currentTabIdx: index,
        currentCateId: cateId,
        pageIndex: 1,
        currentData: [],
        hasLoadingText: true,
        loadText: '正在加载中',
      })
      this.renderList()
    },

    getInitData: function () {
      const that = this

      // 先从配置中心读取 pageTitle
      getPromotionConfig()
        .then(cfg => {
          const configTitle = cfg.pagetitle || ''
          that.setData({ _configPageTitle: configTitle })
        })
        .catch(err => {
          console.warn('[promotion] 配置读取失败', err)
        })
        .finally(() => {
          const locateid = that.data.type == 1 ? 4 : 3
          let pageTitle = '活动列表'
          if (that.options.t === '2') {
            pageTitle = that.data._configPageTitle || '优惠列表'
          }
          that.setData({ pageTitle, locateid })

          // 获取全量数据(200条),用于分类组合和列表渲染
          const listParams = {
            MallID: that.mallId,
            Type: that.data.type,
            dataType: 0,
            orderField: 1,
            pageIndex: 1,
            pageSize: 200,
          }
          common.invokeAPI(`${api.ApiRootUrl_Hui_Promotion}GetProIndexList`, listParams, {
            successCallback: function (listRes) {
              const modelList = (listRes.d && listRes.d.PromotionModelList) || []
              const listStyleType = (listRes.d && listRes.d.PromotionDisplayStyle) || ''

              // 缓存全量数据,后续分类切换/分页不再请求接口
              that._allData = that.formatResultData(modelList, listStyleType)

              // 从全量数据组合分类列表
              const cateMap = {}
              modelList.forEach(item => {
                if (item.CategoryID && !cateMap[item.CategoryID]) {
                  cateMap[item.CategoryID] = { ID: item.CategoryID, Name: item.CategoryName }
                }
              })
              const cateList = [
                { Name: '全部', ID: '' },
                ...Object.values(cateMap),
              ]

              that.setData({ cateList, listStyleType })
              that.renderList()
            },
            errorCallback: function () {
              that.renderList()
            },
          })
        })
    },

    renderList: function () {
      const { currentCateId, pageIndex, pageSize, timeType } = this.data
      const allData = this._allData || []

      // 按分类过滤
      let filtered = allData
      if (currentCateId > 0) {
        filtered = allData.filter(item => item.CategoryID === currentCateId)
      }

      // 按日期过滤(日历选择)
      if (timeType == 6 && this.data.startDate && this.data.endDate) {
        const startTs = new Date(this.data.startDate.replace(/-/g, '/')).getTime()
        const endTs = new Date(this.data.endDate.replace(/-/g, '/')).getTime()
        filtered = filtered.filter(item => {
          const itemStart = new Date(item.StartTime).getTime()
          const itemEnd = new Date(item.EndTime).getTime()
          return itemStart <= endTs && itemEnd >= startTs
        })
      }

      // 客户端分页
      const showList = filtered.slice(0, pageIndex * pageSize)
      const hasMore = filtered.length > showList.length

      this.setData({
        currentData: showList,
        hasCurrentData: hasMore,
        loading: hasMore,
        hasLoadingText: filtered.length > 0,
        loadText: hasMore ? '下滑查看更多' : '以上为全部',
        triggred: false,
      })
    },

    formatResultData: function (result, type) {
      const that = this
      result.forEach(function (item) {
        if (that.data.type == 1) {
          item.hrefUrl = that.domain + $SiteDomain + that.mallId + (item.Version == 2 ? '/activity/detailV2?id=' : '/activity/detail?id=') + item.ID
        } else {
          item.hrefUrl = `${that.domain + $SiteDomain + that.mallId}/promotion/detail?id=${item.ID}`
        }
        if (item.Avatars && item.Avatars.length > 0) {
          item.Avatars = item.Avatars.map(a =>
            common.isNullOrEmpty(a) ? 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
              : a.indexOf('http') === -1 ? common.formatImgUrl(a, 32, 32, 1, 80) : a
          )
        }
        switch (item.Status) {
        case 1: item.tagName = '进行中';    item.tagClassName = 'flag2'; break
        case 2: item.tagName = '即将开始'; item.tagClassName = 'flag1'; break
        case 3: item.tagName = '已结束';   item.tagClassName = 'flag3'; break
        }
        item.imgUrl = common.formatImgUrl(item.PhotoSmall || item.Photo, 217, 217, 1, 80, 'jpg')
        item.Time = `${common.dateFormat(item.StartTime, 'yyyy.MM.dd')}-${common.dateFormat(item.EndTime, 'yyyy.MM.dd')}`
      })
      return result
    },

    getSelectData (e) {
      const date = e.detail.date ? common.dateFormat(e.detail.date, 'yyyy-MM-dd') : ''
      this.setData({
        timeType: e.detail.date ? 6 : 0,
        startDate: date ? `${date} 00:00:00` : '',
        endDate: date ? `${date} 23:59:59` : '',
        currentData: [],
        pageIndex: 1,
        hasCurrentData: true,
      })
      this.renderList()
    },

    onShareAppMessage: function () {
      return { title: this.data.pageTitle, path: this.shareUrl }
    },

    onShareTimeline: function () {
      return { title: this.data.pageTitle }
    },

    onRefresh: function () {
      this.setData({
        hasCurrentData: true,
        pageIndex: 1,
        currentData: [],
        triggred: true,
      })
      this.getInitData()
    },
  })
)

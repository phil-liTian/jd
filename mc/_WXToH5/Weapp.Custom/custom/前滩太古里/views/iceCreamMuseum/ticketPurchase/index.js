import { getMallExtentionConfig } from '../../../extra/apis/common'
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
import { getActiveList } from '../../../extra/apis/active'
import { getIceCreamMuseumConfig } from '../../../extra/apis/iceCreamMuseum/index'
import utils from '../../../utils/util/dateUtil'
import {ApiRootUrl_Hui_Promotion as ApiRootUrlHuiPromotion} from '../../../utils/config/api'
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      config: {},
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      windowHeight: '',
      bannerUrl: '', // 顶部图片URL
      loading: false, // 加载状态
      activData: [], // 分类按钮数据
      filterData: [], // 体验筛选数据
      navBarData: [], // 体验大分类数据
      hiddenCateBox: true, // 是否隐藏体验分类弹窗框
      hiddenFilterBox: true, // 是否隐藏筛选弹窗框
      hiddenSortBox: true, // 是否隐藏排序弹窗框
      hiddenMask: true, // 是否隐藏遮罩层
      pageIndex: 1, // 正常页数
      pageSize: 100, // 数量
      loadText: '', // 加载提醒文案
      hasLoadingText: true, // 显示加载提示文案
      hasNoDataText: false, // 显示无数据文案
      isOver: false, // 是否结束加载数据（正常）
      isOldOver: false, // 是否结束加载数据（往期回顾）
      isLookBackShow: true, // 是否需要展示往期优惠列表（true：展示）
      sortData: [], // 默认排序数据
      firstCateData: [], // 体验左侧数据
      secondCateData: [], // 体验右侧数据
      firstFilterData: [], // 筛选左侧数据
      secondFilterData: [], // 筛选右侧数据
      isopenDatePick: false,
      localData: {
        // 一级分类ID
        oneID: -1,
        // 二级分类ID
        twoID: -1,
        // 体验时间：0：全部时间 1：今天 2：明天 3：后台 4：本周六 5：本周日
        timeType: 0,
        // 是否需要报名 null：不限制 true:需要 false：不需要
        isNeedSign: null,
        // 排序 1:默认排序; 2：开始时间升序; 3：开始时间降序; 4：结束时间升序; 5：结束时间降序;
        orderField: 1,
      },
      timeType: 0,
      myActivity: '', // 我的体验
      calendarBgImg: 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/actipic.png', // 体验日历背景图,
      activityListData: [], // 进行中的体验数据 权重超过100
      startDate: '',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    getTip () {
      getMallExtentionConfig({
        ConfigKey: 'QTTGL_IceCream_ChangeSessionTip',
      }).then(res => {
        if (!res.d) {
          return
        }
        this.setData({
          tipsJson: JSON.parse(res.d.ConfigValue || '{}'),
        })
      })
    },
    onLoad: async function () {
      await this.getIceCreamMuseumConfig()
      this.getTip()
      const { domain, mallId } = getApp().globalData
      const { cateID, subCateID } = this.options
      let localData = this.data.localData
      localData.oneID = cateID
      localData.twoID = subCateID
      var that = this
      // 顶部筛选导航
      let myActivity = `${domain}a/custom/${mallId}/qttgl/ice-cream-museum/sign-up-record`
      let homeUrl = `${domain}a/custom/${mallId}/qttgl/ice-cream-museum/index`
      this.setData({
        localData: localData,
        startDate: utils.formatTime(new Date()),
        myActivity: myActivity,
        homeUrl,
      })
      this.getBannerImg()
      this.getActivList()
      this.selectComponent('#canlender').showCalendar(cateID, subCateID)
      // 获取页面高度用于scroll分页加载
      wx.getSystemInfo({
        success: function (res) {
          that.setData({
            windowHeight: res.windowHeight - that.data.navigationBarHeight,
          })
        },
      })
    },

    async getIceCreamMuseumConfig () {
      return await getIceCreamMuseumConfig().then(res => {
        if (!res.d) {
          return
        }
        const data = res.d
        const { mallId } = getApp().globalData
        this.options.cateID = data.ActivityCategoryID
        this.setData({
          config: {
            ...data,
            bannerLink: data.BannerLink?.replace('{mallId}', mallId),
            bannerUrl: common.formatImgUrl(data.BannerPicture, null, null, 1, 100, '_raw'),
          },
        })
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},
    goMyAct () {
      const { domain, mallId } = getApp().globalData
      const url = `${domain}a/custom/${mallId}/qttgl/ice-cream-museum/sign-up-record`
      common.goRoutePage(url)
    },
    // 获取头图
    getBannerImg () {
      const postData = {
        MallID: getApp().globalData.mallId,
        Type: '1',
      }
      common.invokeAPI(`${ApiRootUrlHuiPromotion}GetListIndex`, postData, {
        successCallback: res => {
          if (res.d) {
            const bannerUrl = common.formatImgUrl(res.d.Photo, 750, 340)
            this.setData({
              bannerUrl,
            })
          }
        },
      })
    },
    /**
     * 获取体验列表数据
     */
    getActivList () {
      let postData = {}
      postData.MallID = getApp().globalData.mallId
      postData.Type = 1
      postData.shopID = null
      postData.CategoryID = this.data.localData.oneID
      postData.SubCategoryID = this.data.localData.twoID == 0 ? null : this.data.localData.twoID
      postData.pageIndex = this.data.pageIndex
      postData.pageSize = this.data.pageSize
      postData.orderField = this.data.localData.orderField
      postData.timeType = this.data.localData.timeType
      postData.isNeedSign = this.data.localData.isNeedSign
      postData.dataType = 0
      let timeType = this.data.localData.timeType
      if (Number(timeType) === 6 || !timeType) {
        postData.StartDate = common.dateFormat(this.data.startDate || new Date(), 'yyyy-MM-dd 00:00:00')
        postData.EndDate = common.dateFormat(this.data.endDate || new Date(), 'yyyy-MM-dd 23:59:59')
      }
      const { domain, mallId } = getApp().globalData

      getActiveList(postData).then(res => {
        if (res.d) {
          this.setData({
            activityListData:
              res?.d?.PromotionModelList?.filter(n => n.IsHasSurplusSession).map(n => ({
                ...n,
                Name2: n.Name?.split('（')?.[0],
                cloudsContent: n.Name?.split('（')?.[1]
                  ?.split('）')?.[0]
                  ?.trim(),
                href: `${domain}a/custom/${mallId}/qttgl/ice-cream-museum/detail?id=${n.ID}&RemainingCount=${
                  n.RemainingCount
                }&date=${this.data.startDate.replace(/\s\d+:\d+:\d+/, '')}`,
                captiontime: `${common.dateFormat(n.StartTime, 'yyyy.MM.dd')}-${common.dateFormat(n.EndTime, 'yyyy.MM.dd')}`,
                Photo: common.formatImgUrl(n.Photo, 160, 200, 1, 100, '_raw'),
                flag: `flag${n.Status === 3 ? '3' : 3 - n.Status}`,
                Avatars:
                  n?.Avatars?.map(m => {
                    if (common.isNullOrEmpty(m)) {
                      return 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
                    }
                    return common.formatImgUrl(m, 32, 32, 1, 80)
                  }) || [],
              })) || [],
          })
        }
      })
    },

    openCalendar () {
      if (!common.isLogin()) {
        common.goAuthPage(this.pageUrl)
        return
      }
      this.setData({
        hiddenFilterBox: true,
        hiddenMask: true,
      })
      let categoryID = this.data.localData.oneID
      let subCategoryID = this.data.localData.twoID == 0 ? null : this.data.localData.twoID
      this.selectComponent('#canlender').showCalendar(categoryID, subCategoryID)
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    loadMore: function () {
      let loading = this.data.loading
      if (!loading) {
        this.getActivList(false)
      }
    },

    getSelectData (e) {
      console.log('e', e)
      let date = common.dateFormat(e.detail.date, 'yyyy-MM-dd')
      let selected = e.detail.selected
      if (!selected) {
        // 没有选中
        let startDate = `${date} 00:00:00`
        let endDate = `${date} 23:59:59`
        let localData = this.data.localData
        localData.timeType = 6
        this.setData({
          localData: localData,
          startDate: startDate,
          endDate: endDate,
          pageIndex: 1,
          scrollTop: 0,
          isOver: false,
          isOldOver: false,
        })
        this.getActivList()
      } else {
        let localData = this.data.localData
        localData.timeType = 0
        this.setData({
          localData: localData,
          pageIndex: 1,
        })
        this.getActivList()
      }
    },
    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      let shareUrl = this.shareUrl
      return {
        title: '体验',
        path: shareUrl,
      }
    },
    onShareTimeline: function () {
      return {
        title: '体验',
      }
    },
  })
)

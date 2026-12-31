import master from '../../../utils/app/master'
import common from '../../../utils/common'
import siteCommon from '../../../utils/config/site'
import { getActivityList, getBanner,getCategory } from '../../../extra/apis/qmCoupon'
import {getPageUrl} from '../../../extra/extraUtils/extraUtils'
Page(master.build({
  data: {
    banners: [], // 轮播图数据
    activityList: [], // 活动列表
    pageIndex: 1,
    pageSize: 10,
    hasMore: true,
    loading: false,
    jifen: getApp().globalData.jifen,
    ...getPageUrl([
      {
        pre: 'custom', next: 'qmVoucher/detail?id=', name:'detail',
      },
    ]),
  },

  onLoad () {
    this.loadBanners()
    this.getCategory()
    this.loadActivityList()
  },
  getCategory () {
    getCategory({
      id: this.options.CategoryId,
    }).then(res => {
      if(res.d.bizCode === 1) {
        this.setData({
          categoryName: res.d.data.Name,
        })
      }else {
        this.setData({
          showSuccess: true,
          type: 'error',
          errorMsg: res.d.msg,
        })
      }
    })
  },
  // 加载轮播图数据
  async loadBanners () {
    try {
      const res = await getBanner({
        pageIndex: 1,
        pageSize: 10,
        CategoryId: this.options.CategoryId,
        MiniOpenId: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName),
      })
      if (res.d.bizCode === 1 && res.d.data) {
        this.setData({
          banners: res.d.data,
        })
      }
    } catch (error) {
      console.error('获取轮播图失败:', error)
    }
  },

  // 加载活动列表
  async loadActivityList (refresh = false) {
    if (this.data.loading || (!refresh && !this.data.hasMore)) return

    try {
      this.setData({ loading: true })
      const res = await getActivityList({
        pageIndex: refresh ? 1 : this.data.pageIndex,
        pageSize: this.data.pageSize,
        CategoryId: this.options.CategoryId,
      })
      if (res.d.bizCode === 1 && res.d.data) {
        const newList = res.d.data?.map(n => ({
          ...n,
          CardTypeNames: n.CardTypeNames,
        }))
        this.setData({
          activityList: refresh ? newList : [...this.data.activityList, ...newList],
          pageIndex: refresh ? 2 : this.data.pageIndex + 1,
          hasMore: newList.length === this.data.pageSize,
        })
      }
    } catch (error) {
      console.error('获取活动列表失败:', error)
    } finally {
      this.setData({ loading: false })
    }
  },

  // 下拉刷新
  async onPullDownRefresh () {
    await this.loadActivityList(true)
    wx.stopPullDownRefresh()
  },

  // 上拉加载更多
  onReachBottom () {
    this.loadActivityList()
  },
}))
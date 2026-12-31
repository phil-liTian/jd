const master = require('../../../utils/app/master.js')
import { getGreenUserInfo, getGreenIntegralRankingList, getGreenCenterPage, getGreenActivityPageConfig } from '../../../extra/apis/greenEnergy/greenEnergy'
import { getMyCouponCount } from '../../../extra/apis/user/index'
import { getSignListV2 } from '../../../extra/apis/activity'
import common from '../../../utils/common'
import { setUrl } from '../index/config'
import pageBehaviors from '../../../extra/behaviors/pageBehaviors'
Page(
  master.build({
    behaviors: [pageBehaviors],
    data: {
      isShowPopup: false,
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      swiperIndex: 0,
      list: [],
      userInfo: {},
      pageIndex: 1,
      pageSize: 3,
      url: {
        ...setUrl(),
      },
    },
    showPopup() {
      this.setData({
        isShowPopup: true,
      })
    },
    bindconfirmCallBack() {
      this.setData({
        isShowPopup: false,
      })
    },
    async init() {
      return await Promise.all([
        this.getGreenUserInfo(),
        this.getGreenIntegralRankingList(),
        this.getMyCouponCount(),
        this.getGreenCenterPage(),
        this.getActivityCount(),
      ])
    },
    async getActivityCount() {
      const res = await getGreenActivityPageConfig()
      if (res.d.bizCode) {
        const { ActivityCategoryId } = res.d.data
        this.setData({
          ActivityCategoryId,
        })
        return await Promise.all([
          getSignListV2({
            CategoryID: ActivityCategoryId,
            PageIndex: 1,
            PageSize: 100,
            Version: 2,
          }),
          getSignListV2({
            CategoryID: ActivityCategoryId,
            PageIndex: 1,
            PageSize: 100,
            Version: 2,
            SearchType: 3,
          }),
        ]).then(([allRes, cancelRes]) => {
          if (!allRes.d || !cancelRes.d) {
            return
          }
          const allSignList = allRes.d
          const cancelSignList = cancelRes.d
          this.setData({
            activityCount: allSignList?.length - cancelSignList?.length,
          })
        })
      }
      return false
    },
    onLoad() {
      this.init()
    },
    async getGreenCenterPage() {
      return await getGreenCenterPage().then(res => {
        if (!res.m) {
          return
        }
        this.setData({
          config: res.d.data?.recommended,
        })
      })
    },
    async getMyCouponCount() {
      return await getMyCouponCount({
        UID: common.getUid(),
      }).then(res => {
        if (res.d) {
          this.setData({
            couponCount: res.d,
          })
        }
      })
    },
    async getGreenIntegralRankingList() {
      let { pageIndex, pageSize } = this.data
      return await getGreenIntegralRankingList({
        pageIndex,
        pageSize,
        Type: 2,
      }).then(res => {
        if (!res.d) {
          return
        }
        const resList = res.d.data?.data || []
        this.setData({
          list: resList,
        })
      })
    },
    async getGreenUserInfo() {
      return await getGreenUserInfo().then(res => {
        if (res.d) {
          this.setData({
            userInfo: res.d.data,
          })
        }
      })
    },
  }),
)

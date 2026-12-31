import commonBehavior from '../commonBehavior'
import { getPageUrl} from '../../extraUtils/extraUtils'
import {getMyCouponCount} from '../../apis/user'
import common from '../../../utils/common'
import getUserCardOpenStatus from '../getUserCardOpenStatus'
import {realNameStatus} from '../../apis/realName'
Component({
  behaviors: [commonBehavior],
  properties: {
    isLogin: {
      type: Boolean,
    },
  },
  observers: {
    isLogin (value) {
      if (value) {
        this.getUserAndMallCard()
        this.getMyCouponCount()
        this.realNameStatus()
      }
    },
  },
  pageLifetimes: {
    show () {
      if (common.isLogin()) {
        this.getUserAndMallCard()
        this.getMyCouponCount()
        this.realNameStatus()
      }
    },
  },
  data: {
    ...getPageUrl([
      {
        pre: 'user',
        next: 'info',
        name: 'info',
      }, {
        pre: 'user',
        next: 'Point/List',
        name: 'pointList',
      },{
        pre: 'coupon',
        next: '',
        name: 'couponList',
      },
      {
        pre: 'user',
        next: 'cardinfo?type=realname',
        name: 'realName',
      },

    ]),
    ...(function () {
      const { statusBarHeight, homePageUrl} = getApp().globalData
      const {top, height} = wx.getMenuButtonBoundingClientRect()
      return {
        homeUrl: homePageUrl,
        floatTop: top,
        floatHeight: height,
        navigationBarHeight: statusBarHeight + 44,
        couponCount: 0,
        cardImage: {
          width: 430,
          height: 76,
        },
      }
    }()),
  },
  methods: {
    showRealNamePop (){
      this.selectComponent('#realNameAuth').showPopup()
    },
    realNameStatus () {
      realNameStatus().then(res => {
        if(res.d.bizCode === 1) {
          this.setData({
            isPassId: res.d.data,
          })
        }
      })
    },
    goAuthPage () {
      if (!common.isLogin()) {
        common.goAuthPage(this.pageUrl)
        return
      }
    },
    getMyCouponCount () {
      getMyCouponCount().then(res => {
        this.setData({
          couponCount: res,
        })
      })
    },
    getUserAndMallCard: getUserCardOpenStatus,
    copyHandler () {
      wx.setClipboardData({
        data: this.data.userInfo.CardNo,
        success: () => {
          common.showToast('复制成功')
        },
      })
    },
  },
})

import commonBehavior from '../commonBehavior'
import {getPageUrl, getPageObj} from '../../extraUtils/extraUtils'
import {getMyCouponCount} from '../../apis/user'
import getUserCardOpenStatus from '../getUserCardOpenStatus'
import common from '../../../utils/common'
import {realNameStatus} from '../../apis/realName'
Component({
  behaviors: [commonBehavior],
  properties: {
    isLogin: {
      type: Boolean,
    },
    globalSetting: {
      type: Object,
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
  ready () {
    this.setData({
      pageUrl: encodeURIComponent(getPageObj(0).pageUrl),
    })
  },
  data: {
    tagList: ['无感积分', '停车优惠', '尊享礼券', '免费活动'],
    ...getPageUrl([
      {
        pre: 'user',
        next: 'center',
        name: 'center',
      }, {
        pre: 'user',
        next: 'Point/List',
        name: 'pointList',
      },{
        pre: 'coupon',
        next: '',
        name: 'couponList',
      },{
        pre: 'user',
        next: 'obc?redirectUrl=',
        name: 'obc',
      },
      {
        pre: 'user',
        next: 'cardinfo?type=realname',
        name: 'realName',
      },
    ]),
    couponCount: 0,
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
  },
})

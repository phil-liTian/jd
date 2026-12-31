import commonBehavior from '../commonBehavior.js'
import common from '../../../utils/common'
import {getUserAndMallCard as getUserAndMallCard2} from '../../apis/common'
import getDataByTemplate from '../../../extra/extraUtils/getDataByTemplate2'
import { getPageUrl} from '../../../extra/extraUtils/extraUtils'
import { getMyCouponCount } from '../../../extra/apis/coupon'
import { getNoticeFavoriteAndCheckinCount, getUserInfo} from '../../../extra/apis/user'
import {setImages} from '../../../extra/extraUtils/setImageTemplate'

Component({
  behaviors: [commonBehavior],
  
  properties: {
    isLogin: {
      type: Boolean,
      observer (value) {
        if(value) {
          this.init()
        }
      },
    },
  },

  data: {
    ...getPageUrl([
      {
        pre: 'user',
        next: 'Point/List',
        name: 'pointList',
      },{
        pre: 'coupon',
        next: '',
        name: 'couponList',
      },{
        pre: 'user',
        next: 'Notice/List',
        name: 'noticeList',
      },{
        pre: 'user',
        next: 'Right/Privilege',
        name: 'right',
      },
      {
        pre: 'user',
        next: 'Info',
        name: 'info',
      },
      {
        pre: 'custom',
        next: 'pointGuide',
        name: 'pointGuide',
      },
    ]),
    ...(function () {
      const {statusBarHeight} = getApp().globalData
      return {
        navigationBarHeight: (statusBarHeight + 44),
      }
    }()),
  },
  pageLifetimes: {
    show () {
      this.init()
    },
  },
  methods: {
    init () {
      if(!common.isLogin()) {
        return
      }
      this.getUserAndMallCard()
      this.getMyCouponCount()
      this.getNoticeFavoriteAndCheckinCount()
      this.getUserInfo()
    },
    getMyCouponCount () { 
      getMyCouponCount({
        SearchType: 1,
      }).then(res => { 
        this.setData({
          couponCount: res.d,
        })
      })
    },
    getUserInfo () { 
      getUserInfo().then(res => { 
        this.setData({
          userCardInfo: res.d,
        })
      })
    },
    getNoticeFavoriteAndCheckinCount () {
      getNoticeFavoriteAndCheckinCount().then(res => {
        this.setData({
          counts: res.d,
        })
      })
    },
    getCardList () {
      return getDataByTemplate('userCenter', 'customUserInfo', ['vipIcon','barImage', 'bgImage']).then(res => {
        this.setData({
          cardList: res.list,
        })
      })
    },
    getUserAndMallCard () {
    
      Promise.all([getUserAndMallCard2(), this.getCardList()]).then(([res]) => {
        this.setData({
          userInfo: res.d,
          cardItem: setImages(this.data.cardList?.find(n => n.name === res.d.CardTitle) || {},['bgImage']),
        })
      })
    },
    openQrCode (){
      this.triggerEvent('openQrCode')
    },
    gotoauthPage () { 
  		common.goAuthPage(this.pageUrl)
    },
    checkIn () {
      this.triggerEvent('checkIn')

    },
  },
})

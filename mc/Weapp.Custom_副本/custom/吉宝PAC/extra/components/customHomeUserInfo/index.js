import baseBehavior from '../../../utils/behavior/baseBehavior'
import commonBehavior from '../commonBehavior'
import common from '../../../utils/common.js'
import { getUserAndMallCard2 } from '../../apis/common.js'
import { getMyCouponCount } from '../../apis/user.js'
import {getPageUrl} from '../../extraUtils/extraUtils'
import {getUnReadMessageCount} from '../../apis/message'

Component({
  behaviors: [baseBehavior, commonBehavior],
  /**
   * 组件的属性列表
   */
  properties: {
    isLogin: {
      type: Boolean,
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    ...getPageUrl([
      {
        pre: 'user',
        next: 'Point/List',
        name: 'pointList',
      },
      {
        pre: 'coupon',
        next: '',
        name: 'coupon',
      },
    ]),
    ...(function () {
      const {domain, mallId} = getApp().globalData
      return {
        iconConfig: {
          url: `${domain}a/user/${mallId}/Notice/List`,
          icon: 'https://i1.mallcoo.cn/sp_mall/8f0etb3e-9469-4699-b170-9a74e8117a18.png',
          isShow: true,
        },
      }
    }()),
    userInfo:{},
    // 微信模板消息数据配置
    subscribeMessageConfig: [
      {
        msgkey: 503,
        template: null,
      },
    ],
    
  },
  observers: {
    isLogin () {
      this.init()
    },
  },
  pageLifetimes: {
    show () {
      this.init()
    },
  },
  /**
   * 组件的方法列表
   */
  methods: {
    init () {
      if(!this.data.isLogin) {
        return
      }
      this.getUserMallAndCard()
      this.getMyCouponCount()
      this.getUnReadMessageCount()
    },
    getUnReadMessageCount (){
      if(!common.isLogin()) {
        return
      }
      getUnReadMessageCount().then(res => {
        if(res.d) {
          this.setData({
            UnReadNoticeCount: res.d.count,
          })
        }
      })
    },
    getMyCouponCount () {
      getMyCouponCount({
        SearchType: 1,
      }).then(res => {
        if (res.m !== 1) {
          return
        }
        this.setData({
          couponCount: String(res.d),
        })
      })
    },
    getUserMallAndCard () {
      getUserAndMallCard2().then(res => {
        if(res.d){
          this.setData({
            userInfo: res.d,
          })
        }
      })
    },
    gotoUserInfo () {
      if (common.isLogin()) {
        const { domain, mallId } = getApp().globalData
        const url = `${domain}a/user/${mallId}/Info`
        common.goRoutePage(url)
      } else {
        common.goAuthPage(this.pageUrl)
      }
    },
  
  },
})

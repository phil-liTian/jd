import commonBehavior from '../commonBehavior'
import {getMyCouponCount} from '../../apis/coupon'
import {getUserAndMallCard2 as getUserAndMallCard } from '../../apis/common'
import {getPageUrl} from '../../extraUtils/extraUtils'
import {getUnReadMessageCount} from '../../apis/message'
import {getListByUserID } from '../../apis/user'
import common from '../../../utils/common'

import { getMallCard } from '../../apis/userApi.js'

const levelBgs = {
  1: 'https://i1.mallcoo.cn/sp_mall/8919h295-7a7f-4b0a-b5b3-65d535275ac4.png',
  3: 'https://i1.mallcoo.cn/sp_mall/8e12h209-44bf-41b5-b9ef-d24127d7a90a.png',
  5: 'https://i1.mallcoo.cn/sp_mall/8f10h5a1-6b91-45a0-a877-0ec5aa8eb46a.png',
  7: 'https://i1.mallcoo.cn/sp_mall/8914hdff-e9d1-4c78-982d-e3ed2dbfcff8.png',
  8: 'https://i1.mallcoo.cn/sp_mall/8414h404-7a7d-47aa-a9b9-4bb1ef4b15ff.png',
  9: 'https://i1.mallcoo.cn/sp_mall/8d1ahe90-971a-402a-82f1-5b8adf059f48.png',
  default: 'https://i1.mallcoo.cn/sp_mall/8414h404-7a7d-47aa-a9b9-4bb1ef4b15ff.png',
}

Component({
  behaviors: [commonBehavior],
  properties: {
  
    isLogin: {
      type: Boolean,
      observer (value) {
        if(value) {
          this.refreshHandler()
        }
      },
    },
  },
  
  data: {
    ...(function () {
      const {jifen} = getApp().globalData
      return {
        jifen,
      }
    }()),
    ...getPageUrl([{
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
      next: 'Notice/List',
      name: 'notice',
    },
    {
      pre: 'user',
      next: 'info',
      name: 'info',
    },
    {
      pre: 'medal',
      next: 'MedalList',
      name: 'medalList',
    },
    {
      pre: 'user',
      next: 'center',
      name: 'center',
    },
    {
      pre: 'custom',
      next: 'nwhfsd/raiders',
      name: 'Raiders',
    },
    ]),
  },

  methods: {
    refreshHandler () {
      if(!common.isLogin()) {
        return 
      }
      this.getMyCouponCount()
      this.getUnReadMessageCount()
      this.getWinCountByUserID()
      getMallCard({
        ISRealBonus: true,
      }).then((res) => {
        const {CardLevel} = res.d
        this.setData({
          levelBg: levelBgs[CardLevel] || levelBgs.default,
        })
        this.getUserAndMallCard()
      })
    },
    getUserAndMallCard () {
      getUserAndMallCard({
        ISRealBonus: true,
      }).then(res => {
        this.setData({
          userInfo: res.d,
      
        })
      })
    },
    getWinCountByUserID () {
      getListByUserID().then(res => {
        if (res.m !== 1) {
          return
        }
        const list = res.d || []
        this.setData({
          medalCount: String(list.reduce((res, n)=> res + n.userWinCount,0)),
        }) 
      })
      
    },
    getUnReadMessageCount (){
      getUnReadMessageCount().then(res => {
        if(res.d) {
          this.setData({
            UnReadNoticeCount: res.d.count,
          })
        }
      })
    },
    getMyCouponCount (){
      getMyCouponCount({
        SearchType: 1,
      }).then(res => {
        this.setData({
          couponCount: String(res.d),
        })
      })
    },
    openQrcode () {
      this.triggerEvent('openQrCode')
    },
    gotoLogin () {
      common.goAuthPage(this.data.centerUrl)
    },
  },
})

// customUserMemberInfo component
import behavior from '../commonBehavior.js'
import common from '../../../utils/common'
import {getUserAndMallCard2} from '../../apis/common'
import {getUnreadMessageCount} from '../../apis/msg'
import {mallCardGet, getUserInfo} from '../../apis/userApi'
import { getMyCouponCount } from '../../apis/coupon'
import {getPageUrl} from '../../extraUtils/extraUtils'
Component({
  behaviors: [behavior],
  
  properties: {
    type: {
      type: String,
    },
  },

  data: {
    ...getPageUrl([
      {pre: 'user', name: 'center', next: 'center'},
      {pre: 'user', name: 'info', next: 'info'},
      {pre: 'user', name: 'cardinfo', next: 'cardinfo'},
      {pre: 'coupon', name: 'counpon'},
      {pre: 'user', next: 'Point/List', name: 'pointDetail'},
      {pre: 'user', next: 'Notice/List', name: 'messageList'},
    ]),
    userInfo: '',
    UnReadNoticeCount: 0,
  },
  lifetime () {
    this.init()
  },
  ready () {
    const isLogin = common.isLogin() 
    this.setData({
      isLogin,
    })
    if(isLogin) {
      this.init()
    }
  },

  methods: {
    gotoLogin () {
      let url = this.pageUrl
      common.goAuthPage(url)
    },
    openQrcode () {
      this.triggerEvent('openQrCode')
    },
    init () {
      this.getUserAndMallCard2()
      this.getMyCouponCount()
      this.getUnReadMessageCount()
    },
    getUnReadMessageCount (){
      if(!common.isLogin()) {
        return
      }
      getUnreadMessageCount().then(res => {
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
        let couponCount = res.d
        this.setData({
          couponCount,
        })
      }).catch(err => {
        console.error('获取优惠券数量失败:', err)
      })
    },
    getUserAndMallCard2 () {
      Promise.all([getUserAndMallCard2(), mallCardGet(), getUserInfo()]).then(([res1, res2, res3]) => {
        this.setData({
          userInfo: {
            ...res1.d,
            ...res2.d,
            ...res3.d,
          },
        })
      })
    },
  },
})
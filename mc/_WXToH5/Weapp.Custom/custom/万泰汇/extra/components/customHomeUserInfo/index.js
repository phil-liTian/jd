const common = require('../../../utils/common.js')
import {thousandSeparator, getPageUrl} from '../../extraUtils/extraUtils'
import commonBehavior from '../commonBehavior'
import { getMallExtentionConfig ,getUserAndMallCard2} from '../../apis/common'

import { getUnreadMessageCount } from '../../apis/msg.js'
import { getMyCouponCount } from '../../apis/coupon.js'
import { getMallCard, getCardBackground } from '../../apis/card.js'
Component({
  behaviors: [commonBehavior],
  data: {
    THBonusTomoney: '',
    showPage: false,
    showCode: false,
    // 是否登录
    isLogin: false,
    isopenCard: true,
    CardTitle: '',
    CardNo: '',
    barCodeUrl: '',
    qrCodeUrl: '',
    couponCount: 0,
    pointsToMoney: 0,
    ...getPageUrl([
      {pre: 'user', name: 'center', next: 'info'},
      {pre: 'coupon', name: 'counpon'},
      {pre: 'user', next: 'Point/List', name: 'pointDetail'},
      {pre: 'content', next: 'article/detail?id=16329', name: 'pointTomoney'},
      {pre: 'user', next: 'Right/Privilege', name: 'rights'},
      {pre: 'user', next: 'Notice/List', name: 'messageList'},
    ]),
    // 用户信息
    userInfo: {},
    bgUrl: 'https://i1.mallcoo.cn/sp_mall/835771a2-56cf-4927-8aaa-3ddd8f4f87cf.png',
  },
  lifetimes: {
    ready () {
      const isLogin = common.isLogin()
      this.setData({
        isLogin,
        showPage: true,
      })
      if (isLogin) {
        this.getcardBg()
        this.getUserInfo()
        this.getMallCard()
        this.getMyCouponCount()
        this.getUnreadMsg()
      }
    },
  },
  methods: {
    // 获取消息中心2.0未读消息
    getUnreadMsg () {
      getUnreadMessageCount({}).then(res => {
        if (res) {
          this.setData({
            unReadNoticeCount: res.d.count,
          })
        }
      }).catch(err => {
        console.error('获取未读消息失败:', err)
      })
    },
 
    goAuth () {
      common.goAuthPage(this.pageUrl)
    },
    hideCode () {
      this.setData({
        showCode: false,
      })
    },
    showqrCode () {
      this.setData({
        showCode: true,
      })
    },
    replaceStr (str) {
      return str.replace(/(.{4})/g, '$1 ')
    },
    getcardBg () {
      getCardBackground({}).then(res => {
        const cradBackGround = res.d.data.cradBackGround
        const cardBg = common.formatImgUrl(cradBackGround, null, null, 1, 100, '_raw')
        this.setData({
          cardBg,
        })
      }).catch(err => {
        if (err.d.bizCode === 403) {
          this.setData({
            isopenCard: false,
          })
          return
        }
        console.error('获取会员卡背景失败:', err)
      })
    },
    getMyCouponCount () {
      const postData = {
        SearchType: 1,
      }
      console.log('postData', postData)
      getMyCouponCount(postData).then(res => {
        let couponCount = res.d
        this.setData({
          couponCount,
        })
      }).catch(err => {
        console.error('获取优惠券数量失败:', err)
      })
    },
    getMallCard: function () {
      getMallCard({}).then(res => {
        const data = res.d
        if (!data) {
          console.warn('会员卡数据为空')
          return
        }

        const { BarCode, QrCode, CardNo, CardTitle, CardLevel } = data
        const globalData = getApp().globalData
        const baseUrl = `${globalData.domain}a/home/${globalData.mallId}/service`
        
        // 生成条形码和二维码URL
        const barCodeUrl = !common.isNullOrEmpty(BarCode)
          ? `${baseUrl}/CreateBarCode?code=${BarCode}&w=710&h=140`
          : ''
        
        const qrCodeUrl = !common.isNullOrEmpty(QrCode)
          ? `${baseUrl}/CreateQrCode?code=${QrCode}&w=440&h=440`
          : ''

        this.setData({
          CardNo: this.replaceStr(CardNo),
          CardTitle,
          barCodeUrl,
          qrCodeUrl,
          CardLevel,
        })
      }).catch(err => {
        console.error('获取会员卡信息失败:', err)
      })
    },
 
    // 获取用户信息
    getUserInfo () {
      getUserAndMallCard2({}).then(res => {
        var data = res.d
        const Bonus = data.Bonus
        if (common.isNullOrEmpty(data.Avatar)) {
          data.Avatar = 'https://i1.mallcoo.cn/sp_mall/64gdy208-0058-4630-a986-8cc32ebb1a12.png'
        } else {
          data.Avatar = common.getAvatar(data.Avatar, 320, 320)
        }
        this.getBonusRate(Bonus)
        this.setData({
          userInfo: {
            ...data,
            Bonus: thousandSeparator(Bonus),
          },
        })
      }).catch(err => {
        console.error('获取用户信息失败:', err)
      })
    },
    getBonusRate (Bonus) {
      const postData = {
        ConfigKey: 'THBonusTomoney',
      }
      getMallExtentionConfig(postData).then(res => {
        const value = +res.d.ConfigValue
        console.log('%c ===>', 'font-size:20px;color:#5c5c;',Bonus ,value, parseInt(Bonus / value))
        const pointsToMoney = parseInt(Bonus / value)
        this.setData({
          pointsToMoney,
        })
      }).catch(err => {
        console.error('获取积分兑换比例失败:', err)
      })
    },

    // 点击用户头像
    gotoUserInfo () {
      const isLogin = this.data.isLogin
      const userinfoUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Info`
      if (isLogin) {
        common.goRoutePage(userinfoUrl)
      } else {
        common.goAuthPage(this.pageUrl)
      }
    },
  },
})

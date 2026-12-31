import common from '../../../utils/common'
import commonBehavior from '../commonBehavior'
import { getUserAndMallCard } from '../../apis/common'
import { getMyCouponCount } from '../../apis/coupon/index'
Component({
  behaviors: [commonBehavior],
  /**
   * 组件的属性列表
   */
  properties: {
    
  },
  pageLifetimes: {
    show: function() {
      if(this.data.isLogin) {
        this.getUserAndMallCard()
        this.getMyCouponCount()
      }
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    isLogin: false,
    couponCount: 0,
    userInfo: {},
    couponUrl: '',
    jifen: getApp().globalData.jifen
  },
  ready() {
    this.setData({
      isLogin: common.isLogin(),
      couponUrl: `${getApp().globalData.domain}a/coupon/${getApp().globalData.mallId}`,
    })
    if(this.data.isLogin) {
      this.getUserAndMallCard()
      this.getMyCouponCount()
    }
  },
  /**
   * 组件的方法列表
   */
  methods: {
    changeTriggerEvent(e) {
      this.triggerEvent(e.currentTarget.dataset.methodname)
    },
    async getUserAndMallCard() {
      let res = await getUserAndMallCard()
      if (res.d) {
        let info = res.d
        if (!common.isNullOrEmpty(info.Avatar)) {
          info.AvatarUrl = common.formatImgUrl(info.Avatar, 130, 130, 1, 100, '_raw')
        } else {
          info.AvatarUrl = getApp().globalData.defaultImgUrl
        }
        if(info.Bonus) {
          info.Bonus += '';//转成字符串
          var reg = info.Bonus.indexOf('.') > -1 ? /(\d{1,3})(?=(?:\d{3})+\.)/g : /(\d{1,3})(?=(?:\d{3})+$)/g;//千分符的正则
          info.Bonus = info.Bonus.replace(reg, '$1,');//千分位格式化
        }
        this.setData({
          userInfo: info,
        })
      }
    },
    async getMyCouponCount() {
      const res = await getMyCouponCount({
        SearchType: 1,
      })
      if (res?.d) {
        this.setData({
          couponCount: res.d,
        })
      }
    },
    copyCardno(e) {
      wx.setClipboardData({
        data: e.currentTarget.dataset.cardno,//要复制的数据
        success () {
          common.showToast('复制成功')
        }
      })
    }
  },
})

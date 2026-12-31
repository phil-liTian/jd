import commonBehavior from '../commonBehavior'
import baseBehavior from '../../../utils/behavior/baseBehavior'
import {getUserAndMallCard} from '../../apis/common'
import { getMemberTagByUserID, getMyCouponCount } from '../../apis/user'
import getDataByTemplate from '../../extraUtils/getDataByTemplate2'
import common from '../../../utils/common'
import getIcon from '../../extraUtils/iconManager'
function getTimeOfDay () {
  const now = new Date()
  const hours = now.getHours()
  // 判断时段
  if (hours >= 4 && hours < 12) {
    return '上午'
  } else if (hours === 12) {
    return  '中午'
  } else if (hours >= 13 && hours <= 18) {
    return '下午'
  } else if (hours > 18 && hours <= 24) {
    return '晚上'
  } else {
    return '凌晨'
  }
}

Component({
  behaviors: [commonBehavior, baseBehavior],
  properties: {
    isLogin: {
      type: Boolean,
      observer (value) {
        if (value) {
          this.getUserAndMallCard()
          this.getUserTag()
          this.getMyCouponCount()
        }
      },
    },
  },

  data: {
    userInfo: {},
    subscribeMessageConfig: [
      {
        msgkey: 203,
        template: null,
      },
    ],
    ...(function () {
      const {statusBarHeight, domain,mallId} = getApp().globalData
      const {top, height} = wx.getMenuButtonBoundingClientRect()
      return {
        navLeftHeight: height + (top - statusBarHeight) * 2,
        floatTop: `calc(${top + height / 2}px - 40px)`,
        statusBarHeight,
        timeStr: getTimeOfDay(),
        pointUrl: `${domain}a/user/${mallId}/Point/List`,
        couponUrl: `${domain}a/coupon/${mallId}/MyCoupon/index`,
        infoUrl: `${domain}a/user/${mallId}/Info`,
      }
    })(),
  },
  ready () { 
    this.getMallLogo()
  },
  methods: {
    showMenu () {
      this.selectComponent('#chooseMall').showMenu()
    },
    getMyCouponCount (){
      getMyCouponCount({ SearchType: 1 }).then(res => {
        this.setData({
          couponCount: res?.d || 0,
        })
      })
    },
    getUserAndMallCard () {
      getUserAndMallCard({noShowLoading: true}).then(res => {
        if (res.d) {
          const userInfo = res.d
          this.setData({
            userInfo: userInfo,
          })
          getIcon(String(userInfo.CardLevel), '卡级图标').then(iconItem => {
            this.setData({
              levelIcon: iconItem?.icon,
              shadowColor: iconItem?.color,
              shadowImage: iconItem?.shadowImage ?  common.formatImgUrl(iconItem?.shadowImage, null, null, 1, 100, '_raw') : '',
            })
          })
        }
      })
    },
    getUserTag () {
      getMemberTagByUserID().then(res =>{
        if(res.d.bizCode !== 1){
          return
        }
        const {MemberTagList} = res.d.data
        const MemberTagStrList = MemberTagList.map(n => n.TagName)
        getIcon(MemberTagStrList, '用户身份标签图标').then(iconItem => {
          this.setData({
            tagIcon: iconItem?.icon || '',
            levelIcon2: iconItem?.levelIcon || '',
          })
        })
      })
    },
    getMallLogo (){
      getDataByTemplate('homeComponents', '商场列表', ['mallId', 'logo', 'City'], true).then(res => {
        const mallList = res.list
        const { mallId } = getApp().globalData 
        const currentMall = mallList.find(n => +n.mallId === mallId) || {}
        this.setData({
          currentMall: {
            ...currentMall,
            logo: !currentMall.logo ? '' : common.formatImgUrl(currentMall.logo,null, null, 1, 100, '_raw'),
          },
        })
      })
    },
    goAuthPage (){
      common.goAuthPage()
    },
  },
})

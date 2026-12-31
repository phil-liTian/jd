import commonBehavior from '../commonBehavior'
import {getUserAndMallCard} from '../../apis/common'
import common from '../../../utils/common'
import getIcon from '../../extraUtils/iconManager'
import getDataByTemplate from '../../extraUtils/getDataByTemplate2'
import {getMemberTagByUserID, getMallCardUpCondition} from '../../apis/user'
import {getUnReadMessageCount} from '../../apis/message'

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
  behaviors: [commonBehavior],
  properties: {
    isLogin: {
      type: Boolean,
      observer () {
        this.init()
      },
    },
  }, 
  pageLifetimes: {
    show () {
      this.init()
    },
  },
  data: {
    userInfo: {},
    ...(function () {
      const {statusBarHeight, domain, mallId} = getApp().globalData
      const {top, height, left} = wx.getMenuButtonBoundingClientRect()
      return {
        navLeftHeight: height + (top - statusBarHeight) * 2,
        navContentWidth: left - 10, // 内容区域宽度为胶囊按钮的left值
        floatTop: `calc(${top + height / 2}px - 40px)`,
        statusBarHeight,
        timeStr: getTimeOfDay(),
        infoUrl: `${domain}a/user/${mallId}/Info`,
        pointsUrl: `${domain}a/user/${mallId}/Point/List`,
        noticeUrl: `${domain}a/user/${mallId}/Notice/List`,
      }
    })(),
  },
  ready () {
    this.getCurrentMall()
  },
  methods: {
    showHandler (e){
      this.setData({
        isShow: e.detail,
      })
    },
    init () { 
      if (common.isLogin()) { 
        this.getUserAndMallCard()
        this.getUserTag()
        this.getMallCardUpCondition()
        this.getUnreadMsg()
      }
    },
    // 获取消息中心2.0未读消息
    getUnreadMsg () {
      getUnReadMessageCount({}).then(res => {
        if (res) {
          this.setData({
            unReadNoticeCount: res.d.count,
          })
        }
      }).catch(err => {
        console.error('获取未读消息失败:', err)
      })
    },
    getMallCardUpCondition () {
      getMallCardUpCondition().then(res => {
        if(res.d) {
          const { GradeConditionList,NextMemberCardName } = res.d
          const item = GradeConditionList[0]
          if(!item) {
            return
          }
          this.setData({
            upConditionItem: {
              ...item,
              needValue: common.numSeparateFormat(parseFloat((item.ConditionNumberValue - item.CurrentValue).toFixed(2))),
            },
            NextMemberCardName,
          })
        }
      })
    },
    getCurrentMall (){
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
    showMenu () {
      this.selectComponent('#chooseMall').showMenu()
    },
    getUserAndMallCard () {
      getUserAndMallCard({}, {noShowLoading: true}).then(res => {
        if (res.d) {
          const userInfo = res.d
          this.setData({
            userInfo: userInfo,
          })
          getIcon(String(userInfo.CardLevel), '卡级图标').then(iconItem => {
            this.setData({
              levelIcon: iconItem?.icon || '',
              shadowColor: iconItem?.color || '',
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
        getIcon( MemberTagStrList, '用户身份标签图标').then(iconItem => {
          this.setData({
            tagIcon: iconItem?.icon || '',
            levelIcon2: iconItem?.levelIcon || '',
          })
        })
      })
    },
    goAuthPage (){
      common.goAuthPage()
    },
  },
})

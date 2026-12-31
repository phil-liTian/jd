import common from '../../../utils/common'
import commonBehavior from '../commonBehavior'
import { getMemberRaidersCard, getMallCardUpCondition } from '../../apis/user/index'
import { getAvailablePrivileges } from '../../apis/memberight/index'
import { getUserAndMallCard } from '../../apis/common'
import { thousandSeparator } from '../../extraUtils/extraUtils'
Component({
  behaviors: [commonBehavior],
  /**
   * 组件的属性列表
   */
  properties: {
    
  },
  pageLifetimes: {
    
  },

  /**
   * 组件的初始数据
   */
  data: {
    cardList: [],
    processItemWidth: '100%',
    gradeConditionList: [],
    currentCard: {},
    progressVaule: 0,
  },
  ready() {
    this.getMemberRaidersCard()
  },
  /**
   * 组件的方法列表
   */
  methods: {
    changeTriggerEvent(e) {
      this.triggerEvent(e.currentTarget.dataset.methodname)
    },
    async getMemberRaidersCard() {
      const res = await getMemberRaidersCard()
      let cardList = res?.d?.MemberCardConfigList || []

      const us = await getUserAndMallCard()
      let currentCard = {}
      if(us?.d) {
        cardList.map(g => {
          console.log(g, us)
          if(g.Title === us?.d?.CardTitle) {
            currentCard = g
          }
        })
      }
      
      cardList = cardList.filter(card => {
        return card.CardLevel !== 6 && card.CardLevel !== 7
      })
      let processItemWidth = 0
      switch(cardList.length) {
        case 0:
        case 1:
        case 2:
          processItemWidth = '100%'
          break;
        case 3:
          processItemWidth = '50%'
          break;
        case 4:
          processItemWidth = '33.3%'
          break;
        default:
          processItemWidth = '25%'

      }
      this.setData({
        processItemWidth,
        cardList,
        currentCard,
      })
      this.getMallCardUpCondition()
      this.getAvailablePrivileges(currentCard.ID)
    },
    async getMallCardUpCondition() {
      const res = await getMallCardUpCondition()
      let gradeConditionList = res?.d?.GradeConditionList || []
      if(gradeConditionList.length > 2) gradeConditionList = gradeConditionList.slice(0, 2)
      let progressRate = 0
      gradeConditionList.forEach(c => {
        const num = c.ConditionValue.match(/-?([1-9]\d*(\.\d*)*|0\.[1-9]\d*)/g)
        c.value = 0
        if (num.length>0) {
          c.value = num[0]
        }
        const conditionValueTexts = c.ConditionValue.split(c.value)
        c.description = c.ConditionTitle + (conditionValueTexts[0] || '')
        c.unit = conditionValueTexts[1] || ''
        c.value = thousandSeparator(c.value)
        if(c.ProgressRate && c.ProgressRate > progressRate) progressRate = c.ProgressRate
      })
      this.setData({
        progressVaule: progressRate / 360 * 100,
        gradeConditionList: gradeConditionList
      })
    },
    async getAvailablePrivileges(id) {
      const data = {
        MemberCardConfigID: id
      }
      const res = await getAvailablePrivileges(data)
      let memberRights = res?.d?.data || []
      memberRights.map(item => {
        item.MemberId = id
        item.IconUrl = item.IconUrl ? common.formatImgUrl(item.IconUrl, 200, 200, 1, 100, '_raw') : 'https://i1.mallcoo.cn/sp_mall/7727s390-febe-4648-b597-e2f09b3c9f96.png'
      })
      this.setData({
        memberRights: memberRights
      })
    },
    //跳转权益详情
    goPriviDetail(e) {
      let id = e.currentTarget.dataset.index
      let MemberCardConfigID = e.currentTarget.dataset.memberid ? e.currentTarget.dataset.memberid : '0'
      let prividetailUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Rightdetail/PrivilegeDetail?id=${id}&MemberCardConfigID=${MemberCardConfigID}`
      common.goRoutePage(prividetailUrl);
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

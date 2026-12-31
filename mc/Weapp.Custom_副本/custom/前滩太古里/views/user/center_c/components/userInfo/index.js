import {getMallCardUpConditionStandard} from '../../../../../extra/apis/user/index'
import {thousandSeparator} from '../../../../../extra/extraUtils/extraUtils'
import common from '../../../../../utils/common.js'
import commonBehavior from '../../../../../extra/components/commonBehavior'

const baseBehavior = require('../../../../../utils/behavior/baseBehavior.js')
Component({
  behaviors: [commonBehavior, baseBehavior],
  /**
   * 组件的属性列表
   */
  properties: {
    item: {
      type: Object,
      observer: 'itemChange',
    },
    cardLevelImg: {
      type: String,
    },
    cardNo: {
      type: String,
    },
    urlJson: {
      type: Object,
      value: {},
    },
    gotLoginStatus: {
      type: Boolean,
      observer: 'init',
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    cardUpCondition: {},
    infoList: [],
    upUrl: '',
    domain: '',
    mallId: '',
    ua_page: 'center',
    subscribeMessageConfig: [
      {
        msgkey: 203, // key值根据msg.js中的来
        template: null,
      },
    ],
  },


  /**
   * 组件的方法列表
   */
  methods: {
    init () {
      const {domain, mallId} = getApp().globalData

      this.setData({
        upUrl: `${domain}a/user/${mallId}/right/raiders`,
        degradeUrl: `${domain}a/user/${mallId}/right/raiders?type=degrade`,
        domain,
        mallId,
      })
      if (!common.isLogin()) {
        return
      }
      this.getMallCardUpCondition()
      this.getMallCardUpConditionStandard()

    },
    /* 获取标准升降级配置 */
    getMallCardUpConditionStandard () {
      getMallCardUpConditionStandard().then(res => {
        if (res.d) {
          let {IsCardAutoDegrade, IsCardAutoUpgrade, GradeConditionList, GradingGradeConditionList, GradeChangeTime} = res.d
          GradeConditionList = GradeConditionList || []
          GradingGradeConditionList = GradingGradeConditionList || []
          const {CurrentValue, ConditionNumberValue} = GradingGradeConditionList?.[0] || {}
          const degradeValue = +ConditionNumberValue - (+CurrentValue) || 0
          this.setData({
            cardUpConditionStandard: res.d,
            degradeValue: thousandSeparator(parseFloat(degradeValue.toFixed(2))),
            degradeBarLength: GradingGradeConditionList?.[0]?.CurrentValue / GradingGradeConditionList?.[0]?.ConditionNumberValue * 100 || 0,
            processBarCount: IsCardAutoDegrade && IsCardAutoUpgrade && (degradeValue && +degradeValue !== 0) && (GradingGradeConditionList.length && GradeConditionList.length) ? 2 : (!GradingGradeConditionList.length && !GradeConditionList.length) && !IsCardAutoDegrade && !IsCardAutoUpgrade ? 0 : 1,
          })
          console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;',IsCardAutoDegrade && IsCardAutoUpgrade && (degradeValue && +degradeValue !== 0) && (GradingGradeConditionList.length && GradeConditionList.length) ? 2 : (!GradingGradeConditionList.length && !GradeConditionList.length) && !IsCardAutoDegrade && !IsCardAutoUpgrade ? 0 : 1 )
          this.triggerEvent('setDegradeStatus', (degradeValue || degradeValue === 0) && IsCardAutoDegrade)
          this.triggerEvent('setUpLevelDate', GradeChangeTime)
        }
      })
    },
    gotoUserInfo () {
      let userinfoUrl = this.properties.urlJson.userinfoUrl
      if (common.isLogin()) {
        common.goRoutePage(userinfoUrl)
      } else {
        common.goAuthPage(userinfoUrl)
      }
    },
    // 积分查询
    pointList () {
      // eslint-disable-next-line @typescript-eslint/no-this-alias
      const that = this
      let cardNo = this.properties.cardNo
      if (cardNo) {
        common.goRoutePage(this.properties.urlJson.pointListUrl)
      } else {
        wx.showModal({
          content: '未开通会员卡，是否去开通？',
          success: function (res) {
            if (res.confirm) {
              // 这里是点击了确定以后
              common.goRoutePage(that.properties.urlJson.obcUrl)
            }
          },
        })
      }
    },
    // 跳转链接
    gotoPage (e) {
      if (e.currentTarget.dataset.url) {
        common.goRoutePage(e.currentTarget.dataset.url, e.currentTarget.dataset.type || 'navigateTo')
      }
    },
    itemChange () {
      const {item} = this.properties
      const {domain, mallId} = getApp().globalData
      this.setData({
        infoList: [
          {
            type: 'keyValue',
            label: item.jifen,
            value: item?.UserInfo?.Bonus ? item?.UserInfo?.Bonus : 0,
            url: `${domain}a/user/${mallId}/Point/List`,
          },
          {type: 'keyValue', label: '可用优惠', value: item.CouponCount, url: `${domain}a/coupon/${mallId}`},
        ],
      })
    },
    getMallCardUpCondition () {
      getMallCardUpConditionStandard().then(res => {
        if (res.d) {
          const  {GradeConditionList, GradingGradeConditionList} = res.d
          const list = res.d.GradeConditionList
          const item = list?.[0]
          let cardUpCondition = {}
          if (item) {
            cardUpCondition = {
              ConditionSumValue: item.ConditionNumberValue,
              CurrentConditionValue: item.CurrentValue,
              MemberCardName: res.d.NextMemberCardName,
            }
            cardUpCondition.nextConditionValue = thousandSeparator(parseFloat((cardUpCondition.ConditionSumValue - cardUpCondition.CurrentConditionValue).toFixed(2)))
            cardUpCondition.barLength = (Number(cardUpCondition.CurrentConditionValue) / Number(cardUpCondition.ConditionSumValue)) * 100
          }
          this.setData({
            cardUpCondition,
            ConditionSumValue: Number(GradeConditionList?.[0]?.CurrentValue) || Number(GradingGradeConditionList?.[0]?.CurrentValue) || 0,
          })
        }
      })
    },
  },
})

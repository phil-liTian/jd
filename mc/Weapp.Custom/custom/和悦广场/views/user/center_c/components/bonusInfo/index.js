import commonBehavior from '../../../../../extra/components/commonBehavior'
import {getUserAndMallCard} from '../../../../../extra/apis/user'
import common from '../../../../../utils/common'
import {GetGradeConditionV2, getIntegral} from '../../apis'
import {thousandSeparator,getRect} from '../../../../../extra/extraUtils/extraUtils'
import {getMallExtentionConfig} from '../../../../../extra/apis/common'

Component({
  behaviors: [commonBehavior],
  properties: {
    hasGetLoginStatus: {
      type: Boolean,
      observer: 'init',
    },
  },
  data: {
    process: 10,
    raidersUrl: '',
  },
  ready () {
    const {domain, mallId} = getApp().globalData
    this.setData({
      hqBonusList: `${domain}a/user/${mallId}/point/list?type=0`,
      bonusList: `${domain}a/user/${mallId}/point/list`,
      rightUrl: `${domain}a/user/${mallId}/Right/Privilege`,
    })
  },
  methods: {
    getGradeCondition () {
      GetGradeConditionV2().then(res => {
        if(!res?.d?.data) {
          return
        }
        const { GradeUpRule,GradeExpireTime} = res.d.data
        // const [ruleInfo, ruleInfo2]= GradeUpRule?.[0]?.GradeConditions || []
        // const [gradeDownInfo,gradeDownInfo2]= GradeDownRule?.[0]?.GradeConditions || []
        // this.setGrade(ruleInfo, gradeDownInfo, 1)
        // this.setGrade(ruleInfo2, gradeDownInfo2, 2)
        this.setData({
          nextRule: GradeUpRule?.[0],
          cardValidate: GradeExpireTime ? common.dateFormat(GradeExpireTime || '','yyyy-MM-dd') : '',
        })
      })
    },
    setGrade (ruleInfo = {}, gradeDownInfo = {}, type) {
      const {CurrentValue: currentValueUp ,ConditionValue: conditionValueUp} = ruleInfo
      const {CurrentValue,ConditionValue} = gradeDownInfo
      this.setData({
        [`process${type === 2? '2' : ''}`]: +(currentValueUp/conditionValueUp * 100).toFixed(2),
        [`nextValue${type === 2? '2' : ''}`]: thousandSeparator(parseInt(conditionValueUp - currentValueUp)),
        [[`noGradeDownValue${type === 2? '2' : ''}`]]: thousandSeparator(parseInt(ConditionValue - CurrentValue || 0) ),
      }, () => {
        this.setBubblePosition(type)
      })
    },
    setBubblePosition (type) {
      const parentClass = `.bubble-container${type === 2? 2: 1}`
      Promise.all([ getRect(this, `${parentClass} .bubble-tips`),getRect(this, '.process-bar'),getRect(this, `.process-inner${type === 2 ? 2: 1}`)]).then(res => {
        const [bubbleRes, barRes, innerRes] = res
        const {width: bubbleWidth} = bubbleRes
        const { right: right} = barRes
        const {width: innerWidth} = innerRes
        this.setData({
          [`bubbleLeft${type === 1 ? '' : '2'}`]: Math.min(Math.max( -10, innerWidth - bubbleWidth / 2 ), right - bubbleWidth + 20),
          [`bubblePointLeft${type === 1 ? '' : '2'}`]: Math.max(0 ,innerWidth - 3),
        })
      })
    },
    getUrlConfig () {
      getMallExtentionConfig(
        {
          ConfigKey: 'HyUserRaidersButtonUrl',
        },
        { isShowLoading: false }
      ).then(res => {
        if (!res.d) {
          return
        }
        this.setData({
          raidersUrl: res.d.ConfigValue,
        })
      })
    },
    getIntegral () {
      getIntegral().then(res => {
        if(!res?.d?.bizCode) {
          return
        }
        this.setData({
          hqBonus: thousandSeparator(res.d.data || 0),
        })
      })
    },
    init () {
      if(!common.isLogin()) {
        return
      }
      this.setData({
        isLogin: common.isLogin(),
      })
      this.getUrlConfig()
      this.getGradeCondition()
      this.getIntegral()
      getUserAndMallCard().then(res => {
        if(!res.d) {
          return
        }
        this.setData({
          userInfo: {
            ...res.d,
            Bonus: thousandSeparator(res.d.Bonus || 0),
          },
        })
      })
    },
  },
  pageLifetimes: {
    show () {
      this.init()
    },
  },
})

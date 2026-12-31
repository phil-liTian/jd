import commonBehavior from '../commonBehavior'
import { getUpCondition, getMallCard} from '../../apis/user'
import {getModulesByName, getUserAndMallCard2, getMallExtentionConfig} from '../../apis/common'
import parseTemplate from '../../extraUtils/parseTemplate'
import {realNameStatus} from '../../apis/realName'
import common from '../../../utils/common'
Component({
  behaviors: [commonBehavior],
  properties: {
    isLogin: {
      type: Boolean,
    },
  },
  observers: {
    isLogin () {
      this.init()
    },
  },
  data: {
    // ...getPageUrl([
    //   {
    //     pre: 'user',
    //     next: 'Right/Privilege',
    //     name: 'right',
    //   },
    // ]),
  },
  pageLifetimes: {
    show () {
      this.init()
    },
  },
  methods: {
    async init () {
      if(!common.isLogin()){
        return
      }
      this.realNameStatus()
      await Promise.all([this.getUserAndMallCard(), this.getConfig()])
      const {userInfo, rightUrlList} = this.data
      this.setData({
        rightUrl: rightUrlList?.find(n => +n.name === +userInfo.CardLevel)?.url,
      })
      this.getMallCardUpCondition()
    },
    realNameStatus () {
      realNameStatus().then(res => {
        if(res.d.bizCode === 1) {
          this.setData({
            isPassId: res.d.data,
          })
        }
      })
    },
    getUserAndMallCard () {
      return Promise.all([getUserAndMallCard2(), getMallCard({
        ISRealBonus: true,
      })]).then(([res1,res2]) => {
        if(res1.d && res2.d){
          this.setData({
            userInfo: {
              ...res1.d,
              CardLevel: res2.d.CardLevel,
            },
          })
        }
      })
    },
    getConfig (){
      return getModulesByName({
        configNo: 'userCenter',
      }).then(res => {
        if(res.d.bizCode !== 1){
          return
        }
        const item = res.d.data?.find(n => n.name ==='升级说明')?.elementList?.find(n => n.name === '升级说明') || {}
        const list = res.d.data?.find(n => n.name ==='会员权益跳转')?.elementList
        this.setData({
          upRemainUrl:parseTemplate(item, [])?.url,
          rightUrlList: list?.map(n => parseTemplate(n, [])),
        })
      })
    },
    getMallCardUpCondition (){
      Promise.all([getMallExtentionConfig({
        ConfigKey: 'BJGMGradeConfig',
      }), getUpCondition()]).then(([res, res2]) => {
        if(res.m !== 1 || res2.d.bizCode !== 1) {
          return
        }
        const { ConfigValue } = res.d || {}
        const { YearAmount, DayAmount, NextGradeName } = res2.d.data || {}
        const gradeConditionList = JSON.parse(ConfigValue)?.[NextGradeName] || []
        const cardLevel = this.data.userInfo?.CardLevel
        const isInviteLevel = cardLevel === 4 || cardLevel === 5
        let ruleList
        if (isInviteLevel) {
          ruleList = [
            { ConditionTitle: '当日消费', CurrentValue: DayAmount || 0 },
            { ConditionTitle: '年累计消费', CurrentValue: YearAmount || 0 },
          ]
        } else {
          ruleList = gradeConditionList?.map(n => {
            if (n.key === 'day') {
              n.ConditionNumberValue = n.value || 0
              n.CurrentValue = DayAmount || 0
            }
            if(n.key === 'year') {
              n.ConditionNumberValue = n.value || 0
              n.CurrentValue = YearAmount || 0
            }
            n.process = ( n.CurrentValue/ n.ConditionNumberValue * 100)?.toFixed(2)

            return {
              ...n,
              ConditionTitle: n.label,
            }
          })
        }
        this.setData({
          NextMemberCardName: NextGradeName,
          isInviteLevel,
          ruleList,
        })
      })
    },

  },
})

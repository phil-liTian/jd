const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
import {getMemberCardConfig} from '../../extra/apis/custom'
import {getUserAndMallCard2 as getUserAndMallCard} from '../../extra/apis/common'
import {getMallCardUpCondition, getGradeChangeRuleListV2} from '../../extra/apis/user'
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      gold1:'https://i1.mallcoo.cn/sp_mall/6ax5xe64-0953-4cf5-a7d5-665fd8d83564.png',
      gold2:'https://i1.mallcoo.cn/sp_mall/61x7x149-3771-40a6-9343-87b38e124524.png',
      bgold1:'https://i1.mallcoo.cn/sp_mall/65x0x537-54f5-4be0-89f7-f559aa338eee.png',
      bgold2:'https://i1.mallcoo.cn/sp_mall/6bxax8f4-4c38-406f-8b7e-5860688b9ea3.png',
      hgold1:'https://i1.mallcoo.cn/sp_mall/63xex8fd-ef9b-4290-ba5a-04614d295250.png',
      hgold2:'https://i1.mallcoo.cn/sp_mall/61x1xa44-d2be-4b5e-8e81-213ef27a38a0.png',
      cardList:[],
      consumeMoney:'',
      bigCardImg:'',
      GradeName:'',
      NextGradeName:'',
      NextGradeMoney:'',
      GradeConditionList:[],
    },
    getMemberCardConfig () {
      return getMemberCardConfig().then(res => {
        if(res.m !== 1) {
          return
        }
        this.setData({
          cardList: res.d?.map(n => ({
            type: n.CardLevel,
            name: n.Title,
            cardImg: this.showCardImg(n.Title),
          })),
        })
      })
    },
    getUserAndMallCard () {
      getUserAndMallCard().then(res => {
        if(res.m !== 1){
          return
        }
        let info = res.d
        if (info.SyncState !== 2) {
          const {domain, mallId} = getApp().globalData
          var redirect = this.pageUrl
          var obcUrl = `${domain}a/user/${mallId}/obc?redirectUrl=${encodeURIComponent(redirect)}`
          common.goRoutePage(obcUrl, 'redirectTo')
          return
        }
        const {CardTitle: GradeName} = info
        this.setData({
          GradeName,
          bigCardImg:  this.showCardImg(GradeName),
        })

      })
    },
    onLoad () {
      this.getUserAndMallCard()
      this.getMallCardUpCondition()
      Promise.all([this.getMemberCardConfig(), this.getGradeChangeRuleListV2()]).then(() => {
        this.setRuleList()
      })
    },
    getMallCardUpCondition () {
      getMallCardUpCondition().then(res => {
        if(res.m !== 1){
          return
        }
        const {GradeConditionList, NextMemberCardName, GradingGradeConditionList} = res.d || {}
        const gradeRule = GradeConditionList[0] || GradingGradeConditionList[0]
        this.setData({
          NextGradeName: NextMemberCardName,
          NextGradeMoney: Math.max(gradeRule.ConditionNumberValue - gradeRule.CurrentValue, 0),
          consumeMoney: gradeRule.CurrentValue,
        })
      })
    },
    getGradeChangeRuleListV2 () {
      return getGradeChangeRuleListV2().then(res => {
        if(res.m !== 1){
          return
        }
        const {MCGradeChangeRuleList} = res.d || {}
        this.setData({
          MCGradeChangeRuleList,
        })
      })
    },
    strToThousands (str) {
      const num = str?.match(/\d+/)?.[0]
      return (num || 0).toString().replace(/(\d)(?=(?:\d{3})+$)/g, '$1,')
    },
    setRuleList () {
      const {MCGradeChangeRuleList,cardList} = this.data
      try{
        this.setData({
          cardList: cardList.map((n, i) => {
            const {name} = n
            const rule = MCGradeChangeRuleList.find(n => n.MemberCardName === name)
            const upGradeCondition = []
            if(!rule) {
              upGradeCondition.push('注册即享金卡福利')

            }else {
              const {UpgradeList, DownGradeList} = rule

              if(UpgradeList?.length) {
                upGradeCondition.push( `累计消费满${this.strToThousands(UpgradeList[0])}元升级为${n.name}`)
              }
              if(i >= 1) {
                upGradeCondition.push(`累计消费不足${this.strToThousands(DownGradeList[0])}元，降级为${cardList[i - 1].name}`)
              }
            }
            return {
              ...n,
              upGradeCondition,
            }
          }),
        })
      }catch (e) {
        console.log(e)
      }
    },
    showCardImg (GradeName) {
      const images = {
        '金卡': 'https://i1.mallcoo.cn/sp_mall/6ax5xe64-0953-4cf5-a7d5-665fd8d83564.png',
        '铂金卡': 'https://i1.mallcoo.cn/sp_mall/65x0x537-54f5-4be0-89f7-f559aa338eee.png',
        '黑卡': 'https://i1.mallcoo.cn/sp_mall/63xex8fd-ef9b-4290-ba5a-04614d295250.png',
      }
      return images[GradeName]
    },
  })
)

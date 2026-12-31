// components/mc-swiper/mc-swiper.js
import common from '../../../utils/common.js'
import { getCheckBlackCard } from '../../../extra/apis/card/index'
import { getUserAndMallCard2 as getUserAndMallCard } from '../../../extra/apis/common.js'
Component({
  /**
   * 组件的属性列表
   */
  properties: {},

  /**
   * 组件的初始数据
   */
  data: {
    cardList: [],
    cardUpCondition: {},
    noData: true,
    currentCard: {},
    isGloryBlackCard: false,
  },

  /**
   * 组件的方法列表
   */
  methods: {
    async getMemberCardConfig () {
      let data = {
        MallID: getApp().globalData.mallId,
      }
      const userInfo = await getUserAndMallCard()
      console.log('%c ===>', 'font-size:20px;color:#5c5c;', userInfo)
      common.invokeAPI(
        `${getApp().globalData.domain}api/custom/common/GetMemberCardConfig`,
        data,
        {
          successCallback: res => {
            if (res.d) {
              let resData = res.d
              let cardList = []
              let currentLevelIndex = -1
         
              const currentLevel =  userInfo.d.CardLevel
              
              resData.forEach((e, i) => {
              
                if (
                  e.CardLevel ===
                  currentLevel
                ) {
                  this.data.currentCard = e
                  currentLevelIndex = i
                }
                e.Photo = common.formatImgUrl(e.Photo, 96, 58, 0, 80, '_raw')

                cardList.push(e)
              })
              this.setData({
                cardList: cardList,
                currentLevelIndex,
                currentCard: this.data.currentCard,
              })
            }
          },
          errorCallback: res => {
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
            })
          },
        }
      )
    },
    getMallCardUpCondition () {
      let data = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(
        `${getApp().globalData.domain}api/user/User/GetMallCardUpConditionV2`,
        data,
        {
          successCallback: res => {
           
            if (res.d) {
              let cardUpCondition = res.d
              let condition = res.d

              const changeDesc = item => {
                console.log(
                  '%c ===>',
                  'font-size:20px;color:#5c5c;',
                  item.ConditionTitle
                )
                if (item.ConditionTitle === '最近一年累计基础消费积分') {
                  item.ConditionTitle = '1年内还需累计获得'
                  item.unit = '消费积分'
                }
                if (item.ConditionTitle === '今日累计基础消费积分') {
                  item.ConditionTitle = '当天还需累计获得'
                  item.unit = '消费积分'
                }

                if (
                  item.ConditionTitle ===
                  '变为当前等级之日起1年内累计基础消费积分'
                ) {
                  item.ConditionTitle = '卡级有效期内还需累计获得'
                  item.unit = '消费积分'
                }
                if (
                  item.ConditionTitle === '变为当前等级之日起1年内累计到访频次'
                ) {
                  item.ConditionTitle = '卡级有效期内还需累计消费'
                  item.unit = '天'
                }
                if (item.ConditionTitle === '最近一年累计到访频次') {
                  item.ConditionTitle = '1年内还需累计消费'
                  item.unit = '天'
                }
                return item
              }
              let GradeConditionList = condition.GradeConditionList?.map(
                changeDesc
              )
              let GradeConditionListAnd = condition.GradeConditionListAnd?.map(
                n => n.map(changeDesc)
              )
              const upList = GradeConditionList.length ? GradeConditionList : GradeConditionListAnd?.[0] || []
              // let GradingGradeConditionList = condition.GradingGradeConditionList?.map(
              //   changeDesc
              // )
              //   ?.sort(
              //     (n, m) =>
              //       Number(m.ConditionNumberValue) -
              //       Number(n.ConditionNumberValue)
              //   )
              //   ?.slice(0, 1)
              // let GradingGradeConditionListAnd = condition.GradingGradeConditionListAnd?.map(
              //   changeDesc
              // )
              cardUpCondition.ConditionSumValue =
                upList?.[0]?.ConditionNumberValue
              cardUpCondition.CurrentConditionValue =
                upList?.[0]?.CurrentValue

              cardUpCondition.MemberCardName =
                cardUpCondition.NextMemberCardName

              cardUpCondition.nextConditionValue = (
                (cardUpCondition.ConditionSumValue * 100 -
                  cardUpCondition.CurrentConditionValue * 100) /
                100
              ).toFixed(2)

              cardUpCondition.CurrentConditionValue =
                cardUpCondition.CurrentConditionValue

              cardUpCondition.barLength =
                cardUpCondition.ConditionSumValue === 0
                  ? 100
                  : (cardUpCondition.CurrentConditionValue /
                      cardUpCondition.ConditionSumValue) *
                    100

              cardUpCondition.GradeConditionList = upList?.map(
                n => ({
                  ...n,
                  nextConditionValue: Math.max(parseFloat(
                    Math.max(
                      0,
                      n.ConditionNumberValue - n.CurrentValue
                    ).toFixed(2)
                  ), 0),
                })
              )
             
              this.setData({
                canUp: cardUpCondition.GradeConditionList?.every(
                  n => n.ProgressRate === 360
                ) && cardUpCondition.GradeConditionListAnd?.every(
                  group => group.every(n => n.ProgressRate === 360)
                ),
                GradeConditionList: cardUpCondition.GradeConditionList,
                noData: false,
                cardUpCondition,
              })
            }
            this.getMemberCardConfig()
          },
          errorCallback: res => {
            this.setData({
              noData: true,
            })
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
            })
            this.getMemberCardConfig()
          },
        }
      )
    },
    async getCheckBlackCard () {
      const res = await getCheckBlackCard()
      this.setData({
        isGloryBlackCard: res?.d?.IsGloryBlackCard || false,
      })
    },
  },

  ready () {
    this.getMallCardUpCondition()
    this.getCheckBlackCard()
  },
})

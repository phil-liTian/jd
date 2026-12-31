import commonBehavior from '../commonBehavior'
import common from '../../../utils/common'
import { getUserAndMallCard, getModulesByName } from '../../apis/common'

function setUrl () {
  const { domain, mallId } = getApp().globalData
  return {
    infoUrl: `${domain}a/user/${mallId}/info`,
    cardInfoUrl:`${domain}a/user/${mallId}/cardinfo`,
  }
}

Component({
  behaviors: [commonBehavior],
  /**
   * 组件的属性列表
   */
  properties: {
    hasGetLoginStatus: {
      type: Boolean,
      value: false,
      observer: 'init',
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    userInfo: {},
    ...setUrl(),
    MemberCardConfigs:[],
    isLogin: false,
    percent:0,
    upGradeDesc:'',
  },
  ready () {},
  /**
   * 组件的方法列表
   */
  methods: {
    gotoLogin () {
      common.goAuthPage()
    },

    init () {
      const isLogin = common.isLogin()
      this.setData({
        isLogin,
      })
      if (isLogin) {
        this.getUserInfo()
       
      }
    },
    async getMemberConfig () {
      const params = {
        MallID:getApp().globalData.mallId,
      }
      const {userInfo:{CardLevel}} = this.data
      console.log('CardLevel',CardLevel)
      if (CardLevel === 1) {
        this.setData({
          upGradeDesc:'任意消费并成功积分，即可升级成为尚悦银卡，解锁更多礼遇',
          percent:0,
        })
      } else if (CardLevel === 3){
        let upGradeValue = 0
        const postData = {
          MallID:getApp().globalData.mallId,
        }
        const {d} = await common.invokeAPI(`${getApp().globalData.domain}api/user/User/GetMallCardUpCondition`,postData)
        const GradeConditionList = d.GradeConditionList
        if (GradeConditionList) {
          const max = Math.max.apply(
            Math,
            GradeConditionList.map(function (o) {
              return o.ConditionNumberValue
            })
          )
          const index = GradeConditionList.findIndex(ele => ele.ConditionNumberValue == max)
          const ConditionNumberValue = GradeConditionList[index].ConditionNumberValue // 条件金额
          const CurrentValue = GradeConditionList[index].CurrentValue // 消费金额
          upGradeValue = parseFloat((ConditionNumberValue - CurrentValue).toFixed(2))

          const basicPercent = 34
          const addPercent = Math.min(parseInt(CurrentValue / ConditionNumberValue * 100 * 0.28), 28)
          const percent = basicPercent + addPercent
          this.setData({
            upGradeDesc:`再消费${upGradeValue < 0 ? '一笔' :`${upGradeValue}元`}可升级成为尚悦会金卡，解锁更多礼遇`,
            percent,
          })
        }
       
      } else if (CardLevel === 5){
        this.setData({
          upGradeDesc:'1年内累计消费满200,000元，即有机会受邀成为至尊会，解锁更多礼遇',
          percent:62,
        })
      } else if (CardLevel === 7 || CardLevel === 9){
        this.setData({
          upGradeDesc:'邀约加入至尊会之日起，1年内累计消费达200,000元即可保级',
          percent:100,
        })
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/common/GetMemberCardConfig`,params,{
        successCallback:res => {
          console.log('卡等级',res)
          let MemberCardConfigs = res.d.slice(0,4)
            this.setData({
              MemberCardConfigs,
            })
        },
      })
    },
    getUserInfo () {
      getUserAndMallCard().then(res => {
        if (!res.d) {
          return
        }
        this.setData({
          userInfo: res.d,
        })
        this.getMemberConfig()
        // this.getCardUpcondition()

      })
    },
    refreshMember () {
      this.getUserInfo()
    },
  },
})

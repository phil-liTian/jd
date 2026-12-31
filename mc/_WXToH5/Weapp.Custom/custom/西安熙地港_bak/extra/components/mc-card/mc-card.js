// components/mc-swiper/mc-swiper.js
import common from '../../../utils/common.js'
import { getCheckBlackCard } from '../../../extra/apis/card/index'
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
    getMemberCardConfig () {
      let data = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/common/GetMemberCardConfig`, data, {
        successCallback: res => {
          if (res.d) {
            let resData = res.d
            let cardList = []
            resData.forEach(e => {
              console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', e.CardLevel,this.data.cardUpCondition?.CurrentMemberCardLevel)
              if (e.CardLevel === this.data.cardUpCondition?.CurrentMemberCardLevel) {
                this.data.currentCard = e
              }
              e.Photo = common.formatImgUrl(e.Photo, 96, 58, 0, 80, '_raw')
              if (e.CardLevel !== 4) {
                cardList.push(e)
              }
            })
            this.setData({
              cardList: cardList,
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
      })
    },
    getMallCardUpCondition () {
      let data = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/common/GetMallCardUpCondition`, data, {
        successCallback: res => {
          if (res.d) {
            let cardUpCondition = res.d
            cardUpCondition.nextConditionValue = ((cardUpCondition.ConditionSumValue*100 - cardUpCondition.CurrentConditionValue*100)/100).toFixed(2)
            cardUpCondition.CurrentConditionValue = cardUpCondition.CurrentConditionValue

            cardUpCondition.barLength = (cardUpCondition.CurrentConditionValue / cardUpCondition.ConditionSumValue) * 100
            this.setData({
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
      })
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

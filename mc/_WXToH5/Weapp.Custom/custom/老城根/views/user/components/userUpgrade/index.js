import commonBehavior from '../../../../extra/components/commonBehavior'
import {getUserAndMallCard2} from '../../../../extra/apis/common'
import {getUserExpiredBonus,getUpConditionInfo} from '../../../../extra/apis/user'
import {getPageUrl} from '../../../../extra/extraUtils/extraUtils'
import getDataByTemplate from '../../../../extra/extraUtils/getDataByTemplate2'
Component({
  behaviors: [commonBehavior],
  properties: {
    isLogin: {
      type: Boolean,
    },
  },
  data: {
    ...getPageUrl([
      {pre:'user', name: 'right', next: 'Right/Privilege'},
    ]),
  },
  observers: {
    isLogin (value) {
      if(value) {
        this.setConfig()
        this.getUserExpiredBonus()
        this.getUpConditionInfo()
      }
    },
  },
  methods: {
    setConfig () {
      this.getConfig()
      Promise.all([this.getUserAndMallCard(), this.getCardListConfig()]).then(() => {
        const {CardTitle} = this.data.userInfo
        console.log(this.data)
        const {cardList} = this.data
        const item = cardList.find(item => item.name === CardTitle)
        this.setData({
          cardConfig: item,
        })
      })
    },
    getCardListConfig (){
      return getDataByTemplate('lcgUserCenterConfig', 'cardListConfig', ['cardImage', 'level']).then(res => {
        console.log(res)
        if(res.show) {
          this.data.cardList = res.list
          this.setData({
            cardList: res.list,
          })
        }
      })
    },
    getConfig () {
      return getDataByTemplate('lcgUserCenterConfig', 'otherConfig', ['clearPointTextColor']).then(res => {
        if (res.show) {
          this.setData({
            clearPointTextColor: res.list?.[0]?.clearPointTextColor,
          })
        }
      })
    },
    getUpConditionInfo () {
      getUpConditionInfo().then(res => {
        if(res.d.bizCode !== 1) {
          return
        }
        const { data: { next_level_amount: nextAmount, addamount, ...rest } } = res.d || {}
        let process = 0 
        if (rest.original_level_name === '黑金卡') { 
          const blackGoldenValue = 15000
          process = addamount / blackGoldenValue * 100
          this.setData({
            isBlackGolden: true,
            blackGoldenValue,
          })
        }

        this.setData({
          upConditionInfo: {
            ...rest,
            nextAmount,
            addamount: parseInt(addamount),
            process:  Math.min(process || (addamount > nextAmount ? 100: addamount/nextAmount * 100), 100),
          },
        })
      })
    },
    getUserExpiredBonus () {
      return getUserExpiredBonus().then(res => {
        if (res?.d?.ExpiredBounsTips) {
          this.setData({
            expiredBounsTips: res.d.ExpiredBounsTips?.replace(' 00:00:00', ''),
          })
        }
      })
    },
    showCardNo () {
      this.triggerEvent('show')
    },
    getUserAndMallCard (){
      return getUserAndMallCard2().then(res => {
        if(res.m !== 1) {
          return
        }
        this.data.userInfo = res.d
        this.setData({
          userInfo: res.d,
        })
      })
    },
  },
})

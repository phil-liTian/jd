import master from '../../../utils/app/master'
import common from '../../../utils/common'
import {getMallCard} from '../../../extra/apis/userApi'
import {getDeductionMallRule} from './api'
Page(master.build({
  data: {
    cardList: [],
  },
  openQrcode () {
    this.selectComponent('#memberQrcode').openQrcode()
  },
  autologinCallback () { 
    if (common.isLogin()) {
      Promise.all([getMallCard(), this.getDeductionMallRule()]).then(res => {
        this.setCardRule(res)
      })
    } else { 
      this.getDeductionMallRule().then(res => { 
        this.setCardRule([null, res])
      })
    }
  },
  onLoad () {
    this.setData({
      activityId: this.options.id,
    })
  },

  setCardRule ([cardRes]) {
    const { CardLevel } = cardRes?.d || {}
    const {configs: {cardRules}} = this.data
    this.setData({
      cardRule: cardRules.find(n => n.cardLevel === CardLevel) || cardRules[0],
    })
  },
  getDeductionMallRule () {
    return getDeductionMallRule({
      id: this.options.id,
    }).then(res => {
      if(res.d.bizCode !== 1) {
        return
      }
      const {activityEnd,activityBegin,weekDays,availableTimeBegin,availableTimeEnd,...rest} = res.d.data
      const weekDayStrs = ['周日', '周一', '周二', '周三', '周四', '周五', '周六','周日']
      this.setData({
        configs: {
          ...rest,
          weekDays: weekDays.map(n => weekDayStrs[n]),
          activityEnd: common.dateFormat(activityEnd.replace(/-/g, '/'), 'yyyy年MM月dd日'),
          activityBegin: common.dateFormat(activityBegin.replace(/-/g, '/'), 'yyyy年MM月dd日'),
          availableTimeBegin: availableTimeBegin?.substring(0, 5) || '',
          availableTimeEnd: availableTimeEnd?.substring(0, 5) || '',
        },

      })
    })
  },

}))

import commonBehaviors from '../../../../extra/components/commonBehavior'
import style from '../../behavirs/style'
import { exchangeFund } from '../../apis/index'
import common from '../../../../utils/common'
Component({
  behaviors: [commonBehaviors, style],
  properties: {
    show: {
      type: Boolean,
    },

  },
  data: {
    grade: 1,
    max: 1,
    count: 1,
    min: 1,
    mallId: getApp().globalData.mallId,
  },
  ready () {
    this.getUserEnergyInfo()
    this.getThemeConfig(1)
    Promise.all([this.getConfig(), this.getUserEnergyInfo()]).then(() => {
      const { otherConfig: { unitFundEnergy: unitEnergy, unitFund ,fundDes}, userInfo: { remainingEnergyValue } } = this.data
      const grade = unitEnergy / unitFund
      this.setData({
        fundDes,
        max: parseInt(remainingEnergyValue / unitEnergy) * unitEnergy,
        grade: grade,
        min: 0,
        count: unitEnergy,
        exchangeCount: Math.floor(unitFund),
      })

    })
  },
  observers: {
    show (value) {
      if(value) {
        this.getUserEnergyInfo()
      }
    },
  },
  methods: {
    showMoreDesc () { 
      this.setData({
        showMore: !this.data.showMore,
      })
    },
    close () {
      this.triggerEvent('close')
    },
    changeHandler ({ detail: { count } }) {
      const { grade } = this.data
      if (count === this.data.count) {
        return
      }
      this.setData({
        count: count,
        exchangeCount: Math.floor(count/grade),
      })
    },
    confirmHandler () {
      const { grade, count } = this.data
      if (count % grade > 0) { 
        this.setData({
          count: Math.floor(count / grade) * grade,
          exchangeCount: Math.floor(count/grade),
        })
        common.showToast(`请输入${grade}整数倍`)
        return
      }
    },
    confirmExchange () {
      if (this.data.count === 0) { 
        return
      }
      exchangeFund({
        energyValue: this.data.count,
      }).then(res => {
        if (res.bizCode !== 1) {
          return
        }
        this.close()
        this.triggerEvent('success')
      })
    },
  },
})

import commonBehaviors from '../../../../extra/components/commonBehavior'
import style from '../../behavirs/style'
import { exchangeBonus } from '../../apis/index'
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
  },
  ready () {
    this.getUserEnergyInfo()
    this.getThemeConfig(1)
    Promise.all([this.getConfig(), this.getUserEnergyInfo()]).then(() => {
      const { otherConfig: { unitEnergy }, userInfo: { remainingEnergyValue } } = this.data
      this.setData({
        max: parseInt(remainingEnergyValue / unitEnergy),
        grade: unitEnergy,
        min: unitEnergy,
        count: unitEnergy,
      }, () => {
        console.log(this.data)
      })

    })
  
  },
  methods: {
    close () {
      this.triggerEvent('close')
    },
    changeHandler ({ detail: { count } }) {
      if (count === this.data.count) {
        return
      }
      this.setData({
        getBonus: count * this.data.grade,
        count: count,
      })
    },
    blurHandler ({detail: {count}}) {
      const { grade } = this.data
      this.setData({
        count: Math.floor(count / grade),
      })
    },
    confirmExchange () {
      exchangeBonus({
        energyValue: this.data.count,
      }).then(res => {
        if (res.bizCode !== 1) {
          return
        }
        this.close()
        common.showToast('兑换成功')
      })
    },
  },
})

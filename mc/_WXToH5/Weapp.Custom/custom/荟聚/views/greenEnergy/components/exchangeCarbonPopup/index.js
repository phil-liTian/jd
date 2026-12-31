import commonBehaviors from '../../../../extra/components/commonBehavior'
import style from '../../behavirs/style'
import { exchangeCarbon } from '../../apis/index'
import { getPageUrl } from '../../../../extra/extraUtils/extraUtils'

Component({
  behaviors: [commonBehaviors, style],
  properties: {
    show: {
      type: Boolean,
    },

  },
  data: {
    grade: 1,
    exchangeCount: '0.20',
    count: 1,
    isSuccess:  false,
    ...getPageUrl([
      {
        pre: 'custom',
        next: 'greenEnergyExchangeRecord',
        name: 'donationRecord',
      },
    ]),
  },
  ready () {
    this.getThemeConfig(1)
    this.getConfig()
  },
  observers: {
    show (value) {
      if(value) {
        this.getUserEnergyInfo()
      }
    },
    count (value) {
      this.setData({
        exchangeCount: (value/5).toFixed(2),
      })
    },
  },
  methods: {
    close () {
      this.setData({
        isSuccess: false,
      })
      this.triggerEvent('close')
    },
    changeHandler ({ detail: { count }}) {
      if (count === '') {
        this.setData({
          count,
        })
        return
      }
      if (count === this.data.count) {
        return
      }
      this.setData({
        count,
      })
    },
    confirmExchange () {
      const {count} = this.data
      exchangeCarbon({
        energyValue: count,
      }).then(res => {
        if(res.bizCode !== 1) {
          return
        }
        this.setData({
          isSuccess: true,
          exchangeValue: res.data,
        })
      })
    },
  },
})

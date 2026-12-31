import { getBonusGuideConfig } from '../../../../../extra/apis/custom'

Component({
  properties: {
    guideModalShowType: {
      type: String,
    },
  },
  data: {
    jifen: '',
    PhotoBonus: '',
    ScanBonus: '',
  },
  ready() {
    this.setData({
      jifen: getApp().globalData.jifen,
    })

    this.getBonusGuideConfig()
  },
  methods: {
    getBonusGuideConfig() {
      getBonusGuideConfig().then(res => {
        console.log('%c ===>', 'font-size:20px;color:#5c5c;', res)
        if (res.d) {
          this.setData({
            ...res.d,
          })
        }
      })
    },
  },
})

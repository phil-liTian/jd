const master = require('../../../utils/app/master.js')
import { getGreenConventionShop } from '../../../extra/apis/greenEnergy/greenEnergy'
import pageBehaviors from '../../../extra/behaviors/pageBehaviors'
Page(
  master.build({
    behaviors: [pageBehaviors],
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
    },
    onLoad() {
      this.init()
    },
    async init() {
      return await this.getDetail()
    },
    async getDetail() {
      return await getGreenConventionShop({
        id: this.options.id,
      }).then(res => {
        if (!res.d.data) {
          return
        }
        this.setData({
          detail: res.d.data,
        })
      })
    },
  }),
)

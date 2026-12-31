import commonBehavior from '../commonBehavior'
import { getUserCenterComponentConfig } from '../../apis/home'
Component({
  behaviors: [commonBehavior],
  /**
   * 组件的属性列表
   */
  properties: {},
  data: { gradeConditionList: [] },
  ready() {
    const { domain, mallId } = getApp().globalData
    this.setData({
      quanUrl: `${domain}a/coupon/${mallId}`,
    })
    this.getUserCenterComponentConfig()
  },
  methods: {
    getUserCenterComponentConfig() {
      getUserCenterComponentConfig().then(res => {
        if (res.d.data) {
          const list = res.d.data.icons || []
          this.setData({
            list,
          })
        }
      })
    },
  },
})

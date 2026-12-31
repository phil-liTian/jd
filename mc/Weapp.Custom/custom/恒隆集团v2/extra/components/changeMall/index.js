import commonBehavior from '../commonBehavior'
import { getCurrentMall } from '../../extraUtils/getMall'
Component({
  behaviors: [commonBehavior],
  properties: {
  },
  data: {
    ...(function () {
      const { statusBarHeight, mallId, domain } = getApp().globalData
      return {
        showStickBlock: false,
        mallName: '',
        chooseMallUrl: `${domain}a/home/${mallId}/chooseMall/index`,
        navigationBarHeight: statusBarHeight + 44,
      }
    })(),
  },
  pageLifetimes: {
    async show() {
      const item = await getCurrentMall()
      this.setData({
        mallName: item?.MallName,
      })
    },
  },
  methods: {
  },
})

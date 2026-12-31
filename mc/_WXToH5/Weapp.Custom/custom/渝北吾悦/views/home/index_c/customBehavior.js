import commonBehavior from '../../../extra/components/commonBehavior'
import { getHomeComponentConfigByMallID } from '../../../extra/apis/home'

module.exports = Behavior({
  commonBehavior: [commonBehavior],
  data: {
    componentsData: [],
  },
  methods: {
    setShowStatus (e) {
      const {type} = e.currentTarget.dataset
      this.setData({
        [`${type}Show`] : e.detail,
      })
    },
    customOnShow () {
      this.getHomeComponentConfigByMallID()
    },
    getHomeComponentConfigByMallID () {
      getHomeComponentConfigByMallID().then(res => {
        if (!res.d) {
          return
        }
        res.d?.data?.forEach(n => {
          this.setData({
            [`componentsData[${n.componentType - 1}]`]: n,
          })
        })
      })
    },
  },
})

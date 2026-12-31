import master from '../../../utils/app/master'
import styleBehavior from '../behavirs/style'
import { getActivityGuide } from '../apis/index'

Page(master.build({
  behaviors: [styleBehavior],
  data: {
  
  },

  onLoad () {
    this.getThemeConfig(1)
    getActivityGuide().then(res => {
      this.setData({
        activityGuide: res.data,
      })
    })
  },
}))

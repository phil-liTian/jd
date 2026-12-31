import master from '../../../utils/app/master'
import { getActivityConfig  } from '../detail/apis'
Page(master.build({
  onLoad () {
    getActivityConfig().then(res => {
      this.setData({
        rule: res.data,
      })
    })
  },
}))

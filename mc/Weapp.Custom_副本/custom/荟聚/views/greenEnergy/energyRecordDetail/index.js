import master from '../../../utils/app/master'
import styleBehavior from '../behavirs/style'
import { getUserEnergyDetail} from '../apis/index'
import { getMall} from '../../../extra/apis/common'
Page(master.build({
  behaviors: [styleBehavior],
  data: {
   
    ...(function () {
      return {
      }
    }()),
  },
  onLoad () {
    this.getThemeConfig()
    this.getUserEnergyDetail()
    this.getMall()
  },
  getMall () {
    getMall().then(res => { 
      this.setData({
        mallInfo: res.d,
      })
    })
  },
  getUserEnergyDetail () {
    getUserEnergyDetail({
      id: this.options.id,
    }).then(res => { 
      if (res.bizCode !== 1) { 
        return
      }
      this.setData({
        detail: res.data,
      })
    })
  },
}))

import master from '../../../utils/app/master'
import common from '../../../utils/common'
import { goBack } from '../../../extra/extraUtils/extraUtils'
import { getUserInfo } from '../../../extra/apis/user'

Page(master.build({
  data: {
    ...(function () {
      return {
      }
    }()),
  },
  onLoad ({ type, result }) {
    this.setData({
      type, result,
    })
    getUserInfo().then(res => {
      if(res.d) {
        const mobile = String(res.d.Mobile || '')
        this.setData({
          mobile: `${mobile.substring(0, 4)}****${mobile.substring(8)}`,
        })
      }
    })
  },
  goHome () {
    common.goHomePage()
  },
  goBack () {
    goBack()
  },
}))
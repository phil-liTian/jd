const master = require('../../../utils/app/master.js')
import {getUserAgreementConfig} from './api'
Page(master.build({
  data: {
  },
  onLoad () {
    this.getUserAgreementConfig()
  },
  getUserAgreementConfig () {
    getUserAgreementConfig().then(res => {
      if(!res.d) {
        return
      }
      this.setData({
        userAgreementList: res.d.CustomUserAgreementList,
      })
    })
  },
}))

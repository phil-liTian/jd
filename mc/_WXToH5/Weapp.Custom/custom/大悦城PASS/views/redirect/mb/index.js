import master from '../../../utils/app/master'
import common from '../../../utils/common'
import {netEaseBill} from '../../../extra/apis/customV3'
Page(master.build({
  data: {
  },
  async onLoad () {
    if(!common.isLogin()) {
      common.goAuthPage(this.getCurrentPageUrl(), '', '', 'redirectTo')
      return
    }
    const res = await netEaseBill()
    if(res.m !== 1) {
      return
    }
    const url = `${res.d}${res.d.includes('?') ? '&' : '?'}${common.objToQueryString(this.options)}`
    common.goRoutePage(url, 'redirectTo', false)
  },
  
  getCurrentPageUrl () {
    const {domain, mallId} = getApp().globalData
    return this.pageUrl || `${domain}a/custom/${mallId}/setMobileRedirect?${common.objToQueryString(this.options)}`
  },
}))

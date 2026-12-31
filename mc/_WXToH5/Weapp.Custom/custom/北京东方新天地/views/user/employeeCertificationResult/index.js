import master from '../../../utils/app/master'
import common from '../../../utils/common'
import { applyHJEmployeeResult } from '../../../extra/apis/employeeCertification'
import { goBack, getPageUrl } from '../../../extra/extraUtils/extraUtils'

Page(master.build({
  data: {
    ...(function () {
      return {
        status: 0,
      }
    }()),
    ...getPageUrl([{
      pre: 'custom',
      next: 'employeeCertification',
      name: 'certification',
    }]),
  },
  onLoad () {
    applyHJEmployeeResult().then(res => {
      if(res.bizCode !== 1){
        return
      }
      this.setData({
        detail: res.data,
      })
    })
  },
  goBack () {
    goBack()
  },
  reCertification () {
    common.goRoutePage(`${this.data.certificationUrl}?isRe=1`, 'redirectTo')
  },
}))
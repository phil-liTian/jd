import master from '../../../utils/app/master'
import {visaValidate} from '../../../extra/apis/customV3'
import { goBack } from '../../../extra/extraUtils/extraUtils.js'
Page(master.build({
  onLoad () {
    visaValidate().then(res => {
      const {validateUrl} = res.d.data
      this.gotoPage({
        currentTarget: {
          dataset: {
            url: validateUrl,
            routetype: 'redirectTo',
          },
        },
      })

    }).catch(() => {
      setTimeout(() => {
        goBack()
      }, 2500)
    })
  },
}))

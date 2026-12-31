import {goBack} from '../../../extra/extraUtils/extraUtils'
const master = require('../../../utils/app/master')
const common = require('../../../utils/common')
import {realNameStatus, realNameVerify} from '../../../extra/apis/realName'
import {getUserAndMallCard2} from '../../../extra/apis/common'

Page(
  master.build({
    data: {
      showSuccess: false,
    },
    inputHandler ({currentTarget: {dataset: {name}}, detail: {value}}) {
      this.setData({
        [name]: value,
      })
    },
    onLoad () {
      this.realNameStatus()
      this.getMallCardPromise = getUserAndMallCard2()
    },
    closeAndBack () {
      this.setData({
        showSuccessPopup: false,
      })
      goBack()
    },
    submit () {
      const {name,cardId} = this.data
      if(!name) {
        common.showToast('请输入真实姓名')
        return
      }
      if(!cardId) {
        common.showToast('请输入身份证号码')
        return
      }
      if(this.data.isLoading) {
        return
      }
      this.data.isLoading = true
      realNameVerify({
        idCard: cardId,
        name: name,
      }).then(res => {
        this.data.isLoading = false
        if (res.d.bizCode !== 1) {
          return
        }
        if (res.d.data) {
          this.setData({
            showSuccess: true,
          })
        }
      }).catch(() => {
        this.data.isLoading = false
      })
    },
    realNameStatus () {
      realNameStatus().then(res => {
        if (res.d.bizCode !== 1) {
          return
        }
        if (res.d.data) {
          this.setData({
            showSuccessPopup: true,
            showSuccess: true,
            name: res.d.Name,
            cardId: 'xxxxxxxxxxxxxxxxxx',
          })
        }
      })
    },
  })
)

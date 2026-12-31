const master = require('../../../utils/app/master')
const common = require('../../../utils/common')
import {isPassIdCheck, getIdCheck} from '../../../extra/apis/realName'
import {getUserAndMallCard2} from '../../../extra/apis/common'
const RSA = require('./jsencrypt.min')
import key from './key'
const jsEncrypt = new RSA()
jsEncrypt.setPublicKey(key)
Page(
  master.build({
    inputHandler ({currentTarget: {dataset: {name}}, detail: {value}}) {
      this.setData({
        [name]: value,
      })
    },
    onLoad () {
      this.isPassIdCheck()
      this.getMallCardPromise = getUserAndMallCard2()
    },
    closeAndBack () {
      this.setData({
        showSuccessPopup: false,
      })
      // goBack()
    },
    async submit () {
      const {name,cardId} = this.data
      if(!name) {
        common.showToast('请输入真实姓名')
        return
      }
      if(!cardId) {
        common.showToast('请输入身份证号码')
        return
      }
      const userRes = await this.getMallCardPromise
      getIdCheck({
        CardNo: userRes.d.CardNo,
        IdCard: jsEncrypt.encrypt(cardId),
        Name: jsEncrypt.encrypt(name),
        checkMember: true,
      }).then(() => {
        this.isPassIdCheck()
      })
    },
    isPassIdCheck () {
      isPassIdCheck().then(res => {
        if (res.m !== 1) {
          return
        }
        if (res.d.IsPass || res.d?.d?.IsPass) {
          const userName = res.d.Name || res.d?.d?.Name || ''
          this.setData({
            showSuccessPopup: true,
            showSuccess: true,
            name: userName,
            cardId: '******************',
          })
        }
      })
    },
  })
)

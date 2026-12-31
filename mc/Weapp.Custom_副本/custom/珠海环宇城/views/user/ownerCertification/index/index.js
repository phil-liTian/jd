import master from '../../../../utils/app/master'
import common from '../../../../utils/common'
import {verifyOwner, sendSmSOwnerCode} from '../apis/index'
import {getPageUrl} from '../../../../extra/extraUtils/extraUtils'
Page(master.build({
  data: {
    ...getPageUrl([
      {pre:'custom', next: 'ownerCertification/toGetGift', name: 'toGetGift'},
      {pre:'custom', next: 'ownerCertification/giftReceived', name: 'giftReceived'},
    ]),
  },
  verifyOwner (params = {}, showError) {
    return verifyOwner(params, showError).then(res => {
      if(res.d.bizCode === 1) {
        common.goRoutePage(`${this.data.toGetGiftUrl}?roomId=${res.d.data.roomId}`,'redirectTo')
      }else if(res.d.bizCode === 10002) {
        common.goRoutePage(this.data.giftReceivedUrl,'redirectTo')
      }
    })
  },
  getCode () {
    const { mobile } = this.data
    if (!/1\d{10}/.test(mobile)) {
      common.showToast('请输入正确的手机号')
      return
    }
    this.setCountDown(60)
    sendSmSOwnerCode({
      Mobile: mobile,
    }).then(res => {
      if (res.d.bizCode !== 1) {
        return
      }
      this.setCountDown(60)
    })
  },
  setCountDown (countDown) {
    this.setData({
      countDown,
    })
    this.data.timer = setTimeout(() => {
      if (countDown > 0) {
        this.setCountDown(countDown - 1)
      }
    }, 1000)
  },
  inputHandler ({ detail: { value }, currentTarget: { dataset: { name } } }) {
    this.setData({
      [name]: value,
    })
  },
  async goLogin () {
    const {code, mobile} = this.data
    if(this.data.isLoading) {
      return
    }
    this.data.isLoading = true
    try{
      await this.verifyOwner({
        Code: code,
        Mobile: mobile,
      }, true)
    }catch(e) {
    }
    this.data.isLoading = false
  },
}))

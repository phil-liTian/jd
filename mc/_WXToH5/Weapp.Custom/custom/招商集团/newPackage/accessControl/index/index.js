import master from '../../../utils/app/master'
import common from '../../../utils/common'
import {goBack, getPageUrl} from '../../../extra/extraUtils/extraUtils'
import {getDoorConfig,openDoor,getDoorPopup} from '../../../extra/apis/accessControl'
Page(master.build({
  data: {
    step: 1,
    showDoorPopup: false,
    doorPopup: null,
    ...getPageUrl([
      {name: 'record',pre: 'custom', next: 'accessControl/record'},
    ]),
  },
  onLoad () {
    this.getConfig()
  },
  getConfig () {
    getDoorConfig({
      ConfigId: this.options.id,
    }).then(res => {
      this.setData({
        config: res.d.data,
      })
    })
  },
  changeAuth () {
    if(!this.data.isRead) {
      common.showToast('请先完成协议阅读')
      return
    }
    this.setData({
      isAuth: !this.data.isAuth,
    })
  },
  goBack () {
    goBack()
  },
  showProtocol () {
    this.setData({
      isShowProtocol: true,
    })
  },
  hidePopup () {
    this.setData({
      isShowProtocol: false,
      isRead: true,
    })
  },
  openDoor () {
    const {isAuth, config} = this.data
    if(!isAuth) {
      common.showToast(`请先授权${config?.AgreementTitle}`)
      return
    }
    openDoor({
      ConfigId: this.options.id,
    }).then((res) => {
      if(res.d.bizCode !== 1) {
        return
      }
      this.setData({
        step: 2,
      })
      this.fetchDoorPopup()
    })
  },
  fetchDoorPopup () {
    getDoorPopup({
      ConfigId: this.options.id,
    }).then(res => {
      if (res.d.data?.PopupImageUrl) {
        this.setData({
          doorPopup: res.d.data,
          showDoorPopup: true,
        })
      }
    })
  },
  closeDoorPopup () {
    this.setData({ showDoorPopup: false })
  },
  handleDoorPopupTap () {
    const {doorPopup} = this.data
    this.setData({ showDoorPopup: false })
    if (doorPopup?.PopupRedirectUrl) {
      common.goRoutePage(doorPopup.PopupRedirectUrl)
    }
  },
}))

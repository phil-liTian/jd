import commonBehavior from '../commonBehavior'
import common from '../../../utils/common'
import getDataByTemplate from '../../extraUtils/getDataByTemplate2'

Component({
  behaviors: [commonBehavior],
  properties: {
    redirectUrl: {
      type: String,
    },
  },
  data: {
    isAuth: false,
    showRealNamePop: false,
  },
  ready () {
    this.getRealNameConfigs()
  },
  methods: {
    showPopup () {
      this.setData({
        showRealNamePop: true,
      })
    },
    authHandler () {
      this.setData({
        isAuth: !this.data.isAuth,
      })
    },
    confirmSelectHandler () {
      if (!this.data.isAuth) {
        common.showToast('请先阅读并同意以上全部内容')
        return
      }
      this.setData({
        showRealNamePop: false,
      })
      const { mallId, domain } = getApp().globalData
      common.goRoutePage(
        `${domain}a/user/${mallId}/cardinfo?type=realname&cu=${this.data.redirectUrl}`
      )
    },
    closePopupHandler () {
      this.setData({
        showRealNamePop: false,
      })
      this.triggerEvent('close')
    },
    getRealNameConfigs () {
      getDataByTemplate('realNameConfig', 'configs', ['rule']).then(res => {
        this.setData({
          rule: res.list[0]?.rule,
        })
      })
    },
  },
})

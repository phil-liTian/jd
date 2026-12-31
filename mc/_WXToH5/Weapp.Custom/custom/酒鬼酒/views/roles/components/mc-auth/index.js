import common from '../../../../utils/common.js'
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    pagedata: {
      type: Object,
      default: {},
      observer: function (newValue) {
        this.setData({
          udata: newValue,
        })
      },
      immediate: true,
    },
    agreementType: {
      type: String,
      default: '1',
      observer: function (newValue) {
        this.getprotocal(newValue)
      },
      immediate: true,
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    idtypes: [
      { ID: 1, Name: '身份证' },
    ],
    agreetxt: {
      title: '',
      content: '',
    },
    DialogContent: {
      tit: '',
      cancleBtn: '',
      confirmBtn: '知道了',
      isShowBottomBtn: true,
    },
    agreebox: false,
    isdisabled: true,
    credentialInfo: {
      idtype: '身份证',
      type: 1,
    },
    confirmComDataShow: false,
    isInfopop: false,
    isAuth: false,

  },
  pageLifetimes: {
    show() {
      this.getuserdata()
      this.getCookieData()
    },
  },
  methods: {
    hidecardpop() {
      this.setData({
        isInfopop: false,
      })
    },
    openprotal() {
      this.setData({
        isInfopop: true,
      })
    },
    submittap: common.throttle(function () {
      if (this.data.isdisabled) {
        return false
      }
      if (!this.data.agreebox) {
        common.showToast('请先阅读《酉无忌品牌私定官服务协议》')
      } else {
        this.veriAuth()
      }

    }),
    veriAuth() {
      const val1 = this.data.credentialInfo.name || ''
      if (!val1) {
        common.showToast('请输入真实姓名')
        return false
      } else if (common.isSpecialChars(val1)) {
        common.showToast('不能输入含有特殊字符的姓名')
        return false
      }
      if (common.isNullOrEmpty(this.data.credentialInfo.idtype || '')) {
        common.showToast('请选择您的证件类型')
        return false
      }
      const val3 = this.data.credentialInfo.idNbr || ''
      if (!common.isNullOrEmpty(val3)) {
        if (!common.isCardNo(val3)) {
          // 是内陆身份证
          common.showToast('您的身份证格式不正确')
          return false
        }
      } else {
        common.showToast('请输入身份证号')
        return false
      }
      this.setData({
        isdisabled: false,
      })
      // 将输入信息存入cookie
      common.setCookie('_InfoName', val1)
      common.setCookie('_InfoType', this.data.credentialInfo.idtype || '')
      common.setCookie('_InfoNbr', val3)
      this.triggerEvent('submitClick', {
        name: this.data.credentialInfo.name,
        idNbr: this.data.credentialInfo.idNbr,
        type: this.data.isAuth ? '1' : this.data.credentialInfo.type,
      })
    },
    getprotocal(type) {
      let url = `${getApp().globalData.domain}api/distribution/userAgreement/detail`
      common.invokeAPI(
        url,
        { projectId: getApp().globalData.mallId, type },// :this.data. 8 },
        {
          successCallback: res => {
            if (res?.d?.bizCode === 1 && res?.d?.data) {
              this.setData({
                ['DialogContent.tit']: res.d.data.title,
                ['agreetxt.content']: res.d.data.content,
              })
            }
          },
        }
      )
    },
    // 勾选同意协议
    checkagree() {
      this.setData({
        agreebox: !this.data.agreebox,
      })
      this.checkBtn()

    },
    checkBtn() {
      let isdisabled = false
      // 如果用户已实名认证则自动读取信息，勾选协议后按钮高亮
      if (((this.data.credentialInfo.name && this.data.credentialInfo.idtype && this.data.credentialInfo.idNbr) || this.data.isAuth) && this.data.agreebox) {
        isdisabled = false
      } else {
        isdisabled = true
      }
      this.setData({
        isdisabled,
      })
    },
    getuserdata() {
      let url = `${getApp().globalData.domain}api/distribution/user/basic`
      common.invokeAPI(
        url,
        { projectId: getApp().globalData.mallId },
        {
          successCallback: res => {
            if (res?.d?.bizCode === 1 && res?.d?.data) {
              const result = res.d.data.credentialInfo
              if (!common.isNullOrEmpty(result)) {
                this.setData({
                  isAuth: true,
                  credentialInfo: { ...result, idtype: '身份证' },
                })
                this.checkBtn()
              }
            }
          },
        }
      )
    },
    handleInputBlur(e) {
      let type = e.currentTarget.dataset.type
      this.data.credentialInfo[type] = e.detail.value
      this.setData({
        credentialInfo: this.data.credentialInfo,
      })
      this.checkBtn()
    },
    getCookieData() {
      // 从cookie中拿之前输入的信息
      if (common.getCookie('_InfoName')) {
        this.data.credentialInfo.name = common.getCookie('_InfoName')
      }
      if (common.getCookie('_InfoType')) {
        this.data.credentialInfo.idtype = common.getCookie('_InfoType')
      }

      if (common.getCookie('_InfoNbr')) {
        this.data.credentialInfo.idNbr = common.getCookie('_InfoNbr')
        const idnum = this.data.idtypes.findIndex((item) => {
          return item.Name === common.getCookie('_InfoType')
        })
        this.data.credentialInfo.type = this.data.idtypes[idnum].ID
      }
      this.setData({
        credentialInfo: this.data.credentialInfo,
      })
      this.checkBtn()
    },
    handleConfirm() {
      this.cancelapply()
      this.setData({
        confirmComDataShow: false,
      })
    },
  },

})

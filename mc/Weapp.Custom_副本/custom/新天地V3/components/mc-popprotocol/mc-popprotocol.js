// components/mc-popprotocol/mc-popprotocol.js

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    useUserAuthorize: {
      type: Boolean,
      default: false,
    },
    confirmText: {
      type: String,
      value: '授权登录',
    },
    cancelText: {
      type: String,
      value: '取消并退出',
    },
    agreement: {
      type: Object,
      value: {
        userAgreementList: [],
        isShow: false,
      },
      observer: function(newVal) {
        if (newVal) {
          const { userAgreementList, isShow } = newVal
          // 过滤协议名称中的换行符，避免后端配置带入 \r\n 导致渲染错位
          const stripNl = s => (typeof s === 'string' ? s.replace(/[\r\n]+/g, '') : s)
          const cleanedList = (userAgreementList || []).map(item => ({
            ...item,
            AgreementName: stripNl(item.AgreementName),
            PrivacyAgreementName: stripNl(item.PrivacyAgreementName),
            TipsCopywritingPrefix: stripNl(item.TipsCopywritingPrefix),
          }))
          this.setData({
            userAgreementList: cleanedList,
            isShow,
          })
        }
      },
    },
    isAutoChecked: {
      type: Boolean,
      default: false,
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    isShow: false,
    chekedAll: false,
    isDisabled: true,
    userAgreementList: [],
  },
  observers: {
    'userAgreementList.**': function(val) {
      const isDisabled = val.length ? val.filter(item => item.IsForcedConfirmation).some(item => !item.IsDefultChecked) : true
      const chekedAll = this.data.userAgreementList.every(item => item.IsDefultChecked)
      this.setData({
        isDisabled,
        chekedAll,
      })
    },
  },
  methods: {
    stopPageScroll() {
      return
    },
    showAgreement: function(e) {
      const { config, type } = e.currentTarget.dataset
      wx.navigateTo({
        url: `/views/identity/agreement/agreement?type=${type}&config=${encodeURIComponent(JSON.stringify(config))}`,
      })
    },
    handleCancel() {
      this.triggerEvent('NotAcceptCallBack')
      this.setData({
        isShow: false,
      })
    },
    handleConfirm() {
      if (this.data.isDisabled) return
      const { Type, UserAgreementID, AgreementShowType } = this.data.userAgreementList[0]
      const agreementIDList = this.data.userAgreementList.filter(item => item.IsDefultChecked).map(item => item.ID)
      this.triggerEvent('AcceptCallBack', { type: Type, userAgreementID: UserAgreementID, agreementShowType: AgreementShowType, agreementIDList })
    },
    toggleCheck(e) {
      const { index } = e.currentTarget.dataset
      this.setData({
        ['userAgreementList[' + index + '].IsDefultChecked']: !this.data.userAgreementList[index].IsDefultChecked,
      })
    },
    toggleCheckAll() {
      const userAgreementList = [...this.data.userAgreementList]
      userAgreementList.forEach(item => {
        item.IsDefultChecked = !this.data.chekedAll
      })
      this.setData({
        userAgreementList,
      })
    },
    getPhoneNumber(e) {
      this.triggerEvent('GetPhoneNumber', e)
    },
  },
})

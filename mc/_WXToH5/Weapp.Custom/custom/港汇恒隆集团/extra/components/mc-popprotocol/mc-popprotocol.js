// components/mc-popprotocol/mc-popprotocol.js

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    cancelText: {
      type: String,
      value: '不接受并退出登录',
    },
    confirmText: {
      type: String,
      value: '我接受',
    },
    agreementName: {
      type: String,
      value: '',
    },
    agreement: {
      type: Object,
      value: {
        userAgreementList: [],
        isShow: false,
      },
      observer: function (newVal) {
        if (newVal) {
          const { userAgreementList, isShow } = newVal
          var agreementContent=userAgreementList!=null&&userAgreementList.length>0?userAgreementList[0].AgreementContent:''
          this.setData({
            agreementContent,
            isShow,
            userAgreementList,
          })
        }
      },
    },
    agreementContent: {
      type: String,
      value: '',
    },
    isShow: {
      type: Boolean,
      value: false,
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    isShow: false,
    agreement: {},
  },

  /**
   * 组件的方法列表
   */
  methods: {
    // getProtocol() { //外部调用此方法展示弹出层
    //   //模拟数据
    //   this.setData({
    //     agreement: {
    //       AgreementName: '这是标题',
    //       AgreementContent: '这是内容这是内容这是内容这是内容这是内容',
    //     },
    //   })
    //   this.setData({
    //     isShow: true,
    //   })
    // },
    handleCancel () {
      this.triggerEvent('NotAcceptCallBack')
      this.setData({
        isShow: false,
      })
    },
    handleConfirm () {
      if (this.data.isDisabled) return
      const { Type, UserAgreementID, AgreementShowType } = this.data.userAgreementList[0]
      const agreementIDList = this.data.userAgreementList.map(item => item.ID)
      this.triggerEvent('AcceptCallBack', { type: Type, userAgreementID: UserAgreementID, agreementShowType: AgreementShowType, agreementIDList })
    },

    stopPageScroll () {
      return
    },
  },
})

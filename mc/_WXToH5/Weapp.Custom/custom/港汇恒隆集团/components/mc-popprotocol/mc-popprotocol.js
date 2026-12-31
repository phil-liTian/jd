// components/mc-popprotocol/mc-popprotocol.js
import { getModulesByName } from '../../extra/apis/common'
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
      observer: function (newVal) {
        if (newVal) {
          const { userAgreementList, isShow } = newVal
          this.setData({
            userAgreementListOrigin: userAgreementList,
            userAgreementList: userAgreementList?.slice(1).map(n => ({
              ...n,
              TipsCopywritingPrefix1: n.TipsCopywritingPrefix?.split('$agreement$')?.[0],
              TipsCopywritingPrefix2: n.TipsCopywritingPrefix?.split('$agreement$')?.[1],
            })),
            isShow,
          })
        }
      },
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
    'userAgreementList.**': function (val) {
      const isDisabled = val.length ? val.filter(item => item.IsForcedConfirmation).some(item => !item.IsDefultChecked) : true
      const chekedAll = this.data.userAgreementList.every(item => item.IsDefultChecked)
      this.setData({
        isDisabled,
        chekedAll,
      })
    },
  },
  ready () {
    this.getConfig()
  },
  methods: {
    getConfig () {
      getModulesByName({
        templateName: '恒隆集团-会员协议',
      }).then(res => {
        if (!res.d.data) {
          return
        }
        this.setData({
          desc: res.d.data?.[0]?.elementList?.[0]?.property?.text?.value,
        })
      })
    },
    stopPageScroll () {
      return
    },
    showAgreement: function (e) {
      const { config, type } = e.currentTarget.dataset
      wx.navigateTo({
        url: `/views/identity/agreement/agreement?type=${type}&config=${encodeURIComponent(JSON.stringify(config))}`,
      })
    },
    handleCancel () {
      this.triggerEvent('NotAcceptCallBack')
      this.setData({
        isShow: false,
      })
    },
    handleConfirm () {
      if (this.data.isDisabled) return
      console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', this.data.userAgreementList?.concat([this.data.userAgreementListOrigin?.[0]]))
      const { Type, UserAgreementID, AgreementShowType } = this.data.userAgreementList[0]
      const agreementIDList = this.data.userAgreementList
        ?.concat([{ ...this.data.userAgreementListOrigin?.[0], IsDefultChecked: true }])
        .filter(item => item.IsDefultChecked)
        .map(item => item.ID)
      this.triggerEvent('AcceptCallBack', { type: Type, userAgreementID: UserAgreementID, agreementShowType: AgreementShowType, agreementIDList })
    },
    toggleCheck (e) {
      const { index } = e.currentTarget.dataset
      this.setData({
        [`userAgreementList[${index}].IsDefultChecked`]: !this.data.userAgreementList[index].IsDefultChecked,
      })
    },
    toggleCheckAll () {
      const userAgreementList = [...this.data.userAgreementList]
      userAgreementList.forEach(item => {
        item.IsDefultChecked = !this.data.chekedAll
      })
      this.setData({
        userAgreementList,
      })
    },
    getPhoneNumber (e) {
      this.triggerEvent('GetPhoneNumber', e)
    },
  },
})

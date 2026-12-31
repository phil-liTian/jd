import { getNftRouteList } from '../../../../extra/extraUtils/nftRoutes'
import common from '../../../../extra/components/common'
import { userIdentity } from '../../../../extra/apis/nft/index'
import { userIdentityReg } from '../../../../extra/regExp/index'
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    show: {
      type: Boolean,
      value: false,
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    checked: false,
    code: '',
    userAgreementUrl: getNftRouteList().userAgreement,
  },

  ready() {},
  /**
   * 组件的方法列表
   */
  methods: {
    ...common.methods,
    inputHandler(e) {
      this.data.code = e.detail.value
    },
    confirm() {
      const { checked, code } = this.data
      /* 未勾选用户协议 */
      if (!checked) {
        wx.showToast({
          title: '请您先阅读用户协议',
          icon: 'none',
        })
        return
      }
      /* 身份格式问题 */
      if (!userIdentityReg.test(code)) {
        wx.showToast({
          title: '请输入正确的身份证信息',
          icon: 'none',
        })
        return
      }
      userIdentity({
        IDCard: code,
      }).then(res => {
        if (res.d) {
          this.triggerEvent('success')
          this.triggerEvent('close', false)
        }
      })
    },
    stopPageScroll: () => {},
    checkboxChange() {
      this.setData({
        checked: !this.data.checked,
      })
    },
    close() {
      this.triggerEvent('close', false)
    },
  },
})

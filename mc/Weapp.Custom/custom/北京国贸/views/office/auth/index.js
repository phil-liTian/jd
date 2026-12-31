const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
import { officeIdentityAuth } from '../../../extra/apis/office'
import { getUserAndMallCard } from '../../../extra/apis/user'
import { getMallExtentionConfig } from '../../../extra/apis/common'
import { goBack } from '../../../extra/extraUtils/extraUtils'

Page(
  master.build({
    data: {
      statusBarHeight: 20,
      heroHeight: 276,
      heroTextTop: 84,
      contentTop: 168,
      phone: '',
      phoneText: '',
      cardNo: '',
      companyName: '',
      agree: false,
      canSubmit: false,
      submitting: false,
      agreementUrl: 'https://m.mallcoo.cn/a/content/12767/article/detail?id=40193',
    },

    onLoad () {
      const { statusBarHeight } = getApp().globalData
      this.setData({
        statusBarHeight,
        heroHeight: statusBarHeight + 44 + 212,
        heroTextTop: statusBarHeight + 44 + 20,
        contentTop: statusBarHeight + 44 + 104,
      })
      this.getUserPhone()
      this.getAuthStatus()
    },

    autologinCallback () {
      this.getUserPhone()
      this.getAuthStatus()
    },

    getUserPhone () {
      if (!common.isLogin()) {
        return
      }
      getUserAndMallCard().then(res => {
        const data = res?.d || {}
        const phone = data.Mobile || data.Phone || data.BindMobile || ''
        this.setData({
          phone,
          phoneText: this.formatPhone(phone),
        })
      })
    },

    formatPhone (phone) {
      if (!phone || phone.length !== 11) {
        return phone || ''
      }
      return `${phone.substring(0, 3)} ${phone.substring(3, 7)} ${phone.substring(7)}`
    },

    /**
     * 通过勋章判断是否已通过写字楼员工身份认证
     * 参考 officeUserInfo 组件的 checkOfficeTenant：
     * 1. 从 MallExtentionConfig 读取 GuoMao_OfficeIdentity_MedalId 配置的勋章 ID
     * 2. 查询用户已获得的勋章列表，判断是否包含该勋章
     * 已认证则跳转成功页
     */
    async getAuthStatus () {
      const isCertified = await this.checkOfficeTenant()
      if (isCertified) {
        const { domain, mallId } = getApp().globalData
        common.goRoutePage(`${domain}a/custom/${mallId}/office/success`, 'redirectTo', false, false)
      }
    },

    async checkOfficeTenant () {
      try {
        if (!common.isLogin()) return false
        const { domain, mallId } = getApp().globalData
        const [configRes, winList] = await Promise.all([
          getMallExtentionConfig({
            ConfigKey: 'GuoMao_OfficeIdentity_MedalId',
          }, { noShowLoading: true }),
          new Promise((resolve, reject) => {
            common.invokeAPI(`${domain}api/medal/medal/getWinListByUserID`, { mallId }, {
              successCallback: res => resolve(res?.d || []),
              errorCallback: err => reject(err),
            })
          }),
        ])
        const medalId = configRes?.d?.ConfigValue
        if (!medalId) return false
        return winList.some(item => String(item.medalID) === String(medalId))
      } catch (error) {
        console.warn('[office/auth] 查询员工勋章认证状态失败', error)
        return false
      }
    },

    handleInput (e) {
      const { name } = e.currentTarget.dataset
      this.setData({
        [name]: e.detail.value,
      })
      this.checkSubmit()
    },

    toggleAgree () {
      this.setData({
        agree: !this.data.agree,
      })
      this.checkSubmit()
    },

    checkSubmit () {
      const { cardNo, companyName, agree } = this.data
      this.setData({
        canSubmit: !!(cardNo.trim() && companyName.trim() && agree),
      })
    },

    openAgreement () {
      if (!this.data.agreementUrl) {
        return
      }
      common.goRoutePage(this.data.agreementUrl, 'navigateTo', false, false)
    },

    handleSubmit () {
      const { cardNo, companyName, phone, agree, submitting } = this.data
      if (submitting) {
        return
      }
      if (!cardNo.trim()) {
        common.showToast('请输入租户身份卡卡号')
        return
      }
      if (!companyName.trim()) {
        common.showToast('请输入公司名称')
        return
      }
      if (!agree) {
        common.showToast('请先阅读并同意《用户认证隐私条款》')
        return
      }
      if (!phone) {
        common.showToast('未获取到会员绑定手机号，请稍后重试')
        return
      }
      this.setData({ submitting: true })
      officeIdentityAuth({
        mobile: phone,
        cardCode: cardNo.trim(),
        company: companyName.trim(),
      })
        .then(res => {
          if (res?.d?.bizCode !== 1) {
            this.setData({ submitting: false })
            common.showToast(res?.d?.msg || '认证失败，请稍后重试')
            return
          }
          // d.data=true 认证通过并发放勋章；false 为其他角色，身份不符合认证条件
          if (!res?.d?.data) {
            this.setData({ submitting: false })
            common.showToast('身份核验未通过，暂不符合写字楼员工认证条件')
            return
          }
          const { domain, mallId } = getApp().globalData
          common.goRoutePage(`${domain}a/custom/${mallId}/office/success`, 'redirectTo', false, false)
        })
        .catch(res => {
          this.setData({ submitting: false })
          common.showToast(res?.d?.msg || '认证失败，请稍后重试')
        })
    },

    goBack () {
      goBack()
    },

    goHome () {
      common.goRoutePage(getApp().globalData.homePageUrl, 'reLaunch')
    },
  })
)

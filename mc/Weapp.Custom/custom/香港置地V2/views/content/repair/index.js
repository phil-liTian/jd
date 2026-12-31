import { getCurrentOfficeIdentity } from '../../../extra/apis/officeIdentity'
import { ROUTES } from '../../../extra/config/homeConstants'

const master = require('../../../utils/app/master')
const common = require('../../../utils/common')
const { isRepairLink, withEmployeeId } = require('./repair-link')

Page(master.build({
  data: {
    url: '',
    loading: false,
    message: '',
    action: '',
    isEmployee: false,
  },

  onLoad (options = {}) {
    // 路由层可能已解码参数；仅对尚未解码的完整链接解码一次。
    let link = typeof options.url === 'string' ? options.url : ''
    if (!/^https:\/\//i.test(link)) {
      try { link = decodeURIComponent(link) } catch (error) { link = '' }
    }
    this._repairLink = isRepairLink(link) ? link : ''
    const { domain, mallId } = getApp().globalData
    this.pageUrl = `${domain}a/content/${mallId}/repair/index?url=${encodeURIComponent(this._repairLink)}`
  },

  onShow () {
    return this.loadRepair()
  },

  onHide () {
    this._requestId = (this._requestId || 0) + 1
    this.setData({ url: '', loading: false, isEmployee: false })
  },

  onUnload () {
    this._disposed = true
    this._requestId = (this._requestId || 0) + 1
  },

  async loadRepair () {
    if (this._disposed || this.data.loading) return
    if (!common.isLogin()) {
      this.setData({ url: '', message: '请先登录会员账号', action: 'login', isEmployee: false })
      return this.openLogin()
    }
    const requestId = this._requestId = (this._requestId || 0) + 1
    const session = common.getAuthToken()
    const isCurrent = () => !this._disposed && requestId === this._requestId && session === common.getAuthToken()
    this.setData({ url: '', loading: true, message: '', action: '', isEmployee: false })
    try {
      const identity = await getCurrentOfficeIdentity()
      if (!isCurrent()) return
      if (!identity.authenticated) {
        this.setData({ message: '请先完成办公身份认证', action: 'certification' })
        return
      }
      if (identity.type === 1) {
        this.setData({ isEmployee: true, message: '该功能目前仅对办公管理员开放。如需报事报修，请联系您的办公管理员。' })
        return
      }
      if (identity.type !== 2) {
        this.setData({ message: '办公身份类型获取异常，请重试', action: 'retry' })
        return
      }
      if (!this._repairLink) {
        this.setData({ message: '报修链接未配置或格式不正确，请联系工作人员', action: '' })
        return
      }
      const url = withEmployeeId(this._repairLink, identity.employeeId)
      await new Promise((resolve, reject) => {
        wx.redirectTo({
          url: `/pages/index/index?url=${encodeURIComponent(url)}&__direct=true`,
          success: resolve,
          fail: () => reject(new Error('报修页面打开失败，请重试')),
        })
      })
    } catch (error) {
      if (!isCurrent()) return
      this.setData({
        message: error.message || '办公身份获取失败，请重试',
        action: error.code === 'LOGIN_REQUIRED' ? 'login' : 'retry',
      })
    } finally {
      if (!this._disposed && requestId === this._requestId) this.setData({ loading: false })
    }
  },

  openLogin () {
    common.goAuthPage(this.pageUrl)
  },

  onActionTap () {
    if (this.data.action === 'login') return this.openLogin()
    if (this.data.action === 'certification') {
      return common.goRoutePage(`${ROUTES.certification}?cb=${encodeURIComponent(this.pageUrl)}`)
    }
    return this.loadRepair()
  },

}))

import { createVisitorInvitation, getCurrentOfficeIdentity } from '../../extra/apis/visitor'
import {
  buildCalendar,
  buildVisitTimeRange,
  formatDateText,
  formatDateValue,
  shiftMonth,
  validateVisitors
} from './visitor.utils'

const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')

function createVisitor () {
  return { id: `${Date.now()}-${Math.random()}`, name: '', phone: '' }
}

Page(master.build({
  data: {
    reason: '',
    visitDate: '',
    visitDateText: '',
    visitTime: '全天',
    visitArea: '加载中...',
    visitAreaLoading: true,
    officeIdentity: null,
    companyName: '认证企业',
    dateExpanded: true,
    calendar: {},
    visitors: [createVisitor()],
    agreed: false,
    submitting: false,
    successVisible: false,
    submittedInvitation: null,
  },

  onLoad () {
    const today = new Date()
    const visitDate = formatDateValue(today)
    this.setData({
      visitDate,
      visitDateText: formatDateText(visitDate),
      calendar: buildCalendar(today.getFullYear(), today.getMonth() + 1, visitDate),
    })
    this.loadOfficeIdentity()
  },

  async loadOfficeIdentity () {
    try {
      const officeIdentity = await getCurrentOfficeIdentity()
      const visitArea = officeIdentity.authenticated
        ? [officeIdentity.officeBuildingName, officeIdentity.floor].filter(Boolean).join(' ')
        : '未认证办公身份'
      this.setData({
        officeIdentity,
        visitArea: visitArea || '未配置访问区域',
        visitAreaLoading: false,
      })
    } catch {
      this.setData({
        officeIdentity: null,
        visitArea: '访问区域获取失败',
        visitAreaLoading: false,
      })
    }
  },

  goList () {
    const { domain, mallId } = getApp().globalData
    common.goRoutePage(`${domain}a/custom/${mallId}/visitor/list`)
  },

  onReasonInput (e) {
    this.setData({ reason: e.detail.value })
  },

  toggleCalendar () {
    this.setData({ dateExpanded: !this.data.dateExpanded })
  },

  shiftCalendar (e) {
    const offset = Number(e.currentTarget.dataset.offset) || 0
    const { year, month } = this.data.calendar
    const next = shiftMonth(year, month, offset)
    this.setData({ calendar: buildCalendar(next.year, next.month, this.data.visitDate) })
  },

  selectDate (e) {
    const { value, disabled } = e.currentTarget.dataset
    if (!value || disabled) return
    const date = new Date(`${value}T00:00:00`)
    this.setData({
      visitDate: value,
      visitDateText: formatDateText(value),
      calendar: buildCalendar(date.getFullYear(), date.getMonth() + 1, value),
      dateExpanded: false,
    })
  },

  onVisitorInput (e) {
    const { index, field } = e.currentTarget.dataset
    const visitors = this.data.visitors.map(item => ({ ...item }))
    visitors[index][field] = e.detail.value
    this.setData({ visitors })
  },

  toggleAgreement () {
    this.setData({ agreed: !this.data.agreed })
  },

  closeSuccess () {
    this.setData({ successVisible: false })
  },

  preventTouchMove () {
    // 阻止弹窗显示时页面滚动
  },

  onShareAppMessage () {
    const invitation = this.data.submittedInvitation || {}
    return {
      title: '西岸中環访客邀请',
      path: `/views/visitor/pass/index?id=${invitation.id || ''}`,
      imageUrl: '/views/visitor/assets/visitor-share.png',
    }
  },

  async submit () {
    if (this.data.submitting) return
    if (this.data.visitAreaLoading) {
      wx.showToast({ title: '正在获取访问区域，请稍候', icon: 'none' })
      return
    }
    if (!this.data.officeIdentity || !this.data.officeIdentity.authenticated) {
      wx.showToast({ title: '未获取到有效办公身份', icon: 'none' })
      return
    }
    if (!this.data.reason.trim()) {
      wx.showToast({ title: '请输入访客事由', icon: 'none' })
      return
    }
    if (this.data.reason.trim().length > 128) {
      wx.showToast({ title: '访客事由不能超过128个字符', icon: 'none' })
      return
    }
    const visitorError = validateVisitors(this.data.visitors)
    if (visitorError) {
      wx.showToast({ title: visitorError, icon: 'none' })
      return
    }
    if (!this.data.agreed) {
      wx.showToast({ title: '请先阅读并同意访客条款与隐私政策', icon: 'none' })
      return
    }
    this.setData({ submitting: true })
    try {
      const visitTimeRange = buildVisitTimeRange(this.data.visitDate, common.getServerTime())
      const invitation = await createVisitorInvitation({
        reason: this.data.reason.trim(),
        visitDate: this.data.visitDate,
        visitTime: this.data.visitTime,
        ...visitTimeRange,
        visitArea: this.data.visitArea,
        companyName: this.data.companyName,
        visitors: this.data.visitors.map(item => ({ name: item.name.trim(), phone: item.phone.trim() })),
      })
      this.setData({
        submitting: false,
        successVisible: true,
        submittedInvitation: invitation,
      })
    } catch (err) {
      wx.showToast({ title: err.message || '提交失败，请稍后重试', icon: 'none' })
      this.setData({ submitting: false })
    }
  },
}))

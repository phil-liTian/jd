import {
  clearCleaningDraft,
  getCleaningDraft,
  submitCleaningRequest
} from '../../../extra/apis/cleaning'
import { CLEANING_DESCRIPTION, decorateOrder } from '../cleaning.utils'

const master = require('../../../utils/app/master.js')

Page(master.build({
  data: {
    description: CLEANING_DESCRIPTION,
    draft: {},
    submitting: false,
  },

  onLoad () {
    const draft = getCleaningDraft()
    if (!draft.serviceDate) {
      wx.showToast({ title: '请先填写预约信息', icon: 'none' })
      return
    }
    this.setData({ draft: decorateOrder({ ...draft, createdAt: '' }) })
  },

  goBack () {
    wx.navigateBack()
  },

  async submit () {
    if (this.data.submitting) return

    this.setData({ submitting: true })
    try {
      const order = await submitCleaningRequest(this.data.draft)
      clearCleaningDraft()
      wx.redirectTo({ url: `/views/cleaning/result/index?id=${order.id}` })
    } catch {
      wx.showToast({ title: '提交失败，请重试', icon: 'none' })
      this.setData({ submitting: false })
    }
  },
}))

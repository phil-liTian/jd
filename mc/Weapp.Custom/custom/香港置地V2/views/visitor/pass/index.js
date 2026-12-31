import { getVisitorInvitation } from '../../../extra/apis/visitor'
import { decorateInvitation } from '../visitor.utils'

const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')

Page(master.build({
  data: {
    invitation: null,
    loaded: false,
    created: false,
    errorMessage: '',
  },

  onLoad (options) {
    this.invitationId = options.id || ''
    this.setData({ created: options.created === '1' })
    this.loadInvitation()
  },

  async loadInvitation () {
    try {
      const invitation = await getVisitorInvitation(this.invitationId)
      this.setData({
        invitation: invitation ? decorateInvitation(invitation) : null,
        loaded: true,
        errorMessage: '',
      })
    } catch (err) {
      this.setData({
        invitation: null,
        loaded: true,
        errorMessage: err.message || '邀请记录不存在或无权查看',
      })
    }
  },

  goList () {
    const { domain, mallId } = getApp().globalData
    common.goRoutePage(`${domain}a/custom/${mallId}/visitor/list`, 'redirectTo')
  },

  onShareAppMessage () {
    const invitation = this.data.invitation || {}
    return {
      title: '西岸中環访客邀请',
      path: `/views/visitor/pass/index?id=${invitation.invitationId || invitation.id || ''}`,
      imageUrl: '/views/visitor/assets/visitor-share.png',
    }
  },
}))

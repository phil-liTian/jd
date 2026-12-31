import { getVisitorInvitations } from '../../../extra/apis/visitor'
import { decorateInvitation } from '../visitor.utils'

const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')

Page(master.build({
  data: {
    list: [],
    loaded: false,
    previewEmpty: false,
  },

  onLoad (options) {
    this.setData({ previewEmpty: options.empty === '1' })
  },

  onShow () {
    this.loadList()
  },

  async loadList () {
    if (this.data.previewEmpty) {
      this.setData({ list: [], loaded: true })
      return
    }

    try {
      const list = await getVisitorInvitations()
      this.setData({ list: list.map(decorateInvitation), loaded: true })
    } catch {
      this.setData({ list: [], loaded: true })
    }
  },

  openPass (e) {
    const { id } = e.currentTarget.dataset
    const { domain, mallId } = getApp().globalData
    common.goRoutePage(`${domain}a/custom/${mallId}/visitor/pass?id=${id}`)
  },
}))

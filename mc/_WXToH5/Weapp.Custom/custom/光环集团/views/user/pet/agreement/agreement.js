const master = require('../../../../utils/app/master.js')
const { getPetAgreement } = require('../../../../extra/apis/petApi')

Page(master.build({
  data: {
    title: '',
    content: '',
  },

  onLoad() {
    this.loadAgreement()
  },

  async loadAgreement() {
    try {
      const res = await getPetAgreement({})
      if (res.d && res.d.bizCode === 1) {
        this.setData({
          title: res.d.data.title || '',
          content: res.d.data.content || '',
        })
      }
    } catch (e) {
      wx.showToast({ title: '加载失败', icon: 'none' })
    }
  },
}))

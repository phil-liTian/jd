const master = require('../../../utils/app/master.js')

Page(
  master.build({
    data: { navigationBarHeight: getApp().globalData.statusBarHeight + 44 },
    onLoad() {
      const { mallId, domain } = getApp().globalData
      this.setData({
        'url.custommade': `${domain}a/custom/${mallId}/shopping/custommade`,
        'url.detailscs': `${domain}a/shopping/${mallId}/cusProductList`,
        'url.batchinfo': `${domain}a/custom/${mallId}/shopping/batchorders/infobatch`,
      })
    },
  }),
)

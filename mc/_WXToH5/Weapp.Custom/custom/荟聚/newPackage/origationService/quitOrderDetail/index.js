const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')

Page(
  master.build({
    data: {
      quitDetail: {},
    },
    onLoad(options) {
      const detail = JSON.parse(options.detail)
      detail.logs = detail.logs.reverse()
      this.setData({
        quitDetail: detail,
      })
    },
  }),
)

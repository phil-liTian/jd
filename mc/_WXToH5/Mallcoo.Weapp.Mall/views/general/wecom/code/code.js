// views/general/wecom/code/code.js
const master = require("../../../../utils/app/master.js");

Page(master.build({
  data: {
    headTitle: '',
    normalTitle: '',
  },
  onLoad(options) {
    const { qrCodeId, qrCodeType, codeTitle = '', codeDesc = '' } = options

    if (qrCodeType == 1) {
      this.data.normalTitle = '添加企微客户经理'
    } else if (qrCodeType == 2) {
      this.data.normalTitle = '添加企微客户群'
    }

    this.selectComponent('#mcQyCode').init({
      qrCodeId,
      qrCodeType,
      extend: {
        codeType: 1,
        codeTitle,
        codeDesc,
      },
    })
  },
  handlePageChange(e) {
    const { title } = e.detail
    this.setData({
      headTitle: title || this.data.normalTitle
    })
  }
}))
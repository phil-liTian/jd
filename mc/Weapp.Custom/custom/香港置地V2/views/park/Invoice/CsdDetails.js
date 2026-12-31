// views/park/Invoice/CsdDetails.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')

Page(
  master.build({
    data: {
      id: 0,
      orderNo: 0,
      headTitle: '发票详情',
      detailData: {},
      isShowPhone: false,
    },
    onLoad(options) {
      const { id, orderNo } = options
      this.data.id = id
      this.data.orderNo = orderNo
      this.getData()
    },
    getData() {
      let queryObj = {}
      
      if (this.data.id) {
        queryObj.InvoiceID = this.data.id
      } else {
        queryObj.InvoiceOrderNo = this.data.orderNo
      }

      common.invokeAPI(
        `${getApp().globalData.domain}api/park/Invoice/Detail`,
        {
          MallID: getApp().globalData.mallId,
          ...queryObj,
        },
        {
          successCallback: res => {
            if (res.m === 1 && res.d) {
              res.d.displayPrice = this.convertPriceToYuan(res.d.Price)
              res.d.displayVCode = this.getQrCodeUrl({ url: res.d.VCode, w: 320, h: 320 })
              this.setData({
                detailData: res.d,
              })
            }
          },
          errorCallback: res => {
            common.showToast(res.e)
          },
        }
      )
    },
    convertPriceToYuan(value) {
      if (value === undefined) return ''
      return common.priceToYuan(value)
    },
    handleShowPhoneModal() {
      if (this.data.detailData.Tel) {
        this.setData({
          isShowPhone: true,
        })
      }
    },
    getQrCodeUrl({ url, w = 400, h = 400 }) {
      if (!url) return ''
      const qrCodeWebSite = `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/service/CreateQrCode`
      return `${qrCodeWebSite}?w=${w}&h=${h}&code=${url}`
    },
    closePhoneModal() {
      this.setData({
        isShowPhone: false,
      })
    },
  })
)

// views/park/peaceCode/applyInvoice.js
var util = require('../utils/util.js')
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      headTitle: '申请开票',
      isShow_modal: false,
      content_modal: '',
      queryData: '',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      this.data.queryData = options
      this.confirmApply()
    },

    //确认开票-电子发票
    confirmApply: function() {
      const { mid, uid, uuid, oid, pid, ispark } = this.data.queryData
      if (!oid) return
      const postData = {
        UID: uid || 0,
        MallID: mid,
        OrderIDs: [oid],
        ReturnUrl: '',
        IsPark: ispark,
        PkIds: [pid],
        UUID: uuid || '',
      }

      util
        .invokeAPI_Util(util.apiPrefix('/Invoice/ApplyIC'), postData)
        .then(res => {
          if (res != null && res.d != null) {
            let data = res.d
            if (res.m != 1) {
              self.setData({
                isShow_modal: true,
                content_modal: res.e || '',
              })
              return
            }
            if (!common.isNullOrEmpty(data.ReturnUrl)) {
              util.newGoToPage(data.ReturnUrl)
              return
            } else if (!common.isNullOrEmpty(data.InvoiceOrderNo)) {
              util.newGoToPage(this.data.siteDomain_invoiceCenter + '/' + self.data.mallID + '/Invoice/Apply?orderno=' + data.InvoiceOrderNo, 'redirectTo')
              return
            }
          }
        })
        .catch(res => {
          if (res.m != undefined && res.m != null) {
            self.setData({
              isShow_modal: true,
              content_modal: res.e || '',
            })
            return
          }
          wx.showToast({
            icon: 'none',
            title: '开票失败',
          })
        })
    },
  })
)

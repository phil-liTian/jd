const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const app = getApp()
Page(
  master.build({
    data: {
      list: [],
      baseInfo: '',
    },
    onLoad: function(options) {
      let infoArr = [options?.mname, options?.uname]
      this.setData({
        baseInfo: common.isNullOrEmpty(options?.mname)
          ? options?.uname
          : `${options?.mname || ''}${!common.isNullOrEmpty(options?.uname) ? '商场' + options?.uname + '商户' : ''}`,
      })
      this.getData(options)
    },
    onShow: function() {},
    handleCopy(e) {
      var text = e.currentTarget.dataset.textcopy
      wx.setClipboardData({
        data: text,
        success: function(res) {
          //zzk 2024-05-09删除get-ClipboardData
        },
      })
    },
    getData(options) {
      common.invokeAPI(
        `${getApp().globalData.domain}api/dyshop/order/bindUserId`,
        { dyOrderId: options?.dyoid || 0, mallId: getApp().globalData.mallId, orderId: options?.oid || 0 },
        {
          successCallback: res => {
            if (res.d?.bizCode == 1 && res.d.data) {
              let result = res.d.data
              this.setData({
                list: [
                  { tit: '订单基本信息', sub: result.dyOrderId || '--', showcopy: false, showsub: false },
                  { tit: '可用团购数量', sub: result.canUseCount || '--', showcopy: false, showsub: false },
                  { tit: 'SKU名称', sub: result.dySkuName || '--', showcopy: true, showsub: false },
                  { tit: 'SKU ID', sub: result.dySkuId || '--', showcopy: true, showsub: false },
                  { tit: '商品名称', sub: result.name || '--', showcopy: true, showsub: false },
                  { tit: '购买时间与截止日期', sub: result.orderCreateDate || '--', sub1: result.endTime || '--', showcopy: false, showsub: true },
                ],
              })
            } else {
              common.showToast(res?.msg || '请求失败，请重试')
            }
          },
          errorCallback: err => {
            common.showToast(err?.msg || '请求失败，请重试')
          },
        }
      )
    },
  })
)

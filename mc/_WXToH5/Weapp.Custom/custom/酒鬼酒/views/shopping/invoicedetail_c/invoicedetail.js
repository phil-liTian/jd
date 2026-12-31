const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      orderId: 0,
      invoicedata: {},
      isShowPhoneModal: false,
      orderHeight: 600,
      ActType: 1, //2创始版本，1定制版本
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.setData({
        ActType: options?.ActType ? options.ActType : 1,
        orderId: options?.orderId || 0,
      })
      this.getinvoicedata()
    },
    getOrderHeight() {
      let self = this
      wx.nextTick(() => {
        wx.createSelectorQuery()
          .in(this)
          .select('#topview')
          .boundingClientRect(rect => {
            wx.createSelectorQuery()
              .in(self)
              .select('#btmview')
              .boundingClientRect(rect1 => {
                let recth = getApp().globalData.windowHeight - getApp().globalData.statusBarHeight
                if (rect?.height) {
                  recth -= rect.height
                }
                if (rect1?.height) {
                  recth -= rect1.height
                }
                self.setData({
                  orderHeight: recth,
                })
              })
              .exec()
          })
          .exec()
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},
    getinvoicedata() {
      let url = `${api.ApiRootUrl_Shopping}order/GetOrderInvoice?_mid=${getApp().globalData.mallId}`
      common.invokeAPI(
        url,
        { OrderID: this.data.orderId, MallID: getApp().globalData.mallId },
        {
          successCallback: res => {
            if (res?.d) {
              let result = res.d
              result
              let toparr = [
                { name: '开票金额', value: result.Amount, isShow: true, themcolor: true },
                { name: '开票类型', value: result.InvoiceType, isShow: true },
                { name: '发票内容', value: result.InvoiceConent, isShow: true },
                { name: '抬头名称', value: result.InvoiceTitle, isShow: true },
                { name: '税号', value: result.TaxNo, isShow: !common.isNullOrEmpty(result.TaxNo) },
                { name: '企业地址', value: result.CompanyAddress, isShow: !common.isNullOrEmpty(result.CompanyAddress) },
                { name: '电话号码', value: result.CompanyMobile, isShow: !common.isNullOrEmpty(result.CompanyMobile) },
                { name: '申请时间', value: common.dateFormat('yyyy-MM-dd HH:ss', result.ApplyTime), isShow: !common.isNullOrEmpty(result.ApplyTime) },
              ]
              let btmarr = [
                { 订单状态: result.OrderStatus },
                { name: '订单编号', value: result.OrderNo },
                { name: '下单时间', value: common.dateFormat('yyyy-MM-dd HH:ss', result.OrderTime) },
              ]
              result.Products.forEach((item, index) => {
                item.Photo = common.formatImgUrl(item.Photo.replace('//i1.mallcoo.cn', ''), 71 * 2, 65 * 2, 1, 100)
                item.godetailUrl =
                  this.data.ActType == 2
                    ? `${this.domain}a/custom/${getApp().globalData.mallId}/shopping/custommade}`
                    : `${this.domain}a/custom/shopping/${getApp().globalData.mallId}/product/detail?id=${item.ProductId}}`
              })
              let goshopURL = `${this.domain}a/shopping/${getApp().globalData.mallId}/product/list?cateID=""&shopID=${result.ShopID}`
              this.setData({
                invoicedata: { toparr, products: result.Products, btmarr, concatPhone: result.ContactNum, ShopName: result.ShopName, goshopURL },
              })
            } else {
              common.showToast('请求错误')
            }
            this.getOrderHeight()
          },
        },
      )
    },
    //联系电话
    openPhoneModal: function() {
      this.setData({
        isShowPhoneModal: true,
      })
    },
    closePhoneModal: function() {
      this.setData({
        isShowPhoneModal: false,
      })
    },
  }),
)

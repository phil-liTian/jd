// views/ddddd/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      list: [],
      udata: {},
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      this.getData()
      this.getuserbasic()
    },
    getuserbasic() {
      this.pullDownComponent?.loadingStatus(0, this.data.pageIndex === 1)
      let url = `${getApp().globalData.domain}api/distribution/user/basic`
      common.invokeAPI(
        url,
        { projectId: getApp().globalData.mallId },
        {
          successCallback: res => {
            if (res?.d?.bizCode === 1 && res?.d?.data) {
              this.setData({
                userdata: res.d.data,
              })
            }
          },
        }
      )
    },
    getData() {
      wx.showLoading({ title: '加载中...', mask: true })
      let url = `${getApp().globalData.domain}api/distribution/agent/stock/pickup`
      common.invokeAPI(
        url,
        { projectId: getApp().globalData.mallId },
        {
          successCallback: res => {
            wx.hideLoading()
            if (res?.d?.bizCode === 1 && res?.d?.data) {
              const result = res.d.data
              result.forEach((item) => {
                item.productImgUrl = common.formatImgUrl(item.productImgUrl, '144', '144')
                item.currentQtyShow = common.numSeparateFormat(item.currentQty)
                item.inPriceShow = common.numSeparateFormat(parseFloat(item.inPrice).toFixed(2)).split('.')
              })
              this.setData({
                list: result,
              })
            } else {
              common.showToast(res?.d?.msg || '请求失败')
            }
          },
          errorCallback: err => {
            wx.hideLoading()
            common.showToast(err?.d?.msg || '请求失败')
          },
        }
      )
    },
    handleOrders(e) {
      let itemdata = e.currentTarget.dataset.item
      let miniurl = `${getApp().globalData.domain}/a/custom/${getApp().globalData.mallId}/shopping/custommade?abc=xxx` // 跳转路径（带参）
      let userType = this.data.userdata.type
      // 创始版本自提下单
      if (itemdata.AcType === 2) {
        miniurl = `${getApp().globalData.domain}/a/shopping/${getApp().globalData.mallId}/product/detail?id=${itemdata.id}`
      }
      if (userType === 3) {
        // 经销商
        miniurl += `&skuId=${itemdata.refSkuId}&distributionCode=supply,${this.data.userdata.code}`
      }
      if (userType === 2) {
        // 分享官自用提货
        miniurl += `&distributionCode=distributer,${this.data.userdata.code}`
      }
      common.goRoutePage(miniurl)
    },

  }))
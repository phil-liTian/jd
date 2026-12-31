const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

const app = getApp()

Page(
  master.build({
    data: {
      cardIndexUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/giftcardIndex`, // 储值卡首页
      invoiceUrl: '', // 标准开票页
      lasttime: 5,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad (options) {
      this.data.orderNo = options?.orderNo
      console.log('orderNo', this.data.orderNo)
    },

    // 查询订单状态
    GetOrderStatus () {
      let postData = {
        MallID: getApp().globalData.mallId,
        orderNo: this.data.orderNo,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/GetOrderStatus`, postData, {
        successCallback: res => {
          if (res.d.bizCode == 1) {
            let result = res.d.data
            if (!common.isNullOrEmpty(result.successAdImageList)) {
              result.successAdImageList.map(item => {
                item.image = common.formatImgUrl(item.image, 686, 292, 1, 100, '_raw')
              })
            }
            this.setData({
              detaildata: result,
            })
          }
        },
      })
    },

    //获取returnUrl
    getinvoicing () {
      let postData = {
        MallID: `${getApp().globalData.mallId}`,
        orderNos: [this.data.orderNo],
      }
      let url = `${getApp().globalData.domain}api/customv3/XingHe/invoicing`
      common.invokeAPI(url, postData, {
        successCallback: (res) => {
          let result = res.d.data
          if (!common.isNullOrEmpty(result)) {
            this.setData({
              invoiceUrl: result.returnUrl,
            })
            console.log('invoiceUrl', this.data.invoiceUrl)
          }
        }
      })
    },

    // 处理倒计时
    timeInterval () {
      let lasttime = this.data.lasttime
      var interval = setInterval(() => {
        if (lasttime > 1) {
          lasttime--
          this.setData({
            lasttime,
          })
          console.log('lasttime', lasttime)
        } else {
          // 自动跳转至储值卡首页
          clearInterval(interval)
          common.goRoutePage(this.data.cardIndexUrl)
        }
      }, 1000)
      this.setData({
        interval,
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () { },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      this.timeInterval()
      this.GetOrderStatus()
      this.getinvoicing()
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {
      clearInterval(this.data.interval)
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      clearInterval(this.data.interval)
    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () { },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () { },
  })
)

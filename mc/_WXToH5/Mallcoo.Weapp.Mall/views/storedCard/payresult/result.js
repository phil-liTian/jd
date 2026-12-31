const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js');

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    id: 0,//订单id
    resultData: {},
  },


  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      id: options.orderTradeNo
    });
    this.getData();

  },
  //获取订单信息
  getData() {
    let self = this;
    var postData = {
      mallId: getApp().globalData.mallId,
      orderTradeNo: self.data.id
    };
    var url = `${api.ApiRootUrl_storedCard}order/payResult`
    common.invokeAPI(url, postData, {
      successCallback: function (res) {
        if (res?.d?.data?.payOrderState == 3) {
          self.setData({
            resultData: {
              status: 'success',
              tit: '支付成功',
              btnText: "查看订单",
              orderType: res.d.data.orderType,
              price: res.d.data.payOrderAmount,
              img: 'https://res.mallcoo.net/mobile/css/1.0.0/images/handlesuc-v3.png'
            }
          })
        } else {
          self.setData({
            resultData: {
              status: 'fail',
              tit: '支付失败',
              btnText: "重新购买",
              orderType: 0,
              price: '',
              img: 'https://res.mallcoo.net/mobile/css/1.0.0/images/handlefail-v3.png'
            }
          })
        }
      },
      errorCallback: function (err) {
        self.setData({
          resultData: {
            status: 'fail',
            tit: '支付失败',
            btnText: "重新购买",
            orderType: 0,
            price: '',
            img: 'https://res.mallcoo.net/mobile/css/1.0.0/images/handlefail-v3.png'
          }
        })
      }
    })
  },
  /**
   *查看订单
   */
  showOrder: function () {
    let url = `${this.domain}a/storedCard/${getApp().globalData.mallId}/order${this.data.resultData.orderType != 0 ? `?orderType=${this.data.resultData.orderType}` : ''}`
    common.goRoutePage(url, 'redirectTo');
  },
  //处理
  HandleNormBtn() {
    if (this.data.resultData.status == "fail") {
      this.returnIndex()
    } else {
      this.showOrder()
    }
  },
  /**
   * 返回储值卡首页
   * 
   */
  returnIndex: function () {
    common.goRoutePage(`${this.domain}a/storedCard/${getApp().globalData.mallId}/storedlist`, 'reLaunch');//,'reLaunch'
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {

  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {

  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {

  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {

  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () {

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {

  },

}))
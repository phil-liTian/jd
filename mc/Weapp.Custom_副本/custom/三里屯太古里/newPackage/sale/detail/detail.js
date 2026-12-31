const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js');
var sa = require("../../../utils/statistics/wxSA.js");
//const { wxml, style } = require('./page.js')
const app = getApp()
// eslint-disable-next-line prettier/prettier
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: app.globalData.statusBarHeight + 44,
    url: "",
    // canvasWidth: app.globalData.windowWidth,
    //canvasHeight :app.globalData.windowHeight * 2
    // canvasHeight :1150,
    docno: '',
    storecode: '',
    txtype: '',
    imageData:null
    // detail: {}
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {  
    //this.widget = this.selectComponent('.widget');
    this.setData({
      docno: options.docno,
      storecode: options.storecode,
      txtype: options.txtype,
      url: `${app.globalData.domain}a/custom/${app.globalData.mallId}/TGL/saledetail?docno=${options.docno}&storecode=${options.storecode}`
    })
  },

  //网页向小程序 postMessage时
  bindmessage: function (options) {
    if (options && options.detail && options.detail.data) {
      this.setData({
        imageData : options.detail.data[0].imgData
      })
      this.saveImg();
    }
  },

  saveImg: function(){
    wx.getFileSystemManager().writeFile({
      filePath: wx.env.USER_DATA_PATH + '/image.jpeg',  //这里先把文件写到临时目录里. 
      data: this.data.imageData.slice(22), //注意这里
      encoding: 'base64',
      success: res => {
        console.log('success')
        wx.saveImageToPhotosAlbum({
          filePath: wx.env.USER_DATA_PATH + '/image.jpeg', //这是把临时文件 保存到 相册, 收工
          success: res => {
            wx.showToast({ title: '保存成功！' })
          },
          fail: error => { console.log(error) }
        })
      },
      fail: error => { console.log(error) }
    })
  },

  loadError: function (e) {
    var error = (e && e.detail) || "网页运行出错";
    common.logError(error, 3);
  },
  bindload: function (e) {
    this.pageUrl = e && e.detail && e.detail.src;
    sa.webView(this.pageUrl)
  },

  // getSaleDetails () {
  //   let that = this,
  //     param = {}
  //   param.MallID = app.globalData.mallId;
  //   param.Docno = this.data.docno;
  //   param.StoreCode = this.data.storecode;

  //   common.invokeAPI(api.ApiRootUrl_Custom + `/TGL/GetSaleDetails`, param, {
  //     successCallback: function(res) {
  //       if (res.m == 1) {
  //         res.d.qrCodeUrl = `${app.globalData.domain}a/home/${app.globalData.mallId}/service/CreateBarCode?code=${res.d.docno}&w=406&h=124`;
  //         let tender = res.d.tender;

  //         that.setData({
  //           detail: res.d
  //         })
  //       }
  //     },
  //     errorCallback: function(res) {

  //     },
  //   })
  // },

  // renderToCanvas() {
  //   let that = this;
  //   let query = wx.createSelectorQuery();
  //   query.select('#totalmoney').boundingClientRect(function (rect) {
  //     style.totalmoney.width = rect.width + 5;
  //     style.totalpay.width = app.globalData.windowWidth - 20 - rect.width;
  //     style.box.height = that.data.canvasHeight;
  //     style.detail.height = 950;
  //     const p1 = that.widget.renderToCanvas({ wxml, style })
  //     p1.then((res) => {
  //       console.log('container', res.layoutBox)
  //       that.container = res
  //     })
  //   }).exec();
  // },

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

  // /**
  //  * 用户点击右上角分享
  //  */
  // onShareAppMessage: function () {

  // }
}))


const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const app = getApp();

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    title: "物流信息",
    isShowModal: true,
    kongge_phone: '',
    focusStatus: false,
    isable: false,
    iptStatus: true,
    pageInfo: {},
    isback: false,
    jifen: getApp().globalData.jifen,
    dataList: [],//数据列表
    displayObj: {}
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      pageInfo: options
    })
    this.getDetails()
    // console.log(options)
  },
  copyNum() {
    var that = this
    wx.setClipboardData({
      data: this.data.pageInfo.num,
      success (res) {
        console.log(res)    
      }
    })
  },
  getDetails() {
    wx.showLoading({
      title: '加载中',
    })
    let that = this
    let data = {
      ExpressCompanyCode: that.data.pageInfo.companyCode,
      ExpressNumber: that.data.pageInfo.num,
      SourceType: this.data.pageInfo.type
    }
    common.invokeAPI(this.domain + 'api/shopping/Express/GetExpressList', data, {
      successCallback(res) {
        wx.hideLoading()
        if(res.d) {
          that.setData({
            dataList: that.handleData(res.d.ExpressFollows),
            displayObj: res.d.ExpressList[0]
          })
        }
      },
      errorCallback() {
        wx.hideLoading()
      }
    })
  },
  handleData(data) {
    let arr =  data.map(item => {
      item.h = common.dateFormat(item.FollowTime, 'MM-dd')
      item.s = common.dateFormat(item.FollowTime, 'HH:mm')

      return item
    })

    return arr
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () { },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () { },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () { },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () { },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () { },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {

  },

  /**
   * 用户点击右上角分享
   */
  onShareAppMessage: function () { },
}))

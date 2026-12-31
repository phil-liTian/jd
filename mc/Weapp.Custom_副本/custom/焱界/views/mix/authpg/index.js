// newPackage/user/centerTransfer/index.js
const master = require("../../../utils/app/master.js");
const api = require('../../../utils/config/api.js')
const common = require("../../../utils/common.js");
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    info: {
      name: '', //姓名
      IDnum: '', //身份证号
    },
    isdisabled: true, //默认按钮灰掉
  },

  //用户第一次进登录页时拦截让进入认证页，当认证完以后存一个值到cookie中，走登录流程。此时不管有没有登录都不再认证，除非清了缓存就再进入此页面。
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
  },
  //监听姓名
  getName(e) {
    let self = this
    let info = self.data.info
    info.name = e.detail.value
    self.setData({
      info: info
    })
    self.checkdstate()
  },
  //监听身份证号
  getINum(e) {
    let self = this
    let info = self.data.info
    info.IDnum = e.detail.value
    self.setData({
      info: info
    })
    self.checkdstate()
  },
  //删除输入
  hideName(e) {
    let self = this
    let info = self.data.info
    info.name = ''
    self.setData({
      info: info
    })
  },
  hideIDnum(e) {
    let self = this
    let info = self.data.info
    info.IDnum = ''
    self.setData({
      info: info
    })
  },
  //验证按钮状态
  checkdstate() {
    let self = this
    let isdisabled = self.data.isdisabled
    if (self.data.info.name && self.data.info.IDnum) {
      isdisabled = false,
        self.setData({
          isdisabled: isdisabled
        })
    } else {
      isdisabled = true
      return false
    }
  },
  //发起认证
  certifyClick() {
    let self = this
    let info = self.data.info
    if (!common.isNullOrEmpty(info.name)) {
      //验证真实姓名是否符合要求的格式（2到20位汉字）
      var reg = /^[\u4E00-\u9FA5]{2,20}$/
      if (!reg.test(info.name)) {
        common.showToast('您输入的真实姓名不正确，请重新输入')
        return
      }
    }
    if (!common.isNullOrEmpty(info.IDnum)) {
      //验证身份证号是否符合要求的格式
      var IDnum = common.checkIDCard(info.IDnum)
      if (!IDnum) {
        common.showToast('您输入的身份证无效，请重新输入有效证件')
        return
      }
    }

    let postData = {
      MallID: getApp().globalData.mallId,
      Name: info.name,
      IDCard: info.IDnum,
    }
    common.invokeAPI(getApp().globalData.domain + 'api/custom/common/GetIdCheck', postData, {
      successCallback(res) {
        if (res.m == 1) {
          //m=1就是实名验证成功,跳转回登录页
          common.setCookie('ischeck', true) //把标识存入cookie中，不存入链接中是因为进入登录页会刷新2次传的值会丢失
          common.goAuthPage(self.pageUrl);  //跳入登录页
        }
      },
      errorCallback(res){
        wx.showModal({
          title: '提示',
          content: res.e,
          confirmText: '确认',
          showCancel:false,
          complete: function (res) {
              common.goHomePage();
          },
        })
      }
    })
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

  /**
   * 用户点击右上角分享
   */
  onShareAppMessage: function () {

  }
}))
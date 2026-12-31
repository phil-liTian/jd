
// views/tuan/order/list.js
const master = require("../../../../utils/app/master.js");
const common = require("../../../../utils/common.js");
const api = require('../../../../utils/config/api.js');

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    isShowAlert: false,
    uploadimageShow: 'none',
    msg: '',
    alertMsg: '',
    id: '',
    OrderId: "",
    inputTitle: '',
    Photo: [],
    submited: false,//防止重复提交
    subStatus: 1,//0 保存 1 提交
    reportId: '',
    initImgs: []
  },

  addImage() {
    let self = this;
    self.setData({
      uploadimageShow: 'block'
    })
    self.selectComponent('#uploadImgComponet').selectImg();
  },
  save() {
    let self = this;
    this.setData({
      subStatus: 0
    })
    self.sendData();
  },
  submit() {
    let self = this;
    self.setData({
      subStatus: 1
    })
    self.msgSecCheck();
  },
  msgSecCheck() {
    let self = this;
    let alr = ''
    // let { msg , inputTitle } = this.data
    if (common.isNullOrEmpty(self.data.inputTitle)) {
      alr = "请填写标题"
    }
    if (common.isNullOrEmpty(self.data.msg)) {
      alr = "请填写正文"
    } else {
      self.data.msg.length < 15 ? alr = "正文字数需不少于15字" : '';
    }
    if (self.data.Photo.length < 1) {
      alr = "请上传照片"
    }
    if (self.data.submited) {
      alr = "请勿重复提交"
    }
    if (!common.isNullOrEmpty(alr)) {
      self.setData({
        alertMsg: alr,
        isShowAlert: true
      })

    } else {
      self.sendData()
    }

  },
  sendData() {
    let self = this;
    let postData = {
      OnTrialProductId: self.data.id,
      Title: self.data.inputTitle,
      Content: self.data.msg,
      Photos: self.data.Photo,
      Mallid: getApp().globalData.mallId,
      Status: self.data.subStatus,
      OrderId: self.data.OrderId
    }
    self.setData({
      submited: true
    })
    wx.showLoading();
    let url = `${api.ApiRootUrl_Custom}THGC/SubmitTrialReport`;
    common.invokeAPI(url, postData, {
      successCallback: function (res) {
        wx.hideLoading();
        if (res.m === 1) {
          if (getCurrentPages().length == 1) { //说明当前是第一页
            common.goRoutePage(self.domain + 'a/custom/' + getApp().globalData.mallId + '/probation/index/index', "redirectTo");
          } else {
            wx.navigateBack({
              delta: 1
            })
          }
        }
      }, errorCallback: function (res) {
        wx.hideLoading();
        self.setData({
          submited: false
        })
        common.showToast(common.isNullOrEmpty(res.e) ? "提交失败请重试" : res.e)
      }
    })

  },
  inputText(e) {
    let self = this;
    self.setData({
      inputTitle: e.detail.value
    })
  },
  //上传图片和删除图片时判断提交按钮状态，以及留言状态
  uploadStatus: function (e) {
    if (e.detail.hasOwnProperty('folderFilePaths')) {
      this.setData({
        Photo: e.detail.folderFilePaths
      })
    }
    if (e.detail.hasOwnProperty('value')) {
      this.setData({
        msg: e.detail.value
      })
    }
    if (this.data.Photo.length < 1) {
      this.setData({
        uploadimageShow: 'none'
      })
    }
    wx.hideLoading();
  },
  getDetailData() {
    let self = this;
    let postData = {
      TrialReportId: self.data.reportId,
      Mallid: getApp().globalData.mallId
    }
    let url = `${api.ApiRootUrl_Custom}THGC/GetTrialReportDetail`;
    common.invokeAPI(url, postData, {
      successCallback: function (res) {
        if (res?.d) {
          let { Content, Title, Photos } = res.d
          self.setData({
            inputTitle: !!Title ? Title : '',
            msg: Content,
            Photo: !!Photos ? Photos : []
          })
          if (!!Photos && Photos.length > 0) {
            self.setData({
              uploadimageShow: false
            })
            let swipArray = res.d.Photos.map((item) => {
              return { path: common.formatImgUrl(item, 750, 500, 0, 100, 'jpg', 1), filePath: item.replace("sp_mall", "") };
            })
            self.setData({
              initImgs: swipArray
            })
          }
        }
      }, errorCallback: function (err) {
        common.showToast(common.isNullOrEmpty(err.e) ? "请求失败" : err.e)
      }
    })
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    debugger
    this.setData({
      id: common.isNullOrEmpty(options.id) ? '' : options.id,
      OrderId: common.isNullOrEmpty(options.oid) ? '' : options.oid,
      reportId: common.isNullOrEmpty(options.reportId) ? '' : options.reportId
    })
    if (!common.isNullOrEmpty(options.reportId)) {
      this.getDetailData();
    }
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
})
)
// views/tuan/order/list.js
const master = require("../../../../utils/app/master.js");
const common = require("../../../../utils/common.js");
const api = require('../../../../utils/config/api.js');

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    id: '',
    detailData: {},
    isShare: false,//用于区分分享
    inviteURL: '',
    autoplay: true
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      id: common.isNullOrEmpty(options.id) ? '' : options.id,
      isShare: common.isNullOrEmpty(options.isShare) ? false : options.isShare,
      inviteURL: `${this.domain}a/custom/${getApp().globalData.mallId}/invite/index`
    })
    this.getDetailData();
  },
  getDetailData() {
    let self = this;
    let postData = {
      TrialReportId: self.data.id,
      Mallid: getApp().globalData.mallId
    }
    let url = `${api.ApiRootUrl_Custom}THGC/GetTrialReportDetail`;
    common.invokeAPI(url, postData, {
      successCallback: function (res) {
        if (res?.d) {
          let swipArray = [];
          res.d.Photos.forEach((item) => {
            swipArray.push(common.formatImgUrl(item, undefined,
              undefined, 0, 100, 'jpg', 1));
          })
          res.d.OnTrialImg = common.formatImgUrl(res.d.OnTrialImg, 45, 45, 0, 100, 'jpg', 1);
          res.d.Sketch = common.formatImgUrl(res.d.Sketch, 150, 150, 0, 100);
          res.d.Avatar = common.formatImgUrl(res.d.Avatar, 130, 130, 0, 100, 'jpg', 1);
          res.d.swipArray = swipArray;
          res.d.SubmitTime = common.dateFormat(res.d.SubmitTime, "yyyy-MM-dd HH:mm:ss");
          res.d.PointsShow = common.numSeparateFormat(res.d.Points);
          self.setData({
            detailData: res.d
          })
        }
      }, errorCallback: function (err) {
        common.showToast(common.isNullOrEmpty(err.e) ? "请求失败" : err.e)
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
    let self = this;
    let shareUrl = this.shareUrl
    if (self.data.detailData.IsCsurrentUser && self.data.detailData.CanShare) {
      let url = `${this.domain}a/custom/${getApp().globalData.mallId}/probation/report/detail?id=${self.data.id}&isShare=true`;
      shareUrl = "/pages/index/index?q=" + encodeURIComponent(url);
    }
    return {
      title: self.data.detailData.OnTrialName,
      path: shareUrl,
      imageUrl: ''
    }
  }
})
)
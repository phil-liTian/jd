// views/comment/add/add.js
var $mid = 0;
const common = require('../../../utils/common.js');
const master = require("../../../utils/app/master.js");
const api = require('../../../utils/config/api.js');
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    msg: '',
    _sid: '',
    pageTitle: '写评论',
    Photo:'',
    processing:false,
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function(options) {
    var that = this;
    $mid = that.mallId;
    this.setData({
      _sid: options.rid
    })

  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function() {

  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function() {

  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function() {

  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function() {

  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function() {

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function() {

  },

  //提交评论
  sendComment: common.throttle(function() {
    var that = this;
    var postData = {
      RID: this.data._sid,
      MallID: $mid,
      Content: that.data.msg,
      Photo: that.data.Photo
    }
    common.invokeAPI(api.ApiRootUrl_Home + "comment/PostComment", postData, {
      successCallback: function(res) {
        if (res != null && res.m == 1) {
          that.setData({
            processing: false
          })
          if (getCurrentPages().length == 1) { //说明当前是第一页
              common.goRoutePage(that.domain + 'a/home/' + $mid + '/shop/detail?id=' + that.data._sid, "redirectTo");
            } else {
              wx.navigateBack({
                delta: 1
              })
          }
        }
      },
      errorCallback: function(res) {
        console.log("errorCallback = " + JSON.stringify(res));
        common.showToast(res.e)
        that.setData({
          processing: false
        })
      }
    });

  }),

  msgSecCheck: function(){
    var that = this;
    if (that.data.processing) {
      common.showToast('请勿重复提交')
      return;
    }
    var postData = {
      MallID: $mid,
      MsgContent: that.data.msg
    }
    that.setData({
      processing: true
    })
    common.invokeAPI(api.ApiRootUrl_LiteApp + 'SecCheck/MsgSecCheck', postData, {
      successCallback: function (res) {
        if (res != null && res.m == 1) {  
          that.sendComment();
        }
      },
      errorCallback: function (res) {
        //common.showToast(res.e)
        that.setData({
          processing: false
        })
        wx.navigateBack({
          delta: 1
        });
      }
    });
  },

  //提交评论
  sendData: function() {
    var that = this
    if (common.isNullOrEmpty(that.data.msg) || that.data.msg.length < 5) {
      common.showToast('请填写至少5个字')
      return;
    }
   
    that.msgSecCheck()
  },
  //上传图片和删除图片时判断提交按钮状态，以及留言状态
  uploadStatus: function(e) {
    if (e.detail.hasOwnProperty('folderFilePaths')) {
      let Photo = e.detail.folderFilePaths.length?e.detail.folderFilePaths.join(','):'';
      this.setData({
        Photo
      })
    }
    if (e.detail.hasOwnProperty('value')) {
      this.setData({
        msg: e.detail.value
      })
    }
  },
}))
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');

Page(master.build({


  /**
   * 页面的初始数据
   */
  data: {
    id:'',
    pagedata:{},
    imgList: [],
    orderNo: '',
    isOcr: false,
    pageLoading: false,
    submitTime: '',
    billPhotoList: [],
    identifyStatusStr: '审核中',
    identifyStatus: null,
    consumeBonus: '',
    consumeStatus: null,
    consumeStatusStr: '',
    consumeMessage: '',
    requestTime: '',
  },
  getOcrData() {
    const self = this
    common.invokeAPI(
      getApp().globalData.domain + 'api/photobonus/Ticket/GetDetail',
      {
        mallId: getApp().globalData.mallId,
        orderNo: self.data.orderNo
      },
      {
        successCallback(res) {
          if(res?.d?.data) {
            self.setData({
              submitTime: res.d.data.submitTime,
              requestTime: res.d.data.requestTime,
              billPhotoList: res.d.data.billPhotoList,
              identifyStatus: res.d.data.identifyStatus,
              identifyStatusStr: {
                1: '审核通过',
                3: '未通过审核',
              }[res.d.data.identifyStatus],
              consumeBonus: res.d.data.consumeBonus,
              consumeStatus: res.d.data.consumeStatus,
              consumeStatusStr: {
                2: '审核通过',
                3: '未通过审核',
              }[res.d.data.consumeStatus] || '审核中',
              consumeMessage: res.d.data.consumeMessage,
            })
          }
        },
        errorCallback(res) {
          
        },
      }
    )
  },
  getdata:function(){
    let self = this;
    common.invokeAPI(api.ApiRootUrl_User + "user/ApplyRecordDetals", { id: self.data.id }, {
      successCallback: function (res) {
        if (res.m != 1 || res.d == null) {
          common.showToast("数据不存在!");
          common.goRoutePage(self.domain + 'a/user/' + getApp().globalData.mallId + "/ApplyRecord");
        }else{
          var model = res.d;
          model.CreateTime = common.dateFormat(model.CreateTime, "yyyy-MM-dd HH:mm:ss")
          if (model.PosTicketPhotoList != null && model.PosTicketPhotoList.length > 0) {
            var str = "";
            var imgsrclist =[];
            for (var i = 0, len = model.PosTicketPhotoList.length; i < len; i++) {
              var img = model.PosTicketPhotoList[i];
              var hrefimg = common.formatImgUrl(common.img_folder + "/" + img);
              if (len == 1){
                var srcimg = common.formatImgUrl(common.img_folder + "/" + img);
              }else{
                var srcimg = common.formatImgUrl(common.img_folder + "/" + img, 110, 110);
              }
              model.PosTicketPhotoList[i] = srcimg;
              imgsrclist.push(hrefimg);
            }
            self.setData({
              imgList: imgsrclist
            })
          }
          self.setData({
            pagedata: model
          })
    
        }

      }
    })
  },
  //撤销上传
  revoke:function(){
    let self = this;
    wx.showModal({
      title: '',
      content: '确定要撤销上传吗?',
      showCancel: true,
      cancelText: '取消',
      cancelColor: '',
      confirmText: '确定',
      confirmColor: '',
      success: function(res) {
        if (res.confirm) { //这里是点击了确定以后
          common.invokeAPI(api.ApiRootUrl_User + "user/ApplyRecordRevoke", { MallID: getApp().globalData.mallId, id: self.data.id }, {
            successCallback: function (res) {
              if (res.m == 1) {
                  common.showToast("撤销成功");
                  setTimeout(function () {
										common.goRoutePage(self.domain + 'a/user/' + getApp().globalData.mallId + "/ApplyRecord",'redirectTo')
                  }, 1000);
                }
            },
            errorCallback: function (res) {
              common.showToast(res.e)
            }
          });
       }
      },
      fail: function (res) {
        
      },
      complete: function(res) {},
    })

  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      id:options.id,
      jifen: getApp().globalData.jifen,
      orderNo: options.orderNo,
      isOcr: options.ocr == '1',
      pageLoading: true
    })
    if(options.ocr == '1') {
      this.getOcrData()
    }else {
      this.getdata();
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

  // /**
  //  * 用户点击右上角分享
  //  */
  // onShareAppMessage: function () {

  // },

  imgPreview: function (e) {
    common.imgPreview(e);
  }
}))
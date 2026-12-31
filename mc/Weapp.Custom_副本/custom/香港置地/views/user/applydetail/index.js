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
    billPhotoInfoList: [],
    identifyStatusStr: '审核中',
    identifyStatus: null,
    consumeBonus: '',
    consumeStatus: null,
    consumeStatusStr: '',
    consumeMessage: '',
    requestTime: '',
    shopName: '',
    tradeTime: '',
    amount: '',
    completeTime: '',
    showPreviewModal: false,
    currentImage: '',
    rotate: 0,
    rotateRatioScale: 1,
    pixelRatio: 1,
    riskSiftInfoDto: null,
    activePic: '1',
    reBillPhotoUrl: ''
  },
  getOcrData() {
    const self = this
    common.invokeAPI(
      getApp().globalData.domain + 'api/photobonus/reShot/order/detail',
      {
        mallId: getApp().globalData.mallId,
        auditNo: self.data.auditNo,
        userId: common.getUid()
      },
      {
        successCallback(res) {
          if(res?.d?.data) {
            const billPhotoInfoList = res.d.data.billPhotoInfoList?.length ? res.d.data.billPhotoInfoList.map(m => {
              return {
                manualRotateAngle: m.manualRotateAngle || 0,
                rotateAngle: m.rotateAngle || 0,
                receiptImgUrl: m.receiptImgUrl || '',
                rotate: (Math.abs(360+m.manualRotateAngle-m.rotateAngle)+360)%360,
                rotateRatioScale: 1,
                topStyle: 0,
                boxHeight: 'auto'
              }
            }) : []
            self.setData({
              submitTime: res.d.data.submitTime,
              requestTime: res.d.data.requestTime,
              billPhotoInfoList,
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
              consumeMessage: res.d.data.consumeMessage || res.d.data.consumeReason,
              completeTime: res.d.data.auditFinishTime,
              auditStatusStr: {
                1: '待审核',
                2: '审核中',
                3: '审核通过',
                4: '审核驳回',
              }[res.d.data.auditStatus],
              auditStatus: res.d.data.auditStatus,
              reBillPhotoUrl:  res.d.data.reBillPhotoUrl
            })
            if(res.d.data.receiptInfo) {
              self.setData({
                shopName: res.d.data.receiptInfo.shopInfo?.length ? res.d.data.receiptInfo.shopInfo[0].shopName : '',
                tradeTime: res.d.data.receiptInfo.tradeTime,
                amount: res.d.data.receiptInfo.amount,
              })
            }
            if(res.d.data.riskSiftInfoDto) {
              self.setData({
                riskSiftInfoDto: res.d.data.riskSiftInfoDto,
              })
            }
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
  loadimage(e) {
    if(e?.detail) {
      const { width, height } = e.detail
      const i = e.currentTarget.dataset.index
      const billPhotoInfoList = this.data.billPhotoInfoList
      const isRotate = billPhotoInfoList[i].rotate === 0 || billPhotoInfoList[i].rotate === 180
      const rotateRatioScale = isRotate ? 1 : width/height
      billPhotoInfoList[i].rotateRatioScale = rotateRatioScale
      // 实际宽高
      const w = 626
      const h = height * (626 / width)
      const bh = w * ( 626 / h )
      billPhotoInfoList[i].topStyle = isRotate ? 0 : (bh/2 - h/2) + 'rpx'
      billPhotoInfoList[i].boxHeight = isRotate ? 'auto' : (bh + 'rpx')
      this.setData({
        billPhotoInfoList
      })
    }
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      id:options.id,
      jifen: getApp().globalData.jifen,
      auditNo: options.auditNo,
      isOcr: options.ocr == '1',
      pageLoading: true
    })
    this.getOcrData()
    const windowInfo = wx.getWindowInfo()
    this.setData({
      pixelRatio: windowInfo.pixelRatio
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

  // /**
  //  * 用户点击右上角分享
  //  */
  // onShareAppMessage: function () {

  // },

  imgPreview: function (e) {
    const currentImageIndex = e.target.dataset.index
    const img = e.target.dataset.picdata
    this.setData({
      showPreviewModal: true,
      currentImage: img,
      rotate: this.data.billPhotoInfoList[currentImageIndex].rotate,
      rotateRatioScale: this.data.billPhotoInfoList[currentImageIndex].rotateRatioScale,
    })
  },
  handleModalTap() {
    this.setData({
      showPreviewModal: false,
    })
  },
  handlePicTap(e) {
    const i = e.target.dataset.index
    this.setData({
      activePic: i,
    })
  }
}))
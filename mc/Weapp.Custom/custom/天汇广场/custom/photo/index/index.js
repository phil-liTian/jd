// views/promotion/activity/index.js
const common = require('../../../utils/common.js');
const master = require("../../../utils/app/master.js");
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    windowHeight: '',
    popShow: false,
    scanType: 3,
    applyRecordUrl: getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/ApplyRecord',
    bounusImage:{
      type1:'',
      type2:'',
      type3:'',
      type4:'',
    },
    chooseimage:{
      type1:'',
      type2:'',
      type3:'',
      type4:'',
    },
    bonusImgList:[],
    PosTicketBonusBottomDesc:'',//拍照积分说明
    regeneratorRuntime: require('../../../lib/runtime'),
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function(options) {},

  onShow: function() {
    
  },


  //拍照积分
  cameraBtnclick: function(e) {
    let self = this;
    var type = e.currentTarget.dataset.type;

		 wx.chooseImage({
      count: 1,
      sizeType: ['compressed'],
      sourceType: ['album', 'camera'],
      success: async function(res) {
        let wxFilePath = res.tempFiles[0].path;
        self.setData({
          ['chooseimage.type' + type]: wxFilePath
        })
        try{
          let resFile = await common.getUploadImageData(wxFilePath);
          if(!common.isNullOrEmpty(resFile.filePath)){
            self.setData({
              ['bounusImage.type' + type]: resFile.filePath
            })
            var bImgList = []
            for (var key in self.data.bounusImage) {
              if( !common.isNullOrEmpty(self.data.bounusImage[key]) ){
                bImgList.push(self.data.bounusImage[key])
              }
            }
            self.setData({
              bonusImgList:bImgList,
           })
          }
        }catch(e){}
      },
    })

  },
  //上传 图片
  submitPhoto: function(){
    var self = this
    var bImgList = self.data.bonusImgList
    if(bImgList.length < 2){
      return false
    }

    wx.showLoading();
    common.invokeAPI(getApp().globalData.domain + 'api/user/user/RegisterPosTicket', {
      MallID: getApp().globalData.mallId,
      PosTicketPhotoList: bImgList
    }, {
      successCallback: function(res) {
        
        wx.hideLoading();
        if (res.m == 1) {
          common.goRoutePage(getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + "/SelfIntegralOK?scanType=" + self.data.scanType, "reLaunch");
        }
      },
      errorCallback: function(res) {
        wx.hideLoading();
        //如果没有会员卡的话，就跳转到开卡页面
        if (res.m == 403) {
          self.gotoOBC();
        } else {
          common.showToast(common.errMsg(res.e));
          //ui_ctrl.showError(errMsg(res.e));
        }
      }
    });
  },

  gotoOBC: function(message) {
    let self = this;
    let localurl = getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/selfintegral';
		var url = getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + "/obc?redirectUrl=" + encodeURIComponent(localurl);
    common.goRoutePage(url, "reLaunch");
  },

  //扫码积分配置
  getConsumeConfig: function() {
    let self = this;
    common.invokeAPI(getApp().globalData.domain + 'api/user/user/GetMallBonusConfig', {
      MallID: getApp().globalData.mallId
    }, {
      successCallback: function(res) {
        if (!common.isNullOrEmpty(res.d)) {
          var data = res.d;
          if (!common.isNullOrEmpty(res.d.PosTicketBonusBottomDesc)) {
            self.setData({
              PosTicketBonusBottomDesc: data.PosTicketBonusBottomDesc
            });
          }
        }
      }
    })
  },


  showPop(){
    this.setData({
      popShow: !this.data.popShow
    })
  },
  /**
   * 加载更多
   */
  loadMore: function() {
    
  },
  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function() {
    this.getConsumeConfig()
  },
}))
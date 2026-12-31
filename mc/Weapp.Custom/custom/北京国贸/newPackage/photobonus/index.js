const master = require("../../utils/app/master.js");
const common = require("../../utils/common.js");
const api = require('../../utils/config/api.js');

Page(master.build({
  data: {
    windowHeight: getApp().globalData.windowHeight,
    scanType: -1, //
    mallCardData: {}, //会员卡数据
    consumeConfigData: {}, //扫码积分配置数据
    urldata: {}, //页面跳转地址
    mybonusUrl: '', //我的积分url
    applyRecordUrl: '', //拍照记录
    isNotMember: true, //判断是否开卡
    mpdata: {},
    isOpenInvoiceDiscern: false,//是否支持小票ai识别
    isInvoiceAutomaticPass: false, //是否自动审核通过
    subscribeMessageConfig: [
      {
        msgkey: 500,
        template: null
      }
    ],
    previewImage1: '',
    previewImage2: '',
    imageurl1: '',
    imageurl2: '',
    showTip: false,
    contenttext1: '',
    contenttext2: '',
  },
  deleteImage(e) {
    const index = e.currentTarget.dataset.index
    this.setData({ ['previewImage'+index]: '', ['imageurl'+index]: '' })
  },
  async takeCamera(e) {
    const self = this
    const index = e.currentTarget.dataset.index
    await self.requestSubscribeMessageByMsgkey(500)
    wx.chooseImage({
      count: 1,
      sizeType: ['original'],
      sourceType: ['album', 'camera'],
      success: async function (res) {
        let file = res.tempFiles[0];
        let wxFilePath = await self.getCompressWxImage(file);
        wx.showLoading({
          title: '上传中...'
        })
        let resFile = await common.getUploadImageData(wxFilePath);
        if(resFile) {
          self.setData({ ['previewImage'+index]: resFile.fullPath, ['imageurl'+index]: resFile.filePath })
        }
        wx.hideLoading()
      },
      fail: function (res) {
        if (res.errMsg.search('fail cancel') == -1) {
          common.showToast('图片选取失败 ：' + res.errMsg)
        }
      },
    })
  },
  getCompressWxImage(file) {
    return new Promise((resolve, reject) => {
      if (file.size <= (512*1024)) {
        resolve(file.path);
        return;
      }
      let qlt = Math.floor(512*1024*100/file.size)
      wx.compressImage({
        src: file.path,
        quality: qlt,
        success: (res) => {
          console.log(qlt)
          resolve(res.tempFilePath);
        },
        fail: () => {
          reject();
        },
      });
    })
  },
  getdata: function () {
    let self = this;
    if (self.data.scanType <= 0) {
      common.invokeAPI(api.ApiRootUrl_User + "User/GetSelfIntegralGuide", {
        MallID: getApp().globalData.mallId
      }, {
        successCallback: function (res) {
          var scanType;
          if (res.m == 1) {
            if (res.d.IsScanBonus && res.d.IsPhotoBonus) {
              scanType = 3;
            } else if (res.d.IsScanBonus) {
              scanType = 2;
            } else if (res.d.IsPhotoBonus) {
              scanType = 1;
            }
          } else {
            scanType = 3;
          }
          self.setData({
            scanType: scanType,
            mpdata: res.d
          });
        }
      });
    }
    self.getMallCard();
    self.getConsumeConfig();
    //我的积分跳转到积分详情
    var mybonusUrl = self.domain + 'a/user/' + getApp().globalData.mallId + "/Point/List";
    //跳转到拍照申请记录
    var applyRecordUrl = self.domain + 'a/user/' + getApp().globalData.mallId + "/ApplyRecord";

    //跳转到积分指南
    var selfintegralGuideUrl = self.domain + 'a/user/' + getApp().globalData.mallId + "/SelfintegralGuide";
    //扫码积分
    self.setData({
      mybonusUrl: mybonusUrl, //我的积分url
      applyRecordUrl: applyRecordUrl, //拍照记录

    })

  },
  isUploadUserInfo: function () {
    let self = this;
    if(!self.data.imageurl1) {
      common.showToast('请上传销售小票')
      return
    }
    wx.showLoading({
      title: '',
      mask: true,
    })
    common.invokeAPI(self.domain+'api/customv3/BJGM/VipBuffetBonus_MK', {
      MallID: getApp().globalData.mallId,
      salesImg: self.data.previewImage1,
      payImg: self.data.previewImage2,
    }, {
      successCallback: function (res) {
        wx.hideLoading();
        if (res.d?.bizCode == 1) {
          common.goRoutePage(self.domain + 'a/user/' + getApp().globalData.mallId + "/SelfIntegralOK?scanType=" + self.data.scanType, 'redirectTo');
        }else {
          common.showToast(common.errMsg(res.d?.msg));
        }
      },
      errorCallback: function (res) {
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
  gotoOBC: function (message) {
    let self = this;
    let localurl = self.domain + 'a/user/' + getApp().globalData.mallId + '/selfintegral';
    var url = self.domain + 'a/user/' + getApp().globalData.mallId + "/obc?redirectUrl=" + encodeURIComponent(localurl);
    common.goRoutePage(url, "reLaunch");
  },

  //扫码积分配置
  getConsumeConfig: function () {
    let self = this;
    common.invokeAPI(api.ApiRootUrl_User + 'user/GetConsumeConfig', {
      MallID: getApp().globalData.mallId
    }, {
      successCallback: function (res) {
        if (!common.isNullOrEmpty(res.d)) {
          var data = res.d;
          if (!common.isNullOrEmpty(res.d.ConsumeDesc)) {
            data.ConsumeDesc = data.ConsumeDesc;
          } else {
            data.ConsumeDesc = '';
          }
          //跳转到积分指南
          var selfintegralGuideUrl = self.domain + 'a/user/' + getApp().globalData.mallId + "/SelfintegralGuide";
          var nomorlDes = "不知如何" + getApp().globalData.jifen + "？看看";
          var lightDes = "自助" + getApp().globalData.jifen + "指南";
          if (!common.isNullOrEmpty(res.d.ConsumeCenterDesc)) {
            var desc = res.d.ConsumeCenterDesc;
            var subDesc = desc.substring(desc.indexOf('{') + 1, desc.lastIndexOf('}'));
            if (common.isNullOrEmpty(res.d.ConsumeCenterDescURL) || desc.indexOf('{') == -1 || desc.lastIndexOf('}') == -1 || subDesc == "" || subDesc.replace(/{/g, "").replace(/}/g, "") == "") {
              desc = desc.replace(/{/g, "").replace(/}/g, "");
              nomorlDes = desc;
              lightDes = "";
              selfintegralGuideUrl = "";
            } else {
              var strDesc = subDesc.replace(/{/g, "").replace(/}/g, "");
              lightDes = strDesc;
              nomorlDes = desc.substring(0, desc.indexOf('{'));
              selfintegralGuideUrl = res.d.ConsumeCenterDescURL;
            }

          }
          data.nomorlDes = nomorlDes;
          data.lightDes = lightDes;
          data.url = selfintegralGuideUrl;
          self.setData({
            consumeConfigData: data
          });

        }
      }
    })
  },
  getMallCard: function () {
    let self = this;
    wx.showLoading({
      title: '',
    });
    common.invokeAPI(api.ApiRootUrl_User + "user/GetMallCardInfo", {
      MallID: getApp().globalData.mallId
    }, {
      successCallback: function (res) {
        wx.hideLoading();
        self.setData({
          isNotMember: false
        })
        var data = res.d;
        var cardnoArr = res.d.CardNo.split("");
        var cardnoformat = "";
        for (var i = 0; i < cardnoArr.length; i++) {
          if ((i + 1) % 4 != 0) {
            cardnoformat += cardnoArr[i];
          } else {
            cardnoformat += (cardnoArr[i] + " ");
          }
        }
        data.cardnoformat = cardnoformat;
        var img;
        if (res.d.CardPhoto && res.d.CardPhoto.length > 0) {
          img = common.formatImgUrl(res.d.CardPhoto, 710, 420)
        } else {
          img = self.domain_res + 'mobile/css/1.0.0/images/card.png'
        }
        data.img = img;
        self.setData({
          mallCardData: data
        });

      },
      errorCallback: function (res) {
        wx.hideLoading();
        //如果没有会员卡的话，就跳转到开卡页面
        if (res.m == 403) {
          self.gotoOBC();
        } else {
          common.showToast(common.errMsg(res.e));
          //ui_ctrl.showError(errMsg(res.e));
        }
      }
    })
  },

  initMallRule: function (e) {
    let res = e.detail.res
    if(res && res.m == 1 && res.d) {
      this.setData({
        isInvoiceAutomaticPass : res.d.IsInvoiceAutomaticPass
      })
    }
  },
  
  getdata1 () {
    let self = this;
    const id = getApp().globalData.mallId == 12768 ? 25471 : 25546
    common.invokeAPI(api.ApiRootUrl_Content + "article/getdetail", { "id": id, mallId: getApp().globalData.mallId }, {
      successCallback: function (res) {
        if (res && res.d) {
          self.setData({
            contenttext1: res.d.c
          })
        }
      }, errorCallback: function (res) {
        common.showToast(res.e);
      },
    })
  },
  getdata2 () {
    let self = this;
    const id = getApp().globalData.mallId == 12768 ? 25472 : 25547
    common.invokeAPI(api.ApiRootUrl_Content + "article/getdetail", { "id": id, mallId: getApp().globalData.mallId }, {
      successCallback: function (res) {
        if (res && res.d) {
          self.setData({
            contenttext2: res.d.c
          })
        }
      }, errorCallback: function (res) {
        common.showToast(res.e);
      },
    })
  },

  closeTip: function () {
    this.setData({ showTip: false })
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({ jifen: getApp().globalData.jifen, showTip: true })
    this.getdata1()
    this.getdata2()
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
    this.getdata();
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
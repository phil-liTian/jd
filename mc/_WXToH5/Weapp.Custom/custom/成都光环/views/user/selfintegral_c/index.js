const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');

Page(master.build({

  /**
   * 页面的初始数据
   */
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
    regeneratorRuntime: require('../../../lib/runtime'),
    subscribeMessageConfig: [
      {
        msgkey: 500,
        template: null
      }
    ],
    giftdata:[],
    brandIndex:0,
  },

  getdata: function () {
    let self = this;
    //需要兼容之前的  如果不传参数  就直接从后台取数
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
          // self.GetscanType(scanType);
        }
      });
    } else {
      //self.GetscanType(scanType);
    }
    //页面元素赋值获取会员信息
    self.getMallCard();

    //扫码积分配置
    self.getConsumeConfig();
    //我的积分跳转到积分详情
    var mybonusUrl = self.domain + 'a/user/' + getApp().globalData.mallId + "/Point/List";
    //跳转到拍照申请记录
    var applyRecordUrl = self.domain + 'a/user/' + getApp().globalData.mallId + "/ApplyRecord";

    //无感积分补录申请地址
    let wuganUrl = self.domain + 'a/home/' + getApp().globalData.mallId + "/general/wxBusinessCircle";

    //跳转到积分指南
    var selfintegralGuideUrl = self.domain + 'a/user/' + getApp().globalData.mallId + "/SelfintegralGuide";
    //扫码积分
    self.setData({
      mybonusUrl: mybonusUrl, //我的积分url
      applyRecordUrl: applyRecordUrl, //拍照记录
      wuganUrl,
    })

  },

  scanCode: function () {
    let self = this;
    if (self.data.isNotMember) {
      // self.gotoOBC();
      return;
    }
    common.scanQRCode(function (res) {
      console.log(res.result)
      common.checkIntegral(res.result, common);
    });
  },
  //拍照积分
  cameraBtnclick: common.throttle(async function () {

    let self = this;
    if (self.data.isNotMember) {
      // self.gotoOBC();
      return;
    }
    if (self.data.mpdata.IsOpenInvoiceDiscern && self.data.isInvoiceAutomaticPass) {
      self.setData({
        isOpenInvoiceDiscern: self.data.mpdata.IsOpenInvoiceDiscern
      })
      self.selectComponent('#aiCamera').takealum();
    } else {
      await self.requestSubscribeMessageByMsgkey(500)
      wx.chooseImage({
        count: 1,
        sourceType: ['album', 'camera'],
        success: async function (res) {
          let file = res.tempFiles[0];
          try{
            let wxFilePath = await common.getCompressWxImage(file);
            try{
              wx.showLoading({
                title: '上传中...'
              })
              let resFile = await common.getUploadImageData(wxFilePath);
              wx.hideLoading()
              self.isUploadUserInfo(resFile);
            }catch(e){}
          }catch(e){}
        },
        fail: function (res) {
          if (res.errMsg.search('fail cancel') == -1) {
            common.showToast('图片选取失败 ：' + res.errMsg)
          }
        },
      })
    }
  }, 3000),
  isUploadUserInfo: function (res1) {
    let self = this;
    var imageUrl = res1.filePath;
    var bonusImgList = [];
    bonusImgList.push(imageUrl);
    wx.showLoading({
      title: '',
      mask: true,
    })
    common.invokeAPI(api.ApiRootUrl_User + 'user/IsUploadUserInfo', {
      MallID: getApp().globalData.mallId
    }, {
      successCallback: function (res2) {
        wx.hideLoading();
        if (res2.m == 1) {
          if (res2.d) { // 跳转到用户资料页面
            wx.hideLoading();
            common.goRoutePage(self.domain + 'a/user/' + getApp().globalData.mallId + "/UserInfoSubmit?scanType=" + self.data.scanType + "&PosTicketPhoto=" + imageUrl);

          } else { // 直接返回成功
            wx.showLoading();
            common.invokeAPI(api.ApiRootUrl_User + 'user/RegisterPosTicket', {
              MallID: getApp().globalData.mallId,
              PosTicketPhotoList: bonusImgList
            }, {
              successCallback: function (res) {
                wx.hideLoading();
                if (res.m == 1) {
                  common.goRoutePage(self.domain + 'a/user/' + getApp().globalData.mallId + "/SelfIntegralOK?scanType=" + self.data.scanType, "reLaunch");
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
          }

        }
      },
      errorCallback: function (res) {
        wx.hideLoading();
      }
    })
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

  aiChooseImage: function () {

  },

  //获取积分换礼列表数据前十条
  getGift(first) { //first:表示是否从第一页重新加载
    let _this = this;
    if (_this.data.loading) { //加载中
      return;
    }
    if (first) //如果重新加载则初始化pageIndex=1；items=[]
    {
      _this.setData({
        pageIndex: 1,
        giftitems: [],
        over: false,
        dataNone: "none"
      })
    }

    let postData = {
      mid: getApp().globalData.mallId,
      pi: 1,
      ps: 10,
      cid: '',
      bs: '',
      ce: 1,
    };
    // 加载中
    this.setData({
      loading: true,
      loadText: '正在加载中...'
    })
    wx.showLoading({
      title: '加载中',
      mask: true
    })
    common.invokeAPI(api.ApiRootUrl_Gift + 'giftmanager/GetGiftInfoList', postData, {
      successCallback: (res)=> {
        wx.hideLoading();
        let result = res.d;
        let list = _this.data.giftitems;
        _this.data.dataNone = "none";

        if (result == null || result.length == 0) { //没有数据的时候
        } else {
          for (let i = 0; i < result.length; i++) {
            let imgUrl = common.formatImgUrl(result[i].p, 292, 334, 1)
            if (result[i].iht) {
              imgUrl = common.formatImgUrl(result[i].tn, 292, 334, 1)
            }
            var integral = result[i].IsVipPrice ? result[i].DiscountBonus : result[i].b;
            var payMoney = result[i].IsVipPrice ? result[i].DiscountPayMoney : result[i].PayMoney;
            var marketPrice = result[i].MarketPrice

            list.push({
              id: result[i].id,
              img: imgUrl,
              title: result[i].n,
              integralOrg: integral,
              integral: common.numSeparateFormat(integral),
              href: getApp().globalData.domain + "a/gift/" + getApp().globalData.mallId + '/detail?gid=' + result[i].id,
              stock: result[i].sc,
              payType: result[i].PayType,
              payMoneyOrg: payMoney,
              payMoney: common.numSeparateFormat(payMoney),
              IsVipPrice: result[i].IsVipPrice,
              marketPrice: marketPrice,
              IsAboutBegin: result[i].IsAboutBegin,
              LimitStockType: result[i].LimitStockType,
              LimitStockCount: result[i].LimitStockCount,
            });
          }
        }

        _this.setData({
          giftitems: list,
        })
      },
      errorCallback: (res)=> {
        wx.hideLoading();
        wx.showToast({
          title: typeof (res.e) == 'undefined' ? "访问异常,请重试" : res.e,
          icon: 'none',
          duration: 2000
        })
      }
    }, 1);
  },

  //积分换礼swiper
  brandChange (e) {
    let idx = e.detail.current
    this.setData({
      brandIndex: idx,
    })
  },

  //点击左边翻页
  clickleft () {
    let brandIndex = this.data.brandIndex
    let num = brandIndex - 1 >= 0 ? brandIndex - 1 : 0
    this.setData({
      brandIndex: num,
    })
  },
  clickright () {
    let brandIndex = this.data.brandIndex
    let num = brandIndex + 1 < this.data.brandlist.length ? (brandIndex+1) : this.data.brandlist.length-1
    this.setData({
      brandIndex: num,
    })
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({ jifen: getApp().globalData.jifen })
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
    this.getGift(true);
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
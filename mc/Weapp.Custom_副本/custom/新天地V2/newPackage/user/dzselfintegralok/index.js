const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    pageData:{},
    a:'',
    b:'',
    c: '',
    d: '',
    e: '',
    f: '',
    g: '',
    h: '',
    s: '',
    z: '',
    errmsg:'',
    recommendData:{},
    phoneNumb:'',
    success:0,//1 扫码成功 2 扫码失败
    regeneratorRuntime: require('../../../lib/runtime'),
  },

  getdata:function(){
     let self = this;
    var data = {
      MallID: getApp().globalData.mallId,
      UID:"",
      a: self.data.a,
      b: self.data.b,
      c: self.data.c,
      d: self.data.d,
      e: self.data.e,
      f: decodeURI(self.data.f),
      g: decodeURI(self.data.g),
      h: self.data.h,
      s: decodeURI(self.data.s)
     };
    if (!common.isNullOrEmpty(self.data.z)) {
      data.z = decodeURI(self.data.z);
      }
    common.invokeAPI(self.domain + "api/custom/Point/XTDQRCode", data, {
        successCallback: function (res) {
          var data = res.d;
          //data.Success = true;
          self.setData({
            pageData:data,
            success:1
          });
          self.getrecommend();
          //self.GetWeiXinQR();
         
        },
      errorCallback: function (res) {
        var errmsg = "";
        //self.GetWeiXinQR();
        if (res.m > 0) {
          var data = res.d;
          switch (res.m) {
            case 3:
              errmsg = "积分领取失败，该小票已被积分";
              break;
            case 8:
              errmsg = "积分领取失败，该小票已被积分";
              break;
            default:
              errmsg = "积分领取失败，请至服务台向工作人员寻求帮助" + (res.e) ;
              break;
          }
          if (errmsg.length > 0) {
            self.setData({
              errmsg:errmsg,
              pageData:data,
              success: 3
            })
          }
          self.getrecommend();
        } else {
          switch (res.m) {
            case -2:
              errmsg = "积分领取失败，该小票已过期";
              break;
            default:
              errmsg = "积分领取失败，请至服务台向工作人员寻求帮助" + (res.e) ;
              break;
          }
          if (errmsg.length > 0) {
            self.setData({
              errmsg:errmsg,
              success: 2
            })
          }
          self.getrecommend();
        }
      },
    })
  },
  
  //拍照积分
  cameraBtnclick: function () {
    let self = this;
    wx.chooseImage({
      count: 1,
      sizeType: ['original', 'compressed'],
      sourceType: ['album', 'camera'],
      success: async function (res) {
        let wxFilePath = res.tempFiles[0].path;
        try{
          let resFile = await common.getUploadImageData(wxFilePath);
          self.isUploadUserInfo(resFile);
        }catch(e){}
      },
    })

  },
  isUploadUserInfo: function (res1) {
    let self = this;
    var imageUrl = res1.filePath;
    var bonusImgList = [];
    bonusImgList.push(imageUrl);
    common.invokeAPI(self.domain + 'api/user/user/IsUploadUserInfo', { MallID: getApp().globalData.mallId }, {
      successCallback: function (res2) {
        if (res2.m == 1) {
          if (res2.d) {// 跳转到用户资料页面
            common.goRoutePage(self.domain + 'a/user/' + getApp().globalData.mallId + "/UserInfoSubmit?scanType=" + self.data.scanType + "&PosTicketPhoto=" + imageUrl);

          } else {// 直接返回成功
            common.invokeAPI(self.domain + 'api/user/user/RegisterPosTicket', { MallID: getApp().globalData.mallId, PosTicketPhotoList: bonusImgList }, {
              successCallback: function (res) {
                if (res.m == 1) {
                  common.goRoutePage(self.domain + 'a/user/' + getApp().globalData.mallId + "/SelfIntegralOK?scanType=" + self.data.scanType, "reLaunch");
                }
              },
              errorCallback: function (res) {
                //如果没有会员卡的话，就跳转到开卡页面
                if (res.m == 403) {
                  self.gotoOBC(res.e);
                }
                else {
                  common.showToast(common.errMsg(res.e));
                  //ui_ctrl.showError(errMsg(res.e));
                }
              },
              showLoadingFun: function () { }
            });
          }

        }
      }, errorCallback: function (res) { }, showLoadingFun: function () { }
    })
  },
  gotoOBC: function (message) {
    let self = this;
    let localurl = self.domain + 'a/user/' + getApp().globalData.mallId + '/selfintegral'
    var url = self.domain + 'a/user/' + getApp().globalData.mallId + "/obc?redirectUrl=" + encodeURIComponent(localurl);
    common.goRoutePage(url, "reLaunch");
  },

  //打电话
  callPhone: function (e) {
    wx.makePhoneCall({
      phoneNumber: (e.currentTarget.dataset.tel),
    })
  },
  //获取商场配置
  getphoneNumb:function(){
    let self = this;
    common.invokeAPI(self.domain + "api/home/Mall/Get", { "ID": getApp().globalData.mallId}, {
      successCallback: function (res) {
        if (res != null && res.d != null) {
          self.setData({
            phoneNumb: res.d.Telphone
          })
        }
      }
    })

  },
  GetWeiXinQR:function() {
    //   let self = this;
    // common.invokeAPI(self.domain + "api/custom/WeiXin/GetWeiXinQR", { MallID: getApp().globalData.mallId }, {

    //   successCallback: function (res) {
    //     // var data = res.d;
    //     // $('#weixinqr').parents('.xf-ercode').show();
    //     // $('#weixinqr').attr('src', $SiteDomain + $mid + '/Other/QrCode?qr=' + data + '&w=115&h=115');
    //   },
    //   errorCallback: function (res) {
    //   },
      
    // });
  },
  //获取商场推荐位
  getrecommend: function () {
    var self = this;
    common.invokeAPI(self.domain + "api/content/Recommend/GetRecommend", { "MallID": getApp().globalData.mallId,ModuleID:6,RefID:self.data.pageData.ID,SubModuleID:61}, {
      successCallback: function (res) {
        if (res != null && res.d != null) {
          var imgUrl = common.formatImgUrl(res.d.Photo);
          res.d.Photo = imgUrl;
          if (!common.isNullOrEmpty(res.d.ResUrl)) {
            // var dataHref = res.d.ResUrl.replace("{PPRID}", res.d.ID);
            // res.d.ResUrl = dataHref;
          }else{
            res.d.ResUrl = '';
          }
          self.setData({
            recommendData: res.d
          })
        }
      }
    })

  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    var z = common.isNullOrEmpty(options.z)?'':options.z;
    var a = common.isNullOrEmpty(options.a) ? '' : options.a;
    var b = common.isNullOrEmpty(options.b) ? '' : options.b;
    var c = common.isNullOrEmpty(options.c) ? '' : options.c; 
    var d = common.isNullOrEmpty(options.d) ? '' : options.d;
    var e = common.isNullOrEmpty(options.e) ? '' : options.e;
    var f = common.isNullOrEmpty(options.f) ? '' : options.f;
    var g = common.isNullOrEmpty(options.g) ? '' : options.g; 
    var h = common.isNullOrEmpty(options.h) ? '' : options.h; 
    var s = common.isNullOrEmpty(options.s) ? '' : options.s;
    this.setData({
      a: a,
      b: b,
      c: c,
      d: d,
      e: e,
      f: f,
      g: g,
      h: h,
      s: s,
      z: z,
    });
    this.getphoneNumb();
    this.getdata();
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

  // }
}))
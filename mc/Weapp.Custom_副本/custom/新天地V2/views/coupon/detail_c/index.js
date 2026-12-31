const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const CUtil = require("../utils/CUtil.js");
const app = getApp();
var echoss = require('../certificationKit/echoss/echoss-lite-min.js');
var template = require('../certificationKit/template-min.js');

var page={
  /**
   * 页面的初始数据
   */
  data: {
    applyMerchList: [],
    
    testData: '待确认字段',

    isshowAlert: true,
    
    //是否启用口令核销
    IsPwdForVerify: false,
    //是否通过手机号码验证
    IsAuth: false,
    //是否结束加载数据
    isOver: false,
    //是否点击
    isClick: false,
    //初始化数据
    initData: {},
    //是否点击啦核销按钮
    isVeripopClick: false,
    //检查手机号是否通过验证的ajax是否执行完成（True：执行完成）
    isLoadCheckMobileAuth: false,
    //口令确定按钮
    showSureBtn: false,
    hideSureBtn: false,
    //口令数值
    codeVal:'',

    //埋点信息
    _st_data: {
      _cp: "wsk_coupon/MyCoupon/Details",
      _signid: 0,
      _tit: ""
    },

    isEchossInit: false,
    isshowPopArch: false,
    licenseID: "",
    _popArchLoad: false,
    _popArchType: -1,
    _popArchErrMsg: '',

    _testFlag: false,
    hiddenCopyBtn: true,
  },
  changeParentData: function () {
    var pages = getCurrentPages();//当前页面栈
    if (pages.length > 1) {
      var beforePage = pages[pages.length - 2];//获取上一个页面实例对象
      if (beforePage.changeData) {
        beforePage.changeData();//触发父页面中的方法
      }
    }
  },
  onLoad: function (options) {
    console.log('optionsoptions', options);
    this.setData({
      mallId: app.globalData.mallId,
      couponID: options.couponID || 0
    });
    
    template.initializeSuccess =  () => {
      if (this.data._testFlag){
        common.showToast('template.initialize success');
      }
      console.log("initialize success");

      this.setData({
        isshowPopArch: true
      })
      this.data.isUseClick = false;
    }
    template.preventTouchMove = function(){};
    // template.electronicSealUse = this.electronicSealUse;
    // template.electronicSealLoad = this.electronicSealLoad;
    // template.electronicSealStatus = this.electronicSealStatus;
    template.onBeforeStamp =  () => { 
      if (!this.data.initData.isEchoss) {
        return;
      }
      if (this.data._testFlag) {
        common.showToast('template.onBeforeStamp');
      }
      console.log("onBeforeStamp"); 
      this.electronicSealLoad();
    }

    template.certSuccess =  (result) => {
      if (!this.data.initData.isEchoss) {
        return;
      }
      if (this.data._testFlag) {
        common.showToast('template.certSuccess');
      }
      console.log('certSuccess', result);
      if (result != null){
        this.electronicSealUse(result.token);
      }
    }

    template.certError =  (errorCode, errorMessage) => { 
      if (!this.data.initData.isEchoss) {
        return;
      }
      if (this.data._testFlag) {
        common.showToast('template.certError');
      }
      
      console.log("certError: " + errorMessage + "(" + errorCode + ")"); 
      //电子印章自检测失败，支持二次印章
      this.electronicSealStatus(2, errorMessage + "(" + errorCode + ")");
    }   

  },
  electronicSealStatus(type, msg){
    this.setData({
      _popArchLoad: false,
      _popArchType: type,
      _popArchErrMsg: msg || ''
    })
  },
  electronicSealLoad(){
    this.setData({
       _popArchLoad: true,
      _popArchType: -1
    })
  },
  onShow: function(){
    this.getDetail();
  },
  getDetail(){
    //关闭电子印章和印章界面
    let echossDataTemp = this.data.echossData;
    if (echossDataTemp != null){
      echossDataTemp.ckitClose = true;
      this.setData({
        isshowAlert: true,
        isshowPopArch: false,
        echossData: echossDataTemp
      })
    }else{
      this.setData({
        isshowAlert: true,
        isshowPopArch: false,
      })
    }
  
    let postData = {}, that = this, details = that.data;
    postData.CouponID = details.couponID;
    postData.UserID = that.uid;
    postData.MallID = details.mallId;
    common.invokeAPI(that.data.apiDomain + "/mycoupon/GetDetailByID", postData, {
      successCallback: function (res) {
        if (res.d != null) {
          let tempData = res.d;
          tempData.icon = CUtil.GetCouponTypeIcon(tempData.TypeID);
          tempData.VCode = CUtil.formatVCode(tempData.VCode);
          tempData.PartTime = CUtil.toNullTrim(tempData.PartTime);
          tempData.Desc = CUtil.formatCon(CUtil.toNullTrim(tempData.Desc));
          tempData.ConsumerHotline = CUtil.toNullTrim(tempData.ConsumerHotline);
          tempData.EntranceVoucherInfo = CUtil.toNullTrim(tempData.EntranceVoucherInfo);
          tempData.UseDesc = common.formatRichText(tempData.UseDesc);
          tempData.ValidityPeriodStart=common.dateFormat(tempData.ValidityPeriodStart, 'yyyy.MM.dd HH:mm:ss');
          tempData.ValidityPeriodEnd=common.dateFormat(tempData.ValidityPeriodEnd, 'yyyy.MM.dd HH:mm:ss');
          tempData.OperatorTime=common.dateFormat(tempData.OperatorTime, 'yyyy.MM.dd HH:mm:ss');
          tempData.OverdueTime=common.dateFormat(tempData.OverdueTime, 'yyyy.MM.dd HH:mm:ss');
          if (tempData.Verification == 3){
            that.GetShop(tempData.cvrID);
          }
          if (tempData.imgUrl.indexOf('CreateQrCode') > -1){
            tempData.isBarCode = false;
          }else{
            tempData.isBarCode = true;
          }
          //根据返回的值来设定
          tempData.isEchoss = tempData.IsAllApplyBusiness || (tempData.ApplyChannelList != null && tempData.ApplyChannelList.length > 0 && CUtil.inArray(tempData.ApplyChannelList, 25));
  
          var _popArchData = {
            _pic: `${that.data.home_mDomain}/${tempData.imgUrl}`,
            _vCode: tempData.VCode,
            _title: tempData.Name
          }
          //加载数据
          that.setData({
            initData: tempData,
            _popArchData: _popArchData,
          }); console.log('tempData', tempData);
          //使用的电子印章初始化
          if (tempData.isEchoss && tempData.UseState == 3) {
            that.initCkit();
          }

          that.GetMallHasPasswordForVerify();
          that.CheckMobileAuth();
        }
      }
    });
  },
  //获取商户信息
  GetShop: function (cvrID) {
    let that = this;
    var postData = {};
    common.invokeAPI(that.data.apiDomain + "/mycoupon/GetShopByCVRID?cvrID=" + cvrID, postData, {
      successCallback: function (res) {
        console.log('res', res)
        if (res != null) {
          //判断数据是否获取失败
          if (res.m == 0) {
            common.showToast(res.e);
            return;
          }
          let data = res.d;
          data.forEach(item=>{
            item.ShopList = item.ShopList.filter(function(item){return item.ShopName != null && item.ShopName != '';}).sort(function(a,b){
              return a.ShopName.localeCompare(b.ShopName);
            });
            
          });
          that.setData({
            applyMerchList: data
          })
          //处理”展示“是否存在,初始化商户信息
          data.forEach((item, index) => {
            if(item.ShopList.length > 1){
              let firstOne = 0;
              wx.createSelectorQuery().select(`#sbord_${item.ShopList[0].ShopID}`).boundingClientRect((rect) => {
                firstOne = rect.top;
              }).exec();
              wx.createSelectorQuery().select(`#sbord_${item.ShopList[item.ShopList.length - 1].ShopID}`).boundingClientRect((rect) => {
                //console.log('rect.top == firstOne', rect.top == firstOne);
                if(rect != null){
                  //console.log(firstOne, rect.top);
                  item.isShow = (rect.top - firstOne >= 60)
                  //item.isShow = (rect.top != firstOne)
                }
                that.setData({
                  applyMerchList: data
                })
              }).exec();
            }
          });
        }
      }
    });
  },
  //点击核销
  VeripopClick: function () {
    //关闭Loading
    //lib.hideLoading();
    this.ShowPwdForVerifyDiv();
  },
  //打开口令核销DIV
  ShowPwdForVerifyDiv: function () {
    let that = this, details = that.data;
    //判断手机是否通过验证
    if (!details.IsAuth) {
      //跳转到绑定手机号码页面
      common.goRoutePage(details.bindmobile_url + details.mallId + "/bindmobile?redirectUrl=");
      return;
    }
    details.isVeripopClick = false;
    //判断电子印章否
    
    // this.setData({
    //   isshowAlert: details.isEchossInit,
    //   isshowPopArch: details.isEchossInit
    // })
    if (details.isEchossInit){
      this.callCkitPage(details.licenseID);
    }else{
      this.setData({
        isshowAlert: details.isEchossInit,
        //isshowPopArch: details.isEchossInit
      })
      details.isUseClick = false;
    }
  },
  //口令核销
  PwdForVerify: function () {
    let that = this, details = that.data, $mid = details.mallId;
    if (details.isClick) {
      return;
    }
    details.isClick = true;
    if (details.codeVal == "" || !details.showSureBtn) {
      common.showToast('核销口令不能为空');
      details.isClick = false;
      return;
    }
    that.closeAlert();
    let postData = {};
    postData.vcode = CUtil.formatCon(details.initData.VCode);
    postData.pwd = details.codeVal;
    postData.mallID = $mid;
    postData.ChangeChannel = details._type;
    common.invokeAPI(that.data.apiDomain + "/mycoupon/PasswordVerification", postData, {
      successCallback: function (res) {
        if (res != null) {
          //核销成功
          common.showToast('核销成功');
          that.getDetail();
          //刷新上一页
          that.changeParentData();
        }
      },
      errorCallback: function (res) {
        details.isClick = false;
        if (res == undefined && res.m == undefined) {
          common.showToast('核销失败');
          return;
        }

        switch (res.m) {
          //判断是否启用啦口令核销功能，而手机没有通过验证
          case 29:
            //跳转到登录页面
            common.goAuthPage(encodeURIComponent(that.pageUrl));
            return;
          case 634:
            common.showToast('口令核销功能已关闭');
            return;
          default:
            common.showToast(res.e);
            return;
        }
      }
    });
  },
  //获取商场口令核销开关
  GetMallHasPasswordForVerify: function () {
    let postData = {}, that = this, details = that.data;
    common.invokeAPI(that.data.apiDomain + "/Mall/GetHasPasswordForVerify?mallID=" + details.mallId, postData, {
      successCallback: function (res) {
        if (res != null) {
          //判断数据是否获取失败
          if (res.m == 0) {
            common.showToast(res.e);
            return;
          }
          //如果商场关闭啦口令核销功能，则不管券是否启用都将被强制关闭
          if (!res.d) {
            that.setData({
              IsPwdForVerify: false
            })
            details.IsPwdForVerify = false;
          }
          details.isOver = true;
          if (details.isVeripopClick) {
            details.VeripopClick();
          }
        }
      }
    });
  },
  //检查手机号码是否通过验证
  CheckMobileAuth: function () {
    let that = this, param = {}, details = that.data;
    param.MallID = details.mallId;
    common.invokeAPI(that.data.apiDomain + `/mycoupon/CheckMobileAuth`, param, {
      successCallback: function (res) {
        details.isLoadCheckMobileAuth = true;
        if (res.m == 1) {
          details.IsAuth = res.d;
          
          if (details.isVeripopClick) {
            that.VeripopClick();
          }
        }
      },
      errorCallback:function(res){
        debugger
        details.isLoadCheckMobileAuth = true;//测试用的
        details.IsAuth = true;
      }
    });
  },
  /**
   * 点击适用商户
   */
  checkapply: function (e) {
    var idx = e.currentTarget.dataset.index;
    this.data.applyMerchList[idx].isOpen = !this.data.applyMerchList[idx].isOpen;

    this.setData({
      applyMerchList: this.data.applyMerchList,
    })
  },
  /**
   * 立即使用
   */
  useCupon: function () {
    //启动Loading
    //lib.showLoading();
    let that = this, details = that.data;
    details.isVeripopClick = true;
    if(details.isUseClick){
      return;
    }
    details.isUseClick = true;
    if (details.isOver && details.isLoadCheckMobileAuth) {
      that.VeripopClick();
    }
  },
  closeAlert: function () {
    this.setData({
      isshowAlert: true,
      hideSureBtn: false,
      hiddenCopyBtn: true,
    })
  },
  focusBtn(e) {
   
  },
  inputBtn(e){
    this.setData({
      showSureBtn: (e.detail.value != ""),
      hideSureBtn: (e.detail.value == ""),
      codeVal: e.detail.value
    });
  },
  blurBtn(e){
    this.setData({
      codeVal: e.detail.value,
      showSureBtn: (e.detail.value != ""),
      hideSureBtn: (e.detail.value == ""),
    });
  },
  cfCode(e){
    this.PwdForVerify();
  },

  // 电子印章
  echossTouchStart: template.onHandleTouchEvent,
  echossTouchMove: template.echossTouchMove, 
  echossTouchEnd: template.echossTouchEnd, 
  echossTouchCancel: template.echossTouchCancel, 
  echossCkitEvent: template.echossCkitEvent, 
  echossIconEvent: template.echossIconEvent, 
  echossIconInputEvent: template.echossIconInputEvent,
  initCkit:function(){
    let postData = {}, that = this, details = that.data, tempData = details.initData;
    common.invokeAPI(that.data.echossApi + '/Echoss/EchossConfig/v1/GetMallEchossConfig', { MallID: details.mallId }, {
      method: "Get",
      noHeader: true,
      successCallback: function (res) {
        console.log('successCallback', res);
        if (res.m == 1 && res.d.IsOpen == true && res.d.LicenseID != null) {
          //that.callCkitPage(res.d.LicenseID);
          that.data.licenseID = res.d.LicenseID;
        }else{
          //设置电子印章无效
          tempData.isEchoss = false; 
          that.setData({
            initData: tempData
          });
        }
        that.data.isEchossInit = true;
      },
      errorCallback: function (res) {
        console.log('errorCallback', res);
        //设置电子印章无效
        tempData.isEchoss = false;
        that.setData({
          initData: tempData
        });
        that.data.isEchossInit = true;
      }
    });
  },
  callCkitPage: function (licenseId) {
    template.setBackgroundColor("#000000"); 
    template.setBackgroundOpacity("0"); 
    template.setDescription(""); 
    template.setLoadingYn("N");
    template.setIconYn("N");
    const that = this;
    // debugger
    var param = {
      app: this,
      appId: getApp().globalData.appId,//this.data.appId, 
      regionCode: template.REGION_CODE_TYPE.CHINA,
      languageCode: template.LANGUAGE_CODE_TYPE.CHINESE,
      licenseId: licenseId,
      userCode: this.data.openid, //客户会员体系的顾客固有编号 
      merchantCode: "",
      authKey: "",
      extData: {
        "type": this.data.echoss_type,
        "service": this.data.echoss_service,
        "price": this.data.echoss_price
      }
    };
    console.log('param', param);
    template.showEchossCertificationPage({
      app: this, 
      appId: getApp().globalData.appId,//this.data.appId, 
      regionCode: template.REGION_CODE_TYPE.CHINA, 
      languageCode: template.LANGUAGE_CODE_TYPE.CHINESE, 
      licenseId: licenseId, 
      userCode: this.data.openid, //客户会员体系的顾客固有编号 
      merchantCode: "", 
      authKey: "",           
      extData: { 
        "type": this.data.echoss_type,
        "service": this.data.echoss_service,
        "price": this.data.echoss_price
      } 
    }, function(errorCode, errorMessage) { 
    if (that.data._testFlag) {
      common.showToast("initError: " + errorMessage + "(" + errorCode + ")");
    }
    //打开普通的二维码展示
    that.setData({
      isshowAlert: false,
      isshowPopArch: false
    })
    that.data.isUseClick = false;
    console.log("initError: " + errorMessage + "(" + errorCode + ")"); }
    ); 
  },
  btnPopArchClose(e){
    console.log(this);
    let echossDataTemp =  this.data.echossData;
    echossDataTemp.ckitClose = true;
    this.setData({
      isshowPopArch: false,
      echossData: echossDataTemp
    })
    this.electronicSealStatus(-1);
  },
  electronicSealUse(token){
    console.log('token',token);
    // this.electronicSealStatus(0);
    // return;
    const that = this;
    let useInfoList = [];
    useInfoList.push({
      VCode: CUtil.formatCon(that.data.initData.VCode)
    }); 
    //useInfoList.push(CUtil.formatCon(that.data.initData.VCode));
    let postData = {
      MallID: that.data.mallId,
      LicenseID: that.data.licenseID,
      Token: token,
      UserID: that.uid,
      Service: that.data.echoss_type_N,
      ServiceNode: that.data.echoss_service_N,
      IsAllSuccess: true,
      DataSource: that.data._type,
      UseInfoList: useInfoList,
    }
    console.log('ElectronicSealUse', CUtil.formatCon(that.data.initData.VCode), postData);
    common.invokeAPI(`${that.data.apiDomain}/mycoupon/ElectronicSealUse`, postData, {
      successCallback:function(res){
        console.log('successCallback_ElectronicSealUse', res);
        that.electronicSealStatus(1);

        //that.getDetail();
      },
      errorCallback:function(res){
        console.log('errorCallback_ElectronicSealUse', res);
        that.electronicSealStatus(0, res.e || '');
        //that.callCkitPage(that.data.licenseID);
      }
    });
  },
  popArchResult(e){
    const that = this;
    if (e.detail.val == 1){
      //当前页内容刷新
      this.getDetail();
      //刷新上一页
      this.changeParentData();
    } else if (e.detail.val == 0){
      that.callCkitPage(that.data.licenseID);
    }
  },

  //显示复制券码按钮
  showCopyBtn(){
    this.setData({
      hiddenCopyBtn: false
    });
  },

  //复制券码
  copyVcode(e) {
    wx.setClipboardData({
      data: e.currentTarget.dataset.code,
      success: () => {
        this.setData({
          hiddenCopyBtn: true
        })
      },
    });
  },

}
// var layout= require("../layoutConfig.js");
// common.extend(page,layout.layoutConfig);
Page(master.build(page))

// Page(master.build({
// }))
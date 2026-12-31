const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const CUtil = require('../utils/CUtil.js')

const app = getApp();
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    isGiftPopShow: false,
    donationNo:"",
    errorTitle:"",
    errorInfo:"",
    isLogin:false,
    detail:{}
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
   // console.log("111111")
    this.setData({
      donationNo: options.donationno,
      isLogin: common.isLogin()
    })
    this.donationGet();
  },

  //获取券转赠详情
  donationGet: function() {
    let that = this,
      param = {}
    param.MallID = getApp().globalData.mallId
    param.DonationNo = this.data.donationNo;
    common.invokeAPI(CUtil.apiDomain + `/donation/getByNo`, param, {
      successCallback: function(res) {
        if (res.m == 1) {
          if(!common.isNullOrEmpty(res.d.MallLogo)){
            res.d.MallLogo = common.formatImgUrl(res.d.MallLogo, 100, 100, 1, 100);
          }
          if(common.isNullOrEmpty(res.d.BestowLogo)){
            res.d.BestowLogo = "https://i1.mallcoo.cn/sp_mall/65m3xcf8-da05-44c5-9cb0-4643c399a135.png"
          }
          let couponInfo = res.d.DonationCouponInfo;
          let defaultLogoName = couponInfo.Type == 5?'logo2':'logo', defImg = `${that.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${defaultLogoName}.png`;
          couponInfo.MallLogo = res.d.MallLogo;
          couponInfo.LogoList = CUtil.GetLogo(couponInfo, defImg)
          //console.log("couponInfo.LogoList = ", couponInfo.LogoList)
          let descObj = CUtil.GetRightDesc(couponInfo)
          couponInfo.isSupportMulti = descObj.isSupportMulti
          couponInfo.isShowRight = descObj.isShowRight
          couponInfo.text = descObj.text
          couponInfo.unit = descObj.unit

          //couponInfo.overTimeDesc = common.judgeDate(couponInfo.OverdueTime) +" "+ common.dateFormat(couponInfo.OverdueTime, 'HH:mm');
          
          that.setData({
            detail: res.d
          })
        }
      },
      errorCallback: function(res) {
        that.showError(res)
      },
    })
  },

  gotoHome: function(){
    common.goRoutePage(getApp().globalData.homePageUrl, "reLaunch");
  },

  donationReceive: function(){
    if (!this.data.isLogin) {
      let url = `${this.domain}a/coupon/${getApp().globalData.mallId}/donation/receive?donationno=${this.data.donationNo}`
			common.goAuthPage(url);
      return;
    }
    this.receive();
  },

  //领取转赠
  receive: function() {
    let that = this,
      param = {}
    param.MallID =  getApp().globalData.mallId
    param.DonationNo = this.data.donationNo;;
    common.invokeAPI(CUtil.apiDomain + `/donation/Receive`, param, {
      successCallback: function(res) {
        if (res.m == 1) {
          common.showToast("领取成功")   
          setTimeout(function () {
            let url = `${that.domain}a/coupon/${getApp().globalData.mallId}`
            common.goRoutePage(url);
          }, 1500);
        }
      },
      errorCallback: function(res) {
        that.showError(res)
      },
    })
  },
  showError: function(res){
    let title = res.e
    let info = res.e
    if(res.m == 7507){
      title = "券转赠已被领取"
      info = "您来晚了，此券已被领取了…\n去商场看看其他精彩内容吧~~"
    }else if(res.m == 7508){
      title = "数据处理中，请勿重复操作"
      info = "数据处理中，请勿重复操作…\n去商场看看其他精彩内容吧~~"
    }else if(res.m == 7509){
      title = "券不支持转赠"
      info = "此券不支持转赠…\n去商场看看其他精彩内容吧~~"
    }else if(res.m == 7510){
      title = "券已达到转赠次数上限"
      info = "您来晚了，此券已达到转赠次数上限…\n去商场看看其他精彩内容吧~~"
    }else if(res.m == 616){
      title = "券已被使用"
      info = "您来晚了，此券已被使用…\n去商场看看其他精彩内容吧~~"
    }else if(res.m == 617){
      title = "券已过期"
      info = "您来晚了，此券已过期…\n去商场看看其他精彩内容吧~~"
    }else if(res.m == 7004){
      title = "券使用状态异常"
      info = "此券使用状态异常…\n去商场看看其他精彩内容吧~~"
    }
    this.setData({
      isGiftPopShow: true,
      errorTitle: title,
      errorInfo: info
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
}))
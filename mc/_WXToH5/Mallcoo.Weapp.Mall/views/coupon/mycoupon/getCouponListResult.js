const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const CUtil = require("../utils/CUtil.js");
const app = getApp();
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    imgHeadSrc:'',
    isShowRec:false,
    msg:'',
    refCouponRecordListSuc:[],
    refCouponRecordListFail:[],

    //埋点信息
    _st_data: {
      _cp: 'wsk_coupon/MyCoupon/getCouponListResult',
      _signid: 0,
      _tit: '',
    },
    cardNumber:'',//会员卡号
    nickName:'',//会员昵称
    phoneNumber:'',//会员手机号
    uid:'',//会员ID

    isShowNodata: false,
    recommendData: {}
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    
    this.setData({
      mallId: getApp().globalData.mallId,
      frozenID: decodeURIComponent(options.id || 4204),
      guid: decodeURIComponent(options.guid || "524eac9e7d75d1e0"),
      isIphoneX: getApp().globalData.isIphoneX || false,
      imgHead: `${CUtil.mDomain}/assets/images/sucpic1.png`,
      href: `${CUtil.mDomain}/${getApp().globalData.mallId}`
    });
  },
  recommend () {

    let that = this, postData = {
      RefID: that.data.frozenID,
      MallID: that.data.mallId,
      ModuleID: 4,    //1、 商户
      SubModuleID: 41, //11、商户详情,
       AppId: getApp().globalData.appId
    };
    common.invokeAPI(CUtil.siteDomain_Content_API + "Recommend/GetRecommend", postData, {
      successCallback: function (res) {
        console.log(JSON.stringify(res));
        if (res.d != null && res.d.Photo != '') {
          that.setData({
            isShowRec: true,
            imgHeadUrl: res.d.ResUrl,
            imgHeadSrc: common.formatImgUrl(res.d.Photo, 710, 360, 3, 80, "_raw"),
            recommendData: res.d
          })
        }
      }
    });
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
    if (this.data.mallId == undefined) {//防止程序没有onload，直接进入onshow
      this.setData({
        mallId: getApp().globalData.mallId,
        frozenID: decodeURIComponent(this.options.id || 4204),
        guid: decodeURIComponent(this.options.guid || "524eac9e7d75d1e0"),
        isIphoneX: getApp().globalData.isIphoneX || false,
        imgHead: `${CUtil.mDomain}/assets/images/sucpic1.png`,
        href: `${CUtil.mDomain}/${getApp().globalData.mallId}`
      })
    }
    
    if (!common.isLogin()) {
      let url = `${this.domain}a/coupon/${getApp().globalData.mallId}/mycoupon/getCouponListResult?id=${decodeURIComponent(this.options.id || 0)}&guid=${decodeURIComponent(this.options.guid || '')}`;
      common.goAuthPage(url);
      return;
    }
    //this.recommend();
    this.setData({
      refCouponRecordListSuc: [],
      refCouponRecordListFail: [],
      isShowNodata: false,
    });
    this.getUserForOpen();
  },
  getUserForOpen(){
    let that = this, postData = {
      MallID: that.data.mallId
    };
    common.invokeAPI(CUtil.apiDomain + "/MyCoupon/GetUserForOpen", postData, {
      successCallback: function (res) {
        console.log(JSON.stringify(res));
        if (res.m == 1 && res.d != null) {
          that.data.cardNumber = res.d.CardNo;
          that.data.nickName = res.d.NickName;
          that.data.phoneNumber = res.d.Mobile;
          that.data.uid = res.d.UID;
          that.getListData();
        }else{
          let message = res.e || '';
          that.setData({
            isShowNodata: true,
            msg: message
          })
        }
      },errorCallback: function (res) {
        console.log(JSON.stringify(res));
        let message = res.e || '';
        that.setData({
          isShowNodata: true,
          msg: message
        })
      }
    });
  },
  getListData(){
    //获取领取券结果列表
    let that = this, data = { CardNumber: that.data.cardNumber, NickName: that.data.nickName, PhoneNumber: that.data.phoneNumber, GUID: that.data.guid, ID: that.data.frozenID, MallID: that.data.mallId, UserID: that.data.uid }
    common.invokeAPI(CUtil.apicatDomain + "/MyCoupon/ReceiveAllCouponResult", data, {
          successCallback: function (res) {
            
            console.log(JSON.stringify(res));
            let result = res.d, refCouponRecordListSuc = [], refCouponRecordListFail = [];
            if (result != null) {
              that.recommend();
             
              if (result.SuccessList.length > 0) {
                //领取成功列表
                result.SuccessList.forEach(function (item,index){
                  result.SuccessList[index].typeName = CUtil.GetCouponTypeName(item.Type);
                  result.SuccessList[index].icon = CUtil.GetCouponTypeIcon(item.Type);
                  result.SuccessList[index].StateText = CUtil.GetCouponResult(item.DescID);
                  let defaultLogoName = item.Type == 5 ? 'logo2' : 'logo';
                  if (item.Type != 5){
                    result.SuccessList[index].LogoList = result.SuccessList[index].LogoList || [];
                    if (result.SuccessList[index].LogoList.length == 0) {
                      // result.SuccessList[index].isDefaultPics = true;
                      result.SuccessList[index].LogoList.push({
                        url: `${that.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${defaultLogoName}.png`,
                        isDefaultPics: true
                      })
                    } else {
                      let w = ((result.SuccessList[index].LogoList.length == 1) ? 80 : 72), h = w;
                      result.SuccessList[index].LogoList.forEach((m, j) => {
                      result.SuccessList[index].LogoList[j] = {
                        url: common.formatImgUrl(m, w, h),
                        isDefaultPics: false
                      }
                      });
                    }
                  }else{
                    result.SuccessList[index].LogoList = [];
                    result.SuccessList[index].LogoList.push({
                      url: `${that.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${defaultLogoName}.png`,
                      isDefaultPics: true
                    })
                  }
                  
                });
                refCouponRecordListSuc = refCouponRecordListSuc.concat(result.SuccessList);
              }
              if (result.FaileList.length > 0) {
                //领取失败列表
                result.FaileList.forEach(function (item, index) {
                  result.FaileList[index].typeName = CUtil.GetCouponTypeName(item.Type);
                  result.FaileList[index].icon = CUtil.GetCouponTypeIcon(item.Type);
                  result.FaileList[index].StateText = CUtil.GetCouponResult(item.DescID);
                  let defaultLogoName = item.Type == 5 ? 'logo2' : 'logo';
                  if (item.Type != 5){
                    result.FaileList[index].LogoList = result.FaileList[index].LogoList || [];
                    if (result.FaileList[index].LogoList.length == 0) {
                      // result.FaileList[index].isDefaultPics = true;
                      result.FaileList[index].LogoList.push({
                        url: `${that.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${defaultLogoName}.png`,
                        isDefaultPics: true
                      })
                    } else {
                      let w = ((result.FaileList[index].LogoList.length == 1) ? 80 : 72), h = w;
                      result.FaileList[index].LogoList.forEach((m, j) => {
                      result.FaileList[index].LogoList[j] = {
                        url: common.formatImgUrl(m, w, h),
                        isDefaultPics: false
                      }
                      });
                    }
                  }else{
                    result.FaileList[index].LogoList = [];
                    result.FaileList[index].LogoList.push({
                      url: `${that.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${defaultLogoName}.png`,
                      isDefaultPics: true
                    })
                  }
                });
                refCouponRecordListFail = refCouponRecordListFail.concat(result.FaileList);
              }
              console.log('refCouponRecordListSuc', refCouponRecordListSuc, refCouponRecordListFail);
              that.setData({
                refCouponRecordListSuc: refCouponRecordListSuc,
                refCouponRecordListFail: refCouponRecordListFail
              })
            } else {
                that.setData({
                  isShowNodata: true,
                  msg:"哎呀，暂时没有可以领取的的券哦！"
                })
            }

          }, errorCallback: function (res) {
            
            console.log(JSON.stringify(res));
            //lib.showTip(res.e);
            var msg = "";
            switch (res.m) {
              case 3: msg = "服务器错误(01)"; break;
              case 613: msg = "服务器错误(02)"; break;
              case 669: msg = "优惠券已被领取"; break;
              case 625: msg = "优惠券已发完"; break;
              default: msg = res.e; break;
            }
            that.setData({
              isShowNodata: true,
              msg: msg
            })
          }
        });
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
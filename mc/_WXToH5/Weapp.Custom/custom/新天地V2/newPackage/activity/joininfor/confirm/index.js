// views/activity/joininfor/infoconfirm.js
import { getAmountExchangeRule } from '../../../../extra/apis/greenEnergy/greenEnergy'
const master = require("../../../../utils/app/master.js");
const common = require("../../../../utils/common.js");
const app = getApp();

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: (app.globalData.statusBarHeight + 44),
    promotionID: -1,
    sessionID: -1,
    activityInfo: {},
    promotionStartTime: "",
    tips: "",
    bonus: "",
    scoreUnit: "none",
    scoreUnitDec: "积分",
    price: "none",
    priceUnit: "none",
    bonus1: "",
    bonus1Dec: "",
    scoreUnit1: "none",
    scoreUnit1Dec: "积分",
    price1: "none",
    priceUnit1: "none",
    signUpDec: "立即报名",
    signUpStyle: "",
    signInfoList: [],
    writeri: false,
    refreshData: {},
    extraData: {},
    mallID: 0,
    discountModal: '',
    discountList: [],
    discountAmount: 0,
    proportion: -1
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    let Photo = common.formatImgUrl(decodeURIComponent(options.Photo), 70, 70, 1, 100, '_raw');
    let promotionID = options.id;
    let sessionID = "";
    let writeri = false;
    if (options.sessionid) {
      sessionID = options.sessionid;
    }
    if (options.writeri == "true") {
      writeri = true;
    }
    this.setData({
      mallID: getApp().globalData.mallId,
      promotionID: promotionID,
      sessionID: sessionID,
      Photo: Photo,
      writeri: writeri
    })
    this.getAmountExchangeRule();
  },

  async getAmountExchangeRule() {
    await getAmountExchangeRule({
      MallID: getApp().globalData.mallId,
    }).then(res => {
      if (res.m == 1 && res.d.bizCode == 1) {
        this.setData({
          proportion: res.d.data.Proportion
        })
      }
      this.getActivityInfoConfirm();
    }).catch(err => {
      this.getActivityInfoConfirm();
    })
  },

  getActivityInfoConfirm: function () {
    let promotionID = this.data.promotionID;
    let sessionID = this.data.sessionID;
    let activityInfo = this.data.activityInfo;
    let promotionStartTime = this.data.promotionStartTime;
    let tips = this.data.tips;
    let bonus = this.data.bonus;
    let scoreUnit = this.data.scoreUnit;
    let scoreUnitDec = this.data.scoreUnitDec;
    let price = this.data.price;
    let priceUnit = this.data.priceUnit;
    let bonus1 = this.data.bonus1;
    let bonus1Dec = this.data.bonus1Dec;
    let scoreUnit1 = this.data.scoreUnit1;
    let scoreUnit1Dec = this.data.scoreUnit1Dec;
    let price1 = this.data.price1;
    let priceUnit1 = this.data.priceUnit1;

    let postData = {
      MallID: app.globalData.mallId,
      PromotionID: promotionID,
      SessionID: sessionID
    }
    let that = this;
    common.invokeAPI(getApp().globalData.ApiRootUrl_Hui + 'Activity/ActivityInfoConfirm', postData, {
      successCallback: function (res) {
        if (res && res.d) {
          activityInfo = res.d;
          promotionStartTime = res.d.StartTime;
          // var sessionDate = common.dateFormat(res.d.SessionStartTime, 'yyyy年MM月dd日');
          // var sessionStartTime = common.dateFormat(res.d.SessionStartTime, 'HH:mm');
          // var sessionEndTime = common.dateFormat(res.d.SessionEndTime, 'HH:mm');
          let dateArray = common.dateFormat(res.d.SessionStartTime, 'yyyy.MM.dd').split(".");
          let date = new Date(dateArray[0], parseInt(dateArray[1] - 1), dateArray[2]);
          let week = " 周" + "日一二三四五六".charAt(date.getDay());
          activityInfo.sessionDate = common.dateFormat(res.d.SessionStartTime, 'yyyy-MM-dd') + week + " " + common.dateFormat(res.d.SessionStartTime, 'HH:mm');
          // activityInfo.times = sessionStartTime + "-" + sessionEndTime;
          var type = res.d.PayType;
          if (type == 0) {
            bonus1Dec = '免费参与';
          } else if (type == 1) {
            //积分支付
            scoreUnit = "";
            scoreUnitDec = "积分"

            bonus1Dec = res.d.DeductionBonus;
            scoreUnit1 = "";
            scoreUnit1Dec = "积分";
            tips = '（若未报名成功，则会返还积分）';
          } else if (type == 2) {
            //金额支付
            bonus = "none";
            price = "";
            priceUnit = "";

            bonus1 = "none";
            price1 = "";
            priceUnit1 = "";
            tips = '（若未报名成功，则会返还金额）';
          } else if (type == 3) {
            //混合支付
            scoreUnit = "";
            price = "";
            priceUnit = "";

            bonus1Dec = res.d.DeductionBonus;
            scoreUnit1 = "";
            price1 = "";
            priceUnit1 = "";
            tips = '（若未报名成功，则会返还支付金额和积分）';
          }
          let tempE = { PromotionID: res.d.PromotionID }
          let tempData = {
            MallID: getApp().globalData.mallId,
            NeedPayAmount: common.signFigures(res.d.PayAmount * 100),
            canUse: true,
            ExtendFields: JSON.stringify(tempE),
            mType: 0,
            timetip: (new Date().valueOf())
          }
          that.setData({
            promotionStartTime: promotionStartTime,
            activityInfo: activityInfo,
            tips: tips,
            bonus: bonus,
            scoreUnit: scoreUnit,
            scoreUnitDec: scoreUnitDec,
            price: price,
            priceUnit: priceUnit,
            bonus1: bonus1,
            bonus1Dec: bonus1Dec,
            scoreUnit1: scoreUnit1,
            scoreUnit1Dec: scoreUnit1Dec,
            price1: price1,
            priceUnit1: priceUnit1,
            extraData: tempData,
            priceDec: res.d.PayAmount,
          })
          that.getSignUpInfo();
        }
      },
      errorCallback: function (res) {
        wx.showModal({
          content: res.e,
          success: function (res) {
            if (res.confirm) { //这里是点击了确定以后
              let promotion = that.domain + "a/hui/" + app.globalData.mallId + "/promotion/index?t=1";
              common.goRoutePage(promotion);
            } else { }
          }
        })
      }
    });
  },
  //优惠核心回调
  discountRefresh(e) {
    let discountAmount = e.detail.data.Amount / 100
    let priceDec = this.data.activityInfo.PayAmount
    let result = this.discountModal.getRightsModelList()
    let discountList = result.list
    priceDec = priceDec - discountAmount < 0 ? 0 : (priceDec - discountAmount).toFixed(2)
    this.setData({
      discountAmount,
      discountList,
      priceDec
    })
  },

  signUp: function () {
    if (this.data.signUpStyle == "disabled") { return }
    var signInfo = this.getReturnString();
    let writeri = this.data.writeri;
    if ((common.isNullOrEmpty(signInfo) || !signInfo) && writeri) {
      return false;
    }
    if (this.data.proportion > 0 && this.data.priceDec > 0) {
      common.showToast('当前不足以完成本次报名，请选择其它方式')
      return false;
    }
    if (common.isNullOrEmpty(signInfo)) {
      this.signPost();
    } else {
      this.signPostWithInfo(signInfo);
    }
  },

  signPostWithInfo: function (signInfo) {
    let promotionID = this.data.promotionID;
    let sessionID = this.data.sessionID;
    let payType = this.data.payType;
    let signUpDec = "提交中...";
    let signUpStyle = "disabled";
    this.setData({
      signUpDec: signUpDec,
      signUpStyle: signUpStyle
    })
    let that = this;
    var postData = {
      MallID: app.globalData.mallId,
      PromotionID: promotionID,
      PromotionName: this.data.activityInfo.PromotionName,
      PromotionStartTime: this.data.promotionStartTime,
      SignUpInfo: signInfo,
      RightsList: this.data.discountList,
      //SessionID:sessionID,
      ChoiseSessionList: sessionID ? JSON.stringify([{ SessionID: sessionID, Count: 1 }]) : ""
    };
    console.log(JSON.stringify(postData));
    common.invokeAPI(getApp().globalData.ApiRootUrl_Hui + "Activity/ActivitySignUpWithSignInfo", postData, {
      successCallback: function (res) {
        console.log(JSON.stringify(res));
        if (res && res.d && res.d.SignResult) {
          var isFree = false;
          //判断是否是无积分无金额报名
          if (!res.d.IsNeedDeduBonus && !res.d.IsNeedFee) {
            isFree = true;
          }
          if (res.d.IsNeedPayAmount && payType == 2 || payType == 3) {
            var parUrl = res.d.PayUrl;
            let id = that.getQueryString(parUrl, "id");
            that.popPay.accquireOrderInfo(id);
            let signUpDetail = that.domain + "a/hui/" + app.globalData.mallId + '/activity/SignUpDetail?id=' + promotionID + '&oid=' + res.d.OrderID + '&sessionid=' + res.d.SessionID;
            that.setData({
              isShow: true,
              signUpDetail: signUpDetail
            });
            return;
          }
          var signUpResult = that.domain + "a/hui/" + app.globalData.mallId + '/activity/SignUpResult?id=' + promotionID + '&success=true&oid=' + res.d.OrderID + '&sessionid=' + res.d.SessionID;
          wx.removeStorageSync("SignInfo");
          common.goRoutePage(signUpResult);

        } else {
          that.showFail(res, "提交失败");
        }
      },
      errorCallback: function (res) {
        if (res.m == 329) {
          wx.showModal({
            content: '您还没有绑定手机号，无法报名此活动。是否去绑定手机号？',
            success: function (res) {
              if (res.confirm) { //这里是点击了确定以后
                let redirectUrl = that.domain + "a/hui/" + getApp().globalData.mallId + "/activity/detailV2?id=" + that.data.promotionID;
                let Bindmobile = that.domain + "a/user/" + app.globalData.mallId + "/bindmobile?redirectUrl=" + redirectUrl;
                common.goRoutePage(Bindmobile);
              } else { }
            }
          })
        }
        else if (res.m == 403) {
          wx.showModal({
            content: '您还不是会员，无法报名此活动。是否先去开通会员卡？',
            success: function (res) {
              if (res.confirm) { //这里是点击了确定以后
                let redirectUrl = that.domain + "a/hui/" + getApp().globalData.mallId + "/activity/detailV2?id=" + that.data.promotionID;
                let Obc = that.domain + "a/user/" + app.globalData.mallId + "/obc?redirectUrl=" + redirectUrl;
                common.goRoutePage(Obc);
              } else { }
            }
          })
        }
        else {
          that.showFail(res);
        }
      }
    });
  },

  getQueryString: function (parUrl, name) {
    var reg = new RegExp("(^|&)" + name + "=([^&]*)(&|$)", "i");
    var num = parUrl.indexOf("?");
    parUrl = parUrl.substr(num + 1).match(reg);;
    if (parUrl != null) return unescape(parUrl[2]);
    return null;
  },

  closepal: function () {
    this.setData({
      isShow: false,
    })
    let signUpDetail = this.data.signUpDetail;
    if (!common.isNullOrEmpty(signUpDetail)) {
      common.goRoutePage(signUpDetail);
    }
  },

  signPost: function () {
    let promotionID = this.data.promotionID;
    let sessionID = this.data.sessionID;
    let signUpDec = "提交中...";
    let signUpStyle = "disabled";
    this.setData({
      signUpDec: signUpDec,
      signUpStyle: signUpStyle
    })
    let payType = this.data.payType;
    let that = this;
    var postData = {
      MallID: app.globalData.mallId,
      PromotionID: promotionID,
      PromotionName: this.data.activityInfo.PromotionName,
      PromotionStartTime: this.data.promotionStartTime,
      // SessionID: sessionID,
      RightsList: this.data.discountList,
      ChoiseSessionList: sessionID ? JSON.stringify([{ SessionID: sessionID, Count: 1 }]) : ""
    };
    common.invokeAPI(getApp().globalData.ApiRootUrl_Hui + "Activity/SignUp", postData, {
      successCallback: function (res) {
        if (res && res.d && res.d.SignResult) {
          var isFree = false;
          //判断是否是无积分无金额报名
          if (!res.d.IsNeedDeduBonus && !res.d.IsNeedFee) {
            isFree = true;
          }
          if (res.d.IsNeedPayAmount && payType == 2 || payType == 3) {
            var parUrl = res.d.PayUrl;
            let id = that.getQueryString(parUrl, "id");
            let signUpDetail = that.domain + "a/hui/" + app.globalData.mallId + '/activity/SignUpDetail?id=' + promotionID + '&oid=' + res.d.OrderID + '&sessionid=' + res.d.SessionID;
            that.popPay.accquireOrderInfo(id);
            that.setData({
              isShow: true,
              signUpDetail: signUpDetail
            });
            return;
          }
          var signUpResult = that.domain + "a/hui/" + app.globalData.mallId + '/activity/SignUpResult?id=' + promotionID + '&success=true&oid=' + res.d.OrderID + '&sessionid=' + res.d.SessionID;
          common.goRoutePage(signUpResult);
        } else {
          that.showFail(res, "提交失败");
        }
      },
      errorCallback: function (res) {
        if (res.m == 329) {
          wx.showModal({
            content: '您还没有绑定手机号，无法报名此活动。是否去绑定手机号？',
            success: function (res) {
              if (res.confirm) { //这里是点击了确定以后
                let redirectUrl = that.domain + "a/hui/" + getApp().globalData.mallId + "/activity/detailV2?id=" + that.data.promotionID;
                let Bindmobile = that.domain + "a/user/" + app.globalData.mallId + "/bindmobile?redirectUrl=" + redirectUrl;
                common.goRoutePage(Bindmobile);
              } else { }
            }
          })
        }
        else if (res.m == 403) {
          wx.showModal({
            content: '您还不是会员，无法报名此活动。是否先去开通会员卡？',
            success: function (res) {
              if (res.confirm) { //这里是点击了确定以后
                let redirectUrl = that.domain + "a/hui/" + getApp().globalData.mallId + "/activity/detailV2?id=" + that.data.promotionID;
                let Obc = that.domain + "a/user/" + app.globalData.mallId + "/obc?redirectUrl=" + redirectUrl;
                common.goRoutePage(Obc);
              } else { }
            }
          })
        }
        else {
          that.showFail(res);
        }
      }
    });

  },
  showFail: function (res, message) {
    if (message) {
      wx.showToast({
        icon: 'none',
        duration: 2000,
        title: message,
      });
    } else {
      if (res.m == 505) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: "所有剩余场次您均已报名参与",
        });
      } else if (res.m == 508) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: "太火爆了，所有场次均已报满",
        });
      } else if (res.m == 520) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: "来晚了一步，所有场次报名时间已结束",
        });
      } else if (res.m == 523) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: "您的积分不足，无法报名",
        });
      } else {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg
        });
      }
    }
    this.setData({
      signUpDec: "提交失败",
      btnStartStyle: "disabled"
    })
  },


  //填写报名信息相关
  getSignUpInfo: function () {
    let signInfoList = this.data.signInfoList;
    let promotionID = this.data.promotionID;
    //   let freeOrScore = this.data.freeOrScore;
    //  // let freeOrScoreDec = this.data.freeOrScoreDec;
    //   let scoreUnit = this.data.scoreUnit;
    //   let price = this.data.price;
    //   let priceUnit = this.data.priceUnit;
    //   let payType = this.data.payType;
    //   let isMultiSession = this.data.isMultiSession;
    //   let priceDec = this.data.priceDec;
    //   let scoreUnitDec = this.data.scoreUnitDec;
    let that = this;
    let postData = {
      MallID: app.globalData.mallId,
      PromotionID: promotionID
    }
    common.invokeAPI(getApp().globalData.ApiRootUrl_Hui + 'Activity/GetSignUpInfo', postData, {
      successCallback: function (res) {
        if (res && res.d) {
          // payType = res.d.PromotionPayType;
          // isMultiSession = res.d.IsMultiSession;
          // let _bonus = res.d.Bonus;
          // let _price = res.d.Amount;
          // if (payType == 0) {
          //   freeOrScoreDec ='免费参与';
          // } else if (payType == 1) {
          //   //积分支付
          //   freeOrScoreDec = _bonus;
          //   scoreUnit = 'display';
          //   scoreUnitDec = '积分';
          // } else if (payType == 2) {
          //   //金额支付
          //   freeOrScore = 'none';
          //   price = 'display';
          //   priceUnit = 'display';
          //   priceDec = _price;
          // } else if (payType == 3) {
          //   //混合支付
          //   scoreUnit = 'display';
          //   price = 'display';
          //   priceUnit = 'display';
          //   freeOrScoreDec = _bonus;
          //   priceDec = _price;
          // }
          signInfoList = res.d.SignInfoList;
          if (signInfoList.length <= 0) {

          }
          for (var i in signInfoList) {
            let type = signInfoList[i].Type;
            if (type == 4 || type == 5 || type == 14) {
              let modID = signInfoList[i].ID;
              for (var n in signInfoList[i].OptionsRelationsCModel) {
                signInfoList[i].OptionsRelationsCModel[n].modID = modID;
              }
            }
          }
          that.setData({
            signInfoList: signInfoList,
            // isMultiSession: isMultiSession,
            // payType: payType,
            // freeOrScore: freeOrScore,
            // //freeOrScoreDec: freeOrScoreDec,
            // scoreUnit: scoreUnit,
            // price: price,
            // priceUnit: priceUnit,
            // priceDec: priceDec,
            // scoreUnitDec: scoreUnitDec
          })
        }
      },
      errorCallback: function (res) {

      }
    });
  },
  bindKeyInput(e) {
    var id = e.currentTarget.dataset.id;
    let signInfoList = this.data.signInfoList;
    if (signInfoList.length <= 0) {
      return;
    }
    for (var i in signInfoList) {
      switch (signInfoList[i].Type) {
        case 1:
          if (id == signInfoList[i].ID) {
            signInfoList[i].inputValue = e.detail.value;
          }
      }
    }
    this.setData({
      signInfoList: signInfoList
    })
  },

  bindNumberInput(e) {
    var id = e.currentTarget.dataset.id;
    let signInfoList = this.data.signInfoList;
    if (signInfoList.length <= 0) {
      return;
    }
    for (var i in signInfoList) {
      switch (signInfoList[i].Type) {
        case 9:
          if (id == signInfoList[i].ID) {
            signInfoList[i].inputValue = e.detail.value;
          }
      }
    }
    this.setData({
      signInfoList: signInfoList
    })
  },

  bindTextareaInput(e) {
    var id = e.currentTarget.dataset.id;
    let signInfoList = this.data.signInfoList;
    if (signInfoList.length <= 0) {
      return;
    }
    for (var i in signInfoList) {
      switch (signInfoList[i].Type) {
        case 2:
          if (id == signInfoList[i].ID) {
            signInfoList[i].inputValue = e.detail.value;
          }
      }
    }
    this.setData({
      signInfoList: signInfoList
    })
  },

  bindDropDownChange(e) {
    let signInfoList = this.data.signInfoList;
    var id = e.currentTarget.dataset.id;
    if (signInfoList.length <= 0) {
      return;
    }
    for (var i in signInfoList) {
      switch (signInfoList[i].Type) {
        case 7:
          if (id == signInfoList[i].ID) {
            signInfoList[i].index = e.detail.value;
          }
      }
    }
    this.setData({
      signInfoList: signInfoList
    })
  },
  bindDateChange(e) {
    let signInfoList = this.data.signInfoList;
    var id = e.currentTarget.dataset.id;
    if (signInfoList.length <= 0) {
      return;
    }
    for (var i in signInfoList) {
      switch (signInfoList[i].Type) {
        case 6:
          if (id == signInfoList[i].ID) {
            signInfoList[i].date = e.detail.value;
          }
      }
    }
    this.setData({
      signInfoList: signInfoList
    })
  },

  bindRegionChange: function (e) {
    var id = e.currentTarget.dataset.id;
    //console.log(e.detail);
    let signInfoList = this.data.signInfoList;
    if (signInfoList.length <= 0) {
      return;
    }
    for (var i in signInfoList) {
      switch (signInfoList[i].Type) {
        case 8:
          if (id == signInfoList[i].ID) {
            signInfoList[i].location = e.detail.value[0] + "," + e.detail.value[1] + "," + e.detail.value[2];
            signInfoList[i].codes = e.detail.code[0] + "," + e.detail.code[1] + "," + e.detail.code[2];
          }
      }
    }
    this.setData({
      signInfoList: signInfoList
    })
  },

  multiSelect(e) {
    var index = e.currentTarget.dataset.index;
    var id = e.currentTarget.dataset.id;
    let signInfoList = this.data.signInfoList;
    if (signInfoList.length <= 0) {
      return;
    }
    for (var i in signInfoList) {
      switch (signInfoList[i].Type) {
        case 5:
          if (id == signInfoList[i].ID) {
            if (signInfoList[i].OptionsRelationsCModel[index].ischecked) {
              signInfoList[i].OptionsRelationsCModel[index].ischecked = '';
            } else {
              signInfoList[i].OptionsRelationsCModel[index].ischecked = 'checked';
            }
          }
      }
    }
    this.setData({
      signInfoList: signInfoList
    })

  },
  checkBox(e) {
    var index = e.currentTarget.dataset.index;
    var id = e.currentTarget.dataset.id;
    let signInfoList = this.data.signInfoList;
    if (signInfoList.length <= 0) {
      return;
    }
    for (var i in signInfoList) {
      switch (signInfoList[i].Type) {
        case 14:
          if (id == signInfoList[i].ID) {
            if (signInfoList[i].OptionsRelationsCModel[index].ischecked) {
              signInfoList[i].OptionsRelationsCModel[index].ischecked = '';
            } else {
              signInfoList[i].OptionsRelationsCModel[index].ischecked = 'checked';
            }
          }
      }
    }
    this.setData({
      signInfoList: signInfoList
    })
  },
  //radio
  checkedRadio: function (e) {
    var index = e.currentTarget.dataset.index;
    var id = e.currentTarget.dataset.id;
    let signInfoList = this.data.signInfoList;
    if (signInfoList.length <= 0) {
      return;
    }
    for (var i in signInfoList) {
      switch (signInfoList[i].Type) {
        case 4:
          if (id == signInfoList[i].ID) {
            for (var n in signInfoList[i].OptionsRelationsCModel) {
              if (index == n) {
                signInfoList[i].OptionsRelationsCModel[n].ischecked = 'selecked';
              } else {
                signInfoList[i].OptionsRelationsCModel[n].ischecked = '';
              }
            }
          }
      }
    }
    this.setData({
      signInfoList: signInfoList
    })
  },
  uploadimg(e) {
    var that = this;
    let signInfoList = this.data.signInfoList;
    var id = e.currentTarget.dataset.id;
    if (signInfoList.length <= 0) {
      return;
    }
    for (var i in signInfoList) {
      switch (signInfoList[i].Type) {
        case 10:
          if (id == signInfoList[i].ID) {
            wx.chooseImage({
              count: 1,
              sizeType: ['original', 'compressed'],
              sourceType: ['album', 'camera'],
              success(res) {
                // tempFilePath可以作为img标签的src属性显示图片
                var tempFilePath = res.tempFilePaths[0];
                wx.getFileSystemManager().readFile({
                  filePath: tempFilePath,//选择图片返回的相对路径
                  encoding: 'base64', //编码格式
                  success: function (res) {
                    var base64 = res.data;
                    signInfoList[i].imgsrc = 'data:image/jpg;base64,' + base64;
                    common.uploadBase64(null, 'sp_mall', 'data:image/jpg;base64,' + base64, {
                      successCallback: function (res) {
                        let imgUrl = 'sp_mall/' + res.filePath;
                        signInfoList[i].imgUrl = imgUrl;
                        that.setData({
                          signInfoList: signInfoList
                        })
                      },
                      errorCallback: function (res) {
                        console.log(res);
                      }
                    })
                  }
                });
              }
            })
            return;
          }
      }
    }
  },
  clearimg(e) {
    let that = this;
    let signInfoList = this.data.signInfoList;
    var id = e.currentTarget.dataset.id;
    if (signInfoList.length <= 0) {
      return;
    }
    for (var i in signInfoList) {
      switch (signInfoList[i].Type) {
        case 10:
          if (id == signInfoList[i].ID) {
            signInfoList[i].imgsrc = "";
            signInfoList[i].imgUrl = "",
              that.setData({
                signInfoList: signInfoList
              })
            return;
          }
      }
    }
  },
  getReturnString: function () {
    let signInfoList = this.data.signInfoList;
    let settings = [];
    if (signInfoList.length <= 0) {
      return;
    }
    for (var i in signInfoList) {
      if (signInfoList[i].IsMust) {
        let type = signInfoList[i].Type;
        if (type == 1 || type == 2 || type == 9) {
          let inputValue = signInfoList[i].inputValue;
          if (common.isNullOrEmpty(inputValue)) {
            wx.showToast({ icon: 'none', duration: 2000, title: "请输入" + signInfoList[i].Desc, });
            return false;
          }
          if (!(signInfoList[i].MaxLength == 0 && signInfoList[i].MinLength == 0)) {
            if (inputValue.length < signInfoList[i].MinLength || inputValue.length > signInfoList[i].MaxLength) {
              wx.showToast({ icon: 'none', duration: 2000, title: "请输入" + signInfoList[i].Desc + '的指定长度为' + signInfoList[i].MinLength + '至' + signInfoList[i].MaxLength });
              return false;
            }
          }
        } else if (type == 4 || type == 5 || type == 14) {
          let isHaveChecked = false;
          for (var n in signInfoList[i].OptionsRelationsCModel) {
            if (!common.isNullOrEmpty(signInfoList[i].OptionsRelationsCModel[n].ischecked)) {
              isHaveChecked = true;
            }
          }
          if (!isHaveChecked) {
            wx.showToast({ icon: 'none', duration: 2000, title: "请选择" + signInfoList[i].Desc, });
            return false;
          }
        } else if (type == 6) {
          let date = signInfoList[i].date;
          if (common.isNullOrEmpty(date)) {
            wx.showToast({ icon: 'none', duration: 2000, title: "请选择" + signInfoList[i].Desc, });
            return false;
          }
        } else if (type == 8) {
          let location = signInfoList[i].location;
          if (common.isNullOrEmpty(location)) {
            wx.showToast({ icon: 'none', duration: 2000, title: "请选择" + signInfoList[i].Desc, });
            return false;
          }
        } else if (type == 7) {
          let index = signInfoList[i].index;
          if (common.isNullOrEmpty(index)) {
            wx.showToast({ icon: 'none', duration: 2000, title: "请选择" + signInfoList[i].Desc, });
            return false;
          }
        } else if (type == 10) {
          let imgsrc = signInfoList[i].imgsrc;
          if (common.isNullOrEmpty(imgsrc)) {
            wx.showToast({ icon: 'none', duration: 2000, title: "请选择" + signInfoList[i].Desc, });
            return false;
          }
        }
      }
      let each = {};
      each.ID = signInfoList[i].ID;
      each.Name = signInfoList[i].Name;
      each.PromotionSignFieldType = signInfoList[i].PromotionSignFieldType;
      each.Desc = signInfoList[i].Desc;
      each.Key = this.getKey(signInfoList[i]);
      each.Value = this.getValue(signInfoList[i]);
      settings.push(each);
    }
    return JSON.stringify(settings);
  },
  getKey: function (field) {
    let type = field.Type;
    if (type == 1 || type == 2 || type == 6 || type == 7 || type == 9 || type == 10) {
      return '';
    } else if (type == 4) {
      for (var i in field.OptionsRelationsCModel) {
        if (field.OptionsRelationsCModel[i].ischecked == 'selecked') {
          return field.OptionsRelationsCModel[i].ID;
        }
      }
    } else if (type == 5 || type == 14) {
      var arr = [];
      for (var i in field.OptionsRelationsCModel) {
        if (field.OptionsRelationsCModel[i].ischecked == 'checked') {
          arr.push(field.OptionsRelationsCModel[i].ID);
        }
      }
      return arr.join();
    } else if (type == 8) {
      return field.codes || '';
    }
  },
  getValue: function (field) {
    let type = field.Type;
    if (type == 1 || type == 2 || type == 9) {
      return field.inputValue;
    } else if (type == 4) {
      for (var i in field.OptionsRelationsCModel) {
        if (field.OptionsRelationsCModel[i].ischecked == 'selecked') {
          return field.OptionsRelationsCModel[i].Name;
        }
      }
    } else if (type == 5 || type == 14) {
      var arr = [];
      for (var i in field.OptionsRelationsCModel) {
        if (field.OptionsRelationsCModel[i].ischecked == 'checked') {
          arr.push(field.OptionsRelationsCModel[i].Name);
        }
      }
      return arr.join();
    } else if (type == 6) {
      return field.date || '';
    } else if (type == 7) {
      if (field.index) {
        return field.OptionsRelationsCModel[field.index].Name;
      } else {
        return '';
      }
    } else if (type == 8) {
      return field.location || '';
    } else if (type == 10) {
      return field.imgUrl || '';
    }
  },
  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {
    this.popPay = this.selectComponent("#popPay");
    this.discountModal = this.selectComponent('#discountModal')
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

}))
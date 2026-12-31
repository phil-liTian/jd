// views/promotion/detail/index.js
const common = require('../../../utils/common.js');
const $mid = 0;
const $SiteDomain_API = 'api/hui/';
const $SiteDomain = 'a/hui/';
const $SiteDomain_Res = 'https://res.mallcoo.net/';
const app = getApp();
const master = require("../../../utils/app/master.js");
const siteCommon = require('../../../utils/config/site.js')
const home_mDomain = `${getApp().globalData.domain}a/home`

var $SiteDomain_Promotion_API = ""; //m-t.mallcoo.cn/api/hui/
var $SiteMyCoupon = ""; //http://m-t.mallcoo.cn/a/custom/
var $SiteDomain_MyCoupon_WebSite = ""; //m-t.mallcoo.cn/a/coupon/10057
var $Bindmobile = ""; //m-t.mallcoo.cn/a/user/10057/bindmobile?redirectUrl+ encodeURIComponent(window.location.href)
var $ObcUrl = "";
var $confirmType = "";
var $confirmUrl = "";
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    signid: 0,
    signTitle: "",
    purarch: [],
    pageTitle: "",
    detailData: [],
    conditionDesc: "",
    show: 1,
    btnShow: 1,
    buttenTitle: "",
    processing: false,
    disabled: "disabled",
    allDisabled: "disabled",
    isAdd: "",
    isAddName: "",
    isShow: false,
    confirmText: "确定",
    cancelText: "取消",
    beginShare: false,//是否分享
    hiddenDetailModal: true,
    paddingTop: (getApp().globalData.statusBarHeight + 44),
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) { },

  onShow: function () {
    var that = this;
    that.setData({
      signid: that.options.id,
      signTitle: that.options.t ? that.options.t : "",
    })
    $SiteDomain_Promotion_API = that.domain + "api/hui/";
    $SiteMyCoupon = that.domain + "a/custom/";
    $SiteDomain_MyCoupon_WebSite = that.domain + "a/coupon/" + that.mallId;
    $Bindmobile = that.domain + "a/user/" + that.mallId + "/bindmobile?redirectUrl=" + encodeURIComponent(that.domain + 'a/hui/' + that.options.mallId + '/promotion/detail?id=' + that.options.id);
    $ObcUrl = that.domain + "a/user/" + that.mallId + "/obc?redirectUrl=" + encodeURIComponent(that.domain + 'a/hui/' + that.options.mallId + '/promotion/detail?id=' + that.options.id);
    this.innitGetDetail();

  },

  /**
   * 初始化优惠详情
   */
  innitGetDetail: function (callback) {
    var that = this;
    console.log(that.mallId);
    var postData = {
      MallID: that.mallId,
      PromotionID: that.options.id,
      UserToken: common.getCookie(siteCommon.Cookie_TokenName)
    }

    common.invokeAPI(that.domain + $SiteDomain_API + 'Promotion/Get', postData, {
      successCallback: function (res) {
        if (res == null || res.d == null) return;
        var result = res.d;
        var buttenTitle = "领取全部优惠";
        var allDisabled = "";
        if (result.Status == 3) {
          buttenTitle = "优惠过期";
          allDisabled = "disabled";
        } else if (result.Status == 2) {
          buttenTitle = "优惠未开始";
          allDisabled = "disabled";
        }

        //领取条件 start
        //领取条件说明
        var conditionDesc = "";
        var show = 1;
        //开启了领取条件
        if (res.d.MemberLimit && res.d.MemberLimit.IsGetLimit) {
          //绑定手机号
          if (res.d.IsBindMobile) {
            conditionDesc = "领取时需提供手机号"
          }
          //付费会员
          if (res.d.IsIncludeVipCard) {
            conditionDesc += "限" + res.d.VipCardName;
          }
          //会员等级
          if (res.d.IsNeedCardType && !common.isNullOrEmpty(res.d.MemberLimit.MallCardTypeName)) {
            if (conditionDesc.length > 0) {
              conditionDesc += ",";
            }
            if (res.d.IsIncludeVipCard) {
              if (res.d.IsAllCardType) {
                conditionDesc += "且为会员可领取";
              } else {
                conditionDesc += "且类型为:" + res.d.MemberLimit.MallCardTypeName.substring(0, res.d.MemberLimit.MallCardTypeName.length - 1) + "的会员可领取";
              }
            } else {
              if (res.d.IsAllCardType) {
                conditionDesc += "限会员领取";
              } else {
                conditionDesc += "限" + res.d.MemberLimit.MallCardTypeName.substring(0, res.d.MemberLimit.MallCardTypeName.length - 1) + "会员领取";
              }
            }
          }
        }
        //如果为空，领取条件不展示
        if (conditionDesc == "") {
          show = 0;
        }

        result.Photo = common.formatImgUrl(res.d.Photo, 710, 340, 0, 100, "jpg")
        if (result.SharePhoto!=""){
          result.SharePhoto = common.formatImgUrl(res.d.SharePhoto, 300, 240, 1, 100, '_raw');
        }

        if(result.NotShowInList){
          wx.hideShareMenu({
            complete: (res) => {},
          })
        }
        
        that.setData({
          detailData: result,
          conditionDesc: conditionDesc,
          show: show,
          buttenTitle: buttenTitle,
          pageTitle: result.Name,
          allDisabled: allDisabled,
          signTitle: result.Name
        })
        that.innitGetDiscountList();

      },
      errorCallback: function (res) {
        console.log("errorCallback = " + JSON.stringify(res));
      }
    });

  },

  /**
   * 初始化优惠券
   */
  innitGetDiscountList: function (callback) {
    var that = this;
    var postData = {
      MallID: that.mallId,
      PromotionID: that.options.id
    }
    var url = that.domain + $SiteDomain_API + 'Promotion/GetNoLoginDiscountList';
    if (!common.isNullOrEmpty(common.getCookie(siteCommon.Cookie_TokenName))) {
      url = that.domain + $SiteDomain_API + "Promotion/GetDiscountList";
    }
    common.invokeAPI(url, postData, {
      successCallback: function (res) {
        if (res == null || res.d == null) {
          that.setData({
            btnShow: 0
          })
          return;
        }

        that.setData({
          disabled: "",
        })

        var result = res.d;
        var isAdd = "";
        var isAddName = "";
        var isDisabled = true;
        result.forEach(function (item) {
          if (item.CouponSysType == 2) {
            item.couponTypeName = that.GetCouponTypeName2(item.Type);
          } else {
            item.couponTypeName = that.GetCouponTypeName(item.Type);
          }
          item.title = "";
          item.strText = "";
          if (item.Status == -1 && that.data.buttenTitle != "优惠过期") {
            item.title = "已过期";
            item.disabled = "disabled";
          } else if (item.Status == 0 && that.data.buttenTitle != "优惠过期") {
            item.title = "已领光";
            item.disabled = "disabled";
          } else if (item.Status == 1) { //1:已达到每人领取上限
            item.title = "查看";
          } else if (item.Status == 2 && that.data.buttenTitle != "优惠过期") { //2:未领取
            item.title = "立即领取";
            isDisabled = false;
          } else if (item.Status == 3 && that.data.buttenTitle != "优惠过期") { //3:未领完
            item.strText = "已领" + item.UserGetCount + "张";
            item.title = "立即领取";
            isDisabled = false;
          } else if (item.Status == 4 && that.data.buttenTitle != "优惠过期") { //4:已达到每日领取上限
            item.title = "今日领完";
            item.disabled = "disabled";
          }
          if (that.data.buttenTitle == "优惠未开始") {
            item.title = "";
            item.strText = "";
            isDisabled = false;
          }
          if (that.data.buttenTitle == "优惠过期") {
            isDisabled = false;
          }

          if (common.isNullOrEmpty(isAdd)) {
            isAdd = item.ID;
          } else {
            isAdd = isAdd + ',' + item.ID;
          }
          if (common.isNullOrEmpty(isAddName)) {
            isAddName = item.Name;
          } else {
            isAddName = isAddName + ',' + item.Name;
          }
          item.JoinShopList = [];
        })
        //未过期已领完情况下 不展示
        if (isDisabled) {
          var btnShow = 0;
          that.setData({
            btnShow: btnShow,
          })
        }
        that.setData({
          // purarch: result,
          isAdd: isAdd,
          isAddName: isAddName,
        })
        if (result.length > 0) {
          that.GetRuleByPutIDs(result);
        }
      },
      errorCallback: function (res) {
        console.log("errorCallback = " + JSON.stringify(res));
      }
    });

  },

  /**
   *领取/查看 优惠券
   */
  clickReceive: function (e) {
    var that = this;
    var count = e.currentTarget.dataset['count'];
    var cviid = e.currentTarget.dataset['cviid'];
    var id = e.currentTarget.dataset['id'];
    var status = e.currentTarget.dataset['status'];
    var name = e.currentTarget.dataset['name'];
    common.saAddEventArg(
      `${JSON.stringify({
        eventKey: 42,
        eventData: {
          coupon_name: name,
          coupon_id: id,
          vip_condition: that.data.conditionDesc,
          button_name: "立即领取",
        },
      })}`
    )
    if (status == 2 || status == 3) //领取
    {
      that.lead(id, name, 1);
    } else if (status == 1) //查看
    {

      var config = that.data.detailData.CouponSysType;
      if (config == 2) {
        common.goRoutePage($SiteMyCoupon + that.mallId + '/ThirdCoupon/CouponList ');
      } else {

        if (count > 1) //多张
        {
          common.goRoutePage($SiteDomain_MyCoupon_WebSite);
          return;
        } else //单张
        {
          var url = $SiteDomain_MyCoupon_WebSite + "/MyCoupon/Details?couponID=" + cviid;
          common.goRoutePage(url);
          return;
        }
      }
    }
  },

  /**
   *全部领取
   */
  clickReceiveAll: function (e) {
    var that = this;
    var id = e.currentTarget.dataset['id'];
    var name = e.currentTarget.dataset['name'];
    try {
      common.saAddEventArg(
        `${JSON.stringify({
          eventKey: 42,
          eventData: {
            coupon_name: that.data.detailData.Name,
            coupon_id: that.data.detailData.ID,
            vip_condition: that.data.conditionDesc,
            button_name: "领取全部优惠",
          },
        })}`
      )
    } catch (err) {
      console.log("处理埋点数据失败:", err)
    }
    switch (that.data.detailData.Status) {
      case 1:
        that.lead(id, name, 2);
        break;
      case 2:
        break;
      case 3:
        break;
      default:
        wx.showToast({
          title: '领取失败!',
          icon: 'none',
          duration: 2000 //持续的时间
        })
        break;
    }
  },

  lead: function (id, name, type) { //领券 type(1:单券领取;2:多券领取; )
    var that = this;
    if (!common.isLogin()) {
      let pageUrl = this.pageUrl;
      common.goAuthPage(pageUrl);
      // that.setData({
      //   isShow: true,
      //   title: '请先登录',
      //   confirmText:'登陆'
      // })
      $confirmType = 1;
      $confirmUrl = that.domain + 'a/user/' + that.mallId + '/login'
    } else {
      wx.showLoading({
        mask: true,
      })
      if (that.data.processing) {
        wx.showToast({
          title: '当前正在提交订单，请勿重复操作',
          icon: 'none',
          duration: 2000 //持续的时间

        })
        return false;
      }
      var postData = {
        MallID: that.mallId,
        PromotionID: that.options.id,
        RefIDList: id,
        PromotionName: name,
        GiftPackageID: that.giftPackageID //H5无此参数
      };
      that.setData({
        processing: true
      })

      common.invokeAPI($SiteDomain_Promotion_API + "Promotion/ReceiveCoupon", postData, {
        successCallback: function (res) {
          wx.hideLoading();
          that.setData({
            processing: false
          })
          if ( res.m == 1) {

            var postData_actEvent = {
              currPn: 'act_promotion::get', //优惠：act_promotion::get   活动：act_activity::get
              prevPn: '',
              mid: that.mallId,
              //mobile,
              _r: that.options.id,
              _rt: name
            };
            //statistics.doActEvent(postData_actEvent);

            that.innitGetDiscountList(); //刷新列表
            if (false) { //$IsFromMp && type == 1 && res.d.WXCardID != undefined && res.d.WXCardID != "" && res.d.WXCardID != null
              // var openid = util.getCookie($OpenIDCookieName);
              // mp.addWxCard($WxCardSignatureAPI, that.mallId, res.d.WXCardID, res.d.VCode.toString(), openid);
            } else {
              try {
                common.saAddEventArg(
                  `${JSON.stringify({
                    eventKey: 43,
                    eventData: {
                      coupon_name: type == 1 ? name : that.data.detailData.Name,
                      coupon_id: type == 1 ? id : that.data.detailData.ID,
                      is_success: true,
                    },
                  })}`
                )
              } catch (err) {
                console.log("处理埋点数据失败:", err)
              }
              that.setData({
                isReceivePop: true,
                isReceiveSuccess: true,
                receiveErr:'可点击下方按钮查看领取结果'
               // title: '领取成功',
                //confirmText: '查看券包'
              })
              $confirmType = 2;
              // //单张券领取成功
              // if (type == 1) {
              //   that.setData({
              //     isShow: true,
              //     title: '领取成功',
              //     confirmText: '查看券包'
              //   })
              //   $confirmType = 2;

              // } else { //全部券领取成功
              //   that.setData({
              //     isShow: true,
              //     title: '领取成功',
              //     content: '您已全部领取成功',
              //     confirmText: '查看券包'
              //   })
              //   $confirmType = 2;
              // }
            }
          } else //部分失败
          {
            try {
              common.saAddEventArg(
                `${JSON.stringify({
                  eventKey: 43,
                  eventData: {
                    coupon_name: type == 1 ? name : that.data.detailData.Name,
                    coupon_id: type == 1 ? id : that.data.detailData.ID,
                    is_success: false,
                    fail_reason: `失败：${res.d.ErrName}`
                  },
                })}`
              )
            } catch (err) {
              console.log("处理埋点数据失败:", err)
            }
            that.innitGetDiscountList(); //刷新列表
            that.setData({
              isReceivePop: true,
              receiveTitle: '领取失败',
              receiveErr: res.d.ErrName,
            })
            $confirmType = 2;
            // //部分券领取成功部分券领取失败
            // if (type == 2 && res.d.IsPartSuccess != undefined && res.d.IsPartSuccess != null && res.d.IsPartSuccess) {
            //   try {
            //     common.saAddEventArg(
            //       `${JSON.stringify({
            //         eventKey: 43,
            //         eventData: {
            //           coupon_name: type == 1 ? name : that.data.detailData.Name,
            //           coupon_id: type == 1 ? id : that.data.detailData.ID,
            //           is_success: false,
            //           fail_reason: `部分失败：${res.d.ErrName}`
            //         },
            //       })}`
            //     )
            //   } catch (err) {
            //     console.log("处理埋点数据失败:", err)
            //   }
            //   that.innitGetDiscountList(); //刷新列表
            //   that.setData({
            //     isShow: true,
            //     title: '领取结果',
            //     content: res.d.ErrName,
            //     confirmText: '查看券包'
            //   })
            //   $confirmType = 2;
            // } else { //全部失败
            //   try {
            //     common.saAddEventArg(
            //       `${JSON.stringify({
            //         eventKey: 43,
            //         eventData: {
            //           coupon_name: type == 1 ? name : that.data.detailData.Name,
            //           coupon_id: type == 1 ? id : that.data.detailData.ID,
            //           is_success: false,
            //           fail_reason: `全部失败：${res.d.ErrName}`
            //         },
            //       })}`
            //     )
            //   } catch (err) {
            //     console.log("处理埋点数据失败:", err)
            //   }
            //   that.setData({
            //     isShow: true,
            //     title: '领取失败',
            //     content: res.d.ErrName,
            //     confirmText: '查看券包'
            //   })
            //   $confirmType = 2;
            // }

          }
        },
        errorCallback: function (res) {
          wx.hideLoading()
          that.setData({
            processing: false
          })
          if (res.m == 329) {
            // wx.showModal({
            //   title: '提示',
            //   content: '您还没有绑定手机号，无法报名领取此优惠券。是否去绑定手机号？',
            //   showCancel: true,
            //   confirmText: '确定',
            //   success: function(res) {
            //     if (res.confirm) {
            //       common.goRoutePage($Bindmobile);
            //     }
            //   },
            // });

            // that.setData({
            //   isShow: true,
            //   title: '提示',
            //   content: '您还没有绑定手机号，无法报名领取此优惠券。是否去绑定手机号？',
            //   confirmText: '确定'
            // })
            //$confirmType = 1;
            //$confirmUrl = $Bindmobile;
            common.goRoutePage(encodeURIComponent($Bindmobile));

          } else if (res.m == 403) {
            // wx.showModal({
            //   title: '提示',
            //   content: '您还不是会员，无法领取。是否先开通会员卡？',
            //   showCancel: true,
            //   confirmText: '确定',
            //   success: function(res) {
            //     if (res.confirm) {
            //       common.goRoutePage($ObcUrl);
            //     }
            //   },
            // });
            // that.setData({
            //   isShow: true,
            //   title: '提示',
            //   content: '您还不是会员，无法领取。是否先开通会员卡？',
            //   confirmText: '确定'
            // })
            // $confirmType = 1;
            //$confirmUrl = $ObcUrl;
            common.goRoutePage(encodeURIComponent($ObcUrl));

          } else if (res.m == 507) {        
            that.setData({
              errorTitle: '以下等级卡可领取',
              isshowerror:true,
              errorwords:res.e
            }) 
          }else {
            console.log(typeof id)
            try {
              common.saAddEventArg(
                `${JSON.stringify({
                  eventKey: 43,
                  eventData: {
                    coupon_name: type == 1 ? name : that.data.detailData.Name,
                    coupon_id: type == 1 ? id : that.data.detailData.ID,
                    is_success: false,
                    fail_reason: res.e
                  },
                })}`
              )
            } catch (err) {
              console.log("处理埋点数据失败:", err)
            }
            wx.showToast({
              title: res.e,
              icon: 'none',
              duration: 2000 //持续的时间
            })
          }
        }
      });
    }
  },


  //获取券类型简称
  GetCouponTypeName: function (couponType) {
    switch (couponType) {
      case 1:
        return "icon-1";//代
      case 2:
        return "icon-2";//折
      case 3:
        return "icon-3";//兑
      case 4:
        return "icon-4";//惠
      case 5:
        return "icon-5";//停
      case 7:
        return "icon-7";//入
    }
  },


  //获取集团券类型简称
  GetCouponTypeName2: function (couponType) {
    switch (couponType) {
      case 1:
        return "icon-1";//代
      case 2:
        return "icon-2";//折
      case 3:
        return "icon-li";//礼
      case 4:
        return "icon-5";//停
      case 5:
        return "icon-tong";//通

    }
  },

  goCouponIndex: function () {
    var that = this;
    var config = that.data.detailData.CouponSysType;
    if (config == 2) {
      common.goRoutePage($SiteMyCoupon + that.mallId + '/ThirdCoupon/CouponList ');
    }
    if (config == 1) {
      common.goRoutePage(`${that.domain}a/hui/${that.mallId}/promotion/prizelist` );//$SiteDomain_MyCoupon_WebSite
    }
    if (config <= 0) {
      wx.showToast({
        title: '读取配置信息出错！',
        icon: 'none',
        duration: 2000 //持续的时间

      })
      return;
    }
  },
  //获取投放掉的券基本信息
  GetRuleByPutIDs: function (result) {
    let that = this;
    let PICMIDList = result.map((item) => {
      return item.ID;
    });
    var postData = {
      PICMIDList: PICMIDList,
      MallID: that.mallId
    }
    common.invokeAPI(that.domain + 'a/coupon/api/CouponRule/GetRuleByPutIDs', postData, {
      successCallback: function (res) {
        let data = res.d;
        result.forEach(function (item) {
          var dItem = data.find(function (subItem) { return subItem.PICMID == item.ID });
          if (dItem) {
            item.JoinShopList = dItem.JoinShopList;
            item.closeDropdown = false;
            item.showtoggleBtn = false;
            item.href = getApp().globalData.domain + "a/home/" + getApp().globalData.mallId + "/shop/detail?id=";
            item.CouponRuleID = dItem.CouponRuleID
          }
        })
        console.log("result", result)
        that.setData({
          purarch: result,
        })

        //计算是否一行显示,设置是否展示toggle按钮
        result.forEach(function (item, index, arr) {
          if (item.JoinShopList.length > 1) {
            let firstOne = 0;
            wx.createSelectorQuery()
              .select(`#JoinShopList_${item.ID}_0`)
              .boundingClientRect(rect => {
                firstOne = rect.top;
                console.log('firstOne', firstOne);
              })
              .exec()
            let lastIndex = 0, isFinish = false;
            item.JoinShopList.forEach(function (iShop, j) {

              wx.createSelectorQuery()
                .select(`#JoinShopList_${item.ID}_${j}`)
                .boundingClientRect(rect => {
                  if (rect != null) {
                    if (rect.top == firstOne) {
                      lastIndex = j;
                    } else {
                      if (!isFinish) {
                        isFinish = true;
                        console.log('firstOne___End', firstOne, rect.top, lastIndex);
                        if (lastIndex == 0) {
                          lastIndex = lastIndex + 1;
                        }
                        item.JoinShopList[lastIndex].Name = "···";
                        item.JoinShopList = item.JoinShopList.slice(0, lastIndex + 1);
                        that.setData({
                          purarch: result,
                        })
                      }
                    }
                  }
                }).exec()
            })
          }
        })
      },
      errorCallback: function (res) {
        that.setData({
          purarch: result,
        })
      }
    });
  },
  GetLogo: function (item) {
    let defaultLogoName = item.Type == 5 ? 'logo2' : 'logo';
    item.JoinShopList = item.JoinShopList || []
    let w = 72, h = w, LogoList = [], defImg = `${getApp().globalData.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${defaultLogoName}.png`;;
    if (item.Type != 5) {
      if (item.Verification == 2 || (item.Verification == 3 && (item.JoinShopList == undefined || item.JoinShopList == null || item.JoinShopList.length > 1))) {
        let imgUrl = item.MallLogo || defImg
        LogoList[0] = {
          url: common.formatImgUrl(imgUrl, w, h, 1, 100, '_raw'),
          isDefaultPics: true
        }
      } else {
        let imgUrl = (item.JoinShopList.length > 0 && item.JoinShopList[0].Logo) || defImg
        LogoList[0] = {
          url: common.formatImgUrl(imgUrl, w, h, 1, 100, '_raw'),
          isDefaultPics: true
        }
      }
    } else {
      LogoList[0] = {
        url: defImg,
        isDefaultPics: true
      }
    }
    return LogoList
  },
  GetUseTimeObj(PartTimeList, DPTList) {
    let that = this
    let _partTimeList = PartTimeList || []
    let _dPTList = DPTList || []
    let res = []
    if (_dPTList.length == 0) {
      let tempW = ''
      _partTimeList.forEach((item, index) => {
        tempW += `${that.GetWeekInfo(item)}${(index == _partTimeList.length - 1 ? '' : ' ')}`
      })
      res.push({
        weekText: tempW,
        timeText: []
      })
      return res
    }
    let resTemp = []
    PartTimeList.forEach((item, index) => {
      let _str = ''
      if (DPTList.length > 0) {
        let tempTimeArr = DPTList.filter(d => d.Week == item)
        _str = ''
        for (let i = 0, len = tempTimeArr.length; i < len; i++) {
          _str += `${this.GetTime(tempTimeArr[i].TimeBegin)}-${this.GetTime(tempTimeArr[i].TimeEnd)}${i == len - 1 ? '' : '$'}`
        }
        resTemp.push({
          weekText: that.GetWeekInfo(item),
          timeText: _str
        })
      }
    })
    let hasWeekCal = []
    for (let i = 0, len = resTemp.length; i < len; i++) {
      if (hasWeekCal.indexOf(resTemp[i].timeText) > -1) {
        continue
      }
      let temp = resTemp.filter(item => item.timeText = resTemp[i].timeText)
      let timeTemp = ''
      let _strT = ''
      for (let j = 0, len1 = temp.length; j < len1; j++) {
        if (timeTemp == '') {
          timeTemp = temp[j].timeText
        }
        _strT += `${temp[j].weekText}${j == len1 - 1 ? '' : ' '}`
      }
      hasWeekCal.push(resTemp[i].timeText)
      res.push({
        weekText: _strT,
        timeText: timeTemp.split('$')
      })
    }
    return res
  },
  GetRightDesc: function (item) {
    let text = ''
    let unit = ''
    if (item.Type == 1 || item.Type == 2 || item.Type == 5) {
      switch (item.Type) {
        case 1:
          text = item.ReduceMoney
          unit = '元'
          break
        case 2:
          text = item.DiscountAmount
          unit = '折'
          break
        case 5:
          if (item.InsteadMoney > 0) {
            unit = '元'
            text = item.InsteadMoney
          } else if (item.InsteadTime > 0) {
            text = (item.InsteadTime % 30 == 0 ? (item.InsteadTime % 60 == 0 ? (item.InsteadTime / 60.0).toFixed(0) : (item.InsteadTime / 60.0).toFixed(1)) : item.InsteadTime)
            unit = (item.InsteadTime % 30 == 0 ? '小时' : '分钟')
          }
          break
      }
    }
    return {
      isSupportMulti: (item.Verification == 3 && item.JoinShopList != undefined && item.JoinShopList != null && item.JoinShopList.length > 1),
      isShowRight: !common.isNullOrEmpty(text),
      text: text,
      unit: unit
    }
  },
  GetRemarkList: function (item) {
    // item.Remark10 = {
    //   DescName: '备用字段测试',
    //   DescValue: '描述信息',
    //   IsShowOnPage: true
    // }
    let maxC = 10, list = []
    for (let i = 1; i <= maxC; i++) {
      let AttrString = `Remark${i}`
      let model = item[AttrString]
      if (model != undefined && model != null) {
        list.push({
          DescName: model.DescName,
          DescValue: model.DescValue || '',
          IsShowOnPage: model.IsShowOnPage || false
        })
      }
    }
    return list
  },
  GetWeekInfo(num) {
    let str = ''
    switch (num) {
      case 1:
        str = '周一'
        break
      case 2:
        str = '周二'
        break
      case 3:
        str = '周三'
        break
      case 4:
        str = '周四'
        break
      case 5:
        str = '周五'
        break
      case 6:
        str = '周六'
        break
      case 7:
        str = '周日'
        break
      default:
        str = '周一'
        break
    }
    return str
  },
  //获取icon class 或者 名称
  getIconName(type, isClassName = true, PlatformType = 1) {
    let className = '',
      DescName = ''
    switch (type) {
      case 1:
        className = 'ptag-2'
        DescName = '代金券'
        break
      case 2:
        className = 'ptag-3'
        DescName = '折扣券'
        break
      case 3:
        className = 'ptag-1'
        DescName = '兑换券'
        break
      case 4:
        className = 'ptag-5'
        DescName = '优惠券'
        break
      case 5:
        className = 'ptag-6'
        DescName = '停车券'
        break
      case 7:
        className = 'ptag-4'
        DescName = '入场券'
        break
      default:
        break
    }
    if (PlatformType == 3) {
      className = 'ptag-11'
    }
    return isClassName ? className : DescName
  },
  //关闭详情弹窗
  btnConfirm() {
    this.setData({
      hiddenDetailModal: true,
    })
  },
  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {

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

  //取消回调函数
  cancelCallBack() {

    this.setData({
      isShow: false,
    })
  },
  //确定回调函数
  confirmCallBack() {
    var that = this;
    if ($confirmType == 1) {//跳转url
      if (!common.isNullOrEmpty($confirmUrl)) {
        common.goRoutePage($confirmUrl);
      }
    } else if ($confirmType == 2) {//查看券包
      that.goCouponIndex();

    }
    this.setData({
      isReceivePop: false,
    })
  },

  //点击分享操作
  shareThis: function () {
    this.setData({
      beginShare: true
    });
  },

  closepal: function () {
    this.setData({
      beginShare: false
    });
  },

  /**
   * 用户点击右上角分享
   */
  onShareAppMessage: function () {
    this.closepal();
    var that = this;
    var shareTitle = "";
    var sharePhoto = "";
    if (this.data.detailData.ShareTitle != "") {
      shareTitle = this.data.detailData.ShareTitle
    } else {
      shareTitle = this.data.detailData.Name
    }

    if (this.data.detailData.SharePhoto != "") {
      sharePhoto = this.data.detailData.SharePhoto
    } else {
      sharePhoto = this.data.detailData.Photo
    }
    let shareUrl = this.shareUrl;
    return {
      title: shareTitle,
      path: shareUrl,// "/views/promotion/detail/detail?id=" + this.data.detailData.ID + "&mallId=" + that.options.mallId,
      imageUrl: sharePhoto,
    }
  },

  toggleDropDown(e) {
    let i = e.currentTarget.dataset.index
    let arr = this.data.purarch
    arr.forEach(function (item, index) {
      if (i == index) {
        item.closeDropdown = !item.closeDropdown
      } else {
        if (!item.closeDropdown && item.showtoggleBtn) {
          item.closeDropdown = true
        }
      }
    })
    this.setData({
      purarch: arr
    })
  },
  // 切换查看收起优惠券
  showMoreCoupon() {
    const that = this
    const flag = this.data.isShowMoreCoupon
    this.setData({
      isShowMoreCoupon: !flag
    })
    let result = this.data.purarch
    //计算是否一行显示,设置是否展示toggle按钮
    result.forEach(function (item, index, arr) {
      if (item.JoinShopList.length > 1) {
        let firstOne = 0;
        wx.createSelectorQuery()
          .select(`#JoinShopList_${item.ID}_0`)
          .boundingClientRect(rect => {
            firstOne = rect.top;
            console.log('firstOne', firstOne);
          })
          .exec()
        let lastIndex = 0, isFinish = false;
        item.JoinShopList.forEach(function (iShop, j) {

          wx.createSelectorQuery()
            .select(`#JoinShopList_${item.ID}_${j}`)
            .boundingClientRect(rect => {
              if (rect != null) {
                if (rect.top == firstOne) {
                  lastIndex = j;
                } else {
                  if (!isFinish) {
                    isFinish = true;
                    console.log('firstOne___End', firstOne, rect.top, lastIndex);
                    if (lastIndex == 0) {
                      lastIndex = lastIndex + 1;
                    }
                    item.JoinShopList[lastIndex].Name = "···";
                    item.JoinShopList = item.JoinShopList.slice(0, lastIndex + 1);
                    that.setData({
                      purarch: result,
                    })
                  }
                }
              }
            }).exec()
        })
      }
    })
  },
  hideDiscountMcComformModel: function () {
    this.setData({
      isShowDiscountMcComfirm: false,
      isShowCouponDetailMore: false
    })
  },
  showCouponDetail(e) {
    this.GetRuleTemplate(e.currentTarget.dataset.id)
    // const index = e.currentTarget.dataset.index
    // this.setData({
    //   isShowDiscountMcComfirm: true,
    //   couponDetail: this.data.purarch[index]
    // })
  },
  //券详情
  GetRuleTemplate(id) {
    let _this = this
    let groupId = ''
    let postData = {
      RuleID: id,
    }
    if (groupId && groupId > 0) {
      postData.GroupID = groupId
    } else {
      postData.MallID = getApp().globalData.mallId
    }
    common.invokeAPI(`${getApp().globalData.domain}a/coupon/API` + '/CouponRule/GetRuleTemplate', postData, {
      successCallback: res => {
        console.log('/CouponRule/GetRuleTemplate', res)
        if (res.d != null) {
          let list = res.d

          //商户logo处理(用的logo在)
          list.LogoList = _this.GetLogo(list)
          //使用时间段
          list.PartTimeList = list.PartTimeList || []
          list.DPTList = list.DPTList || []
          let resPartTime = _this.GetUseTimeObj(list.PartTimeList, list.DPTList)
          list.resPartTime = resPartTime

          list.JoinShopList = list.JoinShopList || []
          if (!common.isNullOrEmpty(list.JoinShopList)) {
            list.JoinShopList.forEach(function (item, index) {
              item.shopUrl = getApp().globalData.domain + 'a/home/' + getApp().globalData.mallId + '/shop/detail?id=' + item.ID
            })
          }
          let joinMallList = list.JoinMallList;
          if (!common.isNullOrEmpty(joinMallList)) {
            joinMallList.sort(function (a, b) {
              if (a.ID == getApp().globalData.mallId) {
                return -1
              }
            })
            for (var i in joinMallList) {
              joinMallList[i].JoinShopList = [];
              if (i == 0) {
                joinMallList[i].firisOpen = true
              }
              for (var n in list.JoinShopList) {
                if (joinMallList[i].ID == list.JoinShopList[n].MallID) {
                  joinMallList[i].JoinShopList.push(list.JoinShopList[n])
                }
              }
            }
            for (var n in joinMallList) {
              //将同一类型商户分类
              var map = {},
                dest = []
              for (var i = 0; i < joinMallList[n].JoinShopList.length; i++) {
                var ai = joinMallList[n].JoinShopList[i]
                if (!map[ai.CommercialTypeID]) {
                  dest.push({
                    ID: ai.CommercialTypeID,
                    Name: ai.CommercialTypeName,
                    shopList: [ai],
                  })
                  map[ai.CommercialTypeID] = ai
                } else {
                  for (var j = 0; j < dest.length; j++) {
                    var dj = dest[j]
                    if (dj.ID == ai.CommercialTypeID) {
                      dj.shopList.push(ai)
                      break
                    }
                  }
                }
              }
              joinMallList[n].JoinShopList = dest
            }
            list.copyJoinShopList = joinMallList
          }

          list.iconName = this.getIconName(list.Type, true, list.PlatformType)
          list.TypeDesc = this.getIconName(list.Type, false, list.PlatformType)

          //特定券类型添加描述字段
          let descObj = _this.GetRightDesc(list)
          list.isSupportMulti = descObj.isSupportMulti
          list.isShowRight = descObj.isShowRight
          list.text = descObj.text
          list.unit = descObj.unit
          list.toastType = 1
          //备用字段
          list.RemarkList = _this.GetRemarkList(list)
          if (this.data.isnewToast) {
            this.triggerEvent('showQuanToast', list)
          } else {
            this.setData({
              _home_mDomain: home_mDomain,
              quanDetailData: list,
              hiddenDetailModal: false,
              scrollTop: 0,
            })
            // setTimeout(() => {
            this.initHeight();
            // },500)
            if (!common.isNullOrEmpty(list.copyJoinShopList)) {
              list.copyJoinShopList.forEach((item, index, arr) => {
                if (item.JoinShopList && item.JoinShopList.length > 0) {
                  item.JoinShopList.forEach((item, index, arr) => {
                    if (item.shopList.length > 1) {
                      let firstOne = 0
                      let firstHeight = 0
                      wx.createSelectorQuery().in(_this).select(`#sbord_${item.shopList[0].ID}`).boundingClientRect(rect => {
                        if (rect != null) {
                          firstOne = rect.top
                          firstHeight = rect.height
                        }
                      }).exec()

                      wx.createSelectorQuery().in(_this).select(`#sbord_${item.shopList[item.shopList.length - 1].ID}`).boundingClientRect(rect => {
                        if (rect != null) {
                          let maxH = 2 * firstHeight
                          item.isShow = rect.top - firstOne >= maxH
                        }
                        console.log("list.copyJoinShopList=", list.copyJoinShopList)
                        _this.setData({
                          'quanDetailData.copyJoinShopList': list.copyJoinShopList,
                        })
                      }).exec()
                    }
                  })
                }
              })
            }
          }
        }
      },
      errorCallback: function (res) {
        console.log('/CouponRule/GetRuleTemplate', res)
      },
    })
  },
  initHeight() {
    wx.createSelectorQuery().in(this)
      .select("#contentID")
      .boundingClientRect()
      .exec(res => {
        if (res[0] == null) return;
        wx.createSelectorQuery().in(this)
          .select("#headerID")
          .boundingClientRect()
          .exec(res1 => {
            if (res1[0] == null) return;
            wx.createSelectorQuery().in(this)
              .select("#footerID")
              .boundingClientRect()
              .exec(res2 => {
                if (res2[0] == null) return;
                this.setData({
                  scrollHeight: res[0].height - res1[0].height - res2[0].height
                })
              });
          });
      });
  },
  gotoDetail(e) {
    let id = e.currentTarget.dataset.id;
    let mallid = e.currentTarget.dataset.mallid
    if (mallid == getApp().globalData.mallId) {
      let url = this.data._home_mDomain + "/" + mallid + "/shop/detail?id=" + id;
      common.goRoutePage(url)
    }
  },
  // 商户 展开/收起
  checkapply: function (e) {
    var idx = e.currentTarget.dataset.idx
    var index = e.currentTarget.dataset.index
    console.log("idx = " + idx + ", index = " + index)
    // var copyJoinShopList = this.data.quanDetailData.copyJoinShopList
    // copyJoinShopList[idx].isOpen = !copyJoinShopList[idx].isOpen

    this.setData({
      [`quanDetailData.copyJoinShopList[${index}].JoinShopList[${idx}].isOpen`]: !this.data.quanDetailData.copyJoinShopList[index].JoinShopList[idx].isOpen,
      [`quanDetailData.copyJoinShopList[${index}].JoinShopList[${idx}].isShow`]: false
    })

    // this.setData({
    //   'quanDetailData.copyJoinShopList': copyJoinShopList,
    // })
  },
  // 商场 展开/收起
  togshop: function (e) {
    var idx = e.currentTarget.dataset.index;
    this.setData({
      [`quanDetailData.copyJoinShopList[${idx}].firisOpen`]: !this.data.quanDetailData.copyJoinShopList[idx].firisOpen,
    })
  },
  GetTime(str) {
    let _str = str || ''
    if (_str == '' || _str.split(':').length < 2) {
      return _str
    }
    return `${_str.split(':')[0]}:${_str.split(':')[1]}`
  },
  closeReceivePop: function(){
    this.setData({
      isReceivePop: false
    })
  }
}))
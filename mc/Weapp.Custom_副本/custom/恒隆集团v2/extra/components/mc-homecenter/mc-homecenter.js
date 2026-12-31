// components/mc-head/mc-head.js
const app = getApp()
const common = require("../../../utils/common.js");
Component({

  properties: {
    //标题
    title: {
      type: String,
      value: ''
    },
    parentData: {
      type: Object,
      value: {}
    },
    groupName:{
      type:String,
      value:''
    }
  },

  data: {
    statusBarHeight: app.globalData.statusBarHeight,
    navigationBarHeight: (app.globalData.statusBarHeight + 44),
    userInfo: {},
    cardInfo: {},
    progressInfo: {},
    exchangeUrl: '',
    points: '',
    isLogin: false,
    loginUrl: getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/login',
    centerUrl: getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/center',
    submitUrl: getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + '/HL/Submit?usage=1',
    exchangeUrl: getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + '/hl/pointshop?t=1',
    memberCode: '',
    totalNum: 0,//百分比
    UpgradeValue: 0,//差额
    NextTierName: '',//下一个等级
    userStatus: 1,//是否是会员 0：准会员 1：会员
    PreMemberStatus: 0, //会籍审批状态 10,审批中；11,审批通过；12,审批拒绝；
    isHideUpload: true,
    uploadTop: '',
    pointSetting: null,//自助积分配置信息
    memberProfile:"",//会员信息
    ifValidityPeriodDate:false,
    CurrentTierConsume: null,//消费
  },

  methods: {
    /**
     * 返回首页
     */
    backHome: function () {
      var that = this;
      const common = require("../../utils/common.js");
      common.goRoutePage(that.data.homeUrl, "reLaunch");
    },
    //获取积分
    getTotal() {
      //获取手机号码
      if (!common.isLogin()) {
        return
      }
      let mobile = common.getCookie('_mobile')
      let that = this

      if (common.isNullOrEmpty(mobile)) {
        that.gotoLogin()
        return false
      }
      
      let data = {
        MallId: getApp().globalData.mallId,
        CheckMemberKey: mobile
      }

      common.invokeAPI(getApp().globalData.domain + 'api/custom/HL/GetMemberProfileV2', data, {
        successCallback(res) {
          if (res.d != null) {

            //线下有卡，线上没卡的情况，两种处理，1线下访客，点头像去注册；2线下会员，去绑卡页
            if (res.d.MemberType != 1||res.d.mallcard==null||res.d.mallcard.ID == 0) {
               that.setData({
                userStatus: 0
               })
            }else{
              that.setData({
                userStatus: 1
              })
            }

            if (res.d.MemberProfile != null) {
              var tierName = res.d.MemberProfile.TierName
              if(res.d.MemberProfile.TierCode == 100000000 && common.isNullOrEmpty(res.d.MemberProfile.LastConsume)){
                tierName = "水晶准"
              }
              that.setData({
                memberProfile:res.d.MemberProfile,
                UpgradeValue: that.toThousands(res.d.MemberProfile.UpgradeValue),
                KeepTierValue: that.toThousands(res.d.MemberProfile.KeepTierValue),
                points: that.toThousands(res.d.MemberProfile.AvailablePoints),
                name: tierName,//res.d.MemberProfile.TierName,
                memberCode: res.d.MemberProfile.TierCode,
                NextTierName: res.d.MemberProfile.NextTierName ? res.d.MemberProfile.NextTierName : '',
              })
              if(res.d.MemberProfile.CurrentTierConsume != null && res.d.MemberProfile.CurrentTierConsume > 0){
                that.setData({
                  CurrentTierConsume: that.toThousands(res.d.MemberProfile.CurrentTierConsume),
                })
              }
              if (res.d.MemberProfile.TierCode == '000000000') {
                that.setData({
                  userStatus: 0
                })
              } else if (res.d.MemberProfile.TierCode == '100000003' || res.d.MemberProfile.TierCode == '100000004' || res.d.MemberProfile.TierCode == '100000005') {
                that.setData({
                  userStatus: 2,
                  totalNum: '100%'
                })
              } else {
                that.getNext(res.d.MemberProfile.TierCode, res.d.MemberProfile.UpgradeValue)
              }
           
              //审核状态
              if (res.d.MemberProfile.PreMemberStatus == 100000000) {
                // '会籍审批中');
                that.setData({
                  PreMemberStatus: 10
                })
              } else if (res.d.MemberProfile.PreMemberStatus == 100000001) {
                //'审批通过，已是会员');
                that.setData({
                  PreMemberStatus: 11
                })
              } else if (res.d.MemberProfile.PreMemberStatus == 100000002) {
                //'审批未通过，请重新提交');
                that.setData({
                  PreMemberStatus: 12
                })
              }
              //判断会籍到期日是不是本年
              if (res.d.MemberProfile.ValidityPeriod) {
                 let vd = res.d.MemberProfile.ValidityPeriod
                 let vdy = vd.split("-")[0];
                 let date = new Date();
                 let y = date .getFullYear(); 
                 that.setData({
                   ifValidityPeriodDate:vdy==y
                 })
              }

            }

          }

        },
        errorCallback(err) {
          if (err.m == 10050001) {
            // 未查到相关数据
            that.setData({
              userStatus: 0
            })
          }else{
            common.showToast("系统繁忙中，请五分钟后再试");
            that.setData({
              points : "-"
            })
          }
        }
      })
    },
    getNext(code, UpgradeValue) {
      let that = this
      let arr = []
      let data = {
        MallId: getApp().globalData.mallId,
        ConfigKey: 'HL_UpgradeTotalValue'
      }

      common.invokeAPI(getApp().globalData.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', data, {
        successCallback(res) {
          if (res.d) {
            arr = JSON.parse(res.d.ConfigValue)
            //处理数据拿到总金额
            arr.map(item => {
              if (item.CardCode == that.data.memberCode) {
                that.setData({
                  totalNum: ((item.NextTotal - UpgradeValue) / item.NextTotal) * 100 + '%',
                  UpgradeValue: that.toThousands(UpgradeValue)
                })
              }
            })
          }
        }
      })
    },
    toThousands(num) {
      if (String(num).indexOf('.') > 0) {
        var num1 = Number(String(num).split('.')[0])
        var num2 = String(num).split('.')[1]
        return (num1 || 0).toString().replace(/(\d)(?=(?:\d{3})+$)/g, '$1,') + '.' + num2;
      } else {
        return (num || 0).toString().replace(/(\d)(?=(?:\d{3})+$)/g, '$1,');
      }
    },
    getUserAndMallCard: function () {
      if (!common.isLogin()) {
        return
      }
      let that = this
      let postData = {
        MallId: getApp().globalData.mallId,
        ISRealBonus: true,
      }
      let postDataQuan = {
        MallId: getApp().globalData.mallId,
        SearchType: 1
      }
      common.invokeAPI(app.globalData.domain + 'api/user/Coupon/GetMyCouponCount', postDataQuan, {
        successCallback(res) {
          var obj = {}
          obj.quanNum = res.d ? res.d : 0
          that.setData({
            cardInfo: obj
          })
        }
      })
      common.invokeAPI(app.globalData.domain + 'api/custom/common/GetUserAndMallCard', postData, {
        successCallback: function (res) {
          if (res.d) {
            var userInfo = res.d
            if (userInfo.Avatar) {
              userInfo.Avatar = common.formatImgUrl(userInfo.Avatar, 80, 80, 1, 100, '_raw')
            } else {
              userInfo.Avatar = getApp().globalData.defaultImgUrl
            }
            if (userInfo.CardPhoto) {
              userInfo.CardPhoto = common.formatImgUrl(userInfo.CardPhoto, 256, 148, 1, 100, '_raw')
            }
          }
          userInfo.quanUrl = app.globalData.domain + "a/coupon/" + app.globalData.mallId
          // userInfo.pointListUrl = app.globalData.domain + "a/user/" + getApp().globalData.mallId + "/Point/List";
          userInfo.pointListUrl = getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + '/hl/PointQuery'
          that.setData({
            userInfo: userInfo
          })
        },
        errorCallback: function (res) { },
      })
    },
    //关闭购物积分弹框
    uploadCloseBtn() {
      this.setData({ isHideUpload: true });
    },
    touchHandle() {
      return;
    },
    //扫码
    scanCode() {
      if (this.data.isLogin) {
        //登录状态，配置拍照和扫码，都会弹出聚合页
        if (this.data.pointSetting != null) {
          if (this.data.pointSetting.IsPhotoPoint && this.data.pointSetting.IsScanPoint) {
            //弹出聚合页
            let { windowHeight, statusBarHeight } = app.globalData,
              top = statusBarHeight + 44 + 'px';
            this.setData({ isHideUpload: false, uploadTop: top });
          } else if (!this.data.pointSetting.IsPhotoPoint && this.data.pointSetting.IsScanPoint) {
            //只有扫码
            if (this.data.userStatus == 0) {// && this.data.PreMemberStatus != 1
              //非会员，直接去个人中心
              common.goRoutePage(this.data.centerUrl)
            } else {
              //调起扫码
              this.scanPoint()
            }
          } else if (this.data.pointSetting.IsPhotoPoint && !this.data.pointSetting.IsScanPoint) {
            //只有拍照
            if (this.data.userStatus == 0) {// && this.data.PreMemberStatus != 1
              //非会员，直接去个人中心
              common.goRoutePage(this.data.centerUrl)
            } else {
              //去拍照
              this.photoPoint()
            }
          }
        }
      } else {
        common.goRoutePage(this.data.loginUrl)
      }
    },
    gotoPage(e) {
      if (e.currentTarget.dataset.url) {
        common.goRoutePage(e.currentTarget.dataset.url)
      }
    },
    gotoLogin(e) {
      let url = '';
      common.goAuthPage(url);
    },
    isLoginAgain() {
      this.setData({
        isLogin: common.isLogin()
      })
      this.getTotal()
      this.getUserAndMallCard()
    },

    getPointSetting: function () {
      var self = this
      var postData = {
        MallID: getApp().globalData.mallId,
      };
      common.invokeAPI(getApp().globalData.domain + 'api/custom/HL/GetPointSetting', postData, {
        successCallback: function (res) {
          if (res.d) {
            var setting = res.d
            if (!common.isNullOrEmpty(res.d.HomeIcon)) {
              setting.HomeIcon = common.formatImgUrl(res.d.HomeIcon, 148, 148, 1, 100, "png")
            }
            if (res.d.IsPhotoPoint) {
              setting.PhotoIcon = common.formatImgUrl(res.d.PhotoIcon, 148, 148, 1, 100, "png")
            }
            if (res.d.IsScanPoint) {
              setting.ScanIcon = common.formatImgUrl(res.d.ScanIcon, 148, 148, 1, 100, "png")
            }
            self.setData({
              pointSetting: setting
            })

          }
        }, errorCallback: function () { }
      });
    },

    scanPoint: function () {
      if (this.data.userStatus == 0) {
        //非会员
        if (this.data.PreMemberStatus == 0) {
          //没有审核记录
          common.goRoutePage(this.data.centerUrl)
        } else {
          // 有审核记录
          common.scanQRCode(function (res) {
            console.log(res.result)
            common.checkIntegral(res.result, common)
          })
        }
      } else {
        common.scanQRCode(function (res) {
          console.log(res.result)
          common.checkIntegral(res.result, common)
        })
      }
    },
    photoPoint: function () {
      if (this.data.userStatus == 0) {
        common.goRoutePage(this.data.centerUrl)
      } else {
        common.goRoutePage(this.data.submitUrl)
      }
    },

    /**
     * 返回之前的某个页面
     */
  },
  lifetimes: {
    ready() {
      // var url = app.globalData.domain + 'a/custom/' + app.globalData.mallId + '/hl/pointshop?t=1'
      var loginUrl = getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/login?redirectUrl=' + encodeURIComponent(this.data.centerUrl)
      this.getUserAndMallCard()
      this.getTotal()
      this.getPointSetting()
      this.setData({
        // exchangeUrl: url,
        loginUrl: loginUrl,
        isLogin: common.isLogin()
      })
    }
  },
  pageLifetimes: {
    show() {
      // var url = app.globalData.domain + 'a/custom/' + app.globalData.mallId + '/hl/pointshop?t=1'
      var loginUrl = getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/login?redirectUrl=' + encodeURIComponent(this.data.centerUrl)
      this.getUserAndMallCard()
      this.getTotal()

      this.setData({
        isHideUpload: true,
        // exchangeUrl: url,
        loginUrl: loginUrl,
        isLogin: common.isLogin()
      })
    },
    hide() {
      this.setData({
        isHideUpload: true
      })
    }
  }
})
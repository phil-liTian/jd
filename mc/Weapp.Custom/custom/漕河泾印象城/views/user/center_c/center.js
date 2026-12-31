const common = require('../../../utils/common.js')
const initPageData = require('../../../utils/page/initPageData.js')
const master = require('../../../utils/app/master.js');

Page(
  master.build({
    
    data: {
      isFirstIn: true, //是否首次进入
      pageJson: [],
      mainClass: 'wrap wrap_v2',
      mainStyle: '',
      menuBottom: '',
      fAdBottom: '',
      bottomMenuHeight: '',
      isOpenCheckIn: false, //会员消息相关
      syncErrCode: 0, //开卡失败状态
      isNotFillFieldForReCreateMallCard: false, //重新开卡时，是否不需要填写会员开卡字段
      codeJson: {
        barCodeUrl: '', //会员卡条形码
        qrCodeUrl: '', //会员卡二维码
        cardNo: '', //卡号
        cardTitle: '', //卡标题
        codeHide: true, //是否隐藏,
        qrCodeStyle: `margin-top:${(getApp().globalData.statusBarHeight + 44) / 2}px`,
      },
      urlJson: {}, //跳转地址集合
      giftHide: false, //礼包是否关闭
      giftMemerberHide: false, //完善个人资料是否关闭
      countdown: "刷新", //刷新倒计时
      intervalStarted: false, //倒计时是否开始
      ref: true, //是否可以刷新会员卡信息
      cardNo: '',
      setTimeInterval: "",
      //测试绑定手机号码
      isShowPhone: false,
      nearby: {}, //距离最近的一个商场对象
      isShowModal: false, //距离弹窗
      popShow: false, //弹窗广告的切换
      longImgPageIndex: 1, //长图的pageIndex
      isAddminiShow: false,
      pageTitle: "",
      loadPageData: {},
      tagIcon:"",
    },

    onReady: function () { 
     
    },
    onShow: function () {
      var obj = wx.getLaunchOptionsSync()
      console.log('getApp().globalData.statusBarHeight:', getApp().globalData.statusBarHeight)
      this.setData({
        scene: obj.scene,
      })
      if (this.data.isFirstIn) {
        return
      }
      initPageData.setPage(this);
      if (common.isLogin()) {
        this.getUserAndMallCard();
        this.data.pageJson.map((item, index) => {
          if (item && item.PageAsse == 19) {
            this.getMyCouponCount();
          } else if (item && item.PageAsse == 2) {
            this.getMyCouponCount();
          } else if (item && item.PageAsse == 101) {
            this.getNoticeFavoriteAndCheckinCount();
          } else if (item && item.PageAsse == 102) {
            this.getUserGiftPackage();
            this.getUserGiftPackageForMemerInfo();
          } else if (item && item.PageAsse == 103) {
            this.getMemberPlus();
          } else if (item && item.PageAsse == 108) {
            this.getDistribtutionSummary();
          }
        })
      }
    },
     /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {
      this.setData({
        isFirstIn: true
      })
    },


    onHide: function () { },
    onLoad: function (options) {
      let id = options.id;
      initPageData.setPage(this);
      this.pageUrl = getApp().globalData.homePageUrl
      let mallid = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallid) && getApp().globalData.isGroup) {
        console.log(mallid)
        getApp().setMallId(mallid)
        common.switchMall()
      }
      this.initUrl();
      this.directMallGet()
      let loadPageData = {
       // MallID: getApp().globalData.mallId,
        PageType: 2,
        Platform:11,
        AppId: getApp().globalData.appId
      }
      this.setData({
        loadPageData: loadPageData
      })
      this.loadPageData()
    },
    onReachBottom() {
      this.reachBottom();
    },

    getUserMemberTagIcon: function () {
      var _this = this
      var postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/yxc/GetMemberTagIconByUserID', postData, {
        successCallback: function (res) {
          if(!common.isNullOrEmpty(res.d)){
            _this.setData({
              tagIcon: res.d,
            })
          }
        },
      })
    },

    /**
     * 覆盖util/page/initPageData.js文件中同名函数；
     */
    //获取会员的一些登录信息
    getUserAndMallCard: function (isRefresh) {
      if (!common.isLogin()) {
        return
      }
      this.getUserMemberTagIcon();
      var that = this;
      let postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(getApp().globalData.domain + 'api/user/user/GetUserAndMallCard', postData, {
        successCallback: function (res) {
          if (res.d) {
            //memberCenter组件
            let obj = {}
            let userInfo = {}
            let pageJson = that.data.pageJson
            var loginStatus = {}
            let isHaveMC = false;
            pageJson.map((item, index) => {
              if (item && item.PageAsse == 19) {
                isHaveMC = true;
                userInfo = res.d
                if (common.isNullOrEmpty(userInfo.Avatar)) {
                  userInfo.Avatar = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'           
                } else if (userInfo.Avatar.indexOf('http') < 0) {
                  userInfo.Avatar = 'https://i1.mallcoo.cn/' + userInfo.Avatar.replace(/\//g, '').replace(/sp_mall/g,'sp_mall/')
                }
                obj = `pageJson[${index}].userInfo`
                loginStatus = `pageJson[${index}].isLogin`
              }
            })
            if(isHaveMC){
              if (!common.isNullOrEmpty(userInfo.QrCode)) {
                var qrCodeUrl = getApp().globalData.domain + 'a/home/' + getApp().globalData.mallId + '/service/CreateQrCode?code=' + userInfo.QrCode + '&w=440&h=440'
                var barCodeUrl = getApp().globalData.domain + 'a/home/' + getApp().globalData.mallId + '/service/CreateBarCode?code=' + userInfo.BarCode + '&w=710&h=140'
              }
              userInfo.qrCodeUrl = qrCodeUrl
              userInfo.barCodeUrl = barCodeUrl
              userInfo.codeHide = false
              that.setData({
                [obj]: userInfo,
                [loginStatus]: true,
                userInfo:userInfo
              })
            }          

            //userinfo组件、usercard组件
            let info = res.d;
            //2019-10-25新增样式5积分转换
            info.Bonus2 = (function () {
              if(info.Bonus > 9999){
                return info.Bonus > 1000000 ? '100w+' :  (parseInt((info.Bonus/10000)*10)/10) + 'w'
              }
              return info.Bonus
            })()
            let sex = "";
            if (info.Gender == 1) {
              sex = "男士";
            } else if (info.Gender == 2) {
              sex = "女士";
            }
            let userinfoUrl = getApp().globalData.domain + "a/user/" + getApp().globalData.mallId + "/Info"; //跳转链接
            let noticelistUrl = getApp().globalData.domain + "a/user/" + getApp().globalData.mallId + "/Notice/List"; //跳转链接
            let favourlistUrl = getApp().globalData.domain + "a/home/" + getApp().globalData.mallId + "/Shop/FavouriteList?"; //跳转链接
            let syncErrCode = info.SyncErrCode;
            let isNotFillFieldForReCreateMallCard = info.IsNotFillFieldForReCreateMallCard;
            let avatar = !!that.data.userAvatarUrl ? that.data.userAvatarUrl : info.Avatar;
            info.Sex = sex;
            if (!common.isNullOrEmpty(avatar) && common.isLogin()) {
              //info.Avatar = "background-image:url(" + common.formatImgUrl(avatar, 130, 130, 1, 100, '_raw'); + ")";
              info.mAvatar = "background-image:url(" + common.formatImgUrl(avatar, 130, 130, 1, 100, '_raw'); + ")";
            } else {
              info.mAvatar = "background-image:url(" + getApp().globalData.defaultImgUrl + ")";
            }
            info.NickName = !!that.data.userNickName ? that.data.userNickName : info.NickName;
            info.userinfoUrl = userinfoUrl;
            info.noticelistUrl = noticelistUrl;
            info.favourlistUrl = favourlistUrl;
            that.setData({
              syncErrCode: syncErrCode,
              isNotFillFieldForReCreateMallCard: isNotFillFieldForReCreateMallCard
            });
            if (info.SyncState == 2) {
              //会员卡图片
              let imgUserCard = info.CardPhoto;
              if (!common.isNullOrEmpty(imgUserCard)) {
                imgUserCard = common.formatImgUrl(imgUserCard, 710, 420, 0, 100, '_raw');
              } else {
                imgUserCard = common.formatImgUrl("sp_mall/58/z7/h2/b5-9d74-40b9-9858-72ea5207ce03.jpg", 710, 420, 0, 100, '_raw')
              }
              info.CardPhoto = imgUserCard;
              //会员卡号
              let cardNo = info.CardNo;
              let cardnoArr = cardNo.split("");
              let cardnoformat = "";
              for (let i = 0; i < cardnoArr.length; i++) {
                if ((i + 1) % 4 != 0) {
                  if (cardnoArr.length > i) {
                    cardnoformat += cardnoArr[i];
                  }
                } else {
                  if (cardnoArr.length > i) {
                    cardnoformat += (cardnoArr[i] + " ");
                  }
                }
              }
              info.CardNo = cardnoformat;
              let codeJson = that.data.codeJson;
              codeJson.cardNo = cardnoformat;
              codeJson.cardTitle = info.CardTitle;
              var redirect = getApp().globalData.domain + "a/user/" + getApp().globalData.mallId + "/center";
              that.setData({
                codeJson: codeJson,
                cardNo: cardNo,
                'urlJson.ccUrl': getApp().globalData.domain + "a/user/" + getApp().globalData.mallId + "/changecard?_type=changecard&cardNo="+cardNo+"&redirectUrl=" + encodeURIComponent(redirect)
              })
            }
            if (pageJson != null) {
              for (var item in pageJson) {
                if (pageJson[item] && (pageJson[item].PageAsse == 101 || pageJson[item].PageAsse == 102)) {
                  if (pageJson[item].PageAsse == 101) {
                    let userInfoStyle = pageJson[item].UserInfoStyle;
                    if (userInfoStyle == 2 && !common.isNullOrEmpty(avatar) && common.isLogin()) {
                      info.mAvatar = "background-image:url(" + common.formatImgUrl(avatar, 164, 164, 1, 100, '_raw'); + ")";
                    }
                    let mUserBG = "";
                    if (!common.isNullOrEmpty(pageJson[item]._UserInfoBgPhotoUrl)) {
                      mUserBG = common.formatImgUrl(pageJson[item]._UserInfoBgPhotoUrl, 750, 0, 3, 100, '_raw');
                    }
                    if (pageJson[item].HasCardBg && info.CardNo) {
                      mUserBG = info.CardPhoto;
                    }
                    if (!common.isNullOrEmpty(mUserBG)) {
                      pageJson[item].mCssUserBG = "mine-hd-bg1 mine-hd-mask";
                      if (pageJson[item].mUserStyle == 2) {
                        pageJson[item].mCssUserBG = "mine-hd-bg1";
                      }
                    }
                    pageJson[item].mUserBG = mUserBG;
                    if (pageJson[item].mUserStyle == 3 || pageJson[item].mUserStyle == 4 || pageJson[item].mUserStyle == 5) {
                      that.getMemberPlus(item);
                    }
                  }
                  if (isRefresh && pageJson[item].UserInfo){
                    info.CardTitle = pageJson[item].UserInfo.CardTitle;
                    info.Bonus = pageJson[item].UserInfo.Bonus;
                  }
                  pageJson[item].UserInfo = info;
                  //2019年10月25新增样式5背景
                  (function(){
                    if(pageJson[item].UserInfoStyle == 5){
                      if(pageJson[item].HasCardBg && pageJson[item].UserInfo.CardPhoto){
                        //使用卡片的背景
                        pageJson[item].bg5 = 'background-image:url('+ pageJson[item].UserInfo.CardPhoto +')'
                      }else if(pageJson[item]._UserInfoBgPhotoUrl){
                        pageJson[item].bg5 = 'background-image:url('+ pageJson[item]._UserInfoBgPhotoUrl +')'
                      }else if(pageJson[item].BgColor){
                        pageJson[item].bg5 = 'background-color:'+ pageJson[item].BgColor
                      }else{
                        pageJson[item].bg5 = ''
                      }
                    }
                  })()
                }
              }
              
              that.setData({
                pageJson: pageJson
              })
            }
          }
        },
        errorCallback: function (res) { },
      }
      )
    },
  })
)

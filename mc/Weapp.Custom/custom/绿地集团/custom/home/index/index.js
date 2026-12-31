const common = require("../../../utils/common.js");
const homeUtil = require("/homePageData.js");
const privacyConfig = require('../../../utils/app/privacyAgreement.js')
const { getLocationPoint } = require('../../../utils/util/locationUtil.js')
const { requireScope } = require('../../../utils/app/permissionGuard.js')
const app = getApp();
const templateMaping = [{
    key: 1,
    value: "focusPhotos",
    convert: function(data) {
      for (var i = 0; i < data.PhotoInfoList.length; i++) {
        data.PhotoInfoList[i].Photo = common.formatImgUrl(data.PhotoInfoList[i].Photo, data.DisplayWidth, data.DisplayHeight, 4, 80, "_raw");
      }
      data.curMcwxSwiperIdx = 0;
      data.swiperHeight = data.IsFull ? app.globalData.windowHeight + 'px' : data.DisplayHeight / data.DisplayWidth * 750 + 'rpx';
      data.showDots = data.PhotoInfoList.length > 1 && (data.IsFull || data.IsBow) ? true : false;
      data.indicatorColor = '#fff';
      data.indicatorActiveColor = '#f5a623';
      data.previousMargin = !data.IsFull && !data.IsBow ? '32rpx' : '';
      return data;
    }
  },
  {
    key: 101,
    value: "userInfo",
    convert: function(res) {
      console.log('首页个人中心' + JSON.stringify(res));
      let mUserStyle = res.UserInfoStyle;
      let mHasCardBg = res.HasCardBg;
      let mBgType = res.BgType;
      let mUserBG = "";
      // if (common.isNullOrEmpty(mUserBG)){
      //   mUserBG = null;
      // }
      let mCssUserTopA = mUserStyle == 2 ? "mine-topA" : "";
      let mCssUserBG = mUserStyle == 2 ? "mine-hd-bg1" : "";
      mCssUserBG = mUserStyle == 2 ? "mine-hd-bg1" : "";
      mCssUserBG = (mUserStyle == 1 || mUserStyle == 3) && res._UserInfoBgPhotoUrl ? "mine-hd-bg1 mine-hd-mask" : mCssUserBG;
      let mCssMineHead = res._DisplayBtnCount > 0 ? "" : "mine-head";
      let mBtn1 = res.ButtonList && res.ButtonList[0] ? res.ButtonList[0] : {};
      let mBtn2 = res.ButtonList && res.ButtonList[1] ? res.ButtonList[1] : {};
      let mBtn3 = res.ButtonList && res.ButtonList[2] ? res.ButtonList[2] : {};
      res.mUserStyle = mUserStyle;
      res.mHasCardBg = mHasCardBg;
      res.mBgType = mBgType;
      res.mUserBG = mUserBG;
      res.mCssUserTopA = mCssUserTopA;
      res.mCssUserBG = mCssUserBG;
      res.mCssMineHead = mCssMineHead;
      res.mBtn1 = mBtn1;
      res.mBtn2 = mBtn2;
      res.mBtn3 = mBtn3;

      return res;
    }
  },
  {
    key: 2,
    value: "menu",
    convert: function(data) {
      for (var i = 0; i < data.MenuItemList.length; i++) {
        data.MenuItemList[i].Photo = common.formatImgUrl(data.MenuItemList[i].Photo, 90, 90, 1, 80, "_raw");
        data.MenuItemList[i].animtetype = "atime" + parseInt(Math.random() * 9 + 1);
      }
      data.BgPhoto = data.BgPhoto ? common.formatImgUrl(data.BgPhoto, 750, 0, 3) : "";
      var cssCol = 'col-3';
      if (data.IndexMenuStyle == 5) {
        cssCol = 'col-5';
      } else if (data.IndexMenuStyle == 4) {
        cssCol = 'col-4';
      } else if (data.IndexMenuStyle == 3) {
        cssCol = 'col-3';
      }
      data.cssCol = cssCol;
      return data;
    }
  },
  {
    key: 5,
    value: "navi",
    convert: function(data) {
      var css_pos_sideBar = '';
      if (data && data.NaviLeftStyle == 0 && data.NaviRightStyle) {
        css_pos_sideBar = 'posAb-top';
        data.css_pos_sideBar = css_pos_sideBar;
      }
      if (data) {
        var isNaviFloat = data ? data.IsNaviFloat : false;
        if ((data.HasSideBar && data.SideBar == 1) && (data.NaviLeftStyle == 0 && data.NaviRightStyle == 0)) {
          isNaviFloat = true;
        }
        data.isNaviFloat = isNaviFloat;
      }
      var tImgOpen = 'https://res.mallcoo.net/custom_mini/10763/images/leftMenu.png';
      if (!common.isNullOrEmpty(data.SideBarOpenIcon)) {
        tImgOpen = common.formatImgUrl(data.SideBarOpenIcon, 54, 54, 2, 80, "_raw", 2);
      }
      data.tImgOpen = tImgOpen;
      data.mTopStyle = `padding-top:${getApp().globalData.statusBarHeight}px`;
      data.navComStyle = `top:${getApp().globalData.statusBarHeight+44}px;padding-top: 26rpx;`;
      if (data.SideBar == 3) {
        data.navComStyle = `${data.navComStyle}border: 1rpx solid #efefef;`
      }
      var cssSideBar = 'menu_default';
      if (data.IsCustomerSideBarMenuIcon) {
        cssSideBar = '';
      }
      data.cssSideBar = cssSideBar;
      //左侧功能
      var cssNavi = '',
        cssNaviStyle = '',
        photoForNameType;
      if (data.NaviLeftAlign == 1 && data.NaviRightStyle == 0 && !data.HasSideBar) {
        cssNavi = 'taL';
        cssNaviStyle = 'padding-left: 10px;';
      }
      if (!common.isNullOrEmpty(data.NaviLeftPhoto)) {
        data.NaviLeftPhoto = common.formatImgUrl(data.NaviLeftPhoto, 1, 60, 4, 80, '_raw');
      }
      data.cssNavi = cssNavi;
      data.cssNaviStyle = cssNaviStyle;
      //右侧功能
      data.NaviRightPhoto = common.formatImgUrl(data.NaviRightPhoto, 50, 50, 4, 80, '_raw');
      data.leftMenuState = 'left_menu';
      data.maskState = 'mask';
      var leftSideList = data ? (data.SideBarButtonList || []) : [];
      data.SideBarTopPhoto = common.formatImgUrl(data.SideBarTopPhoto, 280, 180, 2, 80, "_raw", 2);
      for (var i = 0; i < leftSideList.length; i++) {
        var lsbWidth = leftSideList[i].PhotoWidth;
        var lsbHeight = leftSideList[i].PhotoHeight;
        lsbWidth = !common.isNullOrEmpty(lsbWidth) && lsbWidth > 0 ? lsbWidth : 42;
        lsbHeight = !common.isNullOrEmpty(lsbHeight) && lsbHeight > 0 ? lsbHeight : 42;
        leftSideList[i].PhotoWidth = lsbWidth;
        leftSideList[i].PhotoHeight = lsbHeight;
        leftSideList[i].Photo = common.formatImgUrl(leftSideList[i].Photo, lsbWidth, lsbHeight, 1, 80, "_raw", 2);
        if (data.SideBarButtonStyle == 2) {
          if (!common.isNullOrEmpty(data.SideBarOpenIcon)) {
            leftSideList[i].PhotoForName = common.formatImgUrl(leftSideList[i].PhotoForName, 180, 70, 0, 80, "_raw", 2);
            photoForNameType = 1;
          } else {
            leftSideList[i].PhotoForName = common.formatImgUrl(leftSideList[i].PhotoForName, 124, 40, 4, 80, "_raw", 2);
            photoForNameType = 2
          }
          if (leftSideList[i].PhotoForNameWidth != 0 && leftSideList[i].PhotoForNameHeight != 0) {
            var h = (photoForNameType == 1) ? 27 : 20;
            var w = h * leftSideList[i].PhotoForNameWidth / leftSideList[i].PhotoForNameHeight;
            leftSideList[i].PhotoForNameStyle = `width:${w * 2}rpx;height:${h * 2}rpx;`;
          } else {
            leftSideList[i].PhotoForNameStyle = '';
          }
        }
      }
      data.SideBarButtonList = leftSideList;
      var lImgOpen = 'https://res.mallcoo.net/mobile/css/1.0.0/images/Left_menu.png';
      var lImgClose = 'https://res.mallcoo.net/mobile/css/1.0.0/images/close.png';
      if (!common.isNullOrEmpty(data.SideBarOpenIcon)) {
        lImgOpen = common.formatImgUrl(data.SideBarOpenIcon, 54, 54, 2, 80, "_raw", 2);
      }
      if (!common.isNullOrEmpty(data.SideBarCloseIcon)) {
        lImgClose = common.formatImgUrl(data.SideBarCloseIcon, 54, 54, 2, 80, "_raw", 2);
      }
      data.SideBarOpenIcon = lImgOpen;
      data.SideBarCloseIcon = lImgClose;
      return data;
    }
  },
  {
    key: 9,
    value: "row",
    convert: function(data) {
      if (data.TitleBlocks && data.TitleBlocks.length > 0) {
        var block1 = data.TitleBlocks[0] ? data.TitleBlocks[0] : {
          Styles: {}
        };
        var block2 = data.TitleBlocks[1] ? data.TitleBlocks[1] : {
          Styles: {}
        };
        var content1 = block1 && block1.Contents && block1.Contents[0] ? block1.Contents[0] : {};
        var content2 = block2 && block2.Contents && block2.Contents[0] ? block2.Contents[0] : {};
        var isCountDown = data.TmplClass == "temp_title2";
        content1.Title = content1.Title ? content1.Title : "";
        data.block1 = block1;
        data.block2 = block2;
        data.content1 = content1;
        data.content2 = content2;
        data.isCountDown = isCountDown;
        data.countdownClass = isCountDown ? '' : 'dis_flex';
        data.countDownStyle = isCountDown ? 'display:inline-block;' : '';
      }

      // 图文
      for (var k = 0; k < data.Blocks.length; k++) {
        var block3 = data.Blocks[k];
        var content = block3.Contents && block3.Contents[0] ? block3.Contents[0] : {};
        var width = content.Photo && content.Width ? content.Width : content.DisplayWidth;
        var height = content.Photo && content.Height ? content.Height : content.DisplayHeight;
        content.calcWidth = width;
        content.calcHeight = height;
        content.photoSrc = common.formatImgUrl(data.Blocks[k].Contents[0].Photo, width, height, 1, 80, "_raw");
        content.divStyle = 'padding-top:' + (height / width * 100) + '%;';

        if (data.TmplClass == 'temp24' || data.TmplClass == 'temp25') {
          content.divStyle += `width: ${width}rpx;height: ${height}rpx;`;
        }
      }

      // 垂直滑动标题
      for (var m = 0; m < data.VDyTitleBlocks.length; m++) {
        var block4 = data.VDyTitleBlocks[m];
        var content = block4.Contents && block4.Contents[0] ? block4.Contents[0] : {};
        var width = content.Width ? content.Width : content.DisplayWidth;
        content.divStyle = 'width:' + width / 2 + 'px';
      }

      for (var m1 = 0; m1 < data.VDyBlocks.length; m1++) {
        var blockM = data.VDyBlocks[m1];
        for (var m2 = 0; m2 < blockM.Contents.length; m2++) {
          var cm = blockM.Contents[m2];
          var width = cm.Photo && cm.Width ? cm.Width : cm.DisplayWidth;
          var height = cm.Photo && cm.Height ? cm.Height : cm.DisplayHeight;
          blockM.Contents[m2].photoSrc = common.formatImgUrl(cm.Photo, width, height, 1, 28, "_raw");
        }
      }

      //水平和垂直滑块处理
      for (var n = 0; n < data.DyBlocks.length; n++) {
        var block5 = data.DyBlocks[n];
        var slideItem = block5.Contents;

        var itemHeight = slideItem[0]._Height;
        var itemWidth = slideItem[0]._Width;

        // 找出一个数组中最大的height和width
        for (var t = 0; t < slideItem.length; t++) {
          if (itemHeight < slideItem[t]._Height) {
            itemHeight = slideItem[t]._Height
          }
          if (itemWidth < slideItem[t]._Width) {
            itemWidth = slideItem[t]._Width
          }
        }

        /**
         * 1.设置为水平方向滑动且数据条数大于1的情况下，根据宽高比来计算height的高度,
         *   为实现每次滑动一个的效果copy一遍数据
         * 2.其它情况直接计算高度
         */
        if (block5._SlideCount > 1 && block5._DirectionClass == 'tmpl-slide-horz') {
          var _height = (itemHeight * (750 / block5._SlideCount) / itemWidth);
          if (block5._SlideCount == 3) {
            _height = _height - (19.5 * 2);
          } else if (block5._SlideCount == 4) {
            _height = _height - (19 * 2);
          }
          block5._HeightStyle = 'height:' + _height + 'rpx';
          block5.Contents = slideItem.concat(block5.Contents);
        } else {
          var _height = (itemHeight * (750 - 32 * 2) / itemWidth)
          block5._HeightStyle = 'height:' + _height + 'rpx';
        }
      }
      return data;
    }

  },
  {
    key: 11,
    value: "bottomMenu",
    convert: function(data) {
      for (var i = 0; i < data.ItemList.length; i++) {
        var photo = common.formatImgUrl(data.ItemList[i].Photo, data.ItemList[i].PhotoWidth, data.ItemList[i].PhotoHeight, 1, 80, "_raw");
        data.ItemList[i].Photo = photo;
      }
      return data;
    }
  },
  {
    key: 12,
    value: "Article",
    convert: function(data) {
      var htmlDecode = function (value) {
        return !value ? value : String(value).replace(/&gt;/g, ">")
          .replace(/&lt;/g, "<").replace(/&quot;/g, '"').replace(/&amp;/g, "&");
      }
      data.Content = `<div style="margin-top:${data.MarginTop}px;padding-left:${data.MarginLeft}px;padding-right:${data.MarginRight}px; background-color:${data.BgColor} !important;">${htmlDecode(data.Content)}</div>`
      return data;
    }
  },
];
var selectMallId = 0
const master = require("../../../utils/app/master.js");
Page(master.build({
  autologinCallback: function() {
    console.log("身份获取结束");
  },

  data: {
    pageJson: [],
    mainClass: "wrap wrap_v2",
    mainStyle: '',
    menuBottom: '',
    fAdBottom: '',
    bottomMenuHeight: '',
    isOpenCheckIn: false, //会员消息相关
    syncErrCode: 0, //开卡失败状态
    isNotFillFieldForReCreateMallCard: false, //重新开卡时，是否不需要填写会员开卡字段
    codeJson: {
      barCodeUrl: "", //会员卡条形码
      qrCodeUrl: "", //会员卡二维码
      cardNo: "", //卡号
      cardTitle: "", //卡标题
      codeHide: true, //是否隐藏,
      qrCodeStyle: `margin-top:${(getApp().globalData.statusBarHeight + 44) / 2}px`
    },
    cardNo: "",
    //测试绑定手机号码
    isShowPhone:false,
    isShowModal: false, //是否展示定位提示弹框
  },
  _click(){
    console.log('点击');
    this.setData({
      isShowPhone:true,
    })
  },
  closePhone(){
    this.setData({
      isShowPhone:false,
    })
  },
  onReady: function() {

  },
  onShow: function() {
    console.log("view/index/index");
  },
  onHide: function() {},
  onLoad: function() {
    var _that = this
    this.directMallGet()
    let mallid = common.getCookie('selectMallId')
    if (!common.isNullOrEmpty(mallid)) {
      getApp().setMallId(mallid)
      common.switchMall()
    }
    this.reloadHomePageData();
    this.getMallExtentionConfig()
  },
  directMallGet: function() {
    //directMallID
    let id = common.getCookie('directMallID')
    if (!common.isNullOrEmpty(id)) {
      selectMallId = id
      common.removeCookie('directMallID')
    }
  },
  //重载页面的内容
  reloadHomePageData: function(reloadCallback) {
    wx.showLoading({
      title: '首页内容加载',
    });
    var _that = this;

    var pageJson = homeUtil.getHomePageData(templateMaping, function(res, d) {
      var globalSetting = d;
      var mainStyle = `background-color: ${globalSetting.BgColor};`;

      if (!common.isNullOrEmpty(globalSetting.BgPhoto)) {
        globalSetting.BgPhoto = common.formatImgUrl(globalSetting.BgPhoto);
        mainStyle += `background-image: url('${globalSetting.BgPhoto}');`
      }

      // for (var item in templateMaping) {
      //   if (templateMaping[item].key == 101) {
      //     _that.getUserAndMallCard();
      //     _that.getNoticeFavoriteAndCheckinCount();
      //   }
      // }

      //先初始化值再设置值
      _that.setData({
        pageJson: [],
        mainStyle: '',
        mainClass: '',
        menuBottom: '',
        bottomMenuHeight: '',
        fAdBottom: ''
      })
      for (var i in res) {
        if (res[i] && res[i].PageAsse == 5) {
          res[i].mallList = _that.data.mallList
        }
      }
      _that.setData({
        pageJson: res,
        mainStyle: mainStyle,
        mainClass: 'wrap wrap_v2'
      });

      _that.setMenuBottom();

      wx.hideLoading();
      reloadCallback && reloadCallback();
    }, function() {
      wx.hideLoading();
      wx.showToast({
        icon: "none",
        image: "https://i1.mallcoo.cn/sp_mall/6dgdyf6c-fc18-4ec2-a2af-4dfdfc463cac.png",
        title: '加载超时',
      })
    });
  },
  menuTap: function() {
    var json = this.data.pageJson;
    var mainClass = "";
    for (var item in json) {
      if (json[item] && json[item].PageAsse == 5) {
        if (json[item].leftMenuState == "left_menu") {
          json[item].leftMenuState = "left_menu .on";
          if (json[item].SideBar != 3) {
            mainClass = 'wrap wrap_v2 on'
          }
          json[item].maskState = "mask on";
        } else {
          json[item].leftMenuState = "left_menu";
          mainClass = "wrap wrap_v2";
          json[item].maskState = "mask";
        }
      }
    }
    this.setData({
      pageJson: json,
      mainClass: mainClass
    });
  },
  openSiderBar: function() {
    var json = this.data.pageJson;
    for (var item in json) {
      if (json[item] && json[item].PageAsse == 5) {
        json[item].SideBarOpen = true;
      }
    }
    this.setData({
      pageJson: json,
    });
  },
  closeSiderBar: function() {
    var json = this.data.pageJson;
    for (var item in json) {
      if (json[item] && json[item].PageAsse == 5) {
        json[item].SideBarOpen = false;
      }
    }
    this.setData({
      pageJson: json,
    });
  },
  mcwxSwiperChage: function(e) {
    var json = this.data.pageJson;
    for (var item in json) {
      if (json[item] && json[item].PageAsse == 1) {
        json[item].curMcwxSwiperIdx = e.detail.current;
      }
    }
    this.setData({
      pageJson: json,
    });
  },
  onPullDownRefresh: function() {
    var that = this;
    //需要对下拉高度进行判断
    this.reloadHomePageData(function() {
      wx.stopPullDownRefresh({
        complete: function(res) {
          // 下拉刷新Ad
          that.selectComponent('#mcPopAd').check();
          that.selectComponent('#mcFloatAd').check();
        }
      })
    });
  },

  //如果有浮动广告且广告在底部，设置页面距离底部高度
  addfAdBottom: function(e) {
    this.setData({
      fAdBottom: `padding-bottom:${e.detail.h}rpx;`
    })
  },

  // 底部有menu时，设置页面距底部的距离
  setMenuBottom: function() {
    wx.createSelectorQuery().select('.fixed_b_menu').boundingClientRect((rect) => {
      if (rect != null) {
        this.setData({
          menuBottom: `padding-bottom:${rect.height}px;`,
          bottomMenuHeight: rect.height
        })
      }
    }).exec();
  },

  // //用户和会员卡信息
  // getUserAndMallCard: function () {
  //   let self = this;
  //   var postData = {
  //     MallId: getApp().globalData.mallId,
  //   }
  //   common.invokeAPI(self.domain + 'api/user/user/GetUserAndMallCard', postData, {
  //     successCallback: function (res) {
  //       if (res.d !== null) {
  //         let info = res.d;
  //         let sex = "";
  //         if (info.Gender == 1) {
  //           sex = "男士";
  //         } else if (info.Gender == 2) {
  //           sex = "女士";
  //         }
  //         let userinfoUrl = self.domain + "a/user/" + self.mallId + "/Info"; //跳转链接
  //         let noticelistUrl = self.domain + "a/user/" + self.mallId + "/Notice/List"; //跳转链接
  //         let favourlistUrl = self.domain + "a/home/" + self.mallId + "/Shop/FavouriteList?"; //跳转链接
  //         let syncErrCode = info.SyncErrCode;
  //         let isNotFillFieldForReCreateMallCard = info.IsNotFillFieldForReCreateMallCard;
  //         let avatar = info.Avatar;
  //         info.Sex = sex;
  //         if (!common.isNullOrEmpty(avatar) && self.data.isLogin) {
  //           info.Avatar = "background-image:url(" + common.formatImgUrl(avatar, 130, 130, 1, 100, '_raw'); + ")";
  //         } else {
  //           info.Avatar = "background-image:url(" + getApp().globalData.defaultImgUrl + ")";
  //         }
  //         info.userinfoUrl = userinfoUrl;
  //         info.noticelistUrl = noticelistUrl;
  //         info.favourlistUrl = favourlistUrl;
  //         self.setData({
  //           syncErrCode: syncErrCode,
  //           isNotFillFieldForReCreateMallCard: isNotFillFieldForReCreateMallCard
  //         });
  //         if (info.SyncState == 2) {
  //           //会员卡图片
  //           let imgUserCard = info.CardPhoto;
  //           if (!common.isNullOrEmpty(imgUserCard)) {
  //             imgUserCard = common.formatImgUrl(imgUserCard, 710, 420, 0, 100, '_raw');
  //           } else {
  //             imgUserCard = common.formatImgUrl("sp_mall/58/z7/h2/b5-9d74-40b9-9858-72ea5207ce03.jpg", 710, 420, 0, 100, '_raw')
  //           }
  //           info.CardPhoto = imgUserCard;
  //           //会员卡号
  //           let cardNo = info.CardNo;
  //           let cardnoArr = cardNo.split("");
  //           let cardnoformat = "";
  //           for (let i = 0; i < cardnoArr.length; i++) {
  //             if ((i + 1) % 4 != 0) {
  //               if (cardnoArr.length > i) {
  //                 cardnoformat += cardnoArr[i];
  //               }
  //             } else {
  //               if (cardnoArr.length > i) {
  //                 cardnoformat += (cardnoArr[i] + " ");
  //               }
  //             }
  //           }
  //           info.CardNo = cardnoformat;
  //           let codeJson = self.data.codeJson;
  //           codeJson.cardNo = cardnoformat;
  //           codeJson.cardTitle = info.CardTitle;
  //           self.setData({
  //             codeJson: codeJson,
  //             cardNo: cardNo
  //           })
  //         }
  //         let pageJson = self.data.pageJson;
  //         if (pageJson != null) {
  //           for (var item in pageJson) {
  //             if (pageJson[item].PageAsse == 101 || pageJson[item].PageAsse == 102) {
  //               if (pageJson[item].PageAsse == 101) {
  //                 let userInfoStyle = pageJson[item].UserInfoStyle;
  //                 if (userInfoStyle == 2 && !common.isNullOrEmpty(avatar) && self.data.isLogin) {
  //                   info.Avatar = "background-image:url(" + common.formatImgUrl(avatar, 164, 164, 1, 100, '_raw'); + ")";
  //                 }
  //                 let mUserBG = "";
  //                 if (!common.isNullOrEmpty(pageJson[item]._UserInfoBgPhotoUrl)) {
  //                   mUserBG = common.formatImgUrl(pageJson[item]._UserInfoBgPhotoUrl, 750, 0, 3, 100, '_raw');
  //                 }
  //                 if (pageJson[item].HasCardBg && info.CardNo) {
  //                   mUserBG = info.CardPhoto;
  //                 }
  //                 if (!common.isNullOrEmpty(mUserBG)) {
  //                   pageJson[item].mCssUserBG = "mine-hd-bg1 mine-hd-mask";
  //                   if (pageJson[item].mUserStyle == 2) {
  //                     pageJson[item].mCssUserBG = "mine-hd-bg1";
  //                   }
  //                 }
  //                 pageJson[item].mUserBG = mUserBG;
  //                 if (pageJson[item].mUserStyle == 3) {
  //                   self.getMemberPlus(item);
  //                 }
  //               }
  //               pageJson[item].UserInfo = info;
  //             }

  //           }
  //           self.setData({
  //             pageJson: pageJson
  //           })
  //         }
  //       }
  //     },
  //     errorCallback: function (res) {
  //       self.showError(res);
  //       wx.showToast({
  //         icon: 'none',
  //         duration: 2000,
  //         title: res.e ? res.e : res.errMsg
  //       });
  //     }
  //   });
  // },
  // //获取未读消息数、关注品牌数、签到次数
  // getNoticeFavoriteAndCheckinCount: function () {
  //   let self = this;
  //   common.invokeAPI(self.domain + 'api/user/user/GetNoticeFavoriteAndCheckinCount', {
  //     MallId: getApp().globalData.mallId
  //   }, {
  //       successCallback: function (res) {
  //         if (res.d != null) {
  //           let isOpenCheckIn = res.d.IsOpenCheckin;
  //           self.setData({
  //             isOpenCheckIn: isOpenCheckIn
  //           })
  //           let pageJson = self.data.pageJson;
  //           if (pageJson != null) {
  //             for (var item in pageJson) {
  //               if (pageJson[item].PageAsse == 101) {
  //                 pageJson[item].NoticeInfo = res.d;
  //               }
  //             }
  //             self.setData({
  //               pageJson: pageJson
  //             })
  //           }
  //         }
  //       },
  //       errorCallback: function (res) {
  //         common.showError(res);
  //         wx.showToast({
  //           icon: 'none',
  //           duration: 2000,
  //           title: res.e ? res.e : res.errMsg
  //         });
  //       }
  //     });
  // },
  // //付费会员
  // getMemberPlus: function (index) {
  //   let self = this;
  //   var postData = {
  //     MallId: getApp().globalData.mallId,
  //   }
  //   common.invokeAPI(self.domain + 'a/vip/API/MemberPlus/Get', postData, {
  //     successCallback: function (res) {
  //       let data = res.d;
  //       if (data != null) {
  //         let currentDate = common.dateFormat(new Date(), 'yyyy-MM-dd');
  //         let icon = data.Icon;
  //         let isHaveIcon = true;
  //         let url = data.DescUrl;
  //         let rightUrl = self.domain + "a/vip/" + self.mallId;
  //         let rightConfirmUrl = self.domain + "a/vip/" + self.mallId + "/order/confirm";
  //         if (common.isNullOrEmpty(icon)) {
  //           isHaveIcon = false;
  //         }
  //         data.DescUrl = url;
  //         data.CurrentDate = currentDate;
  //         data.rightUrl = rightUrl;
  //         data.rightConfirmUrl = rightConfirmUrl;
  //         data.isHaveIcon = isHaveIcon;
  //         let pageJson = self.data.pageJson;
  //         if (pageJson != null) {
  //           if (index) {
  //             pageJson[index].MemberPlusInfo = data;
  //           } else {
  //             for (var item in pageJson) {
  //               if (pageJson[item].PageAsse == 103) {
  //                 pageJson[item].MemberPlusInfo = data;
  //               }
  //             }
  //           }
  //           self.setData({
  //             pageJson: pageJson
  //           })
  //         }

  //       }
  //     },
  //     errorCallback: function (res) {
  //       common.showError(res);
  //       wx.showToast({
  //         icon: 'none',
  //         duration: 2000,
  //         title: res.e ? res.e : res.errMsg
  //       });
  //     }
  //   });
  // },
  onShareAppMessage: function() {},
  ///获取商场配置
  getMallExtentionConfig: function() {
    let that = this
    let postData = {
      MallID: getApp().globalData.mallId,
      ConfigKey: 'LD_littleApp_CityMallList',
    }
    common.invokeAPI(this.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
      successCallback: function(res) {
        let configValue = JSON.parse(res.d.ConfigValue)
        const renderMallList = () => {
          let pageJson = that.data.pageJson
          if (pageJson != null) {
            for (var item in pageJson) {
              if (pageJson[item] && pageJson[item].PageAsse == 5) {
                pageJson[item].mallList = configValue
              }
            }
            that.setData({
              pageJson: pageJson,
            })
          }
          that.setData({
            mallList: configValue,
          })
        }
        const locate = () => {
          if (getApp().globalData.notSwitchMallByLocation) {
            renderMallList()
            return
          }
          getLocationPoint({
            type: 'wgs84',
            success(res) {
              let latitude = res.latitude
              let longitude = res.longitude
              //console.log("当前latitude = " + latitude)
              //console.log("当前longitude = " + longitude)
              for (var i in configValue) {
                let midMallDistance = common.getDistance(
                  latitude,
                  longitude,
                  configValue[i].mall[0].Location.latitude,
                  configValue[i].mall[0].Location.longitude
                )
                let nearbyMid = configValue[i].mall[0].mallId
                let nearbyMall = configValue[i].mall[0].mallName
                for (var n in configValue[i].mall) {
                  let location = configValue[i].mall[n].Location
                  let distance = common.getDistance(latitude, longitude, location.latitude, location.longitude)
                  if (distance < midMallDistance) {
                    midMallDistance = distance
                    nearbyMid = configValue[i].mall[n].mallId
                    nearbyMall = configValue[i].mall[n].mallName
                  }
                  configValue[i].mall[n].distance = distance
                }
                configValue[i].distance = midMallDistance
                configValue[i].nearbyMid = nearbyMid
                configValue[i].nearbyMall = nearbyMall
                //configValue[i].mall.sort(function (a, b) { return a.distance - b.distance });
              }
              configValue.sort(function(a, b) {
                return a.distance - b.distance
              })
              //console.log(JSON.stringify(configValue));
              let mallid = common.getCookie('selectMallId')
              console.log('当前mallid == ' + getApp().globalData.mallId)
              console.log('最近的mallid == ' + configValue[0].nearbyMid)
              console.log('selectMallId == ' + mallid)
              if (!getApp().globalData.notSwitchMallByLocation && common.isNullOrEmpty(mallid) && getApp().globalData.mallId != configValue[0].nearbyMid) {
                getApp().setMallId(configValue[0].nearbyMid)
                common.setCookie('selectMallId', configValue[0].nearbyMid)
                that.setData({
                  mallList: configValue,
                })
                that.onPullDownRefresh()

                return
              }
              console.log('当前mallid == ' + getApp().globalData.mallId)
              console.log('最近的mallid == ' + configValue[0].nearbyMid)
              console.log('selectMallId == ' + selectMallId)
              if (!getApp().globalData.notSwitchMallByLocation && getApp().globalData.mallId != configValue[0].nearbyMid && selectMallId == 0) {
                that.setData({
                  isShowModal: true,
                  mallList: configValue,
                  nearbyMid: configValue[0].nearbyMid,
                  nearbyMall: configValue[0].nearbyMall,
                })
              } else {
                renderMallList()
                //that.onPullDownRefresh();
              }
            },
            fail(res) {
              //console.log("定位fail="+JSON.stringify(res))
              selectMallId = getApp().globalData.mallId
              renderMallList()
              //that.onPullDownRefresh();
            },
            complete(res) {},
          })
        }
        requireScope({
          scene: 'location',
          checkOnly: true,
          action: locate,
          deny: reason => {
            renderMallList()
            if (reason === 'firstAsk' && typeof privacyConfig.checkPrivacyAuthorized === 'function') {
              return privacyConfig
                .checkPrivacyAuthorized()
                .then(authorized => {
                  if (authorized) locate()
                })
                .catch(error => {
                  console.log('定位隐私预检失败', error)
                })
            }
          },
        })
      },
      errorCallback: function(res) {},
    })
  },
  changeMall: function(e) {
    let mallid = e.currentTarget.dataset.id
    let location = e.currentTarget.dataset.location
    let name = e.currentTarget.dataset.name
    getApp().setMallId(mallid)
    common.switchMall()
    selectMallId = mallid
    common.setCookie('selectMallId', mallid)
    this.onPullDownRefresh()
  },
  confirmCallBack: function() {
    this.setData({
      isShowModal: false,
    })
    let mid = this.data.nearbyMid
    selectMallId = mid
    getApp().setMallId(mid)
    this.setData({
      popShow: true,
    })
    common.setCookie('selectMallId', mid)
    this.onPullDownRefresh()
  },

  cancelCallBack: function() {
    this.setData({
      isShowModal: false,
    })
    selectMallId = getApp().globalData.mallId
    let pageJson = this.data.pageJson
    if (pageJson != null) {
      let mallList = this.data.mallList
      for (var item in pageJson) {
        if (pageJson[item] && pageJson[item].PageAsse == 5) {
          pageJson[item].mallList = mallList
        }
      }
      this.setData({
        pageJson: pageJson,
      })
    }
    //this.onPullDownRefresh();
  },
}))
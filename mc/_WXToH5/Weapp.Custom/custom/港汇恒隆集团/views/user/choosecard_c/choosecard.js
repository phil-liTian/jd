// views/user/obc/choosecard/choosecard.js
const master = require("../../../utils/app/master.js");
const api = require('../../../utils/config/api.js');
const common = require('../../../utils/common.js');
const siteCommon = require('../../../utils/config/site.js')
// const user_global=require('../asset/js/global.js');
const user_global = require('../../../utils/userInfo/global.js');
const app = getApp();

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: (app.globalData.statusBarHeight + 44),
    cardNo:'',
    refID:'',
    bindCardField:{},
    thirdCardList:{},
    isShowPWD:false,
    cardSelectedIndex:0,
    mobile: '',
    settings:'',
    btnName:'提交',
    disabled:false,
    type:'',
    pageTitle:'开卡',
    selCardNo:'',
    redirectUrl:'',
    t_countdown: null,
		businessSourceID: 0,//业务来源ID
		businessSourceData: null,//业务来源自定义数据
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    console.log("------> choosecard/choosecard")
    var self = this;
    let redirectUrl = decodeURIComponent(options.redirectUrl);
    if (common.isNullOrEmpty(redirectUrl) || redirectUrl == "undefined"){
      redirectUrl = decodeURIComponent(options.callbackUrl);
    }
		var opsdata = common.addParametsForLoginAndOpencard(getCurrentPages(), redirectUrl,options);
    console.log("redirectUrl = " + redirectUrl)
    self.setData({
      mobile:common.getCookie(siteCommon.Cookie_Mobile),
      type: options._type || 'memberCard',
      redirectUrl: redirectUrl,
			businessSourceID: opsdata.ops_id || 0,
			businessSourceData: opsdata.ops_data || ''
    });
    if (options._type == 'changecard' || options._type == 'choosecarded'){
      self.setData({
        btnName: '提交',
        pageTitle:'换卡',
        selCardNo:options.cardNo
      })
    }else{
      self.getStep();
    }
    self.checkUserByMobile();
    //self.getCardList();
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {
  },

  //获取配置，是否有密码页
  getStep: function () {
    var self = this;
    common.invokeAPI(api.UserGetMallCardSetting, {
      MallID: app.globalData.mallId
    }, {
        successCallback: function (res) {
          let hasPwd = res.d.HaveAppPassword;
          var openCardList;
          if (!!self.data.haveBindCardFieldsList) {
            openCardList = res.d.BindCardFieldsList;
          } else {
            openCardList = res.d.RequiredFieldsList;
          } 
          self.setData({
            bindCardFieldsList: openCardList,
            isShowPWD: hasPwd,
            btnName: hasPwd ? '下一步' : '提交'
          })
        }
      })
  },

  //根据手机号查该用户是否存在
  checkUserByMobile: function () {
    var self = this;
    var mobile = !!common.getCookie(siteCommon.Cookie_Mobile) ? common.getCookie(siteCommon.Cookie_Mobile) : '';
    self.setData({
      mobile: mobile
    });
    var paramD = {
      MallID: app.globalData.mallId,
      Mobile: mobile
    }
    common.invokeAPI(api.LiteAppCheckUserByMobileForOBC, paramD, {
      successCallback: function (res) {
        console.log(res)
        self.setData({
          haveBindCardFieldsList: res.d.HaveBindCardFieldsList
        });

        if(self.data.type=='choosecarded'){
          self.getCardList();
          //self.bindChooseCard();
          return;
        }

        if (self.data.haveBindCardFieldsList){
          debugger
          var obcUrl = getApp().globalData.domain + "a/user/" + getApp().globalData.mallId + "/obc?_type=choosecard&_afterThirdCard=1&redirectUrl=" + encodeURIComponent(self.data.redirectUrl);
          common.goRoutePage(obcUrl, "redirectTo");
          return;
        }
        self.getCardList();
        //self.bindCardFieldsList();
      },
      errorCallback: function (res) {
        common.showToast(res.e);
      }
    })
  },

  //获取第三方会员卡列表 
  getCardList:function(){
    let self = this;
    let paramD={
      MallID: app.globalData.mallId, 
      Mobile: self.data.mobile,
      BindSearchType: 1,
      UserInfo: common.getCookie(siteCommon.Cookie_User_OBC_BindCard_Settings)
    };
    common.invokeAPI(api.UserGetThirdCardList, paramD, {
      successCallback: function (res) {
        console.log(res)
        var cardList = res.d.ThirdCardList;
        if(res.d.OVList && cardList){
          var bindCardField=JSON.parse(res.d.OVList);
          var thirdList = [];
          for(var card of cardList){
            card.CardPhoto = common.formatImgUrl(card.CardPhoto, 750, 0, 3);
            thirdList.push(card);
          }
          self.setData({
            bindCardField: bindCardField,
            cardNo : bindCardField[0].CardNo,
            refID : bindCardField[0].RefID,
            thirdCardList: thirdList
          })
          common.setCookie(siteCommon.Cookie_User_OBC_RefID, bindCardField[0].RefID)
        }
        else{
          if (self.data.type.toLowerCase() == 'bindcard'){
            debugger
            var obcUrl = getApp().globalData.domain + "a/user/" + getApp().globalData.mallId + "/obc?_afterThirdCard=1&redirectUrl=" + encodeURIComponent(self.data.redirectUrl);
            common.goRoutePage(obcUrl, "redirectTo");
            return;
          }
          common.showToast('没有找到会员卡，请联系商场客服人员处理~')
          self.setData({
            disabled: 'disabled'
          });
          setTimeout(function(){
            wx.navigateBack({
              delta: 1
            })
          },2000)
        }
      },
      errorCallback: function (res) {
         
      }
    })
  },

  //选择卡
  bindChooseCard:function(e){
    let self = this;
    self.setData({
      cardSelectedIndex: e.currentTarget.dataset.index,
      selCardNo:e.currentTarget.dataset.cardno
    })
    common.setCookie(siteCommon.Cookie_User_OBC_RefID, e.currentTarget.dataset.refid);

  },

  //提交
  submit:function(){
    let self = this;
    self.setData({
      disabled:'disabled'
    });
    var settings = '{}';
    if (self.data.cardNo != "") {
      var cardIndex = self.data.cardSelectedIndex;
      var cardList = self.data.bindCardField[cardIndex];
      settings = JSON.stringify(cardList);
      self.setData({
        settings: settings,
        refID: cardList.RefID
      })
      common.setCookie(siteCommon.Cookie_User_OBC_Settings, settings)
      //settings = JSON.stringify(self.data.bindCardField[self.data.cardSelectedIndex]);
    }
    console.log("!!self.data.isShowPWD = " + !!self.data.isShowPWD)
    console.log("self.data.isShowPWD = " + self.data.isShowPWD)
    if(!!self.data.isShowPWD){
      self.setData({
        disabled: false
      })
      debugger
      var urlnew = '/views/user/obc/password/password?redirectUrl=' + encodeURIComponent(self.data.redirectUrl);
      if(self.data.businessSourceID !=0){
        urlnew += "&_ops_id=" + self.data.businessSourceID;
      }
      if(!common.isNullOrEmpty(self.data.businessSourceData)){
        urlnew += "&_ops_data=" + self.data.businessSourceData;
      }      
      wx.navigateTo({
				url: urlnew,
      })
      return false;
    }else{
      var type = self.data.type.toLocaleLowerCase();
      if (type == 'changecard' || type == 'choosecarded'){
        self.chooseCard();
      } else if (type == 'membercard' || type=='bindcard'){
        self.openCard();
      }
    }
  },

  //选卡
  chooseCard: function () {
    let self = this;
    
    var url = api.UserChangeCard;//user/ChangeCard
    //var jsonUserInfo = self.data.settings;
    var strUserInfo = self.data.settings;//JSON.stringify(jsonUserInfo);
    var postData = { 
      MallID: app.globalData.mallId,
      SNSType: 8,
      mcSetting: strUserInfo,
      RefID: self.data.refID,
      DataSource: 11,
      InvitedUID: common.getCookie(siteCommon.Cookie_InviterID)
    };
    common.invokeAPI(url, postData, {
      successCallback: function (res) {
        //app.gotoPage($SiteDomain + $mid + '/center');
        common.setCookie(siteCommon.Cookie_TokenName, res.d.Token + ',' + res.d.ProjectType);
        common.setCookie(siteCommon.Cookie_UidName, res.d.UID);
        user_global.setStepList(siteCommon.Cookie_User_OBC_Steps, 'chooseCard');
        self.setData({
          disabled: false
        })
        // wx.redirectTo({
        //   url: '/views/user/center/center',
        // })
        var redirectUrl = self.data.redirectUrl || app.globalData.domain + 'a/user/' + app.globalData.mallId + '/center';
        common.goRoutePage(redirectUrl, 'reLaunch')
      }, errorCallback: function (res) {
        self.setData({
          disabled: false
        })
        common.showToast(res.e);
      },
    });
  },

  //开卡or绑卡
  openCard:function(){
    let self = this;

    var paramD = {
      MallID: app.globalData.mallId,
      Mobile: self.data.mobile,
      mcSetting: self.data.settings,
      SNSType: 8,
      RefID: self.data.refID,
      DataSource: 11,
      InvitedUID: common.getCookie(siteCommon.Cookie_InviterID),
      UnionID: common.getCookie(siteCommon.Cookie_MiniProgramUnionIDName),
			BusinessSourceID: self.data.businessSourceID,
			BusinessSourceData: self.data.businessSourceData,
      OauthID: common.getWxOpenId(),
      MiniOpenID: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)
    };

    common.invokeAPI(api.UserOpenOrBindCard, paramD, {
      successCallback: function (res) {
        common.setCookie(siteCommon.Cookie_TokenName, res.d.Token + ',' + res.d.ProjectType)
        common.setCookie(siteCommon.Cookie_UidName, res.d.UID);
        user_global.setStepList(siteCommon.Cookie_User_OBC_Steps, 'chooseCard');
        self.setData({
          disabled: false
        })
        common.goRoutePage(self.data.redirectUrl)
      }, errorCallback: function (res) {
        self.setData({
          disabled: false
        })
        if (res.m == 307) {
          common.showToast('已是本商场会员');
          wx.navigateBack({
            delta: user_global.getStepCount()
          });
          return false;
        }
        common.showToast(res.e);
      }
    })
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
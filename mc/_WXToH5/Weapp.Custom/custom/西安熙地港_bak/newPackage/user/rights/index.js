// views/user/rights/index.js

const app = getApp();
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
import { getCheckBlackCard } from '../../../extra/apis/card/index'
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    current: 0,
    linkUrl:'',
    memberRights:[],//会员权益列表
    userData:{},//用户数据
    userCurrentMemberData:{},//用户当前等级数据
    upUrl:'',//升级攻略
    meberCardList:[],//会员卡
    allMemberRightList:[],
    currentMeber:'',
    isGloryBlackCard: false,
  },


  getMallMemberArticles: function () {
    var _this = this;
    var postData = {
      MallID: getApp().globalData.mallId,
      ConfigKey: "XTD_MemberArticles"
    }
    common.invokeAPI(_this.domain + "api/custom/MallExtentionConfig/GetMallExtentionConfig", postData, {
      successCallback: function (res) {
        if (res.d != null) {
          var url = res.d.ConfigValue;
          if (!common.isNullOrEmpty(url)) {
            _this.setData({
              linkUrl:url
            })
          }
        }

      }
    });
  },
  
  getMallExtentionConfig: function () {
    var _this = this;
    var postData = {
      MallID: getApp().globalData.mallId,
      ConfigKey: "XTD_CustomRights"
    }
    common.invokeAPI(_this.domain + "api/custom/MallExtentionConfig/GetMallExtentionConfig", postData, {
      successCallback: function (res) {
        if (res.d != null) {
          var ConfigValue = res.d.ConfigValue
          var typeList = JSON.parse(ConfigValue);
          _this.getArticleList(typeList);
        }

      }
    });
  },
  getArticleList: function (index) {
    var _this = this;
    if (index.length != 2) {
      return;
    }
    var pid = index[0];
    var scids = index[1];

    var postData = {
      MallID: getApp().globalData.mallId,
      CategoryID: pid,
    }
    common.invokeAPI(_this.domain + "api/custom/CustomMemberRights/GetCustomMemberRights", postData, {
      successCallback: function (res) {
        var count = res.d.length;
        if (count > 0) {
          var list = res.d;
          var newList = [];
          for (var i in scids) {
            var scid = scids[i];
            var new2List = [];
            for (var j in list) {
              var sidData = list[j];
              if (sidData.SubCategoryIDs.length >= 1) {
                if (sidData.SubCategoryIDs.indexOf(scid) > -1) {
                  new2List.push(sidData);
                }
              } else {
                if (parseInt(scid) == parseInt(sidData.SubCategoryID)) {//如果是当前等级
                  new2List.push(sidData);
                }
              }
              var imgstr = sidData.LTitleImage;
              if (common.isNullOrEmpty(imgstr)) { imgstr = sidData.TitleImage; }
              var imgurl = common.formatImgUrl(imgstr, 80, 80, 1, 100, 'png');
              sidData.imgurl = imgurl;
              var detailUrl = sidData.OuterLinkUrl;
              if (!sidData.IsOuterLink){
                var title = sidData.Title;
                detailUrl = _this.domain + 'a/custom/' + getApp().globalData.mallId + "/XTD/RightsDetail?t=" + encodeURIComponent(title) + "&id=" + sidData.ID + "&scid=" + sidData.SubCategoryID + "&pid=" + pid;
              }
              
              sidData.detailUrl = detailUrl;
              list[j] = sidData;
            }
            newList.push(new2List);
          }
          _this.setData({
            allMemberRightList:newList
          })
          _this.getMallCardList(newList);

        }
      }
    });
  },
  inarrarSearch:function(search,array){
    for (var i in array) {
      if (array[i] == search) {
        return true;
      }
    }
    return false;
  },

  getMallCardList: function (rightList) {
    var _this = this;
    var n = {
      MallID: getApp().globalData.mallId,
    };
    common.invokeAPI(_this.domain + "api/user/User/GetMemberRaidersCard", n, {
      successCallback: function (n) {
        var index = 0;
        if (n != null && n.d != null) {
          var cid = n.d.MenberCardConfigID;
          if(cid == 0){
            var url = _this.domain + 'a/user/' + getApp().globalData.mallId + "/obc?redirectUrl=" + encodeURIComponent(_this.pageUrl);
            common.goRoutePage(url, "redirectTo"); 
            return;
          }
          for (var i in n.d.MemberCardConfigList) {
            
            var title = n.d.MemberCardConfigList[i].Title;
            var cardid = n.d.MemberCardConfigList[i].ID;
            if (cid == cardid) {
              index = i;
              _this.setData({
                current:i,
                currentMeber:i,
                memberRights:rightList[i],
              })
            }
            if (n.d.MemberCardConfigList[i].CardLevel == 2) {//金卡权益背景图 写死
              n.d.MemberCardConfigList[i].backGroundImg = "https://res.mallcoo.net/custom_mini/10763/images/level2.jpg";
            } else if (n.d.MemberCardConfigList[i].CardLevel == 1) {//银卡权益背景图 写死
              n.d.MemberCardConfigList[i].backGroundImg = "https://res.mallcoo.net/custom_mini/10763/images/level1.jpg";
            } else if (n.d.MemberCardConfigList[i].CardLevel == 3) {//白金卡权益背景图 写死
              n.d.MemberCardConfigList[i].backGroundImg = "https://res.mallcoo.net/custom_mini/10763/images/level3.jpg";
            }else if (n.d.MemberCardConfigList[i].CardLevel == 4) {//黑金卡权益背景图 写死
              n.d.MemberCardConfigList[i].backGroundImg = "https://i1.mallcoo.cn/sp_mall/705278b2-a9aa-47a3-99f3-e39abacd1828.png";
            }else{//默认
              n.d.MemberCardConfigList[i].backGroundImg = "https://res.mallcoo.net/custom_mini/10763/images/level2.jpg";
            }
          }
          _this.setData({
            meberCardList: n.d.MemberCardConfigList
          })
         // _this.swiperChange({ detail: { current: _this.data.current } });

        }
        
      },
      errorCallback: function (res) {
        var index = 0;
      }
    })
  },
 
  //获取用户头像
  getUserAvtar:function(){
    var _this = this;
    var n = {
      MallID: getApp().globalData.mallId,
    };
    common.invokeAPI(_this.domain + "api/user/user/GetUserAndMallcardSetting", n, {
      successCallback: function (res) {
        if (res.m == 1) {
          var strAvatar = res.d.Avatar;
          var strAvatar150 = common.getAvatar(strAvatar,56,56);
          _this.setData({
            userData:{avatarimg:strAvatar150},
          })
        }
      }
    })
  },
  getGradeUpConditionList: function () {
    var _this = this;
    var n = {
      MallID: getApp().globalData.mallId,
    };
    common.invokeAPI(_this.domain  + "api/custom/IFS/GetMallCardUpCondition", n, {
      successCallback: function (n) {

        if (n != null && n.d != null) {
          if (n.d.MemberCardName != null) {
            n.d.CurrentConditionValue = parseInt(n.d.CurrentConditionValue);
            n.d.ConditionSumValue = parseInt(n.d.ConditionSumValue);
          } else {
            n.d.CurrentConditionValue = parseInt(n.d.CurrentConditionValue);
            n.d.ConditionSumValue = parseInt(n.d.ConditionSumValue);
          }
          _this.setData({
            userCurrentMemberData:n.d
          })

        }
      }
    })
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {

    this.setData({
      wrapStyle: 'padding-top:' + (app.globalData.statusBarHeight + 44) + 'px',
    })
    this.getMallMemberArticles();//获取新天地会员章程内容
    this.getMallExtentionConfig();
    this.getGradeUpConditionList();
    this.getUserAvtar();//获取用户头像
    this.getCheckBlackCard()
  },

  swiperChange(e){
    this.setData({
      current:  e.detail.current,
      memberRights: this.data.allMemberRightList[e.detail.current] || []
    })
  },

  async getCheckBlackCard() {
    const res = await getCheckBlackCard()
    // res.d = {
    //   IsBlackCard: true,
    //   IsGloryBlackCard: false,
    //   UpgradeTime: '2022-04-08 13:59:23',
    // }
    this.setData({
      isGloryBlackCard: res?.d?.IsGloryBlackCard || false,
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
    
    
    this.setData({
      upUrl: this.domain + 'a/user/' + getApp().globalData.mallId + '/Right/Raiders'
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

  /**
   * 用户点击右上角分享
   */
  onShareAppMessage: function () {

  }
}))


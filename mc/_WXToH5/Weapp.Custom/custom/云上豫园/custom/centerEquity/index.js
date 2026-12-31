const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')
const app = getApp()

Page(
  master.build({

    /**
     * 页面的初始数据
     */
    data: {
      indicatorDots: false,
      autoplay: false,
      swiperIndex: '',
      articleList: null,
      memberCardList: null,
      medalList: null,
      nextCardName: '',
      conditionValue: 0,
      userAvatar: null,
      currentMemberCardID: 0,
      currentMemberCardLevel: 1,
      cardDes: '',
      medalUrl: getApp().globalData.domain + 'a/medal/' + getApp().globalData.mallId + '/MedalList',
      medalDetailUrl: getApp().globalData.domain + 'a/medal/' + getApp().globalData.mallId + '/MedalDetail?id=',

    },
    //swiper
    swiperChange(e) {
      this.setData({
        swiperIndex: e.detail.current,
      })
      this.getArticleDetail()
    },

    getMallExtentionConfig: function (isAgain) {
      var _this = this
      var postData = {
        MallID: getApp().globalData.mallId,
        ConfigKey: 'YuYuan_MemberRights_ArticleID',
      }
      common.invokeAPI(_this.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
        successCallback: function (res) {
          if (res != null && res.d != null) {
            var ConfigValue = res.d.ConfigValue
            var configInfo = JSON.parse(ConfigValue)
            if(configInfo != null && configInfo.CardList != null){
              var cardList = configInfo.CardList;
              var medals = configInfo.MedalList;
              medals.forEach(element => {
                element.Icon = element.DefaultIcon
                element.Name = "解锁勋章"
              });
              _this.setData({
                articleList: cardList,
                medalList: medals
              })
              if (cardList.length > 0) {
                for (var i = 0; i < cardList.length; i++) {
                  var data = cardList[i];
                  data.CardPhoto = common.formatImgUrl(data.CardPhoto, 640, 380, 1, 80, '_raw');
                }
              }
              _this.setData({
                memberCardList: cardList,
              })
              // if (isAgain) {
              //   _this.getArticleDetail()
              // }
              _this.getUserInfo();
              _this.getMedalList();

            }
          }
        },
      })
    },
    //获取文章
    getArticleDetail: function () {
      var self = this
      if (self.data.articleList && self.data.articleList.length > self.data.swiperIndex) {
        self.setData({
          cardDes: "<p></p>",
        })
        let articleInfo = self.data.articleList[self.data.swiperIndex]
        let articleID = articleInfo.ArticleID
        var postData = {
          MallID: getApp().globalData.mallId,
          ID: articleID
        }
        common.invokeAPI(getApp().globalData.domain + "api/content/Article/GetDetail", postData, {
          successCallback: function (res) {
            if (res.d) {
              var article = res.d;
              self.setData({
                cardDes: article.c,
              })
            }
          },
          errorCallback: function (err) {
          }
        })

      } else {
        if (self.data.articleList == null) {
          self.getMallExtentionConfig(true)
        } else {
          common.showToast('会员权益内容配置为空')
        }
      }
    },
    getUserInfo: function(){
      var self = this;
      var postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(getApp().globalData.domain + "api/custom/Common/GetUserAndMallCard", postData, {
        isShowLoading: true,
        successCallback: function (res) {
          if (res != null && res.d != null) {
            var result = res.d
            var userAvatar = common.getAvatar(result.Avatar, 130, 130)
            var index = 0
            if (self.data.memberCardList != null && self.data.memberCardList.length > 0) {
              for (var i = 0; i < self.data.memberCardList.length; i++) {
                var data = self.data.memberCardList[i];
                if (result.CardLevel != null && data.CardLevel == result.CardLevel) {
                  index = i
                }
              }
            }
            self.setData({
              swiperIndex: index,
              userAvatar: userAvatar,
              currentMemberCardLevel: result.CardLevel,
            })

            self.getArticleDetail()
          }
        }
      })

    },

    //升级攻略
    upgradeLink: function () {
      var upgradeUrl = getApp().globalData.domain + "a/user/" + getApp().globalData.mallId + "/Right/Raiders"
      common.goRoutePage(upgradeUrl)
    },

  //获取勋章列表
  getMedalList: function(){
    var that = this
    var login = common.isLogin()
    if (!login) {
      return
    }
    var postData = {
      mallId: getApp().globalData.mallId,
    }
    common.invokeAPI(app.globalData.domain + 'api/medal/medal/getWinListByUserID', postData, {
      successCallback: function (res) {
        if (res != null && res.d != null) {
          let medals = that.data.medalList
          medals.forEach(element => {
            res.d.forEach(elementM => {
              if(element.MedalID == elementM.medalID){
                  element.Icon = element.HighlightIcon
                  element.Name = element.MedalName
              }
            })
          })
          that.setData({
            medalList: medals
          })
        }
      },
    })
  },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.getMallExtentionConfig(false)
      // this.getUserInfo();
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
  })

)
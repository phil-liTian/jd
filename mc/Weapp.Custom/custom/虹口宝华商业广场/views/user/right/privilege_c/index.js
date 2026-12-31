const common = require('../../../../utils/common.js')
const master = require('../../../../utils/app/master.js')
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
      userAvatar: null,
      currentMemberCardID: 0,
    },
    //swiper
    swiperChange(e) {
      this.setData({
        swiperIndex: e.detail.current,
      })
      this.getArticleDetail()
    },

    getMallExtentionConfig: function(isAgain) {
      var _this = this
      var postData = {
        MallID: getApp().globalData.mallId,
        ConfigKey: 'JCWHGC_MemberRights_ArticleID',
      }
      common.invokeAPI(_this.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
        successCallback: function(res) {
          var ConfigValue = res.d.ConfigValue
          var typeList = JSON.parse(ConfigValue)
          _this.setData({
            articleList: typeList,
          })
          if (isAgain) {
            _this.getArticleDetail()
          }
        },
      })
    },
    //获取数据
    getdata: function() {
      var self = this
      var postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(getApp().globalData.domain + 'api/user/user/GetUserAndMallCard', postData, {
        isShowLoading: true,
        successCallback: function(res) {
          if (res != null && res.d != null) {
            var result = res.d
            var userAvatar = common.getAvatar(result.Avatar, 130, 130)

            var index = 0
            if (self.data.memberCardList != null && self.data.memberCardList.length > 0) {
              for (var i = 0; i < self.data.memberCardList.length; i++) {
                var data = self.data.memberCardList[i]
                if (result.CardTitle != null && data.Title == result.CardTitle) {
                  index = i
                  self.data.currentMemberCardID = data.ID
                }
              }
            }

            self.setData({
              swiperIndex: index,
              userAvatar: userAvatar,
              currentMemberCardID: self.data.currentMemberCardID,
            })

            self.getArticleDetail()
          }
        },
      })
    },
    //获取数据
    getMallCardList: function() {
      var self = this
      var postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/Common/GetMemberCardConfig', postData, {
        successCallback: function(res) {
          if (res != null && res.d != null) {
            var result = res.d
            if (result.length > 0) {
              for (var i = 0; i < result.length; i++) {
                var data = result[i]
                data.CardPhoto = common.formatImgUrl(data.Photo, 640, 380, 1, 80, '_raw')
              }
            }
            self.setData({
              memberCardList: result,
            })
            self.getdata()
          }
        },
      })
    },
    //获取文章
    getArticleDetail: function() {
      var self = this
      if (self.data.articleList && self.data.articleList.length > self.data.swiperIndex) {
        let articleInfo = self.data.articleList[self.data.swiperIndex]
        let articleID = articleInfo.ArticleID
        var postData = {
          MallID: getApp().globalData.mallId,
          ID: articleID,
        }
        common.invokeAPI(getApp().globalData.domain + 'api/content/Article/GetDetail', postData, {
          successCallback: function(res) {
            if (res.d) {
              var article = res.d
              self.setData({
                cardDes: article.c,
              })
            }
          },
          errorCallback: function(err) {},
        })
      } else {
        if (self.data.articleList == null) {
          self.getMallExtentionConfig(true)
        } else {
          common.showToast('会员权益内容配置为空')
        }
      }
    },

    //专属权益
    gotoLink: function() {
      var raidersUrl = getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + '/bfc/Equilty'
      common.goRoutePage(raidersUrl)
    },

    //升级攻略
    upgradeLink: function() {
      var upgradeUrl = getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + '/bfc/Raiders'
      common.goRoutePage(upgradeUrl)
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.getMallExtentionConfig(false)
      this.getMallCardList()
      // this.getdata()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {},
  }),
)

const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      windowHeight: getApp().globalData.windowHeight,
      raidersCard: {},
      condition: {},
      ruleList: {},
      scrollleft: 0,
      articleID: '',
      scrollHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
      UserCardLevel: 0,
      cardTitle:'',
      saveContition:{}
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.getUserAndMallCard();

    },
    getUserAndMallCardLevel() {
      let self = this
      const postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(self.domain + 'api/custom/common/GetUserAndMallCard', postData, {
        successCallback: (res) => {
          if (res.d !== null) {
            let info = res.d
            self.setData({
              cardTitle: info.CardTitle,
              UserCardLevel: info.CardLevel,
            })
            //黑卡时
            // if (info.CardLevel == pageJson[item].ComponentsCardConfig.BlackCardLevel) {
            //   self.GetUserTagByUserID()
            // }
            self.getDegradeData()
          }
        },
        errorCallback: function (res) { },
      })
    },
    getDegradeData() {
      const self = this
      var postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/Common/QueryMcMemberDemotionCondition', postData, {
        successCallback: function (res) {
          let result = res.d
          console.log('保级进度', res)
          if (res.d != null) {
            const MallCardPreDeDetailList = result.MallCardPreDeDetailList
            const max = Math.max.apply(
              Math,
              MallCardPreDeDetailList.map(function (o) {
                return o.ConditionValue
              }),
            )
            const index = MallCardPreDeDetailList.findIndex(ele => ele.ConditionValue == max)
            const TitleBefore = res.d.TitleBefore
            const TitleAfter = res.d.TitleAfter
            const ConditionValue = MallCardPreDeDetailList[index].ConditionValue //条件金额
            let expireTime = common.dateFormat(res.d.EndTime, 'yyyy/M/d') //有效期
            const MallCardConditionValue = res.d.MallCardConditionValue //消费金额
            if (MallCardConditionValue >= ConditionValue) {
              var newExpireTime=res.d.EndTime
              if (!(newExpireTime instanceof Date)) {
                newExpireTime = newExpireTime.replace(/-/g, '/').replace('T', ' ');
                newExpireTime = new Date(newExpireTime);
              }
              newExpireTime.setFullYear(newExpireTime.getFullYear() + 1);
              newExpireTime = common.dateFormat(newExpireTime, 'yyyy/M/d') //有效期
              expireTime=newExpireTime
            }
            const saveContition = {
              TitleBefore,
              TitleAfter,
              ConditionValue,
              MallCardConditionValue,
              expireTime,
            }
            self.setData({
              showGrade:true,
              saveContition,
            })
          } else {
            this.setData({
              showGrade:false
            })
          }
        },
        errorCallback: function (res) { 
          this.setData({
            showGrade:false
          })
        },
      })
    },
    getGradeChangeRuleList: function () {
      let self = this
      common.invokeAPI(self.domain + 'api/user/User/GetGradeChangeRuleListV2', { MallID: getApp().globalData.mallId }, {
        successCallback: function (res) {
          let ruleList = res.d;
          for (var i in ruleList.MCGradeChangeRuleList) {
            ruleList.MCGradeChangeRuleList[i].MemberCardPhoto = common.formatImgUrl(ruleList.MCGradeChangeRuleList[i].MemberCardPhoto, 710, 420, 1, 100, '_raw');
          }
          self.setData({
            ruleList: ruleList
          })
        },
      }
      )
    },

    getconfigValue: function () {
      var that = this
      let postData = {
        MallID: getApp().globalData.mallId,
        ConfigKey: 'BFC_RecommendedPosition_ArticleID',
      }
      common.invokeAPI(that.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
        successCallback(res) {
          if (res.d) {
            var _value = res.d.ConfigValue
            if (_value != null) {
              that.data.articleID = _value;
              that.getRecommend();
            }
          }

        },
        errorCallback() { },
      })
    },

    //获取商场推荐位
    getRecommend: function () {
      var self = this;
      var postData = {
        MallID: getApp().globalData.mallId,
        ID: self.data.articleID
      }
      common.invokeAPI(self.domain + "api/content/article/getdetail", postData, {
        successCallback: function (res) {
          if (res != null && res.d != null) {
            var imgUrl = common.formatImgUrl(res.d.p, 750, 380, 1, 100, '_raw');
            res.d.Photo = imgUrl;
            res.d.ResUrl = res.d.olu;
            if (common.isNullOrEmpty(res.d.olu)) {
              res.d.ResUrl = '';
            }
            self.setData({
              recommendData: res.d
            })
          }
        }
      })
    },

    getUserAndMallCard: function () {
      let self = this;
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(self.domain + 'api/user/user/GetUserAndMallCard', postData, {
        successCallback: function (res) {
          if (res.d !== null) {
            let info = res.d;
            if (info.SyncState != 2) {
              var redirect = self.pageUrl;
              var obcUrl = self.domain + "a/user/" + getApp().globalData.mallId + "/obc?redirectUrl=" + encodeURIComponent(redirect);
              common.goRoutePage(obcUrl, "redirectTo");
            } else {
              self.getUserAndMallCardLevel()
              self.getGradeChangeRuleList()
            }

          }
        },
        errorCallback: function (res) {
          //self.showError(res);
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg
          });
        }
      });
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () { },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      this.getconfigValue();
      this.getRecommend();
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () { },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () { },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () { },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () { },

    // /**
    //  * 用户点击右上角分享
    //  */
    // onShareAppMessage: function () {

    // }

  })
)
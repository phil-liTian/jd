// views/integral/index/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const app = getApp()

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: app.globalData.statusBarHeight + 44,
      current: 0,
      linkUrl: '',
      memberRights: [], //会员权益列表
      highlightList: [],
      normalList: [],
      centerTabs: [], //tab
      vipDes: '',
      userData: {
        marginLeft: '0%',
        width: '0%',
        growthValue: 0,
      }, //用户数据
      userCurrentMemberData: {}, //用户当前等级数据
      upUrl: '', //升级攻略
      meberCardList: [], //会员卡
      allMemberRightList: [],
      currentMeber: '',
    },

    inarrarSearch: function(search, array) {
      for (var i in array) {
        if (array[i] == search) {
          return true
        }
      }
      return false
    },

    getNickName: function() {
      var _this = this
      var postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(_this.domain + 'api/custom/activity/GetMallCard', postData, {
        successCallback: function(res) {
          if (res.d) {
            let userinfo = _this.data.userData
            userinfo.nickName = res.d
            _this.setData({
              userData: userinfo,
            })
          }
        },
      })
    },

    getMembergrade: function() {
      var _this = this
      var postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(_this.domain + 'api/custom/activity/GetMembergrade', postData, {
        successCallback: function(res) {
          //res.d = "{\"VIPACCOUNTNO\":\"6005749\",\"GRADE\":\"01\",\"GRADEDESC\":\"缤纷卡\",\"CURRENTBONUS\":470.0,\"GROWTHVALUE\":2167.0,\"NEXTGRADENEEDED\":5000.0,\"NEXTGRADE\":\"02\",\"NEXTGRADEDESC\":\"璀璨卡\",\"CURRENTRIGHTS\":\"1,2,3,4,5,6,7\"}";
          var data = JSON.parse(res.d)
          _this.dealGrade(data)
        },
        errorCallback: function(res) {
          // res.d =
          //   '{"VIPACCOUNTNO":"6005749","GRADE":"01","GRADEDESC":"缤纷卡","CURRENTBONUS":470.0,"GROWTHVALUE":2167.0,"NEXTGRADENEEDED":5000.0,"NEXTGRADE":"02","NEXTGRADEDESC":"璀璨卡","CURRENTRIGHTS":"1,2,3,4,5,6,7"}'
          // var data = JSON.parse(res.d)
          // _this.dealGrade(data)
          // _this.dealGrade();
        },
      })
    },

    dealGrade: function(data) {
      var ratio = 0
      if (data.GRADE == 70) ratio = 0.99
      else ratio = Math.floor((data.GROWTHVALUE / data.NEXTGRADENEEDED) * 100) / 100

      let userinfo = this.data.userData
      userinfo.width = ratio * 100 + '%'
      userinfo.marginLeft = ratio * 100 + '%'
      userinfo.growthValue = data.GROWTHVALUE
      userinfo.nextGradeNeeded = data.NEXTGRADENEEDED
      userinfo.nextGradeDesc = data.NEXTGRADEDESC
      userinfo.gradeDesc = data.GRADEDESC
      userinfo.grade = data.GRADE
      this.setData({
        userData: userinfo,
      })
    },
    getMallExtentionConfig: function() {
      var _this = this
      var postData = {
        MallID: getApp().globalData.mallId,
        ConfigKey: 'JADYC_CustomRights',
      }
      common.invokeAPI(_this.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
        successCallback: function(res) {
          var ConfigValue = res.d.ConfigValue
          var typeList = JSON.parse(ConfigValue)

          _this.getArticleList(typeList)
        },
      })
    },
    getMallMemberCustomRightsTabs: function() {
      var _this = this
      var postData = {
        MallID: getApp().globalData.mallId,
        ConfigKey: 'JADYC_CustomRights_Tabs', //"JADYC_CustomRights_Tabs" XTD_MemberArticles
      }
      common.invokeAPI(_this.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
        successCallback: function(res) {
          var ConfigValue = res.d.ConfigValue
          var typeList = JSON.parse(ConfigValue)
          if (typeList != null && typeList.length > 0) {
            for (var i in typeList) {
              var list = typeList[i]
              _this.getTabList(list, i)
            }
          }
        },
      })
    },

    getTabList: function(list, index) {
      var _this = this
      if (list.length != 2) {
        return
      }
      var pid = list[0]
      var scid = list[1]

      var postData = {
        MallID: getApp().globalData.mallId,
        CID: pid,
        SCID: scid,
        PS: 5,
      }
      common.invokeAPI(_this.domain + 'api/content/Article/GetList', postData, {
        successCallback: function(res) {
          var count = res.d.l.length
          var data = res.d.l
          if (data != null && count > 0) {
            if (index == 0) {
              _this.setData({
                centerTabs: data,
              })
            } else if (index == 1) {
              var strdata = data[0]
              if (strdata != null) {
                _this.setData({
                  vipDes: strdata.s,
                })
              }
            }
          }
        },
      })
    },

    getArticleList: function(index) {
      var _this = this
      if (index.length == 2) {
        var pid = index[0]
        var scids = index[1]

        var postData = {
          MallID: getApp().globalData.mallId,
          CategoryID: pid,
        }
        common.invokeAPI(_this.domain + 'api/custom/CustomMemberRights/GetCustomMemberRights', postData, {
          successCallback: function(res) {
            var count = res.d.length
            if (count > 0) {
              var list = res.d
              var newList = []
              for (var i in scids) {
                var scid = scids[i]
                var new2List = []
                for (var j in list) {
                  var sidData = list[j]
                  if (parseInt(scid) == parseInt(sidData.SubCategoryID)) {
                    let imgstr = sidData.LTitleImage
                    if(common.isNullOrEmpty(imgstr)){
                      imgstr = sidData.TitleImage
                    }
                    let subtitle = sidData.LSubTitle
                    if(common.isNullOrEmpty(subtitle)){
                      subtitle = " "
                    }
                    let imgurl = common.formatImgUrl(imgstr,64,64,4)
                    let detailUrl = sidData.OuterLinkUrl
                    if(!sidData.IsOuterLink){
                      let tit = sidData.Title
                      detailUrl = _this.domain + 'a/custom/' + app.globalData.mallId + '/JADYC/RightsDetail?t=' + encodeURIComponent(tit) + '&id=' + sidData.ID;
                    }
                    sidData.imgurl = imgurl;
                    sidData.subtitle = subtitle;
                    sidData.detailUrl = detailUrl;

                    new2List.push(sidData)
                  }
                }
                newList.push(new2List)
              }
              console.log(newList)
              _this.getMallCardList(newList)
            }
          },
        })
      }
    },

    getMallCardList: function(rightList) {
      var _this = this
      var n = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(_this.domain + 'api/user/User/GetMemberRaidersCard', n, {
        successCallback: function(n) {
          if (n != null && n.d != null) {
            var index = 0
            for (var i in n.d.MemberCardConfigList) {
              var info = n.d.MemberCardConfigList[i]
              if (info.ID == n.d.MenberCardConfigID) {
                //当前等级
                index = i
              }
            }
            //加载九宫格
            var hlist = []
            var llist = []
            for (var j in rightList) {
              if (j <= index) {
                //高亮
                hlist = hlist.concat(rightList[j])
              } else {
                //灰
                llist = llist.concat(rightList[j])
              }
            }

            _this.setData({
              highlightList: hlist,
              normalList: llist,
            })
            console.log('高亮' + hlist)
            console.log('非高亮' + llist)
          } else {
            //加载九宫格
            _this.setData({
              normalList: rightList,
            })
          }
        },
        errorCallback: function() {
          //加载九宫格
          _this.setData({
            normalList: rightList,
          })
        },
      })
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.setData({
        wrapStyle: 'padding-top:' + (app.globalData.statusBarHeight + 44) + 'px',
      })
      this.getMallMemberCustomRightsTabs()
      this.getMallExtentionConfig()
      this.getNickName()
      this.getMembergrade()
    },

    swiperChange(e) {
      this.setData({
        current: e.detail.current,
        memberRights: this.data.allMemberRightList[e.detail.current],
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      this.setData({
        upUrl: this.domain + 'a/user/' + getApp().globalData.mallId + '/Right/Raiders',
      })
    },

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
  })
)

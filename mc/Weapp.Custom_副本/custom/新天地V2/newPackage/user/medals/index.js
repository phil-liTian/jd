const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const app = getApp()

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      userInfo: {
        userAvatar: 'http://temp.im/116x116/000000/000000',
        nickName: '',
        cardName: '会员',
        cardBg: 'http://temp.im/750x360/F5DCB6/F5DCB6',
      },
      medalsData: [
        {
          name: '业主',
          status: 0,
          isHidden: true,
          detail:
            '',
        },
        {
          name: 'INN0+',
          status: 1,
          isHidden: true,
          detail: '',
        },
        {
          name: '瑞安员工',
          status: 2,
          isHidden: true,
          detail: '',
        },
      ],
    },
    getUserAndMallCard: function() {
      let self = this
      var postData = {
        MallID: app.globalData.mallId,
      }
      common.invokeAPI(self.domain + 'api/custom/common/GetUserAndMallCard', postData, {
        successCallback: function(res) {
          let data = res.d
          if (data != null) {
            var name = common.isNullOrEmpty(data.NickName) ? data.UserName : data.NickName
            var avatar = common.getAvatar(data.Avatar, 116, 116)
            var bg = 'https://res.mallcoo.net/custom_mini/10763/images/medals-bg.png'//common.formatImgUrl(data.CardPhoto, 750, 360)

            self.setData({
              userInfo: {
                userAvatar: avatar,
                nickName: name,
                cardName: data.CardTitle,
                cardBg: bg,
              },
            })
          }
        },
        errorCallback: function(err) {
          console.log('getUserAndMallCard' + err)
        },
      })
    },
    getMallExtentionConfig: function() {
      let self = this
      var postData = {
        MallID: app.globalData.mallId,
        ConfigKey: 'XTD_Medals',
      }
      common.invokeAPI(self.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
        successCallback: function(res) {
          let ConfigValue = res.d.ConfigValue
          if (ConfigValue != null) {
            var typeList = JSON.parse(ConfigValue)
            var mlist = []
            for (var key in typeList) {
              let element = typeList[key]
              var mdata = {
                tagid: element.TagID,
                name: element.TagName,
                showName:element.TagShowName,
                status: key,
                isHidden: key == 2?true:false,
                detail: element.TagDes,
              }
              mlist.push(mdata)
            }

            self.setData({
              medalsData: mlist,
            })
            self.getUserTags()
          } else {
            ui_ctrl.showError('获取会员标签失败')
          }
        },
        errorCallback: function(err) {
          ui_ctrl.showError('获取会员标签失败')
        },
      })
    },
    getUserTags: function() {
      let self = this
      var postData = {
        ISRealBonus: true,
        MallId: app.globalData.mallId,
        UID: common.getUid(),
      }
      common.invokeAPI(self.domain + 'api/custom/XTD/GetUserTags', postData, {
        successCallback: function(res) {
          let data = res.d
          if (data != null) {
            for (var i in data) {
              var name = data[i].tag_name
              for (var j in self.data.medalsData) {
                var tm = self.data.medalsData[j]
                if (name == tm.name) {
                  tm.status = 3
                  let medalkey = 'medalsData[' + j + ']' 
                  self.setData({
                    [medalkey] : tm,
                  })
                }
              }
            }
          }
        },
        errorCallback: function(err) {
          self.showError('getMyTuanOrder' + err)
        },
      })
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {},

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      var that = this
      that.getUserAndMallCard()
      that.getMallExtentionConfig()
    },

    gotoValidate() {
      var url = this.domain + 'a/custom/' + app.globalData.mallId + '/XTD/OwnerValidate';
      common.goRoutePage(url);
    },

    showDetail(e) {
      let i = e.currentTarget.dataset.index,
        medalsData = this.data.medalsData

      medalsData.forEach(function(item, index) {
        if (index == i) {
          item.isHidden = false
        } else {
          item.isHidden = true
        }
      })

      this.setData({
        medalsData,
      })
    },

    hiddenDetail(e) {
      let i = e.currentTarget.dataset.index,
        medalsData = this.data.medalsData
      medalsData.forEach(function(item, index) {
        if (index == i) {
          item.isHidden = true
        }
      })

      this.setData({
        medalsData,
      })
    },
  })
)

const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
var siteCommon = require('../../utils/config/site.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      loading: false,
      cityMedalID: '',
      title: '',
      rightList: null,
      isPop: false,
      isHighlight: 0, // 默认0； 点亮1； 未点亮2；
      highlightTypeScanQRCode: 0, //点亮方式 线下点亮1；
      highlightTypeActivityEntry: 0, //点亮方式 线上点亮1；
      configInfo: null,
      cityMembershipTagName: null, //城市勋章配置 线上勋章，线下勋章
      isScanQRCode: false,//点亮来源 options.hs
    },

    //自定义时间控件改变
    onPickerChange() {},
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      if (options && options.cmid) {
        this.setData({
          cityMedalID: decodeURIComponent(options.cmid),
        })
        if (!common.isNullOrEmpty(options.hs) && decodeURIComponent(options.hs) == 1) {
          this.setData({
            isScanQRCode: true
          })
        }

        this.GetMemberRightList()
        this.GetCityMedalConfig()
      }
    },
    gotoliteapp: function() {
      var self = this
      if (self.data.configInfo) {
        var pathUrl = getApp().globalData.domain + 'a/liteapp/' + getApp().globalData.mallId + '/navigateToMiniProgram?appId='
        let appid = self.data.configInfo.AppID
        if (!common.isNullOrEmpty(appid)) {
          pathUrl = pathUrl + appid
        }
        let path = self.data.configInfo.Path
        if (!common.isNullOrEmpty(path)) {
          pathUrl = pathUrl + '&path=' + encodeURIComponent(path)
        }
        let extData = self.data.configInfo.ExtraData
        if (!common.isNullOrEmpty(extData)) {
          pathUrl = pathUrl + '&params=' + encodeURIComponent(extData)
        }
        if (!common.isNullOrEmpty(appid)) {
          common.goRoutePage(pathUrl)
        }
      }
    },
    gotoDetail: function(e) {
      var self = this
      let url =
        getApp().globalData.domain +
        'a/custom/' +
        getApp().globalData.mallId +
        '/qbwc/citymemberright?cmid=' +
        self.data.cityMedalID +
        '&rid=' +
        e.currentTarget.dataset.rid
      common.goRoutePage(url)
    },

    GetCityMembershipTagName: function() {
      var that = this
      let postData = {
        MallID: getApp().globalData.mallId,
        ConfigKey: 'QBWK_CityMembershipTagName',
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
        successCallback(res) {
          if (res.d) {
            var ConfigValue = res.d.ConfigValue
            if (ConfigValue != null) {
              var CityMembershipTagName = JSON.parse(ConfigValue)
              that.setData({
                cityMembershipTagName: CityMembershipTagName,
              })
              that.GetMemberByMobile()
              return
            }
          }
          var cityTagName = { SanQRCode: '', ActivityEntry: '' }
          that.setData({
            cityMembershipTagName: cityTagName,
          })
          that.GetMemberByMobile()
        },
        errorCallback: function(res) {
          var cityTagName = { SanQRCode: '', ActivityEntry: '' }
          that.setData({
            cityMembershipTagName: cityTagName,
          })
          that.GetMemberByMobile()
        },
      })
    },
    GetMemberByMobile: function() {
      var self = this
      var cookieMobile = common.getCookie(siteCommon.Cookie_Mobile)
      if (common.isNullOrEmpty(cookieMobile)) {
        return
      }
      if (self.data.cityMembershipTagName == null) {
        self.GetCityMembershipTagName()
        return
      }
      if (common.isNullOrEmpty(self.data.cityMembershipTagName.SanQRCode) && common.isNullOrEmpty(self.data.cityMembershipTagName.ActivityEntry)) {
        //城市勋章标签名配置为空
        common.showToast('城市勋章标签名配置为空')
        return
      }
      var postData = {
        MallID: getApp().globalData.mallId,
        Mobile: cookieMobile,
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/CityMemberRight/GetMemberByMobile', postData, {
        successCallback: function(res) {
          self.setData({
            isHighlight: 2,
          })
          if (res.d != null && res.d.length > 0) {
            console.log('GetMemberByMobile ==' + res.d)
            //所获得的标签
            var isMedal = false
            var highlightTypeScanQRCode = 0
            var highlightTypeActivityEntry = 0
            var cityMedalRefID = self.data.configInfo.CityMedalRefID

            for (var i in res.d) {
              var tagInfo = res.d[i]

              if (!common.isNullOrEmpty(cityMedalRefID) && cityMedalRefID == tagInfo.plazaCode) {
                //城市勋章编号 == 会员标签所在广场Code
                //tagName 相同 点亮状态
                if (tagInfo.tagName == self.data.cityMembershipTagName.SanQRCode) {
                  isMedal = true
                  highlightTypeScanQRCode = 1
                }
                if (tagInfo.tagName == self.data.cityMembershipTagName.ActivityEntry) {
                  isMedal = true
                  highlightTypeActivityEntry = 1
                }
              }
            }

            if (self.data.isScanQRCode) {
              //线下扫码来源
              self.setData({
                isHighlight: isMedal ? 1 : 2,
                highlightTypeScanQRCode: highlightTypeScanQRCode,
                highlightTypeActivityEntry: highlightTypeActivityEntry,
              })
            } else {
              self.setData({
                isHighlight: isMedal ? 1 : 2,
                highlightTypeScanQRCode: 0,
                highlightTypeActivityEntry: 0,
              })
            }
          }
        },
        errorCallback: function(res) {
          self.setData({
            isHighlight: 2,
          })
        },
      })
    },
    GetCityMedalConfig: function() {
      var self = this
      var postData = {
        MallID: getApp().globalData.mallId,
        CityMedalID: self.data.cityMedalID,
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/CityMemberRight/GetCityMedalConfig', postData, {
        successCallback: function(res) {
          if (res.d != null) {
            self.setData({
              configInfo: res.d,
              title: res.d.Title,
            })
            self.GetMemberByMobile()
          }
        },
        errorCallback: function(err) {},
      })
    },

    GetMemberRightList: function() {
      var self = this
      var postData = {
        MallID: getApp().globalData.mallId,
        CityMedalID: self.data.cityMedalID,
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/CityMemberRight/GetMemberRightList', postData, {
        successCallback: function(res) {
          if (res.d) {
            res.d.map(item => {
              item.TitleImage = common.formatImgUrl(item.TitleImage, 92, 92, 3, 100, 'png')
            })
            self.setData({
              rightList: res.d,
            })
          }
        },
        errorCallback: function(res) {},
      })
    },
    //点亮 领取权益
    gotoHighlight: function() {
      var self = this
      var tagName = ''
      if (self.data.cityMembershipTagName) {
        tagName = self.data.cityMembershipTagName.ActivityEntry
        if (self.data.isScanQRCode) {
          tagName = self.data.cityMembershipTagName.SanQRCode
        }
      }
      if (common.isNullOrEmpty(tagName)) {
        //城市勋章标签名配置为空
        common.showToast('城市勋章标签名配置为空')
        return
      }

      var cookieMobile = common.getCookie(siteCommon.Cookie_Mobile)
      if (common.isNullOrEmpty(cookieMobile)) {
        common.showToast('手机号为空')
        return
      }

      var postData = {
        MallID: getApp().globalData.mallId,
        CityMedalID: self.data.cityMedalID,
        tagName: tagName,
        isScanQRCode: self.data.isScanQRCode,
        Mobile: cookieMobile,
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/CityMemberRight/AddCityMemberTag', postData, {
        successCallback: function(res) {
          if(self.data.isScanQRCode){
            self.setData({
              isHighlight: 1,
              highlightTypeScanQRCode: 1,
              isPop: true,
            })
          }else{
            self.setData({
              isHighlight: 1,
              isPop: true,
            })
          }

        },
        errorCallback: function(res) {
          common.showToast(res.e)
        },
      })
    },
    closePop: function() {
      var self = this
      if (self.data.isPop) {
        self.setData({
          isPop: false,
        })
      }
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
  })
)

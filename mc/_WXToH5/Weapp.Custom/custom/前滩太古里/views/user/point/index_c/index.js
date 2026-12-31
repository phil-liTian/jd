const common = require('../../../../utils/common.js')
const master = require('../../../../utils/app/master.js')
const api = require('../../../../utils/config/api.js')

const app = getApp()

Page(
  master.build({
    data: {
      windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
      isShow: 0,
      errorText: '抱歉，服务器开小差了，请稍后再试！',
      pointBonus: '',
      homeUrl: getApp().globalData.domain + 'a/home/' + getApp().globalData.mallId,
      pointUrl: getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/Point/List',
      noCardGotoUrl: getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/Identity/MobileUser',
      recommendData: {},
      pageUrl: '',
      isNetwork: false,
      ExceptTraceCode: '',
    },

    getBonus: function() {
      var self = this

      if (self.data.isNetwork) {
        return false
      }

      self.setData({
        isNetwork: true,
      })

      const ct = common.getQueryString(self.data.pageUrl, 'ct') || ''

      if (ct === 'hdqt') {
        const postData = {
          MallID: getApp().globalData.mallId,
          TradeNo: decodeURIComponent(self.getFN('fn')) || '',
          BillType: 'hdqt',
        }
        common.invokeAPI(api.ApiRootUrl_Custom + 'Point/GetTradeInfo', postData, {
          successCallback: res => {
            this.getUserCard()

            self.setData({
              isNetwork: false,
              isShow: 4,
              tradeInfo: res.d,
            })
          },
          errorCallback: err => {
            if (err.ExceptTraceCode) {
              self.setData({
                ExceptTraceCode: err.ExceptTraceCode,
              })
            }
            self.setData({
              isNetwork: false,
              isShow: 2,
              errText: err.e,
            })
          },
        })
      } else {
        var postData = {
          MallID: getApp().globalData.mallId,
          FN: decodeURIComponent(self.getFN('FN') || common.getQueryString(self.data.pageUrl, 'd')),
          CustomType: ct,
          Other: common.getQueryString(self.data.pageUrl, 'm') || '',
        }
        common.invokeAPI(api.ApiRootUrl_Custom + 'point/GetBonus', postData, {
          successCallback: function(res) {
            self.getUserMemberBehavior()

            self.setData({
              isNetwork: false,
            })

            if (typeof res.d.CallBack !== 'undefined' && res.d.CallBack != '') {
              common.goRoutePage(res.d.CallBack)
              return
            }
            self.setData({
              isShow: 1,
              pointBonus: res.d.Bonus,
            })
          },
          errorCallback: function(res) {
            self.setData({
              isNetwork: false,
            })

            if (res.m == 320) {
              common.goAuthPage(self.data.pageUrl)
              return false
            }

            self.getUserMemberBehavior()

            if (res.m == 403) {
              self.setData({
                isShow: 3,
              })
              return
            }

            var errText = self.data.errorText
            if (res.e != '') {
              errText = res.e
            }
            self.setData({
              isShow: 2,
              errorText: errText,
            })
          },
        })
      }
    },
    getUserMemberBehavior: function() {
      var self = this
      var postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(api.ApiRootUrl_User + 'user/MemberBehavior', postData, {
        successCallback: function(res) {
          if (res.d != null && !common.isNullOrEmpty(res.d.Url)) {
            self.setData({
              noCardGotoUrl: res.d.Url + '?redirectUrl=' + encodeURIComponent(self.data.pageUrl),
            })
          }
        },
      })
    },

    getFN: function(name) {
      var self = this
      var url = self.data.pageUrl

      var val = ''
      if (url.indexOf('?') > -1) {
        val = url.substring(url.indexOf('?') + 1)
      }
      if (common.isNullOrEmpty(val)) {
        return null
      }

      name = name || ''
      name = name.toLowerCase()
      var array = val.split('&')
      for (var i = 0; i < array.length; i++) {
        var temp = array[i].split('=')
        if (temp[0].toLowerCase() === name) {
          if (temp.length == 2) {
            return temp[1]
          } else if (temp.length > 2) {
            return array[i].substr(temp[0].length + 1)
          } else {
            return null
          }
        }
      }
      return null
    },
    //获取商场推荐位
    getrecommend: function() {
      var self = this
      common.invokeAPI(
        api.ApiRootUrl_Content + 'Recommend/GetRecommend',
        { MallID: getApp().globalData.mallId, ModuleID: 6, RefID: '', SubModuleID: 61 },
        {
          successCallback: function(res) {
            if (res != null && res.d != null) {
              var imgUrl = common.formatImgUrl(res.d.Photo)
              res.d.Photo = imgUrl
              if (!common.isNullOrEmpty(res.d.ResUrl)) {
                var dataHref = res.d.ResUrl.replace('{PPRID}', '')
                res.d.ResUrl = dataHref
              } else {
                res.d.ResUrl = ''
              }
              self.setData({
                recommendData: res.d,
              })
            }
          },
        },
      )
    },
    getUserCard() {
      common.invokeAPI(
        api.ApiRootUrl_User + 'user/GetUserAndMallCard',
        {
          MallId: getApp().globalData.mallId,
        },
        {
          successCallback: res => {
            this.setData({
              cardTitle: res.d.CardTitle,
            })
          },
        },
      )
    },
    receive() {
      if (this.data.isOprate) {
        return false
      }
      this.data.isOprate = true

      const postData = {
        MallID: getApp().globalData.mallId,
        TradeNo: decodeURIComponent(this.getFN('fn')) || '',
        BillType: 'hdqt',
      }
      common.invokeAPI(api.ApiRootUrl_Custom + 'Point/QueryTrade', postData, {
        successCallback: () => {
          this.data.isOprate = false
          this.setData({
            isShow: 5,
          })
        },
        errorCallback: err => {
          this.data.isOprate = false
          if (err.ExceptTraceCode) {
            self.setData({
              ExceptTraceCode: err.ExceptTraceCode,
            })
          }
          this.setData({
            isShow: 2,
            errText: err.e,
          })
        },
      })
    },
    goScan() {
      common.scanQRCode(function(res) {
        common.checkIntegral(res.result, common)
      })
    },
    onLoad: function(options) {
      this.setData({ jifen: getApp().globalData.jifen })
      if (options) {
        var pUrl = decodeURIComponent(options.pageUrl)
        console.log('decodeURIComponent', pUrl)
        this.setData({
          pageUrl: pUrl,
          noCardGotoUrl: getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/Identity/MobileUser?callbackUrl=' + encodeURIComponent(pUrl),
        })
      }
      this.getrecommend()
      this.getBonus()
    },
    onShow: function() {},
  }),
)

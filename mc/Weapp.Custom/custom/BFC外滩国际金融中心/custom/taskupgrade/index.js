const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')
const app = getApp()

Page(
  master.build({
    data: {
      windowHeight: app.globalData.windowHeight - app.globalData.statusBarHeight - 44,
      QuestList: null,
      loadText: '', //加载提醒文案
      loading: false, //是否开启加载
      over: false, //是否加载完成  true表示加载全部
      dataNone: 'none',
      configValue: app.globalData.domain + 'a/user/' + app.globalData.mallId + '/Register?#p=agreement',
    },
    onLoad: function() {
      this.getMemberQuestList()
      // this.getconfigValue()
    },
    onReady: function() {},
    loadMore: function() {},

    //获取
    getMemberQuestList: function() {
      var _this = this
      wx.showLoading({
        mask: true,
        title: '加载中...',
      })
      this.setData({
        loading: true,
        loadText: '正在加载中...',
      })
      let postData = {
        MallID: app.globalData.mallId,
        UID: common.getUid(),
      }
      common.invokeAPI(app.globalData.domain + 'api/custom/MemberQuest/GetQuestList', postData, {
        successCallback(res) {
          wx.hideLoading()
          var result = res.d
          if (result && result.length > 0) {
            for (let index = 0; index < result.length; index++) {
              // switch (result[index].CycleType) {
              //   case 1:
              //     result[index].CycleType = '每日'
              //   case 2:
              //     result[index].CycleType = '每周'
              //     break
              //   case 3:
              //     result[index].CycleType = '每月'
              //     break
              //   case 4:
              //     result[index].CycleType = '每年'
              //     break
              //   default:
              //     result[index].CycleType = ''
              //     break
              // }
              // if (result[index].QuestType == 2) {
              //   result[index].QuestType=_this.getFlushDay(result[index])
              // }
              // if (result[index].QuestType == 3) {
              //   result[index].QuestType=_this.getEndTimeString(result[index].EndTime)
              // }
              if (result[index].ClearUrl != null) {
                if (result[index].ClearUrl.startsWith('https') == false) {
                  result[index].ClearUrl = null
                }
              }
            }

            _this.setData({
              QuestList: result,
              over: true,
              loadText: '以上为全部',
              loading: false,
            })
          } else {
            _this.setData({
              loadText: '',
              dataNone: 'display',
              over: true,
              loading: false,
            })
          }
          console.log(res.d)
        },
        errorCallback() {
          _this.setData({
            loading: false,
            over: true,
            loadText: '',
            dataNone: 'display',
          })
          wx.hideLoading()
          wx.showToast({
            icon: 'none',
            image: 'https://i1.mallcoo.cn/sp_mall/6dgdyf6c-fc18-4ec2-a2af-4dfdfc463cac.png',
            title: '加载超时',
          })
        },
      })
    },
    getconfigValue: function() {
      var that = this
      let postData = {
        MallID: app.globalData.mallId,
        ConfigKey: 'XTD_MemberArticles',
      }
      common.invokeAPI(app.globalData.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
        successCallback(res) {
          if (res.d) {
            var _value = res.d.ConfigValue
            if (_value != null) {
              that.setData({
                configValue: _value,
              })
            }
          }
        },
        errorCallback() {},
      })
    },
    getFlushDay: function(data) {
      var now = new Date()
      switch (data.CycleType) {
        case 1:
          var tagdate = new Date(new Date().setDate(now.getDate() + 1)).toDateString()
          return this.getEndTimeString(tagdate)
        case 2:
          var enddays = 7 - now.getDay()
          var tagtime = new Date(new Date().setDate(now.getDate() + enddays + 1))
          var tagdate = new Date(tagtime.toDateString())
          return this.getEndTimeString(tagdate)
        case 3:
          var tagdate = new Date('2018-' + (now.getMonth() + 2) + '-01 00:00:00')
          return this.getEndTimeString(tagdate)
        case 4:
          var tagdate = new Date(now.getFullYear() + 1 + '-01-01 00:00:00')
          return this.getEndTimeString(tagdate)
      }
    },

    getOutDay: function(data) {
      var now = new Date()
      var tagtime = new Date(data.EndTime)
      var enddays = this.getDays(tagtime)
      return enddays
    },

    getDays: function(tagtime) {
      var now = new Date()
      var enddays = Math.ceil((tagtime.valueOf() - now.valueOf()) / 1000 / 3600 / 24)
      return enddays
    },

    getEndTimeString: function(tagdate) {
      var now = new Date()
      var s = (new Date(tagdate).valueOf() - now.valueOf()) / 1000
      var m = s / 60
      var h = m / 60
      var day = h / 24
      if (day >= 1) {
        return Math.floor(day) + '天'
      }
      if (h >= 1) {
        return Math.floor(h) + '小时'
      }
      if (m >= 1) {
        return Math.floor(h) + '分钟'
      }
      return '1分钟'
    },
  })
)

const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')
const app = getApp()

Page(
  master.build({
    data: {
      qrCode: '',
      userInfo: null,
      time: null, //倒计时时间
      intervalStarted: false, //定时器是否开启
      setTimeInterval: '', //定时器
      maxTime: 30,
      levelClass: '',
      bannerList: [],
      bannerWrapStyle: '',
      bannerSwiperStyle: '',
      bannerItemStyle: ''
    },
    onLoad: function() {},
    onShow: function() {
      if (this.data.intervalStarted) {
        this.setData({
          intervalStarted: false,
        })
        clearInterval(this.data.setTimeInterval)
      }
      this.getExMallCard()
      this.getBannerConfig()
    },
    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {
      if (this.data.intervalStarted) {
        this.setData({
          intervalStarted: false,
        })
        clearInterval(this.data.setTimeInterval)
      }
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {
      if (this.data.intervalStarted) {
        this.setData({
          intervalStarted: false,
        })
        clearInterval(this.data.setTimeInterval)
      }
    },
    getExMallCard: function() {
      let _this = this
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      var postData = {
        MallID: getApp().globalData.mallId,
        UID: common.getUid(),
      }
      common.invokeAPI(
        getApp().globalData.domain + 'api/custom/BFC/GetExMallCard',
        postData,
        {
          successCallback: function(res) {
            wx.hideLoading()
            var recordInfo = res.d
            let reg = /(\d{3})\d{4}(\d{4})/
            if (recordInfo.Mobile) {
              recordInfo.Mobile = recordInfo.Mobile.replace(reg, '$1****$2')
            }

            if (recordInfo.CardLevel == 1){
              _this.setData({
                levelClass: 'levebg1'
              })
            }else if (recordInfo.CardLevel == 2){
              _this.setData({
                levelClass: 'levebg2'
              })
            }else if (recordInfo.CardLevel == 3){
              _this.setData({
                levelClass: 'levebg3'
              })
            }else{
              _this.setData({
                levelClass: 'levebg3'
              })
            }
            var userAvatar = common.getAvatar(recordInfo.Avatar, 130, 130)
            var bonus = recordInfo.Bonus || 0
            _this.setData({
              userInfo: {
                CardNo: recordInfo.CardNo,
                Avatar: userAvatar,
                Bonus: bonus,
                Mobile: recordInfo.Mobile,
                CardTitle: recordInfo.CardTitle,
                CardLevel: recordInfo.CardLevel,
                UserName: recordInfo.UserName,
                RefID: recordInfo.RefID,
                deductAmount: (bonus / 20).toFixed(2),
              },
            })
            // 倒计时
            _this.timeInterval()
          },
          errorCallback: function(res) {
            wx.hideLoading()
            if (res.Code == 320) {
              let pageUrl = this.pageUrl
              common.goAuthPage(encodeURIComponent(pageUrl))
              return false
            }
            common.showToast(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
          },
        },
        1
      )
    },
    /**
     * 获取配置中心 V2 banner 配置
     * ConfigKey: XTD_PointCreditBanner
     * configValuesJson: {"bannerList":[{"image":"图片地址","link":"跳转链接"}]}
     */
    getBannerConfig: function() {
      var _this = this
      common.invokeAPI(
        getApp().globalData.domain + 'api/customv3/CustomPage/getConfig',
        {
          MallID: getApp().globalData.mallId,
          key: 'XTD_PointCreditBanner',
        },
        {
          successCallback: function(res) {
            if (res.d && res.d.data && res.d.data.configValuesJson) {
              try {
                var cfg = JSON.parse(res.d.data.configValuesJson)
                var list = Array.isArray(cfg.bannerList) ? cfg.bannerList : []
                list = list.filter(function(item) {
                  return item && item.image
                }).map(function(item) {
                  // link 类型存的是对象 {Url:'...'}，提取为字符串
                  var rawLink = item.link
                  var url = ''
                  if (rawLink) {
                    url = typeof rawLink === 'string' ? rawLink : (rawLink.Url || '')
                  }
                  item.link = url
                  return item
                })
                // 负 margin 撑满 pointcode 的 padding，swiper 占满 750 宽度
                var wrapStyles = ['margin-left:-32rpx', 'margin-right:-32rpx', 'margin-top:24rpx']
                // swiper-item 的 padding，根据 bannerWidth 算左右居中
                var itemStyles = []
                if (cfg.bannerWidth) {
                  var padding = (750 - parseInt(cfg.bannerWidth)) / 2
                  itemStyles.push('padding-left:' + padding + 'rpx')
                  itemStyles.push('padding-right:' + padding + 'rpx')
                }
                // swiper 高度，默认 200rpx
                var swiperStyles = ['height:200rpx']
                if (cfg.bannerHeight) {
                  swiperStyles.push('height:' + cfg.bannerHeight + 'rpx')
                }
                _this.setData({
                  bannerList: list,
                  bannerWrapStyle: wrapStyles.join(';'),
                  bannerSwiperStyle: swiperStyles.join(';'),
                  bannerItemStyle: itemStyles.join(';'),
                })
              } catch (e) {
                console.warn('banner配置解析失败', e)
              }
            }
          },
          errorCallback: function() {},
        },
        1
      )
    },
    onBannerTap: function(e) {
      var link = e.currentTarget.dataset.link
      if (link) {
        common.goRoutePage(link)
      }
    },
    /**
     * 开启定时器
     */
    timeInterval: function() {
      var _this = this
      if (_this.data.intervalStarted) {
        return
      }
      var setTimeInterval = setInterval(function() {
        _this.countdown()
      }, 1000)
      _this.setData({
        setTimeInterval: setTimeInterval,
        intervalStarted: true,
      })
    },
    countdown: function() {
      var time = this.data.time == null ? -1 : this.data.time
      //console.log(time, 'time')
      if (time > 1) {
        time--
        this.setData({
          time: time,
        })
      } else {
        time = this.data.maxTime
        this.setData({
          time: time,
          qrCode: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/Common/ExQrCode?qr=${this.data.userInfo.CardNo}&ran=${Math.random()}`,
        })
      }
    },
    refresh: function() {
      if (this.data.intervalStarted) {
        this.setData({
          intervalStarted: false,
        })
        clearInterval(this.data.setTimeInterval)
      }
      this.setData({
        time:this.data.maxTime,
        qrCode: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/Common/ExQrCode?qr=${this.data.userInfo.CardNo}&ran=${Math.random()}`,
      })
      this.timeInterval()
    },
  })
)

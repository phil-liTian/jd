//const { lastRun } = require('gulp');
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      transferInfo: '', //转赠信息
      transferid: '', //转增id
      shopUrl: `${getApp().globalData.domain}a/storedCard/${getApp().globalData.mallId}/index`, //商店
      walletUrl: `${getApp().globalData.domain}a/storedCard/${getApp().globalData.mallId}/mywallet`,
      quanUrl: `${getApp().globalData.domain}a/storedCard/${getApp().globalData.mallId}/storedlist`, //我的卡包
      intervalStarted: false, //定时器是否开启
      setTimeInterval: '',
      surTime: {}, //倒计时消息
      isshowPop: false, //是否显示弹框
      alertDes: '',
      shareTitle: '送一份大礼，多一份感情',
      shareText: '最美好的事情就是默默的送出我的祝福，毫无保留',
      realNameAuthShow: false,
    },
    realNameAuthCallback(e) {
      let self = this
      const { needAuth, authed } = e.detail
       self.setData({
         realNameAuthShow:false,
      })
      if (needAuth && !authed) {
        common.showToast('请先实名认证')
        return
      }
     
      let postData = {
        mallId: getApp().globalData.mallId,
        id: self.data.transferid,
      }
      common.invokeAPI(api.ApiRootUrl_storedCard + 'cardGift/receiveGift', postData, {
        successCallback: function(res) {
          if (res.d.bizCode == 1 && res.m == 1) {
            common.showToast('恭喜您，卡片领取成功！')
            setTimeout(() => {
              common.goRoutePage(self.data.quanUrl)
            }, 1000)
          } else {
            common.showToast(res.d.msg)
          }
        },
      })
    },
    //转增信息
    gettransferinfo() {
      let self = this
      let postData = {
        mallId: getApp().globalData.mallId,
        id: self.data.transferid,
      }
      common.invokeAPI(api.ApiRootUrl_storedCard + 'cardGift/getDetail', postData, {
        successCallback: function(res) {
          if (res?.d?.data) {
            let result = res.d.data
            result.userAvatar = common.formatImgUrl(result.userAvatar, 66, 66)
            result.cardStylePic = common.formatImgUrl(result.cardStylePic, 626, 376)
            result.title = self.data.shareTitle // common.isNullOrEmpty(result.title) ? "送一份大礼，多一份感情" : result.title
            self.setData({
              transferInfo: result,
            })
            self.handleInterval()
            if (result.giftStatus == 2) {
              //说明已转赠了
              self.setData({
                isshowPop: true,
                alertDes: '抱歉，该卡片已被领取',
              })
            } else if (result.giftStatus == 3) {
              self.setData({
                isshowPop: true,
                alertDes: '抱歉，卡领取超时',
              })
            }
          } else {
            self.setData({
              isshowPop: true,
              alertDes: '抱歉，卡领取失败',
            })
          }
        },
      })
    },

    //倒计时处理
    countdown: function(time) {
      //obj:dom对象 end:过期时间
      let self = this
      var end = +new Date(common.dateFormat(time, 'yyyy/MM/dd HH:mm:ss')) + 24 * 60 * 60 * 1000 //当前创建时间之后的24小时内
      var now = new Date().getTime()
      if (now < end) {
        var leftTime = parseInt(end - now)
        var s = Math.floor((leftTime / 1000) % 60)
        var m = Math.floor((leftTime / 1000 / 60) % 60)
        var h = Math.floor((leftTime / 1000 / 60 / 60) % 24)
        if (h < 10) {
          h = '0' + h
        }
        if (s < 10) {
          s = '0' + s
        }
        if (m < 10) {
          m = '0' + m
        }
        now += 1000
        self.setData({
          surTime: {
            hour: h,
            min: m,
            sec: s,
          },
        })
      } else {
        clearInterval(self.data.setTimeInterval)
        self.setData({
          surTime: {
            hour: '00',
            min: '00',
            sec: '00',
          },
          skillCountDownEnd: true,
          isshowPop: true,
        })

        if (self.data.skillCountDownEnd) {
          self.setData({
            intervalStarted: false,
          })
        }
      }
    },

    //收下储值卡
    acceptCard() {
      this.setData({
        realNameAuthShow:  true,
      })
    },

    //跳转到商店页
    backToShop() {
      common.goRoutePage(this.data.shopUrl)
    },

    //跳转到钱包页
    backToWallet() {
      common.goRoutePage(this.data.walletUrl)
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      let self = this

      self.setData({
        shareText: options.textValue,
        shareTitle: options.inputTitle,
        transferid: options.id,
      })
    },

    //

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      this.gettransferinfo()
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {
      this.setData({
        intervalStarted: false,
      })
      clearInterval(this.data.setTimeInterval)
    },

    //处理定时器
    handleInterval: function() {
      if (this.data.intervalStarted) {
        return
      }
      this.setData({
        intervalStarted: true,
        skillCountDownEnd: false,
      })
      //todo 开启定时器
      this.timeInterval()
    },

    timeInterval: function() {
      let self = this
      let transferInfo = self.data.transferInfo
      let time = transferInfo.createTime
      if (!common.isNullOrEmpty(time)) {
        clearInterval(self.data.setTimeInterval)
        var setTimeInterval = setInterval(function() {
          self.countdown(time)
        }, 1000)
        self.setData({
          setTimeInterval: setTimeInterval,
        })
      }
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},
  })
)

// views/shopping/winegroup/mygroup/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      isShowWrap: true,
      myBlessUrl: '', // 我的祝福地址
      blessRankUrl: '', // 祝福榜地址
      canshare: false, // 是否可分享
      configData: {
        Astatus: '',
      }, // 配置数据
      edata: {}, // 输入数据
      setTimeInterval: null, // 活动倒计时定时器
      BlessCode: '',
      shareData: {},
      posterdata: {
        Name: '',
      },
      SharePhoto: '', // 分享图
      isShowpop: false,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      let edata = this.data.edata
      if (common.getCookie('_name1')) edata.name1 = common.getCookie('_name1')
      if (common.getCookie('_name2')) edata.name2 = common.getCookie('_name2')
      if (common.getCookie('_words')) edata.words = common.getCookie('_words')
      this.setData({
        myBlessUrl: `${this.domain}a/custom/${getApp().globalData.mallId}/shopping/mybless/index`,
        blessRankUrl: `${this.domain}a/custom/${getApp().globalData.mallId}/shopping/blessrank/index`,
        edata,
      })
      this.getConfig()
      this.verifybtn()
      this.timeInterval()
    },

    // 加载好底部背景图再显示页面
    showhd () {
      setTimeout(() => {
        this.setData({
          isShowWrap: false,
        })
      }, 1000)
    },

    // 获取酒局列表数据
    getConfig () {
      var postData = {
        MallID: getApp().globalData.mallId,
      }
      var url = `${api.ApiRootUrl_Shopping}WineBlessActivity/GetBlessActConfig`
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res.m == 1 && !common.isNullOrEmpty(res.d)) {
            let result = res.d
            result.Astatus = 1
            this.setData({
              configData: result,
            })
          }
        },
        errorCallback: res => {
          let configData = this.data.configData
          if (res.m == '9307') {
            // 活动未开始
            configData.Astatus = 0
          } else if (res.m == '9308') {
            // 活动已结束
            configData.Astatus = 2
          }
          this.setData({
            configData,
          })
        },
      })
    },

    // 随机获取祝福语
    randombless () {
      let arr = this.data.configData.BlessMsgLit
      if (!common.isNullOrEmpty(arr)) {
        let n = Math.floor(Math.random() * arr.length + 1) - 1
        let edata = this.data.edata
        edata.words = arr[n]
        this.setData({
          edata,
          canshare: false,
        })
        this.verifybtn()
      }
    },

    timeInterval () {
      if (this.data.setTimeInterval) return
      this.data.setTimeInterval = setInterval(() => {
        this.countdown()
      }, 1000)
    },

    // 活动倒计时
    countdown () {
      let configData = this.data.configData
      let nowTime = new Date()
      let startTime = configData.ActStartTime
      let endTime = configData.ActEndTime
      let ntime = +new Date(nowTime)
      let stime = +new Date(startTime)
      let etime = +new Date(endTime)

      // 判断活动状态
      if (ntime >= stime && ntime < etime) {
        // 活动进行中
        configData.Astatus = 1
      }

      // 计算天时分秒
      if (configData.Astatus == 1) {
        const diffTime = parseInt((etime - ntime) / 1000)
        // 1天=24*60*60*1000（毫秒）
        // 总时间x  总秒数s=x/1000  总天数d=s/86400  总小时数h=s/3600%24  总分钟m=s/60%60
        const day = parseInt(diffTime / 86400)
        const hour = parseInt((diffTime / 3600) % 24)
        const minutes = parseInt((diffTime / 60) % 60)
        const seconds = parseInt(diffTime % 60)
        configData.daytime = { day: day, hour: hour, min: minutes, seconds: seconds }
        this.setData({
          configData,
        })
      } else {
        clearInterval(this.data.setTimeInterval)
        this.data.setTimeInterval = null
      }
    },

    // 分享好友
    shareclick () {
      let configData = this.data.configData
      let edata = this.data.edata
      if (!common.isLogin()) {
        // 未登录时输入的信息自动存入缓存中
        if (edata.name1) common.setCookie('_name1', edata.name1)
        if (edata.name2) common.setCookie('_name2', edata.name2)
        if (edata.words) common.setCookie('_words', edata.words)

        // 未登录
        let url = `${this.domain}a/custom/${getApp().globalData.mallId}/shopping/invite/index`
        common.goAuthPage(url)
      } else {
        if (configData.Astatus == 0) {
          return
        } else if (configData.Astatus == 2) {
          common.showToast('活动已结束')
          return
        }
        // 校验输入内容
        this.verifyinput()
      }
    },

    // 生成code接口
    sendbless () {
      let edata = this.data.edata
      var postData = {
        MallID: getApp().globalData.mallId,
        NickName: edata.name1,
        AcceptNickName: edata.name2,
        BlessMsg: edata.words,
      }
      var url = `${api.ApiRootUrl_Shopping}WineBlessActivity/SendBless`
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res.m == 1 && !common.isNullOrEmpty(res.d)) {
            let result = res.d
            // 发送好友分享地址
            let shareData = this.data.shareData
            shareData.shareUrl = common.getShareUrl(
              `${this.domain}a/custom/${getApp().globalData.mallId}/shopping/accept/index?BlessCode=${result.BlessCode}&ivtuid=${common.getUid()}`
            )
            console.log('shareUrl', shareData.shareUrl)
            this.setData(
              {
                BlessCode: result.BlessCode,
                shareData,
              },
              () => {
                this.selectComponent('#cposter').getCanvasImgOnly()
              }
            )
          }
        },
      })
    },

    // 确认送出祝福接口
    confirmsend () {
      var postData = {
        MallID: getApp().globalData.mallId,
        BlessCode: this.data.BlessCode,
      }
      var url = `${api.ApiRootUrl_Shopping}WineBlessActivity/SendBlessConfirm`
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res.m == 1) {
            console.log('祝福已发送')
          }
        },
      })
    },

    sharesend () {
      // 发送好友以后所有输入信息置空
      let edata = this.data.edata
      edata.name2 = ''
      edata.words = ''
      common.removeCookie('_name1')
      common.removeCookie('_name2')
      common.removeCookie('_words')
      this.setData({
        edata,
        isShowpop: false,
        canshare: false,
      })
      this.confirmsend()
    },

    // 计算姓名长度
    countTitleLength (val) {
      let reg = /[\u4e00-\u9fa5]/g
      let zArr = val.match(reg) || []
      return val.length + zArr.length
    },

    inputname1 (e) {
      let edata = this.data.edata
      const value = e.detail.value
      let reg = /\p{Emoji_Modifier_Base}\p{Emoji_Modifier}?|\p{Emoji_Presentation}|\p{Emoji}\uFE0F/gu
      let len = this.countTitleLength(value)
      if (len <= 20) {
        edata.name1 = value.replace(reg, '')
      }
      this.setData({
        edata,
      })
      this.verifybtn()
    },

    inputname2 (e) {
      let edata = this.data.edata
      const value = e.detail.value
      let reg = /\p{Emoji_Modifier_Base}\p{Emoji_Modifier}?|\p{Emoji_Presentation}|\p{Emoji}\uFE0F/gu
      let len = this.countTitleLength(value)
      if (len <= 20) {
        edata.name2 = value.replace(reg, '')
      }
      this.setData({
        edata,
      })
      this.verifybtn()
    },
    inputarea (e) {
      let edata = this.data.edata
      const value = e.detail.value
      let reg = /\p{Emoji_Modifier_Base}\p{Emoji_Modifier}?|\p{Emoji_Presentation}|\p{Emoji}\uFE0F/gu
      edata.words = value.replace(reg, '')
      this.setData({
        edata,
      })
      this.verifybtn()
    },

    // 校验输入内容
    verifyinput () {
      let edata = this.data.edata
      let shareData = this.data.shareData
      if (!(edata.name1 && edata.name2 && edata.words)) {
        common.showToast('请完善新年祝福')
      } else {
        // 唤起小程序原生分享
        // 调送出祝福接口
        shareData.title = `${edata.name1}敬了您一杯新春祝福酒`
        this.setData({
          shareData,
        })
        this.sendbless()
      }
    },

    // 按钮状态
    verifybtn () {
      let canshare = this.data.canshare
      let edata = this.data.edata
      let posterdata = this.data.posterdata
      if (!(edata.name1 && edata.name2 && edata.words)) {
        canshare = false
      } else {
        canshare = true
      }

      if (edata.name1) {
        posterdata.Name = edata.name1
      }

      this.setData({
        canshare,
        posterdata,
      })
    },

    shareImgeSuccess (e) {
      this.setData({
        SharePhoto: e.detail,
        isShowpop: true,
      })
      console.log('SharePhoto', this.data.SharePhoto)
    },

    // 关闭弹框
    closepop () {
      this.setData({
        isShowpop: false,
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () { },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () { },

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

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      let shareData = this.data.shareData
      return {
        path: shareData.shareUrl,
        title: shareData.title,
        imageUrl: this.data.SharePhoto,
      }
    },
  })
)

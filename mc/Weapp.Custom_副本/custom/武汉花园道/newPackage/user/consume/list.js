const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

const app = getApp()
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    consumeHistoryList: [],
    pageIndex: 1,
    pageSize: 10,
    over: false,
    loading: false,
    hasLoadingText: false,
    hasNoDataText: false,
    loadText: '',

    isshowcode: false, // 默认不展示二维码弹框
    userdata: {}, // 会员信息
    myInfoUrl:'',// 个人信息页跳转地址
  },

  // 获取会员信息
  getUserMallCard: function () {
    var self = this
    if (!common.isLogin()) {
      return
    }
    let postData = {
      MallId: getApp().globalData.mallId,
    }
    common.invokeAPI(`${self.domain}api/user/user/GetUserAndMallCard`, postData, {
      successCallback: function (res) {
        if (res.d) {
          var result = res.d
          let imgUserCard = result.CardPhoto

          if (!common.isNullOrEmpty(imgUserCard)) {
            imgUserCard = common.formatImgUrl(imgUserCard, 550, 344, 0, 100, '_raw')
          } else {
            imgUserCard = common.formatImgUrl('sp_mall/58/z7/h2/b5-9d74-40b9-9858-72ea5207ce03.jpg', 550, 344, 0, 100, '_raw')
          }
          result.imgUserCard = imgUserCard     
          self.setData({
            userdata: result,
          })
        }
      },
    })
  },

  // 二维码弹框
  codeclick () {
    this.setData({
      isshowcode: true,
    })
  },
  hidecode () {
    this.setData({
      isshowcode: false,
    })
  },
  // 展示二维码
  getcodeimg: function (e) {
    let self = this
    var postData = {
      MallId: getApp().globalData.mallId,
    }
    common.invokeAPI(`${self.domain}api/user/MallCard/Get`, postData, {
      successCallback: function (res) {
        let data = res.d
        if (data != null) {
          if (!common.isNullOrEmpty(data.QrCode)) {
            self.data.userdata.qrCodeUrl = `${self.domain}a/home/${getApp().globalData.mallId}/service/CreateQrCode?code=${data.qrCode}&w=440&h=440`
          }
          self.setData({
            userdata: self.data.userdata,
          })
        }
      },
    })
  },

  // 刷新会员卡信息
  refreshMember: function () {
    var that =this
    let ref = that.data.ref
    if (ref) {
      that.setData({
        ref: false,
      })
      var postData = {
        MallId: getApp().globalData.mallId,
        ISRealBonus: true,
      }
      common.invokeAPI(`${that.domain}api/user/user/GetMallCard`, postData, {
        successCallback: function (res) {
          let title = res.d.CardTitle
          let bonus = res.d.Bonus
          let pageJson = that.data.pageJson
          if (pageJson != null) {
            for (var item in pageJson) {
              if (pageJson[item] && (pageJson[item].PageAsse == 101 || pageJson[item].PageAsse == 102)) {
                pageJson[item].UserInfo.Bonus = bonus
                pageJson[item].UserInfo.CardTitle = title
              }
            }
            that.setData({
              pageJson: pageJson,
            })
          }
          that.getUserMallCard(true)
        },
        errorCallback: function (res) {
          console.log(`errorCallback = ${JSON.stringify(res)}`)
        },
      })

    } else {
      wx.showModal({
        content: '请稍后再试',
      })
    }
    setTimeout(function () {
      that.setData({
        ref: true,
      })
    }, 10000)
  },

  getconsumeHistoryList: function () {
    let over = this.data.over
    if (over) { return }
    this.setData({ loading: true })
    let pageIndex = this.data.pageIndex
    let pageSize = this.data.pageSize
    let consumeHistoryList = this.data.consumeHistoryList
    let loadText = this.data.loadText
    let hasLoadingText = this.data.hasLoadingText
    let hasNoDataText = this.data.hasNoDataText
    let that = this
    var requestData = { MallID: app.globalData.mallId, PageIndex: pageIndex, PageSize: pageSize }
    common.invokeAPI(`${that.domain}api/custom/Point/QueryConsumeList`, requestData, {
      successCallback: function (res) {
        var result = res.d
        that.setData({
          phoneNumber: result.TelPhone,
          totalBonus: result.Bonus,
        })
        if (result.consumeHistoryList.length < pageSize) {
          over = true
          loadText = '以上为全部'
          hasLoadingText = true
          that.setData({
            over: over,
            loadText: loadText,
            hasLoadingText: hasLoadingText,
            hasNoDataText: false,
          })
          if (result.consumeHistoryList.length == 0) {
            if (pageIndex == 1) {
              hasLoadingText = false
              hasNoDataText = true
              that.setData({
                hasNoDataText: hasNoDataText,
                hasLoadingText: hasLoadingText,
              })
            }
            return
          }
        }
        pageIndex += 1
        for (var i in result.consumeHistoryList) {
          let data = `ShopName=${encodeURIComponent(result.consumeHistoryList[i].ShopName)
             }&TradeTime=${encodeURIComponent(result.consumeHistoryList[i].TradeTime)
             }&Amount=${common.isNullOrEmpty(result.consumeHistoryList[i].Amount)}`
          result.consumeHistoryList[i].url = `${that.domain}a/user/${app.globalData.mallId}/point/listDetails?${data}`
          consumeHistoryList.push(result.consumeHistoryList[i])
        }
        that.setData({
          consumeHistoryList: consumeHistoryList,
          loading: false,
          pageIndex: pageIndex,
        })
      }, errorCallback: function (res) {
        wx.showToast({ icon: 'none', duration: 2000, title: res.e ? res.e : res.errMsg })
      },
    })
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.getUserMallCard()
    this.getconsumeHistoryList()
    this.getcodeimg()// 获取二维码
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {

  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {

  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {

  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {

  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () {

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {
    let loading = this.data.loading
    if (loading) { return }
    this.getconsumeHistoryList()
  },

  /**
   * 用户点击右上角分享
   */
  onShareAppMessage: function () {

  },
}))

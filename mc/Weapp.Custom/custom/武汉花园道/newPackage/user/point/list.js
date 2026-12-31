const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

const app = getApp()
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    bonusHistoryList: [],
    pageIndex: 1,
    pageSize: 10,
    over: false,
    loading: false,
    hasLoadingText: false,
    hasNoDataText: false,
    loadText: '',
    expiredBounsTips: '',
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
          let TotalBonus = result.Bonus
          if (!common.isNullOrEmpty(imgUserCard)) {
            imgUserCard = common.formatImgUrl(imgUserCard, 550, 344, 0, 100, '_raw')
          } else {
            imgUserCard = common.formatImgUrl('sp_mall/58/z7/h2/b5-9d74-40b9-9858-72ea5207ce03.jpg', 550, 344, 0, 100, '_raw')
          }
          result.TotalBonus = common.numSeparateFormat(TotalBonus)
          result.imgUserCard = imgUserCard     
          self.setData({
            userdata: result,
          })
        }
      },
    })
  },

  getBonusTips: function (){
    var requestData = { MallID: app.globalData.mallId }
    let that = this
    common.invokeAPI(`${api.ApiRootUrl_User}Bonus/GetUserExpiredBonus`, requestData, {
      successCallback: function (res) {
        if (res != null && res != '' && res.d != null && res.d != '' && !common.isNullOrEmpty(res.d.ExpiredBounsTips)) {
          that.setData({
            expiredBounsTips: res.d.ExpiredBounsTips,
          })
        }
      },
    })
  },
  getBonusHistoryList: function () {
    let over = this.data.over
    if (over) { return }
    this.setData({ loading: true })
    let pageIndex = this.data.pageIndex
    let pageSize = this.data.pageSize
    let bonusHistoryList = this.data.bonusHistoryList
    let loadText = this.data.loadText
    let hasLoadingText = this.data.hasLoadingText
    let hasNoDataText = this.data.hasNoDataText
    let that = this
    var requestData = { MallID: app.globalData.mallId, PageIndex: pageIndex, PageSize: pageSize }
    common.invokeAPI(`${api.ApiRootUrl_User}Bonus/GetBonusHistoryList`, requestData, {
      successCallback: function (res) {
        var result = res.d
        that.setData({
          phoneNumber: result.TelPhone,
          totalBonus: result.TotalBonusStr,
        })
        if (result.GetBonusHistoryList.length < pageSize) {
          over = true
          loadText = '以上为全部'
          hasLoadingText = true
          that.setData({
            over: over,
            loadText: loadText,
            hasLoadingText: hasLoadingText,
            hasNoDataText: false,
          })
          if (result.GetBonusHistoryList.length == 0) {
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
        for (var i in result.GetBonusHistoryList) {
          let desc = result.GetBonusHistoryList[i].Desc ? result.GetBonusHistoryList[i].Desc : result.GetBonusHistoryList[i].BonusType
          let TotalAmount = common.isNullOrEmpty(result.GetBonusHistoryList[i].TotalAmount) ? '' : encodeURIComponent(result.GetBonusHistoryList[i].TotalAmount)
          let PromotionAmount = common.isNullOrEmpty(result.GetBonusHistoryList[i].PromotionAmount) ? '' : encodeURIComponent(result.GetBonusHistoryList[i].PromotionAmount)
          let ConsumeSkuList = common.isNullOrEmpty(result.GetBonusHistoryList[i].ConsumeSkuList) ? '' : JSON.stringify(result.GetBonusHistoryList[i].ConsumeSkuList)
          let data = `BonusType=${encodeURIComponent(result.GetBonusHistoryList[i].BonusType)
             }&BonusTime=${encodeURIComponent(result.GetBonusHistoryList[i].BonusTime)
             }&Bonus=${encodeURIComponent(result.GetBonusHistoryList[i].Bonus)
             }&Desc=${encodeURIComponent(desc)
             }&Remark1=${encodeURIComponent(result.GetBonusHistoryList[i].Remark1)
             }&Remark2=${encodeURIComponent(result.GetBonusHistoryList[i].Remark2)
             }&Remark3=${encodeURIComponent(result.GetBonusHistoryList[i].Remark3)
             }&Remark4=${encodeURIComponent(result.GetBonusHistoryList[i].Remark4)
             }&MallName=${encodeURIComponent(result.GetBonusHistoryList[i].MallName)
             }&TotalAmount=${TotalAmount
             }&PromotionAmount=${PromotionAmount
             }&ConsumeSkuList=${ConsumeSkuList}`
          result.GetBonusHistoryList[i].url = `${that.domain}a/user/${app.globalData.mallId}/point/listDetails?${data}`
          bonusHistoryList.push(result.GetBonusHistoryList[i])
        }
        that.setData({
          bonusHistoryList: bonusHistoryList,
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
    this.getBonusTips()
    this.getBonusHistoryList()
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
    this.getBonusHistoryList()
  },

  /**
   * 用户点击右上角分享
   */
  onShareAppMessage: function () {

  },
}))

// views/point/list/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

const app = getApp()

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      expiredBounsTips: '',
      totalBonus: '',
      phoneNumber: '',
      bonusHistoryList: [],
      pageIndex: 1,
      pageSize: 10,
      over: false,
      loading: false,
      hasLoadingText: false,
      hasNoDataText: false,
      loadText: '',
      cardImgUrl: '', // 卡样
      mallinfo: '',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.checkOBC()
      this.setData({ jifen: getApp().globalData.jifen })
    },

    checkOBC () {
      var requestData = { MallID: app.globalData.mallId }
      common.invokeAPI(`${api.ApiRootUrl_User}user/GetMallCard`, requestData, {
        successCallback:(res)=> {
          this.getBonusTips()
          this.getBonusHistoryList()
          // 根据等级展示不同卡样
          let result = res.d
          if (result.CardLevel == 1) {
            result.cardImgUrl = 'https://i1.mallcoo.cn/sp_mall/7cg5qe0b-4c92-4dc0-ad78-21e727e20c62.png'
          } else if (result.CardLevel == 2) {
            result.cardImgUrl = 'https://i1.mallcoo.cn/sp_mall/78g0q6c0-7a63-4152-9dd3-c44e6be41a8b.png'
          } else if (result.CardLevel == 3) {
            result.cardImgUrl = 'https://i1.mallcoo.cn/sp_mall/7cgfq50d-bcf9-440e-8096-b3a55d1468d7.png'
          } else if (result.CardLevel == 4) {
            result.cardImgUrl = 'https://i1.mallcoo.cn/sp_mall/72g9qd67-78b1-4c05-b44c-1814d70b949b.png'
          } else {
            result.cardImgUrl = 'https://i1.mallcoo.cn/sp_mall/7ag7q8b3-8495-4a97-9f3a-e097c279f0d4.png'
          }
          this.setData({
            mallinfo:result,
          })
        },
        errorCallback:(res)=> {
          var redirect = `${this.domain}a/user/${app.globalData.mallId}/Point/List`
          var obcUrl = `${this.domain}a/user/${app.globalData.mallId}/obc?redirectUrl=${encodeURIComponent(redirect)}`
          common.goRoutePage(obcUrl, 'redirectTo')
        },
      })
    },

    getBonusTips: function () {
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
      if (over) {
        return
      }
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
            loadText = '' // "以上为全部"不要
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
            let TotalAmount = common.isNullOrEmpty(result.GetBonusHistoryList[i].TotalAmount)
              ? ''
              : encodeURIComponent(result.GetBonusHistoryList[i].TotalAmount)
            let PromotionAmount = common.isNullOrEmpty(result.GetBonusHistoryList[i].PromotionAmount)
              ? ''
              : encodeURIComponent(result.GetBonusHistoryList[i].PromotionAmount)
            let ConsumeSkuList = common.isNullOrEmpty(result.GetBonusHistoryList[i].ConsumeSkuList)
              ? ''
              : JSON.stringify(result.GetBonusHistoryList[i].ConsumeSkuList)
            let data =
              `BonusType=${ 
              encodeURIComponent(result.GetBonusHistoryList[i].BonusType) 
              }&BonusTime=${ 
              encodeURIComponent(result.GetBonusHistoryList[i].BonusTime) 
              }&Bonus=${ 
              encodeURIComponent(result.GetBonusHistoryList[i].Bonus) 
              }&Desc=${ 
              encodeURIComponent(desc) 
              }&Remark1=${ 
              encodeURIComponent(result.GetBonusHistoryList[i].Remark1) 
              }&Remark2=${ 
              encodeURIComponent(result.GetBonusHistoryList[i].Remark2) 
              }&Remark3=${ 
              encodeURIComponent(result.GetBonusHistoryList[i].Remark3) 
              }&Remark4=${ 
              encodeURIComponent(result.GetBonusHistoryList[i].Remark4) 
              }&MallName=${ 
              encodeURIComponent(result.GetBonusHistoryList[i].MallName) 
              }&TotalAmount=${ 
              TotalAmount 
              }&PromotionAmount=${ 
              PromotionAmount 
              }&ConsumeSkuList=${ 
              ConsumeSkuList}`
            result.GetBonusHistoryList[i].url = `${that.domain}a/user/${app.globalData.mallId}/point/listDetails?${data}`
            bonusHistoryList.push(result.GetBonusHistoryList[i])
          }
          that.setData({
            bonusHistoryList: bonusHistoryList,
            loading: false,
            pageIndex: pageIndex,
          })
        },
        errorCallback: function (res) {
          wx.showToast({ icon: 'none', duration: 2000, title: res.e ? res.e : res.errMsg })
        },
      })
    },

    call: function () {
      if (!this.data.phoneNumber) return
      wx.makePhoneCall({
        phoneNumber: this.data.phoneNumber,
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {
      let loading = this.data.loading
      if (loading) {
        return
      }
      this.getBonusHistoryList()
    },
  })
)

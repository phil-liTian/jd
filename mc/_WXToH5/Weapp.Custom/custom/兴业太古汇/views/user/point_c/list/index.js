// views/point/list/index.js
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
const { queryClearBonus } = require('../../../../extra/apis/home/index')
const { getMallExtentionConfig } = require('../../../../extra/apis/common')

const app = getApp()

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      showClearBonusTips: '',
      clearBonusTips: '您有bonus积分将于time到期，请尽快使用',
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      expiredBounsTips: '',
      totalBonus: '0',
      phoneNumber: '',
      bonusHistoryList: [],
      pageIndex: 1,
      pageSize: 10,
      over: false,
      loading: false,
      hasLoadingText: false,
      hasNoDataText: false,
      loadText: '',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function() {
      this.checkOBC()
      this.setData({ jifen: getApp().globalData.jifen })
    },

    getBonusResetTips() {
      getMallExtentionConfig({
        ConfigKey: 'XYTGH_jifenClearConfig',
      }).then(res2 => {
        if (!res2.d) {
          return
        }
        queryClearBonus({
          UID: common.getUid(),
        }).then(res1 => {
          if (res1?.d) {
            let { ConfigValue } = res2.d
            ConfigValue = JSON.parse(ConfigValue)
            if (ConfigValue.switch) {
              const expiredTime = res1.d.expiredTime
                ? new Date(new Date(res1.d.expiredTime.replace(/-/g, '/')).getTime() + 24 * 60 * 60 * 1000)
                : new Date(String(new Date().getFullYear() + 1))
              const year = expiredTime.getFullYear()
              const month = expiredTime.getMonth() + 1
              const date = expiredTime.getDate()

              this.setData({
                showClearBonusTips: Boolean(+res1?.d?.point),
                clearBonusTips: ConfigValue.tips.replace('bonus', res1?.d?.point).replace(
                  'time',
                  ConfigValue.timeFormat
                    .replace('YYYY', year)
                    .replace('MM', month)
                    .replace('DD', date),
                ),
              })
            }
          }
        })
      })
    },
    checkOBC: function() {
      var requestData = { MallID: getApp().globalData.mallId }
      let that = this
      common.invokeAPI(api.ApiRootUrl_User + 'user/GetMallCard', requestData, {
        successCallback: function(res) {
          that.getBonusTips()
          that.getBonusHistoryList()
        },
        errorCallback: function(res) {
          var redirect = that.domain + 'a/user/' + getApp().globalData.mallId + '/Point/List'
          var obcUrl = that.domain + 'a/user/' + getApp().globalData.mallId + '/obc?redirectUrl=' + encodeURIComponent(redirect)
          common.goRoutePage(obcUrl, 'redirectTo')
        },
      })
    },

    getBonusTips: function() {
      var requestData = { MallID: getApp().globalData.mallId }
      let that = this
      common.invokeAPI(api.ApiRootUrl_User + 'Bonus/GetUserExpiredBonus', requestData, {
        successCallback: function(res) {
          if (res != null && res != '' && res.d != null && res.d != '' && !common.isNullOrEmpty(res.d.ExpiredBounsTips)) {
            that.setData({
              expiredBounsTips: res.d.ExpiredBounsTips,
            })
          }
        },
      })
    },

    getBonusHistoryList: function() {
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
      var requestData = { MallID: getApp().globalData.mallId, PageIndex: pageIndex, PageSize: pageSize }
      common.invokeAPI(api.ApiRootUrl_User + 'Bonus/GetBonusHistoryList', requestData, {
        successCallback: function(res) {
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
              'BonusType=' +
              encodeURIComponent(result.GetBonusHistoryList[i].BonusType) +
              '&BonusTime=' +
              encodeURIComponent(result.GetBonusHistoryList[i].BonusTime) +
              '&Bonus=' +
              encodeURIComponent(result.GetBonusHistoryList[i].Bonus) +
              '&Desc=' +
              encodeURIComponent(desc) +
              '&Remark1=' +
              encodeURIComponent(result.GetBonusHistoryList[i].Remark1) +
              '&Remark2=' +
              encodeURIComponent(result.GetBonusHistoryList[i].Remark2) +
              '&Remark3=' +
              encodeURIComponent(result.GetBonusHistoryList[i].Remark3) +
              '&Remark4=' +
              encodeURIComponent(result.GetBonusHistoryList[i].Remark4) +
              '&MallName=' +
              encodeURIComponent(result.GetBonusHistoryList[i].MallName) +
              '&TotalAmount=' +
              TotalAmount +
              '&PromotionAmount=' +
              PromotionAmount +
              '&ConsumeSkuList=' +
              ConsumeSkuList
            result.GetBonusHistoryList[i].url = that.domain + 'a/user/' + getApp().globalData.mallId + '/point/listDetails?' + data
            bonusHistoryList.push(result.GetBonusHistoryList[i])
          }
          that.setData({
            bonusHistoryList: bonusHistoryList,
            loading: false,
            pageIndex: pageIndex,
          })
        },
        errorCallback: function(res) {
          wx.showToast({ icon: 'none', duration: 2000, title: res.e ? res.e : res.errMsg })
        },
      })
    },

    call: function() {
      if (!this.data.phoneNumber) return
      wx.makePhoneCall({
        phoneNumber: this.data.phoneNumber,
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      this.getBonusResetTips()
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {
      let loading = this.data.loading
      if (loading) {
        return
      }
      this.getBonusHistoryList()
    },
  }),
)

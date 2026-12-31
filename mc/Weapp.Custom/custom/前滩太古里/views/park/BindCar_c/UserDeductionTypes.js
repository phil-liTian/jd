var util = require('../utils/util.js')
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const app = getApp()
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      headTitle: '使用优惠',
      //车场权益
      deductionList: [],
      deduContent: '',
      //埋点信息
      _st_data: {
        _cp: 'BindCar/UserDeductionTypes',
        _tit: '使用优惠',
      },
      shareData: {
        ShareTitle: '使用优惠',
      },
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      if (!this.options.parkType) {
        this.options.parkType = 0
      }
      this.setData({
        mallID: getApp().globalData.mallId,
        pid: options.pid || 0,
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},
    //获取车场配置的权益
    getOfflineDeductionTypes: function() {
      const self = this

      util
        .invokeAPI_Util(util.apiPrefix('/BindCar/GetOfflineOrderRecord'), { MallID: self.data.mallID, parkType: self.options.parkType })
        .then(res => {
          let result = res.d
          return result
        })
        .then(res => {
          self.getUserDeductionTypes(res)
        })
        .catch(res => {
          wx.showToast({
            icon: 'none',
            title: '获取车场权益失败',
          })
        })
    },
    //获取用户选择的权益
    getUserDeductionTypes: function(offlineDeduTypes) {
      let self = this
      util
        .invokeAPI_Util(util.apiPrefix('/BindCar/GetUserDeductionTypes'), { MallID: self.data.mallID })
        .then(res => {
          let result = res.d
          //result = { AllowOrderRecord:[3,4]};
          if (offlineDeduTypes != null) {
            let list = []
            let offlineOrderRecords = offlineDeduTypes.OfflineOrderRecord
            if (offlineOrderRecords != null) {
              for (let i = 0; i < offlineOrderRecords.length; i++) {
                let isSelect = false
                if (result != null && result.AllowOrderRecord != null && result.AllowOrderRecord.length > 0) {
                  var index = result.AllowOrderRecord.findIndex(x => x == offlineOrderRecords[i])
                  if (index > -1) {
                    isSelect = true
                  }
                } else {
                  isSelect = false
                }
                list.push({
                  deductionType: offlineOrderRecords[i],
                  deductionTypeString: offlineDeduTypes.OrderRecordName[offlineOrderRecords[i]],
                  isSelect: isSelect,
                })
              }
            }
            self.setData({
              deductionList: list,
              deduContent: offlineDeduTypes.DeduContent,
            })

            console.log('deductionList1:')
          }
        })
        .catch(res => {
          wx.showToast({
            icon: 'none',
            title: '获取用户权益失败',
          })
        })
    },
    //保存用户权益
    bindUserDeductionTypes: function() {
      let self = this

      if (self.data.loading) {
        return
      }

      let list = self.data.deductionList
      let deduTypes = []
      for (let i = 0; i < list.length; i++) {
        if (list[i].isSelect) {
          deduTypes.push(list[i].deductionType)
        }
      }

      var postData = {
        MallID: self.data.mallID,
        AllowDeductionTypes: JSON.stringify(deduTypes),
        parkType: self.options.parkType,
      }

      self.setData({ loading: true })
      util.invokeAPI_Util(util.apiPrefix('/BindCar/BindUserDeductionTypesV3'), postData).then(res => {
        self.setData({ loading: false })

        if (res.m == 1) {
          self.gotoBack()
        }
      })
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      const curHandle = this
      curHandle.getOfflineDeductionTypes()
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
    onReachBottom: function() {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage() {
      let shareUrl = this.shareUrl
      return {
        path: `${shareUrl.includes('?') ? shareUrl + '&' : shareUrl + '?'}parkType=${this.options.parkType}`,
      }
    },
    onShareTimeline: function() {
      return {
        title: this.data.shareData.ShareTitle,
      }
    },
    selectDiscount: function(e) {
      var deductionList = this.data.deductionList
      var index = e.currentTarget.dataset.index
      deductionList[index].isSelect = !deductionList[index].isSelect
      this.setData({
        deductionList: deductionList,
      })
    },
  }),
)

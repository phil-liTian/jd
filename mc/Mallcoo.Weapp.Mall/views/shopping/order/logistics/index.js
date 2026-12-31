const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      Tips: '此笔订单有多条物流信息',
      list: [],
      orderId: '',
      returnOrderId: '', //退款id 查询退款物流时候必填
      selectedID: '',
      expressId: '',
      //content: '沙度飞斧付付付付付付付付付付水电费电话：17525639858 或 021-2563984',
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.setData({
        orderId: options.orderId,
        returnOrderId: common.isNullOrEmpty(options.returnOrderId) ? 0 : options.returnOrderId,
      })
      this.getData()
      //this.filterphone();
    },

    getData() {
      let self = this
      wx.showLoading({
        mask: true,
        title: '加载中...',
      })
      var expressId = common.isNullOrEmpty(self.data.selectedID) ? 0 : self.data.selectedID
      common.invokeAPI(
        api.ApiRootUrl_Shopping +
          'Express/GetExpressFollowByExpressNumber_New?_mid=' +
          getApp().globalData.mallId +
          '&orderId=' +
          self.data.orderId +
          '&returnOrderId=' +
          self.data.returnOrderId +
          '&expressId=' +
          expressId,
        {},
        {
          successCallback: function(res) {
            wx.hideLoading()
            if (res != null && res.m == 1 && res.d != null) {
              var Progress = res.d.ExpressFollowList
              var result = res.d.ExpressInfoList
              result.forEach(function(item) {
                if (res.d.ExpressInfo.ID == item.ID) {
                  item.selected = true
                  item.Progress = Progress
                  if (Progress.length > 0) {
                    Progress[0].IsSign = true
                    item.Progress.forEach(function(item2) {
                      item2.CurrentDay = common.dateFormat(item2.FollowTime, 'MM-dd')
                      item2.CurrentTime = common.dateFormat(item2.FollowTime, 'HH:mm')
                      item2.ExpressContext = item2.ExpressContext.replace(
                        /\b(([1]\d{10}|([\(（]?0[0-9]{2,3}[）\)]?[-]?)?([2-9][0-9]{6,7})+(\-[0-9]{1,4})?))\b/g,
                        '<a href="tel:$1" style="color:#0099FF;padding:0 4rpx;" data-reply-phone="{{$1}}" bindtap="phoneCall">$1</a>'
                      )
                    })
                  }
                } else {
                  item.selected = false
                }
              })
              self.setData({
                list: result,
                //ExpressContext: ExpressContext
              })
            }
          },
          errorCallback: function(err) {
            wx.hideLoading()
          },
        }
      )
    },

    toggleShow(e) {
      let i = e.currentTarget.dataset.index
      if (this.data.list[i].selected) return
      let list = [...this.data.list]
      list.forEach(function(item, index) {
        if (index == i) {
          item.selected = true
        } else {
          item.selected = false
        }
      })
      this.setData({
        selectedID: list[i].ID,
      })
      this.getData()
    },

    handleCopyNumber(e) {
      let number = e.currentTarget.dataset.number
      wx.setClipboardData({
        data: number,
        success: function(res) {
          common.showToast('已复制运单号：' + number)
        },
      })
    },

    //筛选电话号码
    // filterphone() {
    //   var temp = this.data.content.replace(/(([1]\d{10}|([\(（]?0[0-9]{2,3}[）\)]?[-]?)?([2-9][0-9]{6,7})+(\-[0-9]{1,4})?))/g, '<a href="tel:$1" style="color:#0099FF;padding:0 4rpx;" data-reply-phone="{{$1}}" bindtap="phoneCall">$1</a>')
    //   this.setData({
    //     content: temp
    //   })
    // },
    phoneCall: function(e) {
      wx.makePhoneCall({
        phoneNumber: e.currentTarget.dataset.replyPhone,
        success: function() {
          console.log('成功拨打电话')
        },
      })
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},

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
  })
)

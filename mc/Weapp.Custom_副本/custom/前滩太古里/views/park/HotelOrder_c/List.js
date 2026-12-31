const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      domain: '',
      parkType: 0,
      pid: -1, //车场id
      headTitle: '缴费记录',
      navigationBarHeight: 64 + 40 + 49, //(getApp().globalData.statusBarHeight + 49+40),
      windowHeight: '',
      pageIndex: 1,
      pageSize: 10,
      hasData: false, //是否有数据
      loadData: true, //是否加载数据，如果已到达尾部，不需要再加载
      loading: false, //加载状态
      loadText: '加载中',
      showLoadText: true,
      orderList: [], //订单列表数据
      isNormal: false,
      invoiceType: 0,
      //埋点信息
      _st_data: {
        _cp: 'wsk_custom/hotelOrder/List',
        _tit: '缴费记录',
      },
      shareData: {
        ShareTitle: '缴费记录',
      },
      menuBottom: 'bottom:49px;',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      if (!this.options.parkType) {
        this.options.parkType = 1
      }
      const { mallId: mallID, domain } = getApp().globalData
      var self = this
      self.setData({
        mallID,
        domain,
        pid: options.pid || 0,
        isIphoneX: getApp().globalData.isIphoneX,
        parkType: self.options.parkType,
      })
      self.getInvocieSet()
    },
    //查询列表
    getList: function() {
      let self = this
      if (!self.data.loadData) {
        return
      }
      var postData = {
        mallID: getApp().globalData.mallId,
        pageIndex: self.data.pageIndex,
        parkType: self.options.parkType,
        pageSize: self.data.pageSize,
        uuid: common.getLigthUID(),
        invoiceStatus: 1,
      }

      self.setData({
        loading: true,
      })

      const api = getApp().globalData.domain + 'api/taikooli/ParkOrder/ParkOrderList'
      common.invokeAPI(api, postData, {
        successCallback: res => {
          self.setData({
            loading: false,
          })

          let result = res.d

          var _pageIndex = self.data.pageIndex
          //没有数据
          if (result == null || result.length == 0) {
            self.setData({
              isNormal: true,
              loadData: false,
              loadText: '以上为全部',
              showLoadText: false,
            })
          } else {
            for (let i = 0; i < result.length; i++) {
              if (result[i].payTime) {
                result[i].payTime = common.dateFormat(result[i].payTime, 'yyyy-MM-dd HH:mm')
              }
            }
            console.log(result)
            var list = self.data.orderList.concat(result)
            if (result.length < self.data.pageSize) {
              self.setData({
                isNormal: true,
                hasData: true,
                orderList: list,
                loadData: false,
                loadText: '以上为全部',
              })
            } else {
              self.setData({
                isNormal: true,
                hasData: true,
                orderList: list,
                pageIndex: ++_pageIndex,
                //loadText: "点击查看18年9月-18年11月缴费记录",
              })
            }
          }
        },
        errorCallback: err => {
          wx.showToast({
            icon: 'none',
            title: '加载失败',
          })
          self.setData({
            loading: false,
          })
        },
      })
    },
    getMore: function() {
      //wx.stopPullDownRefresh();
      if (!this.data.loading) {
        this.getList()
      }
    },
    //重置变量
    reset: function() {},
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {
      let that = this
      this.parkMenu = this.selectComponent('#parkMenu')
      setTimeout(() => {
        this.parkMenu
          .createSelectorQuery()
          .select('.global_nav')
          .boundingClientRect(rect => {
            console.log('rect', rect)
            if (rect != null && rect.height > 49) {
              that.setData({
                menuBottom: 'bottom:' + rect.height + 'px;',
              })
            }
          })
          .exec()
      }, 800)
      //this.getList();
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      // let token = common.getAuthToken();
      // this.data.IsLogin = !(token == undefined || token == null || String.prototype.trim.call(token) === "");
      // if (!this.data.IsLogin) {
      //   this.gotoLogin();
      //   return;
      // }
      this.getList()
    },
    getInvocieSet() {
      const self = this
      const postData = {
        mallID: getApp().globalData.mallId,
        uuid: common.getLigthUID(),
        parkType: self.options.parkType,
      }

      const api = getApp().globalData.domain + 'api/taikooli/Invoice/InvoiceSet'
      common.invokeAPI(api, postData, {
        successCallback: res => {
          self.setData({
            invoiceType: res.m,
          })
        },
        errorCallback: err => {
          self.setData({
            invoiceType: err.m,
          })
        },
      })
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
      this.getMore()
    },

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
  }),
)

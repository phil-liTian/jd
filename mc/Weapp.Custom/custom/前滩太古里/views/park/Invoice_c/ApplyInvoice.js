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
      headTitle: '申请开票',
      orderList: [],
      pageIndex: 1,
      pageSize: 10,
      isNormal: false,
      hasData: false, //是否有数据
      loadData: true, //是否加载数据，如果已到达尾部，不需要再加载
      loading: false, //加载状态
      loadText: '加载中',
      showLoadText: true,
      btnEnable: false, //按钮状态
      isCheckAll: false, //是否选中全部
      totalAmount: 0, //合计金额
      isShow_modal: false,
      content_modal: '',
      //埋点信息
      _st_data: {
        _cp: 'invoice/Applyinvoice',
        _tit: '申请开票',
      },
      isParkInvoice: false, //是否分车场开票
      curParkID: 0,
      hasCheckedCount: 0,
      IsPark: 0,
      shareData: {
        ShareTitle: '申请开票',
      },
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      if (!this.options.parkType) {
        this.options.parkType = 0
      }
      var self = this
      self.setData({
        mallID: getApp().globalData.mallId,
        pid: options.pid || 0,
      })

      //获取页面高度用于scroll分页加载
      // wx.getSystemInfo({
      //   success: function (res) {
      //     self.setData({
      //       windowHeight: res.windowHeight - self.data.navigationBarHeight
      //     })
      //   },
      // })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},
    //查询列表
    getList: function() {
      let self = this
      if (!self.data.loadData) {
        return
      }
      var postData = {
        mallID: self.data.mallID,
        pageIndex: self.data.pageIndex,
        pageSize: self.data.pageSize,
        uuid: common.getLigthUID(),
        parkType: self.options.parkType,
        invoiceStatus: 0,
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
          if (_pageIndex == 1 && (result == null || result.length == 0)) {
            self.setData({
              isNormal: true,
              loadData: false,
              hasData: false,
              showLoadText: false,
            })
          } else if (result == null || result.length == 0) {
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
    //获取更多
    getMore: function() {
      //wx.stopPullDownRefresh();
      if (!this.data.loading) {
        this.getList()
      }
    },
    //单选
    checkOne: function(e) {
      let self = this
      if (self.data.isClickOne) {
        return
      }
      self.data.isClickOne = true
      let list = self.data.orderList
      let total = self.data.totalAmount

      var order = list.find(function(item, index, arr) {
        return item.orderID == e.currentTarget.dataset.id
      })
      // if (self.data.isParkInvoice) {
      //   if (self.data.curParkID == 0) {
      //     self.data.curParkID = order.ParkID
      //     list.forEach((item) => {
      //       item.disabled = item.ParkID != self.data.curParkID
      //     })
      //   }
      //   if(self.data.curParkID != order.ParkID) {
      //     self.data.isClickOne = false
      //     return
      //   }
      // }
      // if(order.disabled){
      //   self.data.isClickOne = false
      //   return;
      // }
      if (!order.isChecked) {
        total += order.needPayAmount - 0
        self.data.hasCheckedCount++
      } else {
        total -= order.needPayAmount - 0
        self.data.hasCheckedCount--
      }
      order.isChecked = !order.isChecked
      // if(self.data.isParkInvoice && self.data.hasCheckedCount == 0) {
      //   self.data.curParkID = 0
      //   list.forEach((item) => {
      //     item.disabled = false
      //   })
      // }
      let allCheck = order.isChecked
      if (allCheck) {
        let len = list.filter(i => {
          return !i.isChecked
        }).length
        allCheck = len == 0
      }
      self.setData({
        isCheckAll: allCheck,
        orderList: list,
        btnEnable: total > 0,
        totalAmount: util.signFigures(total),
      })
      self.data.isClickOne = false
    },
    //全选
    checkAll: function() {
      let self = this
      if (self.isParkInvoice) {
        return
      }
      let list = self.data.orderList
      let checkAll = self.data.isCheckAll
      let total = 0
      for (let i = 0; i < list.length; i++) {
        //checkItems.push(i)
        // if (list[i].disabled) {
        //   continue;
        // }
        list[i].isChecked = !checkAll
        if (!checkAll) total += list[i].needPayAmount - 0
      }

      self.setData({
        isCheckAll: !checkAll,
        orderList: list,
        btnEnable: total > 0,
        totalAmount: util.signFigures(total),
      })
    },
    //确认开票-电子发票
    confirmApply: function() {
      let self = this

      if (self.data.loading) {
        return
      }
      self.setData({
        loading: true,
      })
      let list = self.data.orderList
      let orderIds = []
      for (let i = 0; i < list.length; i++) {
        if (list[i].isChecked) {
          orderIds.push(list[i].orderID)
        }
      }
      if (orderIds.length == 0) {
        return
      }

      const postData = {
        parkType: self.options.parkType,
        mallID: self.data.mallID,
        orderIDs: orderIds,
        returnUrl: `${self.data.mDomain}/${self.data.mallID}/Order/List?pid=${self.data.pid}&parkType=${self.options.parkType}`,
        uuid: common.getLigthUID(),
      }
      const api = getApp().globalData.domain + 'api/taikooli/Invoice/InvoiceApply'
      common.invokeAPI(api, postData, {
        successCallback: res => {
          self.setData({
            loading: false,
          })
          if (res != null && res.d != null) {
            let data = res.d
            if (res.m != 1) {
              self.setData({
                isShow_modal: true,
                content_modal: res.e || '',
              })
              return
            }
            if (!common.isNullOrEmpty(data.returnUrl)) {
              util.newGoToPage(data.returnUrl)
              return
            } else if (!common.isNullOrEmpty(data.invoiceOrderNo)) {
              util.newGoToPage(
                self.data.siteDomain_invoiceCenter + '/' + self.data.mallID + `/Invoice/Apply?parkType=${self.options.parkType}&orderno=` + data.invoiceOrderNo,
              )
              return
            }
          }
        },
        errorCallback: err => {
          self.setData({
            loading: false,
          })
          if (err.m != undefined && err.m != null) {
            self.setData({
              isShow_modal: true,
              content_modal: err.e || '',
            })
            return
          }
          wx.showToast({
            icon: 'none',
            title: '开票失败',
          })
        },
      })

      // util.invokeAPI_Util(util.apiPrefix("/Invoice/ApplyIC"), postData).then(res => {
      //   self.setData({
      //     loading: false,
      //   })
      //   if(res != null && res.d != null){
      //     let data = res.d
      //     if(res.m != 1){
      //         self.setData({
      //           isShow_modal: true,
      //           content_modal: res.e || ''
      //         })
      //         return;
      //     }
      //     if (!common.isNullOrEmpty(data.ReturnUrl)){
      //       util.newGoToPage(data.ReturnUrl);
      //       return;
      //     }
      //     else if (!common.isNullOrEmpty(data.InvoiceOrderNo)){
      //       util.newGoToPage(self.data.siteDomain_invoiceCenter + '/' + self.data.mallID +"/Invoice/Apply?orderno="+ data.InvoiceOrderNo);
      //       return;
      //     }
      //   }
      // }).catch(res => {
      //   self.setData({
      //     loading: false,
      //   })
      //   if (res.m != undefined && res.m != null) {
      //     self.setData({
      //       isShow_modal: true,
      //       content_modal: res.e || ''
      //     })
      //     return;
      //   }
      //   wx.showToast({
      //     icon: 'none',
      //     title: '开票失败'
      //   })
      // });
    },
    getInvocieSet() {
      let self = this
      var postData = {
        MallID: self.data.mallID,
        parkType: self.options.parkType,
      }

      util.invokeAPI_Util(util.apiPrefix('/Invoice/InvoiceSet'), postData).then(res => {
        console.log(res)
        if (res.m == 1 && res.d != null) {
          let data = res.d
          var IsParkInvoice = data.IsParkInvoice || 0
          self.setData({
            isParkInvoice: IsParkInvoice == 1,
          })
          self.data.IsPark = IsParkInvoice
        }
        self.getList()
      })
    },
    modal_confirm(e) {
      this.setData({
        isShow_modal: false,
      })
    },
    //重置变量
    reset: function() {},
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      this.getInvocieSet()
      this.getList()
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

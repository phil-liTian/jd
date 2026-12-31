const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      PageIndex: 1,
      PageSize: 10,
      orderStatus: '',
      hasNextPage: false,
      tabDatas: [
        {
          name: '全部',
          status: '',
        },
        {
          name: '待提货',
          status: '7',
        },
        {
          name: '待归还',
          status: '8',
        },
        {
          name: '已完成',
          status: '1',
        },
        {
          name: '已关闭',
          status: '2',
        },
      ],
      orderList: [],
      qrcodeModal: false,
      qrcodeImg: '',
      leaseConfig: {},
      showPopup: false,
      intervalStarted: false, //定时器是否开启
      setTimeInterval: '',

      windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44 - 48,
      loading: false, // 上拉加载更多的loading
      refreshLoading: false, // 下拉刷新页面的loading
    },

    initList: function () {
      this.setData({
        refreshLoading: true,
      })
      this._pullRefresh()
      setTimeout(() => {
        this.setData({
          // list: [],
          refreshLoading: false,
        })
      }, 1000)
    },

    _pullRefresh () {
      wx.stopPullDownRefresh()
      // 数据重置
      this.setData({
        orderList: [], 
        PageIndex:1,
      })
      wx.showLoading({
        title: '数据加载中',
        mask: true,
      })
      this._getOrderList()
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      if (this.options.tabStatus) {
        this.setData({
          orderStatus: this.options.tabStatus,
        })
      }
      if (!common.isLogin()) {
        let url = `${this.pageUrl}`
        common.goAuthPageParamter(`_ops_id=${24}&_ops_data=${encodeURIComponent('物品租借')}`, url)
        return
      }
    },
    makePhoneCall () {
      wx.makePhoneCall({
        phoneNumber: this.data.leaseConfig.ServiceTel,
      })
    },
    _getLeaseConfig () {
      const params = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/Lease/LeaseConfig?_type=3`, params, {
        successCallback: res => {
          const leaseConfig = res.d
          this.setData({
            leaseConfig,
          })
        },
      })
    },

    //扫码归还
    scanCode () {
      common.scanQRCode(res => {
        common.checkIntegral(res.result, common)
      })
    },
    //关闭租金说明弹框
    closePopup () {
      this.setData({
        showPopup: false,
        detailDragStyle: '',
      })
    },
    handleSheetTouchStart (e) {
      const touch = e.touches && e.touches[0]
      if (!touch) {
        return
      }
      this.leaseSheetDrag = {
        startY: touch.clientY,
        startTime: Date.now(),
      }
    },
    handleSheetTouchMove (e) {
      const touch = e.touches && e.touches[0]
      const drag = this.leaseSheetDrag
      if (!touch || !drag) {
        return
      }
      const offset = Math.max(0, touch.clientY - drag.startY)
      this.setData({
        detailDragStyle: `transform: translateY(${offset}px); transition: none;`,
      })
    },
    handleSheetTouchEnd (e) {
      const drag = this.leaseSheetDrag
      if (!drag) {
        return
      }
      const touch = e.changedTouches && e.changedTouches[0]
      const offset = touch ? Math.max(0, touch.clientY - drag.startY) : 0
      const duration = Math.max(Date.now() - drag.startTime, 1)
      const shouldClose = offset >= 80 || (offset >= 20 && offset / duration >= 0.5)
      this.leaseSheetDrag = null
      this.setData({
        showPopup: shouldClose ? false : this.data.showPopup,
        detailDragStyle: shouldClose ? '' : 'transform: translateY(0);',
      })
    },
    handleSheetTouchCancel () {
      if (!this.leaseSheetDrag) {
        return
      }
      this.leaseSheetDrag = null
      this.setData({
        detailDragStyle: 'transform: translateY(0);',
      })
    },
    gotoPayPage (e) {
      const { payid, img } = e.currentTarget.dataset
      // 支付明细接口不返回租借物品图片，物品图通过 url 透传给支付明细页展示
      const imgQuery = common.isNullOrEmpty(img) ? '' : `&img=${encodeURIComponent(img)}`
      const url = `${getApp().globalData.domain}a/pay/${getApp().globalData.mallId}/pay/payorder?id=${payid}${imgQuery}`
      common.goRoutePage(url)
    },
    //支付租借费
    gotoPayRent (e) {
      const { orderno, addressid } = e.currentTarget.dataset
      const payUrl = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/Lease/payment?orderno=${orderno}&fid=${addressid}`
      common.goRoutePage(payUrl)
    },
    showQrcode (e) {
      const { orderno, type } = e.currentTarget.dataset
      const qrcodeImg = `${getApp().globalData.domain}a/custom/Common/QrCode?qr=${orderno}`

      // 归还二维码弹框需要实时更新归还状态，开启定时器查询接口
      if (type == 1) {
        this.handleInterval(orderno)
        return
      }

      this.setData({
        qrcodeModal: true,
        qrcodeImg,
        qrpoptype: type,
      })
    },
    //处理定时器
    handleInterval (orderno) {
      if (this.data.intervalStarted) {
        return
      }
      this.setData({
        intervalStarted: true,
      })
      //todo 开启定时器
      this.timeInterval(orderno)
    },
    timeInterval (orderno) {
      var self = this

      var setTimeInterval = setInterval(function () {
        self.orderstatus(orderno)
      }, 1000)
      self.setData({
        setTimeInterval: setTimeInterval,
      })
    },
    hideCode () {
      this.setData({
        qrcodeModal: false,
        intervalStarted: false,
      })
      clearInterval(this.data.setTimeInterval)
    },
    changeStatus (e) {
      const { status } = e.currentTarget.dataset
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      this.data.orderList = []
      this.data.PageIndex = 1
      this.setData({
        orderStatus: status,
      })
      this._getOrderList()
    },
    cancelOrder (e) {
      const { orderno, ustatus } = e.currentTarget.dataset
      this.selectComponent('#cancel-order-dialog').show({
        title: '温馨提示',
        content: '确认取消订单？',
        success: res => {
          if (res.confirm) {
            if (ustatus == 5) {
              //待支付未支付订单
              this._confirmCancelOrder_u(orderno)
            } else {
              this._confirmCancelOrder(orderno)
            }
          }
        },
      })
    },
    _confirmCancelOrder_u (orderno) {
      const params = {
        OrderNo: orderno,
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/Lease/CancelUFOrder`, params, {
        successCallback: res => {
          this.data.PageIndex = 1
          this.data.orderList = []
          this._getOrderList()
        },
        errorCallback: err => {
          common.showToast(err.e || '网络异常！请稍后重试')
        },
      })
    },
    _confirmCancelOrder (orderno) {
      const params = {
        OrderNo: orderno,
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/Lease/cancelOrder`, params, {
        successCallback: res => {
          this.data.PageIndex = 1
          this.data.orderList = []
          this._getOrderList()
        },
        errorCallback: err => {
          common.showToast(err.e || '网络异常！请稍后重试')
        },
      })
    },
    loadMore () {
      const { hasNextPage } = this.data
      if (hasNextPage) {
        this.data.PageIndex++
        this._getOrderList()
      }
    },

    //租借说明
    showAppoint (e) {
      const { id, receiveAddress } = e.currentTarget.dataset
      const params = {
        ID: id,
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/Lease/GetLeaseItemInfo`, params, {
        successCallback: res => {
          let result = res.d
          const selArr = [{ Address: '请选择', AddressId: '' }]
          const StockAddressList = [...selArr, ...res.d.StockAddressList]

          let aValue, aid
          StockAddressList.forEach(function (item, index) {
            if (item.IsDefault == 1) {
              aValue = index
              aid = item.AddressId
            }
          })
          //筛选出当前等级卡样信息
          let curitem = result.CardLevelCostList.filter((item)=>{
            return item.CardID == result.CardTypeID
          })
          let curitem1 = result.CardLevelCostList.filter((item)=>{
            return item.CardID != result.CardTypeID
          })

          // 会员专享数据
          if(!common.isNullOrEmpty(result.MemberCardConfigList)){
            let narr = []
            result.MemberCardConfigList.map((item)=>{
              narr.push(item.Title)
            })
            let str = narr.join('、')
            this.setData({
              vipcards:str,
            })
          }

          this.setData({
            StockAddressList,
            goodsInfo:result,
            cardCur:curitem[0],
            cardlist:curitem1,
          },function (){
            if (aid != null) {
              this.setData({
                addressValue: [aValue],
                addressid: aid,
              })
            }
          }
          )
          const ret = res.d
          const DateLimitType = res.d.DateLimitType
          let returnTimeDesc = ''
          const LeaseDateLimit = ret.LeaseDateLimit
          if (DateLimitType == 2) {
            returnTimeDesc = `最晚归还时间：请于租借后${ret.LeaseTimeLimitEF}小时内归还`
          } else if (DateLimitType == 1) {
            if (LeaseDateLimit == 0) {
              returnTimeDesc = `最晚归还时间：请于当天${ret.LeaseTimeLimit.substring(0, ret.LeaseTimeLimit.lastIndexOf(':'))}前归还`
            } else if (LeaseDateLimit == 1) {
              const time = ret.LeaseTimeLimit.substring(ret.LeaseTimeLimit.lastIndexOf('.') + 1)
              returnTimeDesc = `最晚归还时间：请于次日${time.substring(0, time.lastIndexOf(':'))}前归还`
            } else if (LeaseDateLimit == 2) {
              const time = ret.LeaseTimeLimit.substring(ret.LeaseTimeLimit.lastIndexOf('.') + 1)
              returnTimeDesc = `最晚归还时间：请于第三天${time.substring(0, time.lastIndexOf(':'))}前归还`
            } else if (LeaseDateLimit == 6) {
              const time = ret.LeaseTimeLimit.substring(ret.LeaseTimeLimit.lastIndexOf('.') + 1)
              returnTimeDesc = `最晚归还时间：请于第七天${time.substring(0, time.lastIndexOf(':'))}前归还`
            } else if (LeaseDateLimit == 14) {
              const time = ret.LeaseTimeLimit.substring(ret.LeaseTimeLimit.lastIndexOf('.') + 1)
              returnTimeDesc = `最晚归还时间：请于第十五天${time.substring(0, time.lastIndexOf(':'))}前归还`
            }
          }
          this.setData({
            returnTimeDesc,
          })
        },
      })
      this.setData({
        showPopup: true,
        leaseInfoReceiveAddress: receiveAddress || {},
      })
    },
    // 按订单状态组装状态名、提示文案等展示信息，与订单数据相关的提示差异统一在这里定义
    getOrderStatus (item) {
      let objStatus = ''
      let SnameColor = ''
      let tipColor = ''
      let tipText = ''
      let showbtns = false
      // Status:1 交易成功；2交易关闭；3退款失败；4退款中；5待支付；6已预约；7待提货；8待归还；9待归还超时. UFStatus==5待支付未支付;11 已归还，待支付使用费
      switch (item.Status) {
      case 1:
        objStatus = '交易成功'
        SnameColor = ''
        tipColor = 'fc_default'
        if (Number(item.OverTime) > 0) {
          if (Number(item.Amount) > 0) {
            tipText = '逾期不退押金'
          }
        } else  {
          if (Number(item.Amount) > 0) {
            // 押金为 0 的订单不涉及退押金，不展示「押金已全额退还」
            tipText = '押金已全额退还'
          }
        }
        showbtns = false
        break
      case 2:
        objStatus = '交易关闭'
        SnameColor = ''
        tipColor = 'f_color999'
        tipText = '订单已取消'
        showbtns = false
        break
      case 3:
        objStatus = '退款失败'
        SnameColor = 'f_tipcolor'
        tipColor = 'f_color999'
        tipText = '详情请咨询客服'
        showbtns = true
        break
      case 4:
        objStatus = '退款中'
        SnameColor = 'fc_default'
        tipColor = 'f_color999'
        if (Number(item.Amount) > 0) {
          tipText = '已支付押金将会原路退还'
        }
        showbtns = false
        break
      case 5:
        objStatus = '待支付'
        SnameColor = 'f-blue'
        tipColor = ''
        tipText = ''
        showbtns = true
        break
      case 6:
        objStatus = '已预约'
        SnameColor = 'fc_default'
        tipColor = ''
        tipText = ''
        showbtns = true
        break
      case 7:
        objStatus = '待提货'
        SnameColor = 'f-blue'
        tipColor = ''
        tipText = ''
        showbtns = true
        break
      case 8:
        objStatus = '待归还'
        SnameColor = 'f-blue'
        tipColor = 'f_tipcolor'
        tipText = ''
        showbtns = true
        break
      case 9:
        //已超时
        objStatus = '待归还'
        SnameColor = ''
        tipColor = 'f_tipcolor'
        tipText = ''
        showbtns = true
        break
      case 10:
        objStatus = '物品遗失'
        SnameColor = ''
        tipColor = 'fc_default'
        tipText = '详情请咨询商场客服'
        showbtns = false
        break
      case 11:
        objStatus = '已归还待支付'
        SnameColor = ''
        tipColor = 'f_tipcolor'
        if (Number(item.OverTime) > 0 && Number(item.Amount) > 0) {
          tipText = '逾期不退押金'
        }
        showbtns = true
        break
      }

      var obj = {
        objStatus,
        SnameColor,
        tipColor,
        tipText,
        showbtns,
      }
      return obj
    },

    // 金额展示规则：统一保留两位小数，0 值返回 '0.00'（调用处展示「0.00元」）
    formatMoney (value) {
      // '' / null / 非数值（NaN、undefined）原样返回，不按 0 处理，与 wxml 的 leaseOrderUi.money 口径一致
      if (value === '' || value === null) return value
      const num = Number(value)
      if (num !== num) return value
      return (Math.round(num * 100) / 100).toFixed(2)
    },

    //租借商品订单列表
    _getOrderList () {
      const params = {
        PageIndex: this.data.PageIndex,
        PageSize: this.data.PageSize,
        MallID: getApp().globalData.mallId,
        Status: this.data.orderStatus,
      }

      common.invokeAPI(`${getApp().globalData.domain}api/custom/Lease/LeaseOrders`, params, {
        successCallback: res => {
          wx.hideLoading()
          const list = res.d

          if (list.length < this.data.PageSize) {
            this.setData({
              hasNextPage: false,
            })
          } else {
            this.setData({
              hasNextPage: true,
            })
          }

          const orderList = [...this.data.orderList, ...list]
          for (const item of orderList) {
            item.LImage = common.formatImgUrl(item.LImage, 80, 80, 1, 100, '_raw')
            const statusInfo = this.getOrderStatus(item)
            item.StatusName = statusInfo.objStatus
            item.SnameColor = statusInfo.SnameColor
            item.tipColor = statusInfo.tipColor
            item.tipText = statusInfo.tipText
            item.showbtns = statusInfo.showbtns

            //使用费用
            if (item.UFStatus == 5 || item.Status == 1) {
              //待支付未支付订单
              if (item.UFUseBonus && item.UFAmount) {
                //列表页如果返回金额为负值则隐藏
                item.totalFee = item.UFAmount > 0 ? `${item.UFUseBonus}积分+${this.formatMoney(item.UFAmount)}元` : `${item.UFUseBonus}积分`
              } else if (item.UFUseBonus && !item.UFAmount) {
                item.totalFee = `${item.UFUseBonus}积分`
              } else if (!item.UFUseBonus && item.UFAmount) {
                item.totalFee = `${this.formatMoney(item.UFAmount)}元`
              } else {
                item.totalFee = '0.00元'
              }
            } else {
              if (item.TotalMoney) {
                item.totalFee = `${this.formatMoney(item.TotalMoney)}元`
              } else {
                item.totalFee = '0.00元'
              }
            }

            item.isshowdetail = false
          }
          this.setData({
            orderList,
          })
        },
      })
    },

    //展示使用费用详情
    toggledetail (e) {
      let idx = e.currentTarget.dataset.index
      let fee = e.currentTarget.dataset.fee
      if (fee == '0.00元') return
      let orderList = this.data.orderList
      orderList[idx].isshowdetail = !orderList[idx].isshowdetail
      this.setData({
        orderList,
      })
    },

    //查询订单状态
    orderstatus (orderno) {
      const params = {
        OrderNo: orderno,
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/lease/GetLeaseOrderStatus`, params, {
        successCallback: res => {
          if (res.m == 1 && !common.isNullOrEmpty(res.d)) {
            let result = res.d
            if (result.Status == 11) {
              let payUrl =
                `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/Lease/payment?orderno=${result.OrderNo}&fid=${result.AddressId}`
              common.goRoutePage(payUrl)
            } else if(result.Status == 8 || result.Status == 9){
              const qrcodeImg = `${getApp().globalData.domain}a/custom/Common/QrCode?qr=${orderno}`
              //继续展示弹框
              if(!this.data.qrcodeModal){
                this.setData({
                  qrcodeModal: true,
                  qrcodeImg,
                  qrpoptype: 1,
                })
              }
            } else{
              //猫管家后台如果已经扫了码归还了，则关闭二维码弹框同时刷新页面，计时器关闭
              if(!this.data.qrcodeModal) return
              this.setData({
                qrcodeModal: false,
                orderList:[],
                PageIndex:1,
                intervalStarted: false,
              })
              clearInterval(this.data.setTimeInterval)
              this._getOrderList()
            }
          }
        },
        errorCallback: err => {},
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      this.setData({
        orderList: [],
        PageIndex: 1,
        qrcodeModal: false,
      })
      this._getLeaseConfig()
      this._getOrderList()
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {
      this.setData({
        intervalStarted: false,
      })
      clearInterval(this.data.setTimeInterval)
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      this.setData({
        intervalStarted: false,
      })
      clearInterval(this.data.setTimeInterval)
    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {
      this.loadMore()
    },
  })
)

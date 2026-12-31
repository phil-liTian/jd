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
      pid: -1, // 车场id
      headTitle: '缴费记录',
      navigationBarHeight: 64 + 40 + 49, //(getApp().globalData.statusBarHeight + 49+40),
      windowHeight: '',
      pageIndex: 1,
      pageSize: 10,
      hasData: false, // 是否有数据
      loading: false, // 加载状态
      isOver: false, // 加载结束
      loadText: '加载中',
      showLoadText: true,
      orderList: [], // 订单列表数据
      isNormal: false,
      invoiceType: 0,
      //埋点信息
      _st_data: {
        _cp: 'Order/List',
        _tit: '缴费记录',
      },
      shareData: {
        ShareTitle: '缴费记录',
      },
      menuBottom: 'bottom:49px;',
      isLogin: false,
    },
    onLoad(options) {
      this.setData({
        mallID: getApp().globalData.mallId,
        pid: options.pid || 0,
      })
      this.getInvocieSet()
      this.getLoginStatus()
    },
    getLoginStatus() {
      let token = common.getAuthToken()
      if (token) {
        this.setData({
          isLogin: true,
        })
      } else {
        this.setData({
          isLogin: false,
        })
      }
    },
    async getList(first = true) {
      if (first) {
        this.setData({
          orderList: [],
          loadText: '加载中',
          showLoadText: true,
        })
        this.data.loading = false
        this.data.isOver = false
        this.data.pageIndex = 1
      }

      if (this.data.loading || this.data.isOver) return

      this.data.loading = true

      let uuid = ''
      try {
        uuid = await common.getLigthUIDSync()
      } catch (e) {}

      const postData = {
        MallID: getApp().globalData.mallId,
        pageIndex: this.data.pageIndex,
        pageSize: this.data.pageSize,
        UUID: uuid,
      }

      util
        .invokeAPI_Util(util.apiPrefix('/ParkFee/GetParkFeeOrderListNew'), postData)
        .then(res => {
          let result = res.d

          if (result?.length) {
            for (let i = 0; i < result.length; i++) {
              result[i].FreeAmount = parseFloat(util.priceToYuan(result[i].ParkingFee - result[i].NeedPayAmount))
              result[i].NeedPayAmount = util.priceToYuan(result[i].NeedPayAmount)
              if (result[i].PayTime) {
                result[i].PayTime = common.dateFormat(result[i].PayTime, 'yyyy-MM-dd HH:mm')
              }
            }

            var list = this.data.orderList.concat(result)

            this.setData({
              isNormal: true,
              hasData: true,
              orderList: list,
            })

            if (result.length < this.data.pageSize) {
              this.setData({
                isOver: true,
                loadText: '以上为全部',
              })
            } else {
              this.data.pageIndex++
            }
          } else {
            this.setData({
              isNormal: true,
              hasData: this.data.pageIndex === 1 ? false : true,
              showLoadText: this.data.pageIndex === 1 ? false : true,
              loadText: '以上为全部',
              isOver: true,
            })
          }
          this.data.loading = false
        })
        .catch(res => {
          wx.showToast({
            icon: 'none',
            title: '加载失败',
          })
          this.data.loading = false
        })
    },
    getMore() {
      this.getList(false)
    },
    getTabBarDomInfo(e) {
      this.setData({
        menuBottom: `bottom:${e.detail.bottom}px`,
      })
    },
    onShow() {
      this.getList()
    },
    getInvocieSet() {
      let self = this
      var postData = {
        MallID: getApp().globalData.mallId,
      }

      util
        .invokeAPI_Util(util.apiPrefix('/Invoice/InvoiceSet'), postData)
        .then(res => {
          if (res.m == 1 && res.d != null && res.d.InvoiceType != null) {
            self.setData({
              invoiceType: res.d.InvoiceType,
            })
          }
        })
        .catch(res => {})
    },
    onReachBottom() {
      this.getMore()
    },
    onShareAppMessage() {
      let shareUrl = this.shareUrl
      return {
        path: shareUrl,
      }
    },
    onShareTimeline() {
      return {
        title: this.data.shareData.ShareTitle,
      }
    },
  })
)

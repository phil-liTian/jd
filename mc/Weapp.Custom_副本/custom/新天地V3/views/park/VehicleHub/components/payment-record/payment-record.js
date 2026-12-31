var util = require('../../../utils/util.js')
const common = require('../../../../../utils/common.js')
const baseBehavior = require('../../../../../utils/behavior/baseBehavior.js')

Component({
  properties: {
    pid: {
      type: Number,
      value: 0,
    },
  },
  /**
   * 组件混入
   */
  behaviors: [baseBehavior],
  data: {
    mallID: '',
    pageIndex: 1,
    pageSize: 10,
    hasData: false,
    loading: false,
    isOver: false,
    loadText: '加载中',
    showLoadText: true,
    orderList: [],
    isNormal: false,
    invoiceType: 0,
    isLogin: false,
    _st_data: {
      _cp: 'Order/List',
      _tit: '缴费记录',
    },
    pageStyle: '',
    domain: '',
    isFirstIn: true,
  },
  lifetimes: {
    attached () {
      this.data.isFirstIn = true
      this.setData({
        mallID: getApp().globalData.mallId,
      })
      this.getInvocieSet()
      this.getLoginStatus()
      this.getList(true)
      this.setData({
        domain: getApp().globalData.domain,
      })
    },
    ready () {
      try {
        const res = wx.getSystemInfoSync()
        const windowHeight = res.windowHeight
        const statusBarHeight = res.statusBarHeight
        const height = windowHeight - statusBarHeight - 44
        this.setData({
          pageStyle: `height: calc(${height}px - 88rpx - 120rpx - var(--safe-bottom))`,
        })
      } catch (e) {}
    },
  },
  pageLifetimes: {
    show () {
      if (this.data.isFirstIn) {
        this.data.isFirstIn = false
        return
      }
      this.getList(true)
    },
  },
  methods: {
    getLoginStatus () {
      const token = common.getAuthToken()
      this.setData({ isLogin: !!token })
    },
    async getList (first = true) {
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
        .invokeAPI_Util(
          util.apiPrefix('/ParkFee/GetParkFeeOrderListNew'),
          postData
        )
        .then(res => {
          const result = res.d

          if (result && result.length) {
            for (let i = 0; i < result.length; i++) {
              result[i].FreeAmount = parseFloat(
                util.priceToYuan(
                  result[i].ParkingFee - result[i].NeedPayAmount
                )
              )
              result[i].NeedPayAmount = util.priceToYuan(
                result[i].NeedPayAmount
              )
            }

            const list = this.data.orderList.concat(result)
            this.setData({ isNormal: true, hasData: true, orderList: list })

            if (result.length < this.data.pageSize) {
              this.setData({ isOver: true, loadText: '以上为全部' })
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
        .catch(() => {
          wx.showToast({ icon: 'none', title: '加载失败' })
          this.data.loading = false
        })
    },
    getMore () {
      this.getList(false)
    },
    onScrollToLower () {
      this.getMore()
    },
    getInvocieSet () {
      const self = this
      util
        .invokeAPI_Util(util.apiPrefix('/Invoice/InvoiceSet'), {
          MallID: getApp().globalData.mallId,
        })
        .then(res => {
          if (res.m == 1 && res.d != null && res.d.InvoiceType != null) {
            self.setData({ invoiceType: res.d.InvoiceType })
          }
        })
        .catch(() => {})
    },
    gotoPage (e) {
      const url = e.currentTarget.dataset.url
      if (url) util.newGoToPage(url)
    },
    gotoLogin () {
      common.gotoLogin()
    },
  },
})

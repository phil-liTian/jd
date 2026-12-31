// views/list/index.js
let $SiteDomain = ''
let $mid = ''
const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const api = require('../../../utils/config/api.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      pageIndex: 1,
      pageSize: 10,
      over: false, //加载结束
      loading: false, //加载状态

      listData: [],
      loadText: '',
      showNoData: false,
      hiddenLoadText: true,
      isIphoneX: getApp().globalData.isIphoneX || false,
      headerHeight: getApp().globalData.statusBarHeight + 44,
      scrollBodyHeight: getApp().globalData.windowHeight - (getApp().globalData.statusBarHeight + 44),
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      $SiteDomain = this.domain + 'a/invoicecenter/'
      $mid = getApp().globalData.mallId

      this.initData()
      this.getList()
    },
    initData() {
      //初始化数据
      this.data.pageIndex = 1
      this.data.pageSize = 10
      this.data.over = false
      this.data.loading = false

      this.setData({
        listData: [],
        loadText: '',
        showNoData: false,
        hiddenLoadText: true,
      })
    },

    filterUrl(data) {
      let url = ''
      if (data.InvoiceStatus == 2 || data.InvoiceStatus == 3 || data.InvoiceStatus == -3) {
        url = `${$SiteDomain}${$mid}/Invoice/Detail?orderno=${data.InvoiceOrderNo}`
      } else if (data.InvoiceStatus == 1) {
        url = `${$SiteDomain}${$mid}/Invoice/Apply?orderno=${data.InvoiceOrderNo}`
      } else {
        url = ''
      }
      return url
    },

    loadMore() {
      if (this.data.over) return
      this.getList()
    },

    getList() {
      let postData = {
        MallID: $mid,
        PageIndex: this.data.pageIndex,
        PageSize: this.data.pageSize,
        UID: common.getUid() || '',
        RefId: common.getLigthUID(),
      }
      wx.showLoading({
        mask: true,
        title: '加载中...',
      })
      common.invokeAPI(api.ApiRootUrl_Invoicecenter + 'InvoiceOrder/QueryInvoiceOrderList', postData, {
        successCallback: res => {
          wx.hideLoading()

          if (res == null || res.d == null || res.d.length < 1) {
            this.data.over = true
            this.setData({
              showNoData: true,
            })
            return
          }

          let result = res.d
          if (result.length < this.data.pageSize) {
            this.data.over = true
            if (this.data.pageIndex != 1 && result.length == 0) {
              this.setData({
                hiddenLoadText: false,
                loadText: '以上为全部',
              })
              return
            }
          }

          this.data.pageIndex += 1
          if (result != null && result.length > 0) {
            this.setData({
              hiddenLoadText: true,
            })

            if (result.length == 100) {
              //单条时进入详情页
              let data = result[0]
              if (data.InvoiceStatus == 2 || data.InvoiceStatus == 3 || data.InvoiceStatus == -3) {
                var url = `${$SiteDomain}${$mid}/Invoice/Detail?orderno=${data.InvoiceOrderNo}`
                // common.goRoutePage(url, 'redirectTo')
                // common.goRoutePage(

                // )
              } else {
                var url = `${$SiteDomain}${$mid}/Invoice/Apply?orderno=${data.InvoiceOrderNo}`
                common.goRoutePage(url, 'redirectTo')
                // common.goRoutePage(
                //   `${$SiteDomain}${$mid}/Invoice/Apply?orderno=${
                //     data.InvoiceOrderNo
                //   }`
                // )
              }

              return
            }

            result.forEach(item => {
              item.url = this.filterUrl(item)
            })
          } else {
            this.setData({
              hiddenLoadText: false,
              loadText: '以上为全部',
            })
          }

          let listData = this.data.listData
          listData = listData.concat(result)

          this.setData({
            listData,
          })

          this.data.loading = false
          if (this.data.over && this.data.hiddenLoadText) {
            this.setData({
              hiddenLoadText: false,
              loadText: '以上为全部',
            })
          }
        },
        errorCallback: res => {
          wx.hideLoading()
          if (res.m == 320) {
            // 去登录页
            common.goAuthPage(this.pageUrl)
            return
          }
          this.data.loading = false
          this.setData({
            showNoData: true,
          })
        },
      })
    },
  })
)

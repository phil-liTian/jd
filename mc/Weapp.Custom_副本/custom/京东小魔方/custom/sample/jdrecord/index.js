const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
import utils from '../../../extra/utils.js'
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      title: '领取记录',
      domain: getApp().globalData.domain,
      list: [],
      currentObj: {},
      currentStatus: 1,
      targetMallId: 0,
      jdOrderIds: [],
      specialId: 0,
      machineId: 0,
      productType: 0,
      from: ''
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.setData({
        machineChannelId: options.machineChannelId,
        currentStatus: 1,
        targetMallId: options.targetMallId,
        specialId: options.specialId,
        machineId: options.machineId,
        from: options.from
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () { },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      this.pageIndex = 1
      this.setData({
        list: [],
      })
      this.getJdList()
    },
    changeProductType ({ target: { dataset: { index } } }) {
      this.setData({
        productType: index,
        list: [],
        pageIndex: 1,
      })
      this.pageIndex = 1
      this.getList()
    },
    // 获取用户京东侧领取记录
    getJdList () {
      let data = {
        appid: 'jd_mallcoo_smartvend',
        functionId: 'try_machineMy',
        body: {},
        t: new Date().getTime(),
        loginType: 2,
      }
      utils.$http({ method: 'GET', data }).then(res => {
        if (res.data) {
          this.data.jdOrderIds = res.data.orders.map(item => {
            return item.orderId
          })
          this.getList()
        }
      })
    },
    changeSelect ({
      target: {
        dataset: { index },
      },
    }) {
      if (this.data.loading) return
      this.setData({
        currentStatus: index,
        list: [],
        pageIndex: 1,
      })
      this.pageIndex = 1
      this.getList()
    },
    onShareAppMessage () {
      return {
        title: this.data.details.machineChannel.shareTitle,
        imageUrl: this.data.details.machineChannel.sharePic,
      }
    },
    cancel () {
      // 取消积分兑换
    },

    getList () {
      wx.showLoading({
        title: '加载中',
      })
      this.data.loading = true
      var that = this
      let postData = {
        mallId: getApp().globalData.mallId,
        machineChannelId: this.data.machineChannelId,
        pageIndex: this.pageIndex,
        pageSize: 10,
        ProductType: this.data.productType
      }
      if (this.data.productType != 1) {
        postData.codeStatus = this.data.currentStatus
      } else {
        postData.codeStatus = null
      }
      if (this.data.specialId) {
        // 如果有专题页ID参数specialId，表示混合渠道过来的
        postData.specialId = this.data.specialId
      } else {
        // 如果没有专题页ID参数specialId，表示京东自有渠道过来的
        postData.jd_OrderIds = this.data.jdOrderIds
      }
      if (this.data.targetMallId) {
        postData.centralizationRequest = {
          isCentralization: true,
          mallId: this.data.targetMallId,
        }
      }
      common.invokeAPI(`${this.domain}api/smartvend/code/getList`, postData, {
        successCallback (res) {
          if (res.m === 1 && res.d && res.d.data) {
            that.setData({
              details: res.d.data,
              list: [...that.data.list, ...res.d.data],
            })
            wx.hideLoading()
          } else {
            wx.hideLoading()
          }
          that.data.loading = false
        },
        errorCallback (res) {
          wx.hideLoading()
          that.data.loading = false
        },
      })
    },
    gotoDetail ({
      currentTarget: {
        dataset: { index },
      },
    }) {
      let url
      if (!this.data.specialId) {
        url = `${getApp().globalData.domain}a/sample/${getApp().globalData.mallId}/detail/index?id=${index}`
      } else {
        url = `${getApp().globalData.domain}a/sample/${getApp().globalData.mallId}/jdcode/index?id=${index}&from=mix&machineId=${this.data.machineId}`
      }
      if (this.data.targetMallId) {
        url = `${url}&targetMallId=${this.data.targetMallId}`
      }
      common.goRoutePage(url)
    },

    computedDis (data) { },
    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () { },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () { },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () { },
    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {
      if (this.isAll || this.data.loading) return
      this.pageIndex++
      this.getList()
    },
  })
)

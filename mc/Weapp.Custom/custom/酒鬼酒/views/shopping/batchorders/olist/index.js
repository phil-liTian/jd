const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      curtab: 0, //当前付款状态
      oStatus: [
        { name: '全部', value: 1 },
        { name: '待发货', value: 3 },
        { name: '待收货', value: 4 },
        { name: '已完成', value: 5 },
        { name: '售后', value: 6 },
      ], //付款状态
      inputData: { type: 'search', placeholder: '请输入收件人姓名或收件人手机号', showCancle: false },
      isshowPage: 1, //1不显示页面 2 显示列表 3显示无数据
      BCOrderID: '',
      searchKey: '',
      pageindex: 1,
      pagesize: 10,
      oListData: { list: [] },
      hasLoadingText: false,
      isloading: false,
      windowHeight: getApp().globalData.windowHeight,
      toView: '',
    },
    selectab(e) {
      const idx = e.currentTarget.dataset.index
      this.setData({
        curtab: idx,
      })
      this.handleRefresh()
    },
    copytext(e) {
      var text = e.currentTarget.dataset.textcopy
      wx.setClipboardData({
        data: text,
        showToast: false,
        success: function(res) {
          common.showToast('复制成功')
        },
      })
    },
    handleSearchResult(e) {
      this.setData({
        searchKey: e.detail,
      })
      this.handleRefresh()
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      this.setData({
        BCOrderID: options?.BCOrderID,
      })
      this.gettotalData()
      this.getdata()
    },

    //预览弹框
    reviewClick(e) {
      let id = e.currentTarget.dataset.id
      common.goRoutePage(`${getApp().globalData.domain}a/view/shopping/winebottle?mallId=${getApp().globalData.mallId}&id=${id}`)
    },

    //获取总体订单金额
    gettotalData() {
      let postdata = {
        MallID: getApp().globalData.mallId,
        BCOrderID: this.data.BCOrderID,
      }
      let url = `${api.ApiRootUrl_Shopping}/BatchCustom/Order/Summary?_mid=${getApp().globalData.mallId}`
      common.invokeAPI(url, postdata, {
        successCallback: res => {
          if (res?.m == 1 && res?.d) {
            let result = res.d
            result.Amount = common.numSeparateFormat(parseFloat(result.Amount).toFixed(2))
            result.Quantity = common.numSeparateFormat(result.Quantity)
            this.setData({
              ['oListData.totalInfo']: result,
            })
          }
        },
      })
    },
    getdata: function() {
      this.setData({
        isLoading: true,
      })
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      let postdata = {
        MallID: getApp().globalData.mallId,
        PageIndex: this.data.pageindex,
        PageSize: this.data.pagesize,
        BCOrderID: this.data.BCOrderID,
        SearchKey: this.data.searchKey,
        OrderStatus: this.data.oStatus[this.data.curtab].value,
      }
      let pageIndex = this.data.pageindex
      let url = `${api.ApiRootUrl_Shopping}/BatchCustom/Order/COrderList?_mid=${getApp().globalData.mallId}`
      common.invokeAPI(url, postdata, {
        successCallback: res => {
          wx.hideLoading()
          if (res?.m && res?.d?.length) {
            let result = res.d
            let list = this.data.oListData.list
            pageIndex += 1
            result.forEach(items => {
              items?.OrderDetailList.forEach(item => {
                item.Photo = common.formatImgUrl(item.Photo, 168, 168)
                item.subName = `${item.Property1ValueName}${item.Property2ValueName}`
              })
              items.OrderTime = common.dateFormat(items.OrderTime, 'yyyy-MM-dd')
              items.TotalPriceShow = common.numSeparateFormat(parseFloat(items.TotalPrice).toFixed(2)).split('.')
              items.exURL = `${this.domain}a/shopping/${getApp().globalData.mallId}/Express/ExpressList?orderId=${items.OrderID}&sourceType=1`
              if (items?.OrderDetailList.length > 2) {
                items.isshowmore = true
              }
              list.push(items)
            })
            this.setData({
              ['oListData.list']: list,
              pageindex: pageIndex,
              isLoading: false,
              isshowPage: 2,
              hasLoadingText: res.d.length < 10,
            })
          } else {
            if (this.data.pageindex === 1) {
              this.setData({
                ['oListData.list']: [],
                isLoading: true,
                isshowPage: 3,
              })
            } else {
              this.setData({
                hasLoadingText: true,
              })
            }
          }
        },
        errorCallback: err => {
          wx.hideLoading()
          this.setData({
            isshowPage: 3,
          })
          common.showToast(err?.e || '请求失败')
        },
      })
    },
    //查看更多
    moretoggle(e) {
      let idx = e.currentTarget.dataset.index
      let oListData = this.data.oListData.list
      oListData[idx].isshowmore = !oListData[idx].isshowmore
      this.setData(
        {
          ['oListData.list']: oListData,
        },
        () => {
          this.setData({ toView: 'witem' + idx })
        },
      )
    },
    handleRefresh() {
      this.setData({
        pageindex: 1,
        ['oListData.list']: [],
        isloading: false,
      })
      this.getdata()
      // this.pullDownComponent.loadingStatus(2, false)
    },
    handleLoadMore() {
      //判断是否为true
      if (this.data.isLoading) return
      this.getdata()
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh() {
      this.handleRefresh()
    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom() {
      this.handleLoadMore()
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage() {},
  }),
)

const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const app = getApp()
let pageIndex = 1;
Page(
  master.build({

    /**
     * 页面的初始数据
     */
    data: {
      pageIndex:1,
      backgroundValue:'rgb(2,24,29)',
      scrollHeight:"",
      navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
      orderList:[],
      lastPage:false
    },
    loadMore () {
      const lastPage = this.data.lastPage;
      if (lastPage) {
        return;
      } else {
        pageIndex++
        this._getOrderList()
      }
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      const scrollHeight = `height:calc(100vh - ${this.data.navigationBarHeight}px)`
      this.setData({
        scrollHeight
      })
      this._getOrderList()
    },
    _getOrderList () {
      const postData = {
        MallId:getApp().globalData.mallId,
        pageIndex:pageIndex,
        pageSize:10
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/deposit/GetOrderPageList`,postData,{
        successCallback:(res) => {
          console.log('订单列表',res)
          const list = res.d;
          for (const iterator of list) {
            iterator.Amount = iterator.Amount.toFixed(2)
            iterator.PayAmount = iterator.PayAmount.toFixed(2)
            iterator.DiscountAmount = iterator.DiscountAmount.toFixed(2)
          }
          const lastPage = res.last
          const orderList = this.data.orderList;
          const totalList = [...orderList,...list]

          this.setData({
            lastPage,
            orderList:totalList
          })
        }
      })
    },
    gotoDetail (e) {
      const id = e.currentTarget.dataset.id
      const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/deposit/payOrder?id=${id}`
      common.goRoutePage(url)
    },


    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {

    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {

    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {

    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {

    },
  })
)
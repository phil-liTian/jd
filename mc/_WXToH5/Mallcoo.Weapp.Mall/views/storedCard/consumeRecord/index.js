//const { lastRun } = require('gulp');
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      windowHeight: getApp().globalData.windowHeight - (getApp().globalData.statusBarHeight + 44),
      pageIndex: 1,
      pageSize: 10,
      list: [],
      showView: false
    },
    handleRefresh() {
      this.setData({
        list: [],
        pageIndex: 1,
        showView: false
      })
      this.getList()
    },

    handleLoadMore() {
      this.getList()
    },
    onLoad: function (options) {
      // this.pullDownComponent = this.selectComponent('#pulldown')
      this.getList()
    },
    getList: function () {
      //first:是否初次加载
      let self = this
      // self.pullDownComponent?.loadingStatus(1)
      var postData = {
        mallId: getApp().globalData.mallId,
        pageIndex: self.data.pageIndex,
        pageSize: self.data.pageSize,
      }
      wx.showLoading({
        title: '加载中...'
      })
      common.invokeAPI(`${api.ApiRootUrl_storedCard}member/transList`, postData, {
        successCallback: function (res) {
          wx.hideLoading()
          if (res?.d?.data?.transListDTOList) {
            let result = res.d.data.transListDTOList
            self.handel(result)
            self.data.pageIndex += 1
            self.setData({
              pageIndex: self.data.pageIndex,
              showView: true
            })
            self.selectComponent('#pulldown')?.loadingStatus(2, result.length === self.data.pageSize)
          } else {
            if (self.data.pageIndex === 1) {
              self.setData({
                list: [],
              })
            }
            self.setData({
              pageIndex: self.data.pageIndex,
              showView: true
            })
            self.selectComponent('#pulldown')?.loadingStatus(0, self.data.pageIndex === 1)
          }

        },
        errorCallback: function (err) {
          wx.hideLoading()
          common.showToast(err?.e)
          self.setData({
            showView: true
          })
          self.selectComponent('#pulldown')?.loadingStatus(-1)
        },
      })
    },
    handel(resultdata) {
      resultdata.forEach(item => {
        item.tranDateTime = common.dateFormat(item.tranDateTime, "yyyy-MM-dd HH:mm:ss")
        item.statusCalss = item.recordType == 2 ? 'ritext_red' : "ritext_green"   //2 表示退款 1 消费记录
        item.consumeAmountDes = item.recordType == 2 ? `+￥${item.consumeAmount} 用户退款` : `-￥${item.consumeAmount}`
      });
      this.setData({
        list: this.data.list.concat(resultdata)
      })
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      this.pullDownComponent?.pullDownScrollTop()
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () { },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () { },
  })
)

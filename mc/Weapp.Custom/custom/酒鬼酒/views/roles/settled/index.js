// views/ddddd/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      list: [],
      pageIndex: 1,
      pageSize: 10,
      windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 64,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      this.pullDownComponent = this.selectComponent('#pulldown')
      this.handleRefresh()
    },
    handleRefresh() {
      this.setData({
        pageIndex: 1,
        list: [],
        lastUid: 0,
      })
      this.getData()
    },
    handleLoadMore() {
      this.getData()
    },
    getData() {
      this.pullDownComponent?.loadingStatus(1)
      wx.showLoading({ title: '加载中...', mask: true })
      let url = `${getApp().globalData.domain}api/distribution/wallet/xact/list`
      common.invokeAPI(
        url,
        {
          projectId: getApp().globalData.mallId,
          pageSize: 10,
          pageIndex: this.data.pageIndex,
        },
        {
          successCallback: res => {
            wx.hideLoading()
            if (res?.d?.bizCode === 1 && res?.d?.data) {
              const result = res.d.data
              let listn = this.data.list
              result.forEach((item) => {
                listn.push(item)
              })
              this.setData({
                list: listn,
                pageIndex: (this.data.pageIndex += 1),
              })
              this.pullDownComponent?.loadingStatus(2, result.length === 10)

            } else {
              if (this.data.pageIndex === 1) {
                this.setData({
                  list: [],
                })
              }
              this.pullDownComponent?.loadingStatus(0, this.data.pageIndex === 1)
            }
          },
          errorCallback: err => {
            wx.hideLoading()
            common.showToast(err?.d?.msg || '请求失败')
            this.pullDownComponent?.loadingStatus(-1)
          },
        }
      )
    },


  }))
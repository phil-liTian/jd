// views/ddddd/index.js
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')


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
      ptype: '',// // 1对应新增分享官列表 2对应分享官列表
      selectedDate: 2,
    },
    handleRefresh() {
      this.setData({
        pageIndex: 1,
        list: [],
      })
      this.getData()
    },
    handleLoadMore() {
      this.getData()
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      this.pullDownComponent = this.selectComponent('#pulldown')
      this.setData({
        ptype: options.type || '1',
      })
      this.getData()
    },
    handlepicker(e) {
      this.setData({
        selectedDate: e.detail,
      })
      this.handleRefresh()
    },
    getData() {
      this.pullDownComponent?.loadingStatus(1)

      const url = this.data.ptype === '1' ? `${getApp().globalData.domain}api/distribution/distributor/sub/sale/list` : `${getApp().globalData.domain}api/distribution/distributor/sub/list`
      common.invokeAPI(
        url,
        { projectId: getApp().globalData.mallId, pageIndex: this.data.pageIndex, pageSize: this.data.pageSize, timeType: this.data.selectedDate },
        {
          successCallback: res => {
            if (res?.d?.bizCode === 1 && res?.d?.data?.length) {
              const result = res.d.data
              const listn = this.data.list
              result.forEach((item) => {
                item.avatar = common.isNullOrEmpty(item.avatar) ? 'https://i1.mallcoo.cn/sp_mall/7f78g5d3-857e-4a5a-9210-45a2cea2b74f.png' : common.formatImgUrl(item.avatar, '104', '104')
                // item.mobile = common.mobileDimmed(item.mobile, false)
                item.lastTime = common.isNullOrEmpty(item.lastTime) ? item.lastTime : common.dateFormat(item.lastTime, 'yyyy-MM-dd HH:mm:ss')
                item.cutomerOrdersURL = `${getApp().globalData.domain}a/roles/${getApp().globalData.mallId}/customerorders/index?uid=${item.userId}&encryption=1`
                item.name = common.isNullOrEmpty(item.name) ? '' : item.name // common.truncated(item.name)
                item.lsubtit = common.numSeparateFormat(item.orderCount)
                item.rsubtit = common.numSeparateFormat(parseFloat(item.amount).toFixed(2)).split('.')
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
            common.showToast(err?.e || '请求失败')
            this.pullDownComponent?.loadingStatus(-1)
          },
        }
      )
    },

  }))
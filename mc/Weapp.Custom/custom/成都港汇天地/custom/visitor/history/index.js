const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const app = getApp()

Page(
  master.build({
    data: {
      historyList: [],
      pageIndex: 1,
      pageSize: 10,
      loadFinish: false, // 列表是否加载完成
    },

    onLoad: function () {
      this.getHistoryData()
    },

    onReachBottom: function () {
      if (!this.data.loadFinish) {
        this.getHistoryData()
      }
    },

    getHistoryData () {
      const _this = this
      let { historyList, loadFinish, pageIndex, pageSize } = this.data

      const postData = {
        pageIndex: pageIndex,
        pageSize: pageSize,
        UID: common.getUid(),
        MallID: app.globalData.mallId
      }
      const url = `${app.globalData.domain}api/custom/CDGHTD/GetRecordHistory`

      common.invokeAPI(url, postData, {
        // isShowLoading: true,

        successCallback (res) {
          historyList = historyList.concat(res.d)
          if (res.d.length < pageSize) {
            loadFinish = true
          } else {
            pageIndex += 1
          }
          _this.setData({
            historyList,
            loadFinish,
            pageIndex
          })
        },

        errorCallback(err) {
          common.showToast(typeof err.e == 'undefined' ? '网络异常,请重试' : err.e)
        }
      })
    },

    // 去信息展示页面
    goDisplayPage (e) {
      const type = e.currentTarget.dataset.type
      const id = e.currentTarget.dataset.id
      const url = `${app.globalData.domain}a/custom/${getApp().globalData.mallId}/visitor/infoDisplay?type=${type}&id=${id}`
      common.goRoutePage(url)
    }
  })
)
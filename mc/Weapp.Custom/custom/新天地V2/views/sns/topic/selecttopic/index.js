
const app = getApp()
const common = require('../../../../utils/common.js')
const master = require('../../../../utils/app/master.js')
let { domain, statusBarHeight, windowHeight } = app.globalData
import getMallInfo from '../../../../extra/extraUtils/getMallInfo'
Page(master.build({
  data: {
    windowHeight: 0,
    statusBarHeight: 0,
    over: false,
    PageSize: 10,
    PageIndex: 1,
    backgroundValue: 'rgba(51,51,51,1)',
    topiclist: [],
  },
  onLoad: async function () {
    this.getTopicList()
    this.setData({
      mallInfo: await getMallInfo(),
    })
  },
  onShow: function () {
  },
  onReady: function () {
    this.getStatusBarHeight()
  },
  // 获取头部状态高度
  getStatusBarHeight: function () {
    this.setData({
      statusBarHeight,
      windowHeight,
    })
  },
  // 选择话题
  selectTopic: function (e) {
    let { id, txt: topicContext } = e.currentTarget.dataset
    common.setCookie('selectTopicItem', JSON.stringify({ id, topicContext }))
    wx.navigateBack()
  },
  // 选择话题列表
  getTopicList: function () {
    let { PageIndex, PageSize, topiclist, over } = this.data
    if (over) return
    let data = { MallID: getApp().globalData.mallId, PageSize, PageIndex }

    common.invokeAPI(`${domain}api/custom/Community/GetSelectTopicList`, data, {
      successCallback: (res) => {
        if (res && res.m == 1) {
          let contentlist = res.d
          topiclist.push(...contentlist)
          PageIndex++
          this.setData({
            topiclist,
            PageIndex,
            over: contentlist.length < PageSize ? true : false,
          })
        }
      },
      errorCallback: function (res) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
    })
  },
}))

// newPackage/artculture/index.js
// views/activity/list/index.js
const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
const api = require('../../utils/config/api.js')
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    curpage: 2,
    list: [],
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad (options) {
    this.getlist()
  },

  // 搜索
  searchtap (e) {
    let val = e.detail.value
    let listcopy = JSON.parse(JSON.stringify(this.data.list))
    let arr = []
    if (val) {
      arr = listcopy.filter((item) => {
        return item.tit.includes(val)
      })
    } else {
      this.getlist()
    }
    this.setData({
      list: arr,
    })
  },

  // 获取列表
  getlist () {
    var postData = {
      MallID: getApp().globalData.mallId,
      templateName: '艺术文化',
    }
    common.invokeAPI(`${getApp().globalData.domain}api/customv3/CustomPage/getModulsByName`, postData, {
      successCallback: (res) => {
        if (res?.d?.data?.length) {
          const result = res.d.data[0]?.elementList

          result.forEach((item) => {
            item.pic = common.formatImgUrl(item.property.module1ele3.value, 677, 260, 0, 100, '_raw')
            item.tit = item.property.module1ele0.value
            item.addr = item.property.module1ele1.value
            item.stit = item.property.module1ele2.value
            item.url = item.linkConfig.url
          })

          this.setData({
            list: result,
          })
          console.log('list', this.data.list)
        } else {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res?.d?.msg || '为配置模板，请联系开发人员',
          })
        }
      },
      errorCallback: (res) => {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res?.d?.msg || '为配置模板，请联系开发人员',
        })
      },
    })
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady () {

  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow () {

  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide () {

  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload () {

  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh () {

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom () {

  },

  /**
   * 用户点击右上角分享
   */
  onShareAppMessage () {

  },
}))

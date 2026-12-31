const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      medalList: [],
      medalNum: 0,
      showPage: true,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function() {
      this._getHistoryMedals()
    },
    gotoDetail(e) {
      const medalId = e.currentTarget.dataset.medalid
      const hasread = e.currentTarget.dataset.hasread
      const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/TGL/medalDetail?medalId=${medalId}&hasread=${hasread}`
      common.goRoutePage(url)
    },
    //标记
    _markMedal(medalId) {
      const params = {
        mallId: getApp().globalData.mallId,
        medalId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/medal/custom/medal/updateMedalReadStatus`, params, {
        success: res => {},
      })
    },

    async _getHistoryMedals() {
      const params = {
        mallId: getApp().globalData.mallId,
        timeType: 'Y',
        timeSpan: 1,
      }
      //getMedalList
      //getHistoryMedalList
      const hisMedals = await common.invokeAPI(`${getApp().globalData.domain}api/medal/custom/medal/getHistoryMedalList`, params)
      const medalList = hisMedals.d
      const param = {
        MallID: getApp().globalData.mallId,
      }
      const customMedal = await common.invokeAPI(`${getApp().globalData.domain}api/customv3/Sanlitun/medaConfig`, param)
      const customMedalList = customMedal.d.data

      for (const item of medalList) {
        item.photo = common.formatImgUrl(item.photo, 502, 502, 1, 100, 'png')
        if (item.acquireTime) {
          item.acquireTime = common.dateFormat(item.acquireTime, 'yyyy.MM.dd')
        }

        for (const ele of customMedalList) {
          if (item.id === ele.medalId) {
            item.bgColor = ele.color
            item.lightImg = common.formatImgUrl(ele.icon, 750, 60, 1, 100, 'png')
            item.enName = ele.name_en.trim().split(' ')
            item.ascnyMedalImg = common.formatImgUrl(ele.dynamicBadge, 750, 60, 1, 100, 'png')
          }
        }
      }
      for (let [index, value] of medalList.entries()) {
        value.idx = index + 1 < 10 ? '0' + (index + 1) : index + 1
      }
      this.setData({
        showPage: false,
        medalList,
        medalNum: medalList.length,
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {},
  }),
)

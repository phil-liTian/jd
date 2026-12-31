// views/activity/record/result.js
const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
const api = require('../../utils/config/api.js')
const app = getApp()
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      totalCount: 0,
      orderList: [],
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {},

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},
    _getRecord() {
      const params = {
        page: this.data.page,
        // userId: common.getUid(),
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${this.domain}api/customv3/YiDiGang/orderList`, params, {
        successCallback: res => {
          console.log('订单记录', res)
          const list = res.d.data.data
          let orderList = this.data.orderList
          const totalCount = res.d.data.totalCount
          orderList = [...orderList, ...list]
          for (const item of orderList) {
            item.effectTime = common.dateFormat(item.effectTime, 'yyyy-MM-dd')
            item.invalidTime = common.dateFormat(item.invalidTime, 'yyyy-MM-dd')
            item.createTime = common.dateFormat(item.createTime, 'yyyy-MM-dd')
          }
          if (list) {
            this.setData({
              totalCount,
              orderList,
            })
          }
        },
      })
    },

    /**
     * 生命周期函数--监听页面显示
     */
  }),
)

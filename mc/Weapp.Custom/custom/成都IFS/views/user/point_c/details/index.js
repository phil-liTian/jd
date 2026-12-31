// views/point/listdetails/index.js
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const app = getApp()

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      consumeSkuList: [],
      totalAmount: '',
      promotionAmount: '',
      navigationBarHeight: getApp().globalData.statusBarHeight + 44 + 70,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      let bonus = decodeURIComponent(options.Bonus)
      let bonusTime = decodeURIComponent(options.BonusTime)
      bonusTime = common.dateFormat(bonusTime, 'yyyy-MM-dd HH:mm:ss')
      let bonusType = decodeURIComponent(options.BonusType)
      let desc = decodeURIComponent(options.Desc)
      let remark1 = decodeURIComponent(options.Remark1)
      let remark2 = decodeURIComponent(options.Remark2)
      let remark3 = decodeURIComponent(options.Remark3)
      let remark4 = decodeURIComponent(options.Remark4)
      let re1IsNull = false
      let re2IsNull = false
      let re3IsNull = false
      let re4IsNull = false
      let consumeSkuList = common.isNullOrEmpty(options.ConsumeSkuList) ? '' : JSON.parse(options.ConsumeSkuList)
      let totalAmount = decodeURIComponent(options.TotalAmount)
      let promotionAmount = decodeURIComponent(options.PromotionAmount)
      let mallName = common.isNullOrEmpty(decodeURIComponent(options.MallName)) ? '' : decodeURIComponent(options.MallName)
      if (common.isNullOrEmpty(remark1)) {
        re1IsNull = true
      }
      if (common.isNullOrEmpty(remark2)) {
        re2IsNull = true
      }
      if (common.isNullOrEmpty(remark3)) {
        re3IsNull = true
      }
      if (common.isNullOrEmpty(remark4)) {
        re4IsNull = true
      }
      let num = common.numSeparateFormat(Math.abs(bonus))
      bonus = bonus > 0 ? ('+' + num) : ('-' + num)

      this.setData({
        bonus: bonus,
        bonusType: bonusType,
        bonusTime: bonusTime,
        desc: desc,
        remark1: remark1,
        remark2: remark2,
        remark3: remark3,
        remark4: remark4,
        re1IsNull: re1IsNull,
        re2IsNull: re2IsNull,
        re3IsNull: re3IsNull,
        re4IsNull: re4IsNull,
        consumeSkuList: consumeSkuList,
        totalAmount: totalAmount,
        promotionAmount: promotionAmount,
        mallName: mallName,
        jifen: getApp().globalData.jifen,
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
  }),
)

const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      Tips: '此笔订单有多条物流信息',
      list: [],
			orderId:'',
			returnOrderId:'',//退款id 查询退款物流时候必填
			selectedID:'',
      expressId :'',
      //content: '沙度飞斧付付付付付付付付付付水电费电话：17525639858 或 021-2563984',
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
		
    },

   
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
  })
)

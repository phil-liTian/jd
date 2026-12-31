const master = require("../../../../utils/app/master.js");
const common = require("../../../../utils/common.js");
const api = require('../../../../utils/config/api.js');
Page(master.build({

  /**
   * 页面的初始数据
   */
	data: {
		pageData: '',//页面数据
		tel:'',
		isShowPhoneModal:false,
	},

	getdata: function () {
		let self = this;
		common.invokeAPI(api.ApiRootUrl_Home +  "Mall/Get", { ID: getApp().globalData.mallId }, {
			successCallback: function (res) {
				var pageData = '';
				if (res != null && res.d != null) {
					var tell = res.d.Telphone;
					res.d.Desc = res.d.Desc == null ? '' : res.d.Desc;
					pageData = res.d;

				} else {
					pageData = res.e;
				}
				self.setData({
					pageData: pageData,
					tel:tell
				})

			}
		})

	},
	// 打开电话弹窗
	openPhoneModal: function () {
		this.setData({
			isShowPhoneModal: true
		})
	},
	// 关闭电话弹窗
	closePhoneModal: function () {
		this.setData({
			isShowPhoneModal: false
		})
	},

  /**
   * 生命周期函数--监听页面加载
   */
	onLoad: function (options) {
		this.getdata();
	},

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
	onReady: function () {
 
	},

  /**
   * 生命周期函数--监听页面显示
   */
	onShow: function () {
		
	},

  /**
   * 生命周期函数--监听页面隐藏
   */
	onHide: function () {

	},

  /**
   * 生命周期函数--监听页面卸载
   */
	onUnload: function () {

	},

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
	onPullDownRefresh: function () {

	},

  /**
   * 页面上拉触底事件的处理函数
   */
	onReachBottom: function () {

	},

	// /**
	//  * 用户点击右上角分享
	//  */
	// onShareAppMessage: function () {

	// }
}))
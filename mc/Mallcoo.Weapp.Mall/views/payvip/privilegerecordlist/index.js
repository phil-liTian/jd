const common = require('../../../utils/common.js');
const master = require("../../../utils/app/master.js");

Page(master.build({
	/**
	 * 页面的初始数据
	 */
	data: {
		navigationBarHeight: getApp().globalData.statusBarHeight + 44,
		windowHeight: getApp().globalData.windowHeight - (getApp().globalData.statusBarHeight + 44),
		recordList: [],
		pageIndex: 1,
		pageSize: 15,
		over: false,
		loading: false,
		loadmsg: '',
		dataNone: false,
		loadEnd:true,
		conponURL: '',
	},
	getdata(first) {
		let self = this;
		const loading = this.data.loading
		if (!this.data.loadEnd || loading) {
			return
		}
		wx.showLoading({
			mask: true,
			title: '加载中...',
		})
		var postData = {
			MallID: getApp().globalData.mallId,
			PageIndex: self.data.pageIndex,
			PageSize: self.data.pageSize
		}
		common.invokeAPI(self.domain + "a/vip/API/MemberPlus/GetPrivilegeRecordList", postData, {
			successCallback: function (res) {
				if (res.m === 1) {
					self.setData({
						loading: false
					})
					const result = res.d
					wx.hideLoading()
					if (result?.length) {
						self.setData({
							pageIndex: self.data.pageIndex += 1
						})
						if (result.length < self.data.pageSize) {
							self.setData({
								loadEnd: false,
								loadmsg: '以上为全部'
							})
						}
						self.setData({
							recordList: self.data.recordList.concat(result)
						})
					} else {
						let loadmsg
						let dataNone = false
						if (first) {
							loadmsg = ''
							dataNone = true
						} else {
							loadmsg = '以上为全部'
						}
						self.setData({
							loadEnd: false,
							loadmsg: loadmsg,
							dataNone: dataNone
						})
					}
				}
			}
		})
	},
	loadMore: function () {
		this.getdata(false);
	},
	/**
	 * 生命周期函数--监听页面加载
	 */
	onLoad: function (options) {
		this.setData({
			conponURL: this.domain + "a/coupon/" + getApp().globalData.mallId
		})
		this.getdata(true);
	},

	/**
	 * 生命周期函数--监听页面初次渲染完成
	 */
	onReady: function () { },

	/**
	 * 生命周期函数--监听页面显示
	 */
	onShow: function () {
	},
	/**
	 * 生命周期函数--监听页面隐藏
	 */
	onHide: function () { },

	/**
	 * 生命周期函数--监听页面卸载
	 */
	onUnload: function () { },

	/**
	 * 页面相关事件处理函数--监听用户下拉动作
	 */
	onPullDownRefresh: function () { },

	/**
	 * 页面上拉触底事件的处理函数
	 */
	onReachBottom: function () { this.getdata(false); },


}))

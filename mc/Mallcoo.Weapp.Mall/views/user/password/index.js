const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');

Page(master.build({

	/**
	 * 页面的初始数据
	 */
	data: {
		oldPassword: '',
		newPassword: '',
		disabledchange: 'disabled', //修改密码
		showcode: false,//没有绑定手机号的时候不显示验证码修改密码
	},
	//修改用户密码
	btnClicked: function () {
		let self = this;
		var oPwd = this.data.oldPassword;
		var nPwd = this.data.newPassword;
		if (common.isNullOrEmpty(oPwd) || common.isNullOrEmpty(nPwd)) {
			common.showToast("请输入密码");
			return false;
		}
		if (!common.isPwd(nPwd)) {
			common.showToast("请输入 6-20 位字数字与母组合的密码。");
			return false;
		}
		var postData = { MallID: getApp().globalData.mallId, Pwd: nPwd, OldPwd: oPwd, NotGraphicVCode: true };
		common.invokeAPI(api.ApiRootUrl_User + "user/UpdateUserPwd", postData, {
			successCallback: function (res) {
				common.showToast("密码修改成功");
				wx.navigateBack({
				})

			}, errorCallback: function (res) {
				common.showToast(res.e);
			}
		});
	},
	//输入旧密码
	bindOldpwd: function (e) {
		let self = this;
		var msg = e.detail.value;
		self.setData({
			oldPassword: msg
		});
	},
	//输入新密码
	inputNewfuntion: function (e) {
		let self = this;
		var msg = e.detail.value;
		let disabledchange = this.data.disabledchange
		disabledchange = msg ? '' : 'disabled';
		self.setData({
			newPassword: msg,
			disabledchange: disabledchange,
		});
	},

	//清除旧密码
	clearoldpwd: function () {
		this.setData({
			oldPassword: '',
			disabledchange: false,
		})
	},
	//清除新密码
	clearnewpwd: function () {
		this.setData({
			newPassword: '',
			disabledchange: false,
		})
	},
	//忘记密码使用手机号验证修改密码
	forgetPwd: function () {
		common.goRoutePage(this.domain + 'a/user/' + getApp().globalData.mallId + '/passwordrest');
	},

	/**
	 * 生命周期函数--监听页面加载
	 */
	onLoad: function (options) {
		this.setData({
			showcode: options.showcode
		})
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

}))
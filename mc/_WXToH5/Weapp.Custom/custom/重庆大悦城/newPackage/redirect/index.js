// "plugins": {
//   "QYPlugin": {
//       "version": "1.1.12",
//       "provider": "wxae5e29812005203f"
//   }
// }
Page({
	data: {

	},
	onLoad() {
		var myPluginInterface = requirePlugin('QYPlugin');
		var appId = 'S3K0hnGzKwo';
		myPluginInterface.__configAppId(appId); // 不是微信的appId，是七鱼后台生成的appId
		myPluginInterface._$configAppKey('d9a222e183887d7fc0885fa44a16d538'); // 申请企业的appKey
		myPluginInterface._$configFullScreen(true); // 七鱼全面屏返回适配
		wx.redirectTo({
			url: 'plugin://QYPlugin/chat'
		})
	},
	onReady() {

	},
	onShow() {

	},
	onHide() {

	},
	onUnload() {

	},
	onShareAppMessage() {
		return {
			title: '',
		};
	},
});
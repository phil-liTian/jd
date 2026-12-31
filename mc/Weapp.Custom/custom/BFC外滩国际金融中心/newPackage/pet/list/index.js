const master = require('../../../utils/app/master.js');
const common = require('../../../utils/common.js')
Page(master.build({
	data: {
		pageTitle: "宠物列表",
		navigationBarHeight: getApp().globalData.statusBarHeight + 44,
		pets: [],
		statisticsData: {
			title: "宠物列表",
			signid: "0",
			curentpage: "wsk_custom/bfc/petlist"
		}
	},
	onShow() {
		this.getPetList();
	},
	getPetList() {
		let self = this;
		var postData = {
			MallID: getApp().globalData.mallId
		}
		common.invokeAPI(getApp().globalData.domain + "api/customv2/BFC/GetPetInfoList", postData, {
			isShowLoading: true,
			successCallback: function (res) {
				if (res != null && res.d != null) {
					self.setData({
						pets: res.d
					})
				}
			},
			errorCallback(err) {
				common.showToast(typeof err.e == 'undefined' ? '网络异常,请重试' : err.e);
			}
		})
	},
	editPet(e) {
		var url = getApp().globalData.domain + "a/custom/" + getApp().globalData.mallId + "/bfcpet/detail" + (e.currentTarget.dataset.id ? '?petId=' + e.currentTarget.dataset.id : '');
		console.log(url);
		common.goRoutePage(url)
	},
	onShareAppMessage() {
		return {
			title: '',
		};
	},
}));
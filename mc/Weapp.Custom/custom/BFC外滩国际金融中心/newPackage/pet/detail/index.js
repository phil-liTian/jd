const master = require('../../../utils/app/master.js');
const common = require('../../../utils/common.js');
Page(master.build({
	data: {
		pageTitle: "宠物详情",
		navigationBarHeight: getApp().globalData.statusBarHeight + 44,
		showcropper: false,
		cropperImgSrc: "",
		statisticsData: {
			title: "宠物详情",
			signid: "0",
			curentpage: "wsk_custom/bfc/petdetail"
		},
		petInfo: {
			PetNickName: "",
			PetType: null,
			PetGender: null,
			PetBreed: null,
			PetBirthday: "",
			PetAvatar: "https://i1.mallcoo.cn/sp_mall/68zdmc63-37ef-4dd5-be20-c0228a8b33ba.png"
		},
		referenceInfo: null, //编辑参照变量
		setPetKey: "", // 当前编辑的字段
		// 编辑的宠物信息
		editPetInfo: {
			PetNickName: "",
			PetType: null,
			PetGender: null,
			PetBreed: null,
			PetBirthday: ""
		},
		// 弹出框相关编辑
		showAlert: false,
		alertTitle: "",
		// confirmBtnDisable: false,
		pickInfo: {
			PetType: [],
			PetGender: []
		},
		// 宠物品种选择
		showIndexBar: false,
		barList: [],
		searchBarList: [],
		showDatePickerPlus: false,
		petId: null,
		initDate: "2018-01-01",
		showConfirm: false,
		searchPetBreed: null, //控制search图标显示隐藏
		submitDisable: true,
	},
	onLoad(options) {
		if (options.petId) {
			this.setData({
				petId: options.petId
			})
		}
		this.init();
	},
	async init() {
		let p1 = this.getPetOptions(1, "pickInfo.PetType"),
			p2 = this.getPetOptions(2, "pickInfo.PetGender");
		await Promise.all([p1, p2]);
		if (this.data.petId) this.getPetDetail();
	},
	onShareAppMessage() {
		return {
			title: '',
		};
	},
	//取消
	cancelCropper() {
		this.setData({
			showcropper: false,
		});
	},
	//提交裁剪图片
	submitCropper() {
		this.cropper.getImg(res => {
			let ahaImgSrc = res.url;
			this.setData({
				ahaImgSrc,
				isShowImg: true,
				showcropper: false,
			}, () => {
				this.upLoadImg({ ahaImgSrc });
			});
		})
	},
	//添加图片
	addPetPic() {
		wx.chooseImage({
			count: 1,
			sizeType: ['compressed'],
			sourceType: ['album', 'camera'],
			success: (res) => {
				let url = res.tempFiles[0].path;
				this.setData({
					cropperImgSrc: url,
					showcropper: true
				}, () => {
					this.cropper = this.selectComponent('#uploadimage-cropper');
					//重置图片角度、缩放、位置
					this.cropper.imgReset();
				});
			}
		})
	},
	//上传图片
	upLoadImg({ ahaImgSrc }) {
		wx.getFileSystemManager().readFile({
			filePath: ahaImgSrc, //选择图片返回的相对路径
			encoding: 'base64', //编码格式
			success: (res) => {
				let base64 = res.data;
				wx.showLoading({
					title: '上传中',
				})
				common.uploadBase64(null, 'sp_mall', 'data:image/jpg;base64,' + base64, {
					successCallback: (res) => {
						this.setData({
							"petInfo.PetAvatar": res.fullPath
						})
						this.checkPetInfo();
						wx.hideLoading();
					},
					errorCallback: function (err) {
						wx.hideLoading();
						common.showToast(typeof err.e == 'undefined' ? '网络异常,请重试' : err.e);
					}
				})
			}
		});
	},
	// 搜索宠物
	search(e) {
		const { value } = e.detail;
		// 搜索为空时，查所有
		this.setData({
			"searchBarList": value !== undefined ? this.data.barList.filter(item => {
				return item.value.includes(value);
			}) : JSON.parse(JSON.stringify(this.data.barList))
		})
	},
	setSearchValue(e) {
		this.setData({
			"searchPetBreed": e.detail.value
		})
	},
	// 初始化宠物编辑信息
	initPetInfo(e) {
		const { title } = e.currentTarget.dataset;
		let setPetKey = "";

		switch (title) {
			case "宠物昵称":
				setPetKey = "PetNickName";
				break;
			case "宠物类型":
				setPetKey = "PetType";
				break;
			case "宠物性别":
				setPetKey = "PetGender";
				break;
			case "宠物品种":
				setPetKey = "PetBreed";
				break;
			case "宠物生日":
				setPetKey = "PetBirthday";
				break;
		}
		if (setPetKey === "PetBreed") {
			this.setData({
				setPetKey: setPetKey,
				showIndexBar: true,
				searchBarList: JSON.parse(JSON.stringify(this.data.barList)) // 初始化搜索参数
			})
			return
		}
		if (setPetKey === "PetBirthday") {
			this.setData({
				showDatePickerPlus: true,
				setPetKey: setPetKey,
			})
			return;
		}
		this.setData({
			"editPetInfo.PetNickName": this.data.petInfo.PetNickName,
			"editPetInfo.PetType": typeof this.data.petInfo.PetType !== "number" ? 0 : this.data.petInfo.PetType,
			"editPetInfo.PetGender": typeof this.data.petInfo.PetGender !== "number" ? 0 : this.data.petInfo.PetGender,
			setPetTitle: title,
			setPetKey: setPetKey,
			showAlert: true,
			// confirmBtnDisable: setPetKey === "PetNickName" ? true : false
		});
	},
	// 关闭弹出框，清除状态
	closeReceivePop() {
		this.setData({
			"editPetInfo.PetNickName": "",
			"editPetInfo.PetType": "",
			"editPetInfo.PetGender": [],
			setPetTitle: "",
			showAlert: false,
			// confirmBtnDisable: true
		});
	},
	// 设置宠物信息
	setPetName(e) {
		if (e.detail.value.length > 10) {
			wx.showToast({
				icon: "none",
				title: '宠物名称不能超过十位',
			})
			this.setPetInfo(e.detail.value.slice(0, 10));
			return;
		}
		this.setPetInfo(e.detail.value);
	},
	setPetPick(e) {
		this.setPetInfo(e.detail.value[0]);
	},
	// 确定弹窗编辑-将数据填入编辑变量
	setPetInfo(value) {
		this.setData({
			[`editPetInfo.${this.data.setPetKey}`]: value,
			// confirmBtnDisable: value && value !== this.data.petInfo[this.data.setPetKey] ? false : true
		})
	},
	// 确定弹窗编辑-将数据填入正式变量
	confirmEditInfo() {
		if (this.data.editPetInfo[this.data.setPetKey] !== this.data.petInfo[this.data.setPetKey]) {
			if (this.data.setPetKey === "PetType") {
				this.setData({
					[`petInfo.${this.data.setPetKey}`]: this.data.editPetInfo[this.data.setPetKey],
					"petInfo.PetBreed": null
				})
				this.getPetOptions(3, "barList", this.data.pickInfo[this.data.setPetKey][this.data.editPetInfo[this.data.setPetKey]].key);
			} else {
				this.setData({
					[`petInfo.${this.data.setPetKey}`]: this.data.editPetInfo[this.data.setPetKey]
				})
			}
		}
		this.closeReceivePop();
		this.checkPetInfo();
	},
	// 获取宠物信息参数：性别、品种
	getPetOptions(Type, setKey, ParentKey = "") {
		let self = this;
		var postData = {
			MallID: getApp().globalData.mallId,
			Type: Type,
			ParentKey: ParentKey
		}
		return new Promise((reslove, reject) => {
			common.invokeAPI(getApp().globalData.domain + "api/customv2/BFC/GetOptions", postData, {
				isShowLoading: true,
				successCallback: function (res) {
					if (res && res.d) {
						self.setData({
							[setKey]: res.d,
						})
					}
					reslove();
				},
				errorCallback: function (err) {
					common.showToast(typeof err.e == 'undefined' ? '网络异常,请重试' : err.e);
					reject();
				},
			})
		})
	},
	// 获取宠物详细信息-回填
	getPetDetail() {
		let self = this;
		var postData = {
			MallID: getApp().globalData.mallId,
			ID: self.data.petId
		}
		common.invokeAPI(getApp().globalData.domain + "api/customv2/BFC/GetPetInfo", postData, {
			isShowLoading: true,
			successCallback: function (res) {
				if (res && res.d) {
					self.setData({
						"petInfo.PetNickName": res.d.petNickName,
						"petInfo.PetType": self.data.pickInfo.PetType.findIndex(item => item.key === res.d.petType),
						"petInfo.PetGender": self.data.pickInfo.PetGender.findIndex(item => item.key === res.d.petGender),
						"petInfo.PetBreed": {
							key: res.d.petBreed,
							value: res.d.petBreedName
						},
						"petInfo.PetBirthday": res.d.petBirthday.slice(5, 10),
						"petInfo.PetAvatar": res.d.petAvatar,
						initDate: res.d.petBirthday.slice(0, 10)
					})
					self.setData({
						referenceInfo: JSON.parse(JSON.stringify(self.data.petInfo))
					})
					self.getPetOptions(3, "barList", res.d.petType);
				}
			},
			errorCallback: function (err) {
				common.showToast(typeof err.e == 'undefined' ? '网络异常,请重试' : err.e);
			},
		})
	},
	// 选择宠物品种
	chooseItem(e) {
		this.setData({
			"petInfo.PetBreed": e.detail,
			showIndexBar: false
		})
		this.checkPetInfo();
	},
	// 关闭索引栏-back按钮
	hideIndexBar() {
		this.setData({
			showIndexBar: false
		})
	},
	// 设置宠物生日
	submitPetBirthday(e) {
		this.setData({
			showDatePickerPlus: false,
			'petInfo.PetBirthday': e.detail.dateStr
		})
		this.checkPetInfo();
	},
	// 检测数据是否改变以及是否为空
	checkPetInfo() {
		let disable = false;
		// 编辑状态下，检测数据是否有改变
		if (this.data.petId) {
			if (JSON.stringify(this.data.petInfo) == JSON.stringify(this.data.referenceInfo)) {
				disable = true;
			}
		}
		// 检测各项是否为空
		if (!disable) {
			disable = Object.keys(this.data.petInfo).some(key => {
				return this.data.petInfo[key] === undefined || this.data.petInfo[key] === null || this.data.petInfo[key] === "";
			})
		}
		this.setData({
			submitDisable: disable
		})
	},
	// 提交宠物信息
	submit() {
		const self = this;
		var postData = {
			MallID: getApp().globalData.mallId,
			"PetNickName": this.data.petInfo.PetNickName,
			"PetAvatar": this.data.petInfo.PetAvatar,
			"PetType": this.data.pickInfo.PetType[this.data.petInfo.PetType].key,
			"PetGender": this.data.pickInfo.PetGender[this.data.petInfo.PetGender].key,
			"PetBreed": this.data.petInfo.PetBreed.key,
			"PetBirthday": `2018-${this.data.petInfo.PetBirthday} 00:00:00`
		}
		if (this.data.petId) {
			postData.ID = this.data.petId;
		}
		wx.showLoading({
			title: `${self.data.petId ? '修改' : '添加'}中`,
		})
		common.invokeAPI(getApp().globalData.domain + "api/customv2/BFC/EditPetsInfo", postData, {
			successCallback() {
				common.showToast(`${self.data.petId ? '修改' : '添加'}成功`);
				wx.hideLoading();
				setTimeout(() => {
					wx.navigateBack({
						delta: 1
					})
				}, 1000);
			},
			errorCallback(err) {
				wx.hideLoading();
				common.showToast(typeof err.e == 'undefined' ? '网络异常,请重试' : err.e);
			},
		})
	},
	// 弹出删除确认框
	delPet() {
		this.setData({
			showConfirm: true
		})
	},
	// 删除确认
	confirmDelete() {
		let self = this;
		var postData = {
			MallID: getApp().globalData.mallId,
			ID: this.data.petId
		}
		common.invokeAPI(getApp().globalData.domain + "api/customv2/BFC/DeletePetInfo", postData, {
			isShowLoading: true,
			successCallback() {
				self.cancelDelete();
				common.showToast('删除成功');
				setTimeout(() => {
					wx.navigateBack({
						delta: 1
					})
				}, 1000);
			},
			errorCallback(err) {
				common.showToast(typeof err.e == 'undefined' ? '网络异常,请重试' : err.e)
			},
		})
	},
	// 取消删除
	cancelDelete() {
		this.setData({
			showConfirm: false
		})
	}
}));
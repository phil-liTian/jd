
const master = require("../../../../utils/app/master.js");
const common = require("../../../../utils/common.js");
const app = getApp();


Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
		
	isIphoneX: app.globalData.isIphoneX || false,
    showPlaceholder: true, //是否显示placeholder
    txtInput: '', //搜索框內容
    isfocus: false, //是否聚焦
    showSearchPage: false, //显示搜索页面
    searchHistoryData: [], //搜索历史
    searchEnd: true, //搜索结果是否有商品

    categoryData: [], //分类数据左侧
    currentTab: 0, //当前选中
		searchList:[],//搜索列表
    categoryDataList: [], //分类内容数据
    tabbarList: [],
		recommendData: {}, //推荐位
		cancleName: '取消',
    nosearchdata: false,//搜索时候无数据展示
		tabbarIdx:"",
  },
	/**
   * 用户点击右上角分享
   */
	onShareAppMessage: function () {
		this.closepal();
		let shareUrl = this.shareUrl;

		return {
			title: "积分商城",
			path: shareUrl,
		}
	},
  
  onLoad: function() {
		let self = this;
		this.getCategory();
		this.getCustomIcon("XTD_ShopBottomTab",function(CustomIconList){
			var rule='mallcoo.cn\\/a\\/shopping\\/\\d*\\/product\\/categorylist'
			CustomIconList.forEach((item,index) => {
				let catchRule = item.Url && new RegExp(rule, "i").exec(item.Url)
				if(catchRule){
					self.setData({
						tabbarIdx:index
					})
				}
			});
			 self.setData({
				tabbarList:CustomIconList
			 })
		})
		// this.setData({
		// 	tabbarList: [
		// 		{
		// 			name: '首页',
    //       icon: 'icon3-tabbar-1',
    //       icon_selected: 'icon3-tabbar-11',
    //       src: self.domain + "a/shopping/" + getApp().globalData.mallId + "/Home/Index",
		// 		},
		// 		{
		// 			name: '分类',
		// 			icon: 'icon3-tabbar-2',
    //       icon_selected: 'icon3-tabbar-22',
		// 			src: self.domain + "a/shopping/" + getApp().globalData.mallId + "/product/CategoryList",
		// 		},
		// 		{
		// 			name: '购物车',
		// 			icon: 'icon3-tabbar-3',
    //       icon_selected: 'icon3-tabbar-33',
		// 			src: self.domain + "a/shopping/" + getApp().globalData.mallId + "/user/shoppingcart",
		// 		},
		// 		{
		// 			name: '我的订单',
		// 			icon: 'icon3-tabbar-4',
    //       icon_selected: 'icon3-tabbar-44',
		// 			src: self.domain + "a/shopping/" + getApp().globalData.mallId + "/order/list",
		// 		},
		// 		{
		// 			name: '个人中心',
		// 			icon: 'icon3-tabbar-5',
    //       icon_selected: 'icon3-tabbar-55',
		// 			src: self.domain + "a/user/" + getApp().globalData.mallId + "/center",
		// 		},

		// 	]

   // })

  },
	
  // 获取分类数据
  getCategory: function() {
		let self = this;
		common.invokeAPI(self.domain + 'api/shopping/Category/GetParentCategoryList?_mid=' + getApp().globalData.mallId, {}, {
			successCallback: function (res) {
				if (res.m == 1 && res.d !=null ) {
					var datalist = res.d;
					self.getcategoryData(datalist[0].ID,datalist[0].Name);
					for (var i in datalist) {
						if (common.isNullOrEmpty(datalist[i].Picture)){
							datalist[i].Picture = '';
						}else{
							datalist[i].Picture = common.formatImgUrl(datalist[i].Picture, 524, 240, 1, 100, 'png');
						}
						if (!common.isNullOrEmpty(datalist[i].SysfunctionResUrl)) {
							datalist[i].url = datalist[i].SysfunctionResUrl
						} else {
							datalist[i].url = '';
						}
					}
					self.setData({
						categoryData: datalist
					})
					
				}

			}
		})
  },
	// 获取分类数据右侧
	getcategoryData: function (parentid, parentName) {
		let self = this;
		common.invokeAPI(self.domain + 'api/shopping/Category/GetChildrenCategoryList?_mid=' + getApp().globalData.mallId + "&parentID=" + parentid, {}, {
			successCallback: function (res) {
				if (res.m == 1 && res.d != null) {
					var datalist = res.d;
					for (var i in datalist){
						datalist[i].Picture = common.formatImgUrl(datalist[i].Picture, 210, 210, 1, 100, 'png');
						var url ='';
						if (datalist[i].IsSupportJumpOtherUrl){
							datalist[i].url = datalist[i].SysfunctionResUrl
						}else{
							datalist[i].url = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/list?cateID=' + datalist[i].ID + "&parentID=" + parentid + "&parentName=" + parentName 
						}
						
					}
					self.setData({
						categoryDataList: datalist
					})
				}

			}
		})
	},
  //切换左侧分类
  checkmenu: function(event) {
    var cur = event.currentTarget.dataset.current
		var categoryDataId = this.data.categoryData[cur].ID;
		var parentName = this.data.categoryData[cur].Name;
    this.setData({
      currentTab: cur,
			categoryDataList:[]
      //categoryDataList: categoryDataList,
    })
		this.getcategoryData(categoryDataId,parentName);
		
  },
  // 获取搜索历史数据
  getHistory: function() {
    // this.setData({
    //   searchHistoryData: historyData.data,
    // })
  },
  //输入框聚焦
  bindfocus: function() {
		this.searchHistoryList();
    this.setData({
			hiddenHispanel: false,
      showSearchPage: true,
      searchEnd: true,
    })
  },
  // 输入框失去焦点
  bindblur: function() {
		this.setData({
			searchEnd: false,
		})
	},
  // 键盘输入触发
  bindinput: function(event) {
    var txtInput = event.detail.value
    let ishow = true;
		var cancleName = '取消';
    if (txtInput) {
      ishow = false,
			cancleName = '搜索';
    }
    this.setData({
      showPlaceholder: ishow,
      txtInput: txtInput,
			cancleName: cancleName,
			searchList: []
    })
		this.suggestJS();	

  },

  // 点击完成触发
  bindconfirm: function() {
    var searchEnd = false
    this.setData({
      searchEnd: searchEnd,
			searchList: []
    })

		this.reachBtn();
	
  },
  //取消
  cancel: function() {
		if (this.data.showPlaceholder) {
			this.setData({
				txtInput: '',
				isfocus: false,
				showPlaceholder: true,
				showSearchPage: false,
			})
		} else {
			this.setData({
				searchList: []
			})
			this.reachBtn();
		}
    
  },
  //清空搜索内容
  clearSearch: function() {
    this.setData({
      txtInput: '',
      isfocus: true,
      showPlaceholder: true,
			cancleName : '取消',
      hiddenHispanel: false,
      showSearchPage: true,
      searchEnd: true,
    })
    // this.bindfocus()
  },
  //清空历史搜索
  clearHistory: function() {
		var that = this;
		wx.removeStorage({
			key: 'shoppingproductcategorylistSearch' + getApp().globalData.mallId,
			success: function (res) {
				that.searchHistoryList();
			}
		})
		// wx.showModal({
		// 	title: '提示',
		// 	content: '确认要删除全部搜索记录么？',
		// 	success(res) {
		// 		if (res.confirm) {
		// 			wx.removeStorage({
		// 				key: 'shoppingproductcategorylistSearch' + getApp().globalData.mallId,
		// 				success: function (res) {
		// 					that.searchHistoryList();
		// 				}
		// 			})
		// 		} else if (res.cancel) {
		// 			console.log('用户点击取消')
		// 		}
		// 	}
		// })
  },
	/**
	* 显示主体内容
	*/
	showShopWrap: function () {
		this.setData({
			txtInput: '',
			// isfocus: false,
			showPlaceholder: true,
			showSearchPage: false,
		})
  },
	/**
   *确认按钮
   */
	reachBtn: function () {
		let self = this;
		var listOld = [];
		var listNew = [];
		var str = self.data.txtInput;
		if (typeof str != undefined && !common.isNullOrEmpty(str)) {
			var v = decodeURI(str.replace(/(^\s*)|(\s*$)/g, "")); //清空输入文本的两侧空格
		} else {
			var v = str;
		}
		var url = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/searchresult/list?txtInput=' + str;
		common.goRoutePage(url);
		self.setData({
			txtInput: '',
			isfocus: false,
			showPlaceholder: true,
			showSearchPage: false,
		})
		try {
      const value = wx.getStorageSync('shoppingproductcategorylistSearch' + getApp().globalData.mallId);
			if (value) {
				listOld = JSON.parse('[' + value + ']');
			}
			var id = '',
				name = str;
			var url = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/searchresult/list?txtInput=' + str;
			var itemStr = `{"ID":"${id}","Name":"${name}","url": "${url}"}`;
			listNew.push(JSON.parse(itemStr));
			if (listOld.length) {
				for (var i in listOld) {
					if (listOld[i].Name == name) {
						return;
					}
					listNew.push(listOld[i]);
					if (i >= 9) {
						return false;
					}
				}
			}
			var str = JSON.stringify(listNew);
			wx.setStorage({
        key: 'shoppingproductcategorylistSearch' + getApp().globalData.mallId,
				data: str.substr(1).substr(0, str.length - 2),
			})
		} catch (e) {
			console.log(e)
		}
	},
	/**
   * 查询搜索结果
   */
	suggestJS: function (str) {
		var that = this;
    var str = that.data.txtInput;
		if (typeof str != undefined && !common.isNullOrEmpty(str)) {
			var v = decodeURI(str.replace(/(^\s*)|(\s*$)/g, "")); //清空输入文本的两侧空格
		} else {
			var v = str;
		}
		if (v != '') {
		} else {
			this.searchHistoryList();
			return;
		}

		// var url = that.domain + 'a/shopping/' + getApp().globalData.mallId + '/searchresult/list?txtInput=' + str;
		// common.goRoutePage(url);

		// this.setData({
		// 	txtInput: '',
		// 	isfocus: false,
		// 	showPlaceholder: true,
		// 	showSearchPage: false,
		// })
		var url = that.domain + 'api/shopping/SearchProduct/SearchProduct?mallID=' + getApp().globalData.mallId + "&uID=0" + "&pi=1" + "&ps=100" + "&key=" + v
		common.invokeAPI(url, {}, {
			successCallback: function (res) {
				if (res.m == 1 && res.d.ProducList != null && res.d.ProducList.length > 0) {
					var list = [];
					for (var i = 0; i < res.d.ProducList.length; i++) {
						var data = res.d.ProducList[i];
						var urlold = "i1.mallcoo.cn/";
						var url = data.PhotoDefault;
						if (url.indexOf(urlold) != -1) {
							url = url.substring(url.indexOf(urlold) + urlold.length);
						}
						//data.img = common.formatImgUrl(url, 165, 165, 1, 100, 'png');
						data.pageurl = that.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/detail?id=' + data.ID + "&sid=" + data.ShopID
						list.push(data);
					}
					var pageIndex = ++that.data.pageindex;
					that.setData({
						searchList: list,
            nosearchdata: false
					})
				
        } else {
          that.setData({
            nosearchdata: true
          })
        } 
			},
			errorCallback: function (res) {
        that.setData({
          nosearchdata: true
        })
				console.log("errorCallback = " + JSON.stringify(res));
			}
		});
	},

  /**
   * 将搜索结果保存到本地
   */
	setLocalShopSearch: function (e) {
		var listOld = [];
		var listNew = [];
		var self = this;
		var data = e.currentTarget.dataset.url;
		var url = data.pageurl;
		common.goRoutePage(url);
		self.setData({
			showSearchPage: false,
			showPlaceholder: true,
			txtInput: '',
		})
		try {
			const value = wx.getStorageSync('shoppingproductcategorylistSearch' + getApp().globalData.mallId);
			if (value) {
				listOld = JSON.parse('[' + value + ']');
			}

			var id = data.ID,
				name = data.Name,
				url = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/detail?id=' + data.ID + "&sid=" + data.ShopID

			var itemStr = `{"ID":"${id}","Name":"${name}","url": "${url}"}`;

			listNew.push(JSON.parse(itemStr));
			if (listOld.length) {
				for (var i in listOld) {
					if (listOld[i].ID == id) {
						return;
					}
					listNew.push(listOld[i]);
					if (i >= 9) {
						return false;
					}
				}
			}
			var str = JSON.stringify(listNew);
			wx.setStorage({
				key: 'shoppingproductcategorylistSearch' + getApp().globalData.mallId,
				data: str.substr(1).substr(0, str.length - 2),
			})
		} catch (e) {
			console.log(e)
		}


	},
	/**
   * 查询搜索记录
  */
	searchHistoryList: function () {
		var that = this;
		try {
			const value = wx.getStorageSync('shoppingproductcategorylistSearch' + getApp().globalData.mallId)
			if (value) {
				that.setData({
					searchHistoryData: JSON.parse('[' + value + ']'),
				})
			} else {
				that.setData({
					searchHistoryData: []
				})
			}
		} catch (e) {
			console.log(e)
		}
	},
  
	gonextpage: function (e) {
		let self = this;
		var url = e.currentTarget.dataset.url;
		common.goRoutePage(url);
		self.setData({
			showSearchPage: false,
			showPlaceholder: true,
			txtInput: '',
		})

	},
		//获取底部按钮
		getCustomIcon:function(Code,CallbackFunction)
		{
			var postData={
				MallID: getApp().globalData.mallId,
				Code: Code
			}
			common.invokeAPI(getApp().globalData.domain + 'api/custom/Common/GetIconList', postData, {
				successCallback: function(res) {
					console.log(res)
					var list=res.d||[]
					list.forEach(item => {
						 if(item.Icon){
							item.Icon=common.formatImgUrl(item.Icon, 44 * 2, 44 * 2,0,100);
						 }
					});
					if(typeof CallbackFunction=="function"){
						CallbackFunction(res.d||[])
					}
				},
				errorCallback: function(res) {
					console.log("获取"+Code+"失败")
				},
			})
		},
	// 跳转
  redirectTo: function(e) {
		let url = e.currentTarget.dataset.url
		var rule='((mallcoo.cn\\/a\\/shopping\\/\\d*$)|(mallcoo.cn\\/a\\/shopping\\/\\d*\\/home))'
		let catchRule = url && new RegExp(rule, "i").exec(url)
		if(catchRule){
				common.goRoutePage(url,'redirectTo'); 
		}else{
			common.goRoutePage(url)
		}
  },
}))

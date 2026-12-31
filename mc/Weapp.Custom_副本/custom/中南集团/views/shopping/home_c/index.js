const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    
	swiperlist:[],
    indicatorDots: false,
    autoplay: true,
    currentSwiper: 0,
    categoryList: [],
	productCategoryList:[],
    categoryWidth: '',
    categoryLineMove: '',
		tabbarList: [],
		beginShare: false,
    dtoData: { isShowShopList: false, showShopTitle: '品牌推荐', dtolist: [], shopCount:0},//首页新增模块
		mallTitle: "",
		mallConfig:{
			moreMallUrl : `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/selectmall?key=1`
		},
  },
	//点击分享操作
	shareThis: function () {
		this.setData({
			beginShare: true
		});
	},

	closepal: function () {
		this.setData({
			beginShare: false
		});
	},
  /**
   * 用户点击右上角分享
   */
	onShareAppMessage: function () {
		this.closepal();
		let shareUrl = this.shareUrl;

		return {
			
      title: this.data.mallTitle,
			path: shareUrl,
			imageUrl: this.data.swiperlist[0].Photo,
		}
	},

  onLoad: function() {
		let c_mid = common.getCookie('c_selectMallId')
		if (!common.isNullOrEmpty(c_mid)) {//不为空，
			 this.selectMallId = c_mid
		}

		let cancelSelectMallId = common.getCookie('cancelSelectMallId')
		if (!common.isNullOrEmpty(cancelSelectMallId)) {//不为空，
			 this.selectMallId = cancelSelectMallId
		}
		let self= this;
    this.getMallCustomName();
		this.getswiperList();
this.getdtoList();
    this.getCategory();
    this.getdtoList();
		this.setData({
			tabbarList:[
				{
					name: '首页',
					icon: 'icon3-tabbar-1',
					icon_selected: 'icon3-tabbar-11',
					src: self.domain + "a/shopping/" + getApp().globalData.mallId +"/Home/Index",
				},
				{
					name: '分类',
					icon: 'icon3-tabbar-2',
					icon_selected: 'icon3-tabbar-22',
					src: self.domain + "a/shopping/" + getApp().globalData.mallId + "/product/CategoryList",
				},
				{
					name: '购物车',
					icon: 'icon3-tabbar-3',
					icon_selected: 'icon3-tabbar-33',
					src: self.domain + "a/shopping/" + getApp().globalData.mallId + "/user/shoppingcart",
				},
				{
					name: '我的订单',
					icon: 'icon3-tabbar-4',
					icon_selected: 'icon3-tabbar-44',
					src: self.domain + "a/shopping/" + getApp().globalData.mallId + "/order/list",
				},
				{
					name: '个人中心',
					icon: 'icon3-tabbar-5',
					icon_selected: 'icon3-tabbar-55',
					src: self.domain + "a/user/" + getApp().globalData.mallId + "/center", 
				},

      ]
     
    });
	//动态读scrollview高度
    var that=this;
     wx.getSystemInfo({
        success: function (res) {
           wx.createSelectorQuery().select('#www').boundingClientRect(function (rect) {
              var is_1_height = Number(rect.height) // 节点的宽度
                that.setData({
                   height: is_1_height
                });
            }).exec();
        }
		});
		this.getMallName()
		this.getCustomLocation()
  },
  swiperChange: function(e) {
    this.setData({
      currentSwiper: e.detail.current,
    })
  },
  //点击更多跳转到商户列表页面
  goshoplist:function(){
    var url = this.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/shoplist?parentName=' + this.data.dtoData.showShopTitle;
    common.goRoutePage(url);
    // wx.navigateTo({
    //   url: '/views/shopping/product/shoplist/list?parentName=' + this.data.dtoData.showShopTitle,
    // })
  },
  getdtoList:function(){
    let self = this;
    var url = self.domain + 'api/shopping/shop/getshowshopList?_mid=' + getApp().globalData.mallId + "&ps=8";
    common.invokeAPI(url, {}, {
      successCallback: function (res) {
        if (res != null && res.d != null && res.d.ShowShopConfigModelList != null  && res.d.ShowShopConfigModelList .length >0) {
          var data = res.d;
          var urlold = "i1.mallcoo.cn/";
          for (var i=0; i < data.ShowShopConfigModelList.length;i++){
            var dataitem = data.ShowShopConfigModelList[i];
            dataitem.ShopName = common.isNullOrEmpty(dataitem.ShopName) ? '' : dataitem.ShopName;
            var gourl = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/list?cateID=""' + '&shopID=' + dataitem.ShopID;
            if (common.isNullOrEmpty(dataitem.ShopLogo)){
              dataitem.ShopLogo = "https://i1.mallcoo.cn/sp_mall/6ai5i8fb-46a9-40e1-a98d-dd551299ef86.png";
            }else{
              var url = dataitem.ShopLogo ;
              if (url.indexOf(urlold) != -1) {
                url = url.substring(url.indexOf(urlold) + urlold.length);
              }
              dataitem.ShopLogo = common.formatImgUrl(url,200,100,0,100,'jpg',1)
            }
            dataitem.gourl = gourl;
          }
          var title = '品牌推荐';
          if (!common.isNullOrEmpty(res.d.ShowShopTitle)) {
            title = res.d.ShowShopTitle;
          }
          self.setData({
            dtoData: { isShowShopList: data.IsShowShopList, showShopTitle: title, dtolist: data.ShowShopConfigModelList,shopCount:res.d.ShowShopCount }
          })
        }
      }
    })

  },
 //滚动屏数据
	getswiperList:function(){
		let self = this;
		//var postData = { ftype: 1, _mid: getApp().globalData.mallId};
		var url = self.domain + 'api/shopping/Template/GetFocusPhoto?_mid=' + getApp().globalData.mallId + "&ftype=1";
		common.invokeAPI(url , {}, {
			successCallback: function (res) {
				if (res != null && res.d != null){
					var data = res.d.PhotoInfoList;
						for(var i in data){
							data[i].Photo = common.formatImgUrl(data[i].Photo, 710, 320, 0,100);
							var url = data[i].Url;
							if (data[i].TargetPageType== 1){//商品列表
								url = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/list?cateID=' + data[i].CategoryID +  '&parentName=' + data[i].Name;
							}else if (data[i].TargetPageType == 2){//商品详情
								url = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/detail?id=' + data[i].ActivityID;
							}
							data[i].Url = url;
						}
						self.setData({
							swiperlist:data,
						})
				}


			}
		})
	},
  // 首页分类
  getCategory: function() {
		let self = this;
		var postData = {_mid: getApp().globalData.mallId };
		common.invokeAPI(self.domain + 'api/shopping/Chosen/GetList?_mid=' + getApp().globalData.mallId,{}, {
			successCallback: function (res) {
				if (res != null && res.d != null) {
					var data = res.d.ChosenCategoryList;
					for (var i in data) {
						data[i].Photo = common.formatImgUrl(data[i].Photo, 200, 100,0,100);
            
            if (data[i].IsSupportJumpOtherUrl) {
              data[i].url = data[i].SysfunctionResUrl
            } else {
							data[i].url = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/list?cateID=' + data[i].CustomerCategoryID  + '&parentName=' + data[i].Name;
            }
					}
					var productlist = res.d.ProductCategoryList;
					for (var i in productlist) {
						
            productlist[i].url = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/chosen/List?cid=' + productlist[i].ID ;//点击更多跳转
           
						for (var g in productlist[i].ProductChosenList) {
							if (productlist[i].DisplayType== 1){//矩阵展示
								productlist[i].ProductChosenList[g].Photo = common.formatImgUrl(productlist[i].ProductChosenList[g].Photo, 144 * 2, 145 * 2,0,100);
								if(!common.isNullOrEmpty(productlist[i].Photo_Decorate)){
									productlist[i].ProductChosenList[g].Photo_Decorate = common.formatImgUrl(productlist[i].Photo_Decorate, 144 * 2, 145 * 2,0,100,'_raw');
								}
							}
							if (productlist[i].DisplayType == 2) {//平铺展示
								productlist[i].ProductChosenList[g].Photo = common.formatImgUrl(productlist[i].ProductChosenList[g].Photo, 90 * 2, 90 * 2,0,100);
								if(!common.isNullOrEmpty(productlist[i].Photo_Decorate)){
									productlist[i].ProductChosenList[g].Photo_Decorate = common.formatImgUrl(productlist[i].Photo_Decorate, 90 * 2, 90 * 2,0,100,'_raw');
								}
							}
							var gourl = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/detail?id=' + productlist[i].ProductChosenList[g].ItemID;
							if (!common.isNullOrEmpty(productlist[i].ProductChosenList[g].SysfunctionResUrl)){
								gourl = productlist[i].ProductChosenList[g].SysfunctionResUrl;
							}
							productlist[i].ProductChosenList[g].url = gourl;
							if (common.isNullOrEmpty(productlist[i].ProductChosenList[g].MarketPrice) || productlist[i].ProductChosenList[g].MarketPrice <=0){
								productlist[i].ProductChosenList[g].MarketPrice = 0;
							}
						}
					//	ProductChosenList
					}
					self.setData({
						categoryList: data,
						productCategoryList: productlist
					})
					var categoryWidth =
						self.data.categoryList.length > 8 ? Math.ceil(self.data.categoryList.length / 2) : 4

					self.setData({
						categoryWidth: categoryWidth,
					})
				}


			}
		})
  },

  //获取商场自定义商城名称
  getMallCustomName: function () {
    let self = this;
    //var postData = { id: self.data.id, _mid: getApp().globalData.mallId };
    common.invokeAPI(self.domain + 'api/shopping/Config/GetMallCustomName?_mid=' + getApp().globalData.mallId, {}, {
      successCallback: function (res) {
        if (res != null && res.d != null) {
          let title = res.d;
          if(common.isNullOrEmpty(title)){
            self.setData({
              mallTitle: "到家电商"
            })
          }else{
            self.setData({
              mallTitle: title
            })
          }
        }else{
          self.setData({
            mallTitle: "到家电商"
          })
        }
      },
      errorCallback: function (res) {
        self.setData({
          mallTitle: "到家电商"
        })
      }
    })
  },

  eventhandle: function(e) {
    var b =
      e.detail.scrollLeft /
      (e.detail.scrollWidth - wx.getSystemInfoSync().windowWidth)
    var categoryLineMove = b * 32
    this.setData({
      categoryLineMove: categoryLineMove,
    })
	},
	// 跳转
  redirectTo: function(e) {
		let url = e.currentTarget.dataset.url
		//一级页redirectTo
		if(url == this.data.tabbarList[1].src){
				
				common.goRoutePage(url,'redirectTo'); 
		}else{
			common.goRoutePage(url)
		}
	}, //获取mall名称
	getMallName: function() {
		var that = this
		let postData = {
			ID: getApp().globalData.mallId,
		}
		common.invokeAPI(getApp().globalData.domain + 'api/home/Mall/Get', postData, {
			successCallback(res) {
				var mallConfig=that.data.mallConfig
				if (res.d) {
					mallConfig.mallName=res.d.Name
							that.setData({ mallConfig: mallConfig })
				}
			},
			errorCallback(err) {},
		})
	},
//定制版切换商场
getCustomLocation:function() {
	if (!getApp().globalData.setMallStatus) {
		getApp().globalData.setMallStatus = 0
	}
	let that = this
	let postData = {
		MallID: getApp().globalData.mallId,
		ConfigKey: 'ZNJT_Home_MallList',
	}
	common.invokeAPI(this.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
		successCallback: function(res) {
			let mallConfig = JSON.parse(res.d.ConfigValue)
			var mConfig=that.data.mallConfig
			mConfig.mallCount=mallConfig.MallCount
			that.setData({ mallConfig: mConfig})
			let configValue = mallConfig.Citys
			wx.getLocation({
				type: 'wgs84',
				success(res) {
					let { latitude, longitude } = res
					//记录第一个的距离
					for (var i in configValue) {
						let minDistance = 0
						let nearBy = {}
						let midMallDistance = common.getDistance(
							latitude,
							longitude,
							configValue[i].Mall[0].Location.Latitude,
							configValue[i].Mall[0].Location.Longitude
						) 
						nearBy=configValue[i].Mall[0]
						for (var n in configValue[i].Mall) {
							let location = configValue[i].Mall[n].Location
							let distance = common.getDistance(latitude, longitude, location.Latitude, location.Longitude)
							configValue[i].Mall[n].distance = distance
							if (distance < midMallDistance) {
								midMallDistance = distance
								nearBy=configValue[i].Mall[n]
							}
						}
						configValue[i].distance = midMallDistance
						configValue[i].nearBy=nearBy
						//configValue[i].mall.sort(function (a, b) { return a.distance - b.distance });
					}
					configValue.sort(function(a, b) {
						return a.distance - b.distance
					})
					console.log('JSON.stringify configValue == ' + JSON.stringify(configValue))
					let minDistance=configValue[0].distance
					let nearBy= configValue[0].nearBy
					if (getApp().globalData.mallId != nearBy.MallId && getApp().globalData.setMallStatus == 0) {
						let mallid = common.getCookie('selectMallId')
						if (!common.isNullOrEmpty(mallid) && !that.selectMallId) {
							//不一致且非首次进入
							that.setData({
								isShowModal: true,
								isShowMallName:false,
								nearby: {
									minDistance,
									nearbyLocation: nearBy,
								},
							})
						} else {
							//不一致且首次进入
							if (nearBy.MallId && common.isNullOrEmpty(mallid)) {
								that.setData({
									isShowModal: true,
									isShowMallName:false,
									nearby: {
										minDistance,
										nearbyLocation: nearBy,
									},
								})
							}
						}
						getApp().globalData.setMallStatus = 1 //弹窗的状态
					}
				},
				fail(res) {
					console.log('定位fail：', res)
					
					let mallid = common.getCookie('selectMallId')
					if (common.isNullOrEmpty(mallid)) {
						if(!that.selectMallId){
							that.selectMallId = getApp().globalData.mallId
							that.setData({
								isShowModal: true,
								isShowMallName: true
							})
						}
					}else{
						if(!that.selectMallId){
							that.selectMallId = getApp().globalData.mallId
							that.setData({
								isShowModal: true,
								isShowMallName: true
							})
						}
					}
				},
				complete(res) {},
			})
		},
		errorCallback: function(res) {
			console.log('或缺切换商场数据失败：', res)
		},
	})
},
confirmCallBack: function() {

	var self = this
	var showMallList = self.data.mallConfig;
	if(self.data.isShowMallName){
		//跳列表
		self.setData({
			isShowModal: false,
			isShowMallName: false
		})
		common.goRoutePage(showMallList.moreMallUrl);

	}else{
		self.setData({
			isShowModal: false,
			isShowMallName: false
		})
		let mid = this.nearBy.nearbyLocation.MallId
		this.selectMallId = mid
		// getApp().setMallId(mid)
		// common.switchMall()
		// common.setCookie('selectMallId', mid)
		common.setCookie('c_selectMallId', mid, 1)
		common.removeCookie('cancelSelectMallId')

		let url = getApp().globalData.domain + 'a/shopping/' + mid
		wx.navigateTo({
			url: '/pages/index/index?q=' + encodeURIComponent(url),
		})
		
	}
	
},

cancelCallBack: function() {
	this.setData({
		isShowModal: false,
		isShowMallName: false
	})
	this.selectMallId = getApp().globalData.mallId
	common.setCookie('cancelSelectMallId', getApp().globalData.mallId, 1);

},
}))


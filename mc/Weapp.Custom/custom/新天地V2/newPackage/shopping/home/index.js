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
		customCategory:[],
		tabbarIdx:"",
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
		let self= this;
    this.getMallCustomName();
		this.getswiperList();
this.getdtoList();
		this.getCustomIcon("XTD_ShopCategory",function(CustomIconList){
			var customCategory=[]
			CustomIconList.forEach((item,index) => {
				customCategory.push({
					 url:item.Url,
					 Photo:item.Icon,
					 Name:item.Name,
				})
			});
			self.setData({
				customCategory:customCategory
			 })
			self.getCategory()
		});
		this.get
		this.getdtoList();
		this.getCustomIcon("XTD_ShopBottomTab",function(CustomIconList){
			var rule='((mallcoo.cn\\/a\\/shopping\\/\\d*$)|(mallcoo.cn\\/a\\/shopping\\/\\d*\\/home))'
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
		// 	tabbarList:[
		// 		{   
		// 			name: '首页',
		// 			icon: 'icon3-tabbar-1',
		// 			icon_selected: 'icon3-tabbar-11',
		// 			src: self.domain + "a/shopping/" + getApp().globalData.mallId +"/Home/Index",
		// 		},
		// 		{
		// 			name: '分类',
		// 			icon: 'icon3-tabbar-2',
		// 			icon_selected: 'icon3-tabbar-22',
		// 			src: self.domain + "a/shopping/" + getApp().globalData.mallId + "/product/CategoryList",
		// 		},
		// 		{
		// 			name: '购物车',
		// 			icon: 'icon3-tabbar-3',
		// 			icon_selected: 'icon3-tabbar-33',
		// 			src: self.domain + "a/shopping/" + getApp().globalData.mallId + "/user/shoppingcart",
		// 		},
		// 		{
		// 			name: '我的订单',
		// 			icon: 'icon3-tabbar-4',
		// 			icon_selected: 'icon3-tabbar-44',
		// 			src: self.domain + "a/shopping/" + getApp().globalData.mallId + "/order/list",
		// 		},
		// 		{
		// 			name: '个人中心',
		// 			icon: 'icon3-tabbar-5',
		// 			icon_selected: 'icon3-tabbar-55',
		// 			src: self.domain + "a/user/" + getApp().globalData.mallId + "/center", 
		// 		},

    //   ]

    // });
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
						if(data[i].CustomerCategoryID==-1){
							data.splice(i, 1);
							break;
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
					data.push(...self.data.customCategory)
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
		var rule='mallcoo.cn\\/a\\/shopping\\/\\d*\\/product\\/categorylist'
		let catchRule = url && new RegExp(rule, "i").exec(url)
		if(catchRule){
				
				common.goRoutePage(url,'redirectTo'); 
		}else{
			common.goRoutePage(url)
		}
	}
		
}))


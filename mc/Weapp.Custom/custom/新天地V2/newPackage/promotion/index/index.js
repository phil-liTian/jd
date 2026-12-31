// views/shop/list/index.js
const common = require("../../../utils/common.js");
const master = require("../../../utils/app/master.js")
const app = getApp();

var $mid = 0;//10008;
var $Domain_Home_API = "";//'https://m-t.mallcoo.cn/api/home/';
var $Domain_Home_WebSite = "";//'https://m-t.mallcoo.cn/a/home/';
var $Domain_Map_WebSite = "";//'https://m-t.mallcoo.cn/a/map/';



//默认数据类型
const dataAttrObj = {
  hiddenActivityWrap: false, //是否隐藏内容主体
  hiddenHispanel: true, //是否隐藏搜索
  hiddenSeachRecording: true, //是否隐藏查询记录
  hiddenfilterBox: true, //是否隐藏分类弹窗框
  hiddenMask: true, //是否隐藏遮罩层
  focus: false,  //搜索框是否获取焦点
  key: '', // 默认搜索值
  categoryID: 0,  // 筛选时候id
  orderField: 6,  // 初始排序
  searchHistoryData: [], //历史记录数据
  searchListData: [], //搜索结果数据
  filtrateSelected: [],  // 分类数据
  promotionList:[],
  pageIndex: 1,
  pageSize: 1000,
  //navBarData: JSON.parse(JSON.stringify(navBarData)),  //顶部NavBar数据
  loadText: '', //加载提醒文案
  loading: true, //是否开启加载
  hasLoadingText: true, //显示加载提示文案
  hasNoDataText: false, //显示无数据文案
  scrollTop: 0,   //滚动条置顶,
  recommendData:{},//推荐位数据
  showrecomment: false,
  navBarData :[ {
    type: 'hot',
    title: '最热',
    eventName: 'getHotData',
    selected: true
  }, 
    {
      type: 'new',
      title: '最新',
      eventName: 'getNewData',
      selected: false
    },{
    type: 'sort',
    title: '筛选',
    eventName: 'getSortData',
    selected: false
  }],
  shopID:null
 
}

//Page Build
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: JSON.parse(JSON.stringify(dataAttrObj)),

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    if(!common.isNullOrEmpty(options.shopID)){
      this.setData({
        shopID: parseInt(options.shopID)
      })
    }
    wx.createSelectorQuery().select('#hd_nav1').boundingClientRect((rect) => {
      if (rect && rect.height) {
        this.setData({
          showBoxTopStyle: `top: ${rect.height}px;`
        })
      }
    }).exec();

    this.getCateData();
    
  },

  //关闭窗口,重置数据
  onHide: function(){
    setTimeout(() => {
      this.setData({
        ...JSON.parse(JSON.stringify(dataAttrObj))
      });
    },150)
  },

  onShow: function(){
    //重置数据

    var that = this;
    that.getrecommend()
    //MallID
    $mid = this.mallId;
    //WebSite
    $Domain_Home_API = getApp().globalData.ApiRootUrl_Hui;//home_api;
    $Domain_Home_WebSite = this.domain + 'a/hui/';//home_website;
    
    //设置默认分类
    if (this.options.cid) {
      this.setData({
        categoryID: this.options.cid
      })
    }
    
    // //设置默认搜索值
    // if (this.options.key) {
    //   this.setData({
    //     key: decodeURI(that.options.key)
    //   })
    // }
    //加载数据
    this.getData();
    
  },

  /**
   * 加载更多
   */
  loadMore: function(){
    if(this.data.loading){
      this.getData();
    }
  },

  /**
   * 加载商户数据
   */
  getData: function(){  
    wx.showLoading({
      mask: true,
      title: '加载中...',
    })
    var that = this;
    var postData = {
      MallID: that.mallId,
      pageIndex: that.data.pageIndex,
      orderField: that.data.orderField,
      dataType: 0,
      pageSize: 1000,
      CategoryID: that.data.categoryID,
      Type: 2,
      shopID:that.data.shopID
    }

    this.setData({
      loading: false
    })

    common.invokeAPI($Domain_Home_API + 'Promotion/GetList', postData, {
      successCallback: function (res) {
        
        var result = res.d.PromotionModelList; //商户数据
        
        if (result != null && result.length > 0) {

          if (result.length < that.data.pageSize) {
            var flag = false,
              tips = '以上为全部';
          }
          else {
            var flag = true,
              tips = '正在加载中...';
          }
          var seleckedList = [];
          for (var i = 0; i < result.length; i++) {
            var data = result[i];
            data.StartTime = common.dateFormat(new Date(data.StartTime), 'yyyy.MM.dd');
            data.EndTime = common.dateFormat(new Date(data.EndTime), 'yyyy.MM.dd');
            //data.DateTime = common.dateFormat(new Date(data.StartTime), 'yyyy-MM-dd');
            if (common.isNullOrEmpty(data.PhotoSmall)){
              data.PhotoSmall = "https://res.mallcoo.net/custom_mini/10763/images/coupon-default.png";
            }else{
              data.PhotoSmall = common.formatImgUrl(data.PhotoSmall, 180, 180, 1, 100, '_raw'); 
            }
            data.SubTitle = common.isNullOrEmpty(data.SubTitle) ? '' : data.SubTitle;
            data.DetailUrl = that.domain + 'a/hui/' + that.mallId + '/promotion/detail?id=' + data.ID + '&t=' + encodeURIComponent(data.Name);
            var itemId = data.CategoryID;
            for (var j = 0; j <that.data.filtrateSelected.length; j++) {
              var seleckeddata = that.data.filtrateSelected[j];
              var seleckedCategoryID = seleckeddata;
              if(seleckedCategoryID == itemId){
                 seleckedList.push(data);
              }
            }
            result[i] = data;
          }
          var list=[];
          if (that.data.filtrateSelected.length > 0) {//有筛选分类
            list = that.data.promotionList.concat(seleckedList);
            var pageIndex = ++that.data.pageIndex;
            if(list.length< 1){//未找到筛选项
              that.setData({
                hasLoadingText: false,
                hasNoDataText: true,
                loading: false,
              })
            }else{
              that.setData({
                promotionList: list,
                pageIndex: pageIndex,
                loading: flag,
                loadText: tips
              })
            }
            
          }else{//没有筛选分类时候
            list = that.data.promotionList.concat(result);
            var pageIndex = ++that.data.pageIndex;
            that.setData({
              promotionList: list,
              pageIndex: pageIndex,
              loading: flag,
              loadText: tips
            })
          }
          
         // wx.hideLoading()
        } else {
         //if (that.data.promotionList.length < 1){
            that.setData({
              hasLoadingText: false,
              hasNoDataText: true,
              loading: false,
            })
         // }
         
          
        }
        wx.hideLoading()
      },
      errorCallback: function (res) {
        that.setData({
          hasNoDataText: true,
          loading: false,
        })
        wx.hideLoading();
        wx.showToast({
          icon: "none",
          image: "https://i1.mallcoo.cn/sp_mall/6dgdyf6c-fc18-4ec2-a2af-4dfdfc463cac.png",
          title: '加载超时',
        })
        //console.log("errorCallback = " + JSON.stringify(res));
      }
    });
  },

  /**
   * 显示搜索内容
   */
  showHispanel: function () {
    this.setData({
      hiddenActivityWrap: true,
      hiddenHispanel: false,
      focus: true,
    })
    this.searchHistoryList();
  },

  /**
   * 显示主体内容
   */
  showShopWrap: function () {
    this.setData({
      hiddenActivityWrap: false,
      hiddenHispanel: true,
    })
  },

  /**
   * 查询搜索记录
  */
  searchHistoryList: function(){
    var that = this; 
    try{
      const value = wx.getStorageSync('promotionSearch' + $mid)
      if (value) {
        that.setData({
          searchHistoryData: JSON.parse('[' +value + ']'),
        })
      } else {
        that.setData({
          searchHistoryData: []
        })
      }
    }catch(e){
      console.log(e)
    }
  },

  /**
   * 删除搜索记录
   */
  removeLocalShop: function(){
    var that = this;
    wx.showModal({
      title: '提示',
      content: '确认要删除全部搜索记录么？',
      success(res) {
        if (res.confirm) {
           wx.removeStorage({
              key: 'promotionSearch' + $mid,
              success: function(res) {
                that.searchHistoryList();
              }
            })
        } else if (res.cancel) {
          console.log('用户点击取消')
        }
      }
    })
   
  },
  inputSearch: function(e){
    this.setData({
      key: e.detail.value
    })
    this.suggestJS();
  },

  /**
   * 查询搜索结果
   */
  suggestJS: function(str){
    var that = this;

    if(typeof str != undefined && !common.isNullOrEmpty(str)){
      var v = decodeURI(this.data.key.replace(/(^\s*)|(\s*$)/g, "")); //清空输入文本的两侧空格
    }else{
      var v = this.data.key;
    }

    if(v != ''){
      this.setData({
        hiddenSeachRecording: false
      })
    }else{
      this.setData({
        hiddenSeachRecording: true
      })
      this.searchHistoryList();
      return;
    }

    var postData = {
      MallID: that.mallId,
      KeyWord: '',
      CategoryID:0,
      Type: 2,
      pageIndex: 1,
      pageSize: 1000,
      dataType: 0,
      shopID:that.data.shopID
    }
    common.invokeAPI($Domain_Home_API + 'Promotion/GetList', postData, {
      successCallback: function (res) {
        that.setData({
          hiddenActivityWrap: true, //是否隐藏内容主体
          hiddenHispanel: false, //是否隐藏搜索
        })

        if (res != null && res.d.PromotionModelList != null && res.d.PromotionModelList.length > 0) {
          var result = res.d.PromotionModelList;
          var searchList = [];
          for (var i = 0; i < result.length; i++) {
            var titleStr = result[i].Name;
            var subTileStr = result[i].SubTitle;
            result[i].dataURL = $Domain_Home_WebSite + $mid + '/promotion/detail?id=' + result[i].ID;
            if ((!common.isNullOrEmpty(titleStr) && titleStr.indexOf(v)!=-1) || (!common.isNullOrEmpty(subTileStr) && subTileStr.indexOf(v)!=-1)){
              searchList.push(result[i]);
            }
            
          }
          that.setData({
            searchListData: searchList
          })
        }
      },
      errorCallback: function (res) {
        console.log("errorCallback = " + JSON.stringify(res));
      }
    });
  },
  //点击取消按钮
  cancelSearch:function(){

  },
  /**
   * 将搜索结果保存到本地
   */
  setLocalShopSearch: function(e){
    var listOld = [];
    var listNew = [];

    try {
      const value = wx.getStorageSync('promotionSearch' + $mid);
      if (value) {
        listOld = JSON.parse('[' + value + ']');
      }
      
      var id = e.currentTarget.dataset.id,
        name = e.currentTarget.dataset.name,
        subcategory = e.currentTarget.dataset.subtitle,
        //address = e.currentTarget.dataset.address,
        url = $Domain_Home_WebSite + $mid + '/promotion/detail?id='+ id;

      var itemStr = `{"id":"${id}","name":"${name}","subCategory":"${subcategory}","url": "${url}"}`;

      listNew.push(JSON.parse(itemStr));
      if (listOld.length) {
        for (var i in listOld) {
          if (listOld[i].id == id) {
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
        key: 'promotionSearch' + $mid,
        data: str.substr(1).substr(0, str.length - 2),
      })
    } catch (e) {
      console.log(e)
    }
  },

  /**
   * 初始数据状态
   */
  resetDataStatus: function(){
    this.setData({
      pageIndex: 1,
      loadText: '',
      loading: true,
      shopList: [],
      hasLoadingText: true,
      hasNoDataText: false,
    })
  },
//筛选选中了某个类型
  selectedSortMenu:function(e){
    let sortData = e.currentTarget.dataset.url;
    let cateData = this.data.filtrateData;
    let selectdata = this.data.filtrateSelected;
    for (var i in cateData) {
      if (cateData[i].CategoryID == sortData) {
        // cateData[i].selected = true;
        if (cateData[i].selected) {
          cateData[i].selected = false;
          for (var j in selectdata) {
            if (selectdata[j] == sortData) {
              selectdata.splice(j, 1);
            }
          }

        } else {
          cateData[i].selected = true;
          if (selectdata.indexOf(sortData) == -1) {
            selectdata.push(sortData);
          }
        }
      }
      //  else {
      //   cateData[i].selected = false;
      // }
    }
    this.setData({
      filtrateData: cateData,
      filtrateSelected: selectdata,
      categoryID: 0,
    })
    
  },
  filtrateSure:function(){
 
    this.setData({
      hiddenfilterBox: true,
      hiddenMask: true,
      promotionList:[],
      loadText: '', //加载提醒文案
      loading: true, //是否开启加载
      hasLoadingText: true, //显示加载提示文案
      hasNoDataText: false, //显示无数据文案
      pageIndex:1,
      pageSize:1000
    });
     
    this.getData();
    // if (this.data.filtrateSelected.length < 1){
     
    // }else{
    //  // for (var i in this.data.filtrateSelected) {
    //     this.setData({
    //       categoryID: this.data.filtrateSelected[0],
    //     })
    //     this.getData();
    //   //}
    // }
     
    
  },
  /**
   * 获取分类数据
   */
  getSortData:function(){
   this.setData({
     hiddenfilterBox:false,
     hiddenMask:false,
   })
  },
  getCateData: function(){
    let self = this;
    var categoryTypeRequestData = {
      MallID: self.mallId,
      CategoryID: -1,
      CategoryType: 2
    };
    common.invokeAPI(getApp().globalData.ApiRootUrl_Hui + "Promotion/GetActivityCategoryList", categoryTypeRequestData, {
      successCallback: function (res) {
        var data = res.d.CategoryList;////GetActivityCategoryList
        dataAttrObj.filtrateData=JSON.parse(JSON.stringify(data))
        self.setData({
          filtrateData: data,
         
        })
      },
      errorCallback: function (res) {
      },

    });
  },
  //最新
  getNewData:function(){
       this.setData({
           orderField:7,
         hiddenfilterBox: true,
         hiddenMask: true,
          promotionList: [],
         loadText: '', //加载提醒文案
         loading: true, //是否开启加载
         hasLoadingText: true, //显示加载提示文案
         hasNoDataText: false, //显示无数据文案
         //categoryID: 0,
         pageIndex: 1,
         pageSize: 1000,
       })
    this.getData();
  },
  //最热
  getHotData: function () {
    this.setData({
      orderField: 6,
      hiddenfilterBox: true,
      hiddenMask: true,
      promotionList: [],
      loadText: '', //加载提醒文案
      loading: true, //是否开启加载
      hasLoadingText: true, //显示加载提示文案
      hasNoDataText: false, //显示无数据文案,
      //categoryID:0,
      pageIndex: 1,
      pageSize: 1000,
    })
    this.getData();
  },

  /**
   * 切换顶部选项卡
   */
  selectedNavMenu: function (e) {
    var data = [];
    var type = e.currentTarget.dataset.type;
    let self = this;
    this.data.navBarData.forEach(function (item, index) {
      if (item.type == type) {
        item.selected = true;
        if (type == 'sort') {
          self.setData({
            hiddenfilterBox: false,
            hiddenMask: false,
          })
        }
      } else  {
        item.selected = false;
      }
    })
    data = this.data.navBarData;
    this.setData({
      navBarData: data
    })
  },

  maskclicked: function () {
    this.setData({
      hiddenfilterBox: true,
      hiddenMask: true,
    });
  },

  //获取商场推荐位
  getrecommend: function () {
    var self = this;
    common.invokeAPI(self.domain + "api/content/Recommend/GetRecommend", { "MallID": getApp().globalData.mallId, ModuleID: 7, RefID: '', SubModuleID: 71 }, {
      successCallback: function (res) {
        if (res != null && res.d != null) {
          var imgUrl = common.formatImgUrl(res.d.Photo);
          res.d.Photo = imgUrl;
          if (!common.isNullOrEmpty(res.d.ResUrl)) {
            // var dataHref = res.d.ResUrl.replace("{PPRID}", pprId);
            // res.d.ResUrl = dataHref;
          } else {
            res.d.ResUrl = '';
          }
          self.setData({
            recommendData: res.d,
            showrecomment:true
          })
        }
      }
    })

  },

    /**
   * 用户点击右上角分享
   */
  onShareAppMessage: function () {
    return {
      title: "优惠",
      path: common.getShareUrl(this.domain + 'a/custom/' + getApp().globalData.mallId + '/xtd/offerlist'),
    }
  },
  /**
   * 点击遮罩层时,重置显示状态
   */
  resetBoxStatus: function(){
    this.setData({
      filtrateData:[],
      categoryID:0,
      filtrateSelected:[]
    })
    this.getCateData();
    this.getData(true);
  }
}))
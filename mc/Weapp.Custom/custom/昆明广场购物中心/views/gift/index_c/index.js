// views/integral/index/index.js
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');


Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    windowHeight: '',
    hiddenCateBox: true, //是否隐藏分类弹窗框
    hiddenMask: true, //是否隐藏遮罩层
    categoryID: 0, // 初始业态
    cateData: [], // 分类数据
    pageIndex: 1,
    pageSize: 10,
    loadText: '', //加载提醒文案
    loading: false, //加载状态   true表示加载中
    scrollTop: 0, //滚动条置顶,
    Cname: '', //d-san:升序
    bonusSort: '', // 积分排序 0:asc,1:desc
    canexchange: 0,//1时展示我可兑换 
    imgUrls: [],
    indicatorDots: true,//是否显示点
    items: [], //；列表数据
    giftAPIDomain: api.ApiRootUrl_Gift, //api域名
    giftWebDomain: getApp().globalData.domain + "a/gift/", //web域名
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    over: false, //是否加载完成  true表示加载全部
    isLogin: true, //表示是否登录
    perInforNum: "", //积分
    recordHref: "",//兑换记录的链接
    categoryImgCate: false,//分类是否有图
    isShowRain: false, //表示显示波浪
    dataNone: "none",
    autoplay: true,//是否自动轮播
    isFixed: false,//筛选部分菜单是否吸顶
    top: 0,
    recommendData:"",
    isShowTouchMask: true,
    backgroundValue: 'rgba(255, 255, 255, 0)',
    pointHref: getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/point/list',
    NotSellOut:'',  // 1:不看售罄  空：显示售罄 
    hiddenSortBox: true, //是否隐藏默认选项弹框
    st:'',  //'' 默认  1上架时间  2 人气优先
    subMenu: [
      {
        id: 0,
        Name: '默认',
        st: 0,
        selected: true,
      },
      {
        id: 1,
        Name: '上架时间',
        st: 1,
        selected: false,
      },
      {
        id: 2,
        Name: '人气优先',
        st: 2,
        selected: false,
      },
    ],
    avatorUrl:''
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    var that = this;
    let optionCid = options.cid ? options.cid : "";
    this.data.categoryID = optionCid;
    //顶部切换数据
    var defaultNavData = [{
      type: 'sort',
      index: '0',
      title: '默认',
      iconName: 'Siconv2-sort',
      eventName: 'getNewData',
      // eventName: 'getSortData',
      selected: true
    }, {
      type: 'integral',
      index: '1',
      title: getApp().globalData.jifen+'排序',
      iconName: 'Siconv2-intgr-exchag2',
      eventName: 'getPointData',
      selected: false,
      switchIcon:'normal'
    }, {
      type: 'sellout',
      index: '2',
      title: '不看售罄',
      eventName: 'handleNoSellOut',
      selected: false,
    }, {
      type: 'canexchange',
      index: '3',
      title: '我能兑换',
      eventName: 'getCanExchangeData',
      selected: false,
    }
    ];
    this.setData({
      navBarData: defaultNavData,
      recordHref: this.data.giftWebDomain + getApp().globalData.mallId + "/record",
      jifen: getApp().globalData.jifen,
    }),
      //获取页面高度用于scroll分页加载
      wx.getSystemInfo({
        success: function (res) {
          that.setData({
            windowHeight: res.windowHeight 
          })
        },
      })
    this.basicInit(); //初始化获取数据(分类以及推荐位图)
    //获取顶部的高度
    setTimeout(()=>{
      this.getTopHeight();
      this.setData({
        isShowTouchMask:false
      })
    },1500)
    this.getShareContent();
  },
  handleTouchMove: function () {
    return
  },
  //获取吸顶元素距离顶部的高度
  getTopHeight() {
    let that = this;
    const query = wx.createSelectorQuery(that);
    query.select('#d1').boundingClientRect(function (res) {
      that.data.top = res.top;
    }).exec();
  },
  // scrollTopEvent(e) {
  //   let { scrollTop } = e.detail;

  //   if (scrollTop >= this.data.top - this.data.navigationBarHeight) {
  //     this.setData({
  //       isFixed: true,
  //     })
  //   } else {
  //     this.setData({
  //       isFixed: false,
  //     });
  //   }
  // },
  getuserInfo (e) {
    console.log(e)
    this.setData({
      avatorUrl:e.detail.avatarUrl 
    })
  },
  scrollTopEvent(e) {
    let { scrollTop } = e.detail
    if (scrollTop > this.data.top - this.data.navigationBarHeight) {
      let backgroundValue = common.hexToRgba('#ffffff', 2.4)
      this.setData({
        backgroundValue,
        isFixed: true,
        isScrollTop: true,
      })
    } else {
      let opacity = (scrollTop / 44) * 0.6
      let backgroundValue = common.hexToRgba('#ffffff', opacity)
      this.setData({
        backgroundValue,
        isFixed: false
      })
    }
    if (scrollTop < 60) {
      let backgroundValue = common.hexToRgba('#ffffff', 0)
      this.setData({
        backgroundValue,
      })
    }
  },
  /**
   * 绑定跳转事件
   */
  gotoOpenCardPage: function (e) {
    if (e.currentTarget.dataset.url) {
      common.goRoutePage(e.currentTarget.dataset.url, e.currentTarget.dataset.routeType, false, false);
    }
  },

  /**
   * 加载更多
   */
  loadMore: function () {
    this.getData(false);
  },
  /**
   * 加载全部数据
   */
  getData: function (first) { //first:表示是否从第一页重新加载
    let _this = this;
    if (_this.data.loading) { //加载中
      return;
    }
    if (first) //如果重新加载则初始化pageIndex=1；items=[]
    {
      _this.setData({
        pageIndex: 1,
        items: [],
        over: false,
        dataNone: "none"
      })
    }
    if (_this.data.over) { //加载完成
      return;
    }

    let postData = {
      mid: getApp().globalData.mallId,
      pi: _this.data.pageIndex,
      ps: _this.data.pageSize,
      cid: _this.data.categoryID,
      bs: _this.data.bonusSort,
      ce: _this.data.canexchange,
      st:_this.data.st,
      NotSellOut:_this.data.NotSellOut
    };
    // 加载中
    this.setData({
      loading: true,
      loadText: '正在加载中...'
    })
    wx.showLoading({
      title: '加载中',
      mask: true
    })
    common.invokeAPI(_this.data.giftAPIDomain + 'giftmanager/GetGiftInfoList', postData, {
      successCallback: function (res) {
        wx.hideLoading();
        let result = res.d;
        let list = _this.data.items;
        _this.data.dataNone = "none";
        if (result == null || result.length == 0) { //没有数据的时候
          if (_this.data.pageIndex == 1) {
            _this.data.loadText = "";
            _this.data.dataNone = "display";
          } else {
            _this.data.loadText = "以上为全部";
          }
          _this.data.over = true;
        } else {
          for (let i = 0; i < result.length; i++) {
            let imgUrl = common.formatImgUrl(result[i].p, 750, 375, 4)
            if (result[i].iht) {
              imgUrl = common.formatImgUrl(result[i].tn, 750, 375, 4)
            }
            var integral = result[i].IsVipPrice ? result[i].DiscountBonus : result[i].b;
            var payMoney = result[i].IsVipPrice ? result[i].DiscountPayMoney : result[i].PayMoney;
            var marketPrice = result[i].MarketPrice
            list.push({
              id: result[i].id,
              img: imgUrl,
              title: result[i].n,
              integralOrg: integral,
              integral: common.numSeparateFormat(integral),
              href: _this.data.giftWebDomain + getApp().globalData.mallId + '/detail?gid=' + result[i].id,
              stock: result[i].sc,
              payType: result[i].PayType,
              payMoneyOrg: payMoney,
              payMoney: common.numSeparateFormat(payMoney),
              IsVipPrice: result[i].IsVipPrice,
              marketPrice: marketPrice,
              IsAboutBegin: result[i].IsAboutBegin,
              LimitStockType: result[i].LimitStockType,
              LimitStockCount: result[i].LimitStockCount,
            });
          }
          _this.data.loadText = "";
          if (result.length < _this.data.pageSize) {
            _this.data.loadText = "以上为全部";
            _this.data.over = true
          }
        }

        _this.setData({
          pageIndex: _this.data.pageIndex + 1,
          items: list,
          over: _this.data.over,
          loadText: _this.data.loadText,
          loading: false,
          dataNone: _this.data.dataNone
        }
        )
      },
      errorCallback: function (res) {
        wx.hideLoading();
        _this.setData({
          loading: false,
          loadText: "",
        })
        wx.showToast({
          title: typeof (res.e) == 'undefined' ? "访问异常,请重试" : res.e,
          icon: 'none',
          duration: 2000
        })
      }
    }, 1);
  },
      //不看售罄
      handleNoSellOut: function () {
        if (!this.data.isLogin) {
          common.goAuthPage(this.pageUrl)
          return
        }
        let navBarData = this.data.navBarData
        let NotSellOut = ''
        navBarData.forEach(function (item, index) {
          if (item.type == 'sellout') {
            if (item.selected) {
              item.selected = false
              NotSellOut = ''
            } else {
              item.selected = true
              NotSellOut = 1
            }
          }
        })
        this.setData({
          navBarData,
        })
        this.setData({
          hiddenSortBox: true, //是否隐藏默认选项弹框
          hiddenMask: true, //是否隐藏遮罩层
          pageIndex: 1,
          pageSize: 10,
          loadText: '', //加载提醒文案
          loading: false, //加载状态   true表示加载中
          over: false, //是否加载完成  true表示加载全部
          dataNone: 'none',
          items: [], //；列表数据
          Cname: '', //d-san:升序
          // bonusSort: '0', // 积分排序 0:asc,1:desc
          // st: '',
          // canexchange: 0,
          NotSellOut,
        })
        this.getData(true)
      },
  hiddenMask: function () {
    this.setData({
      hiddenMask: true,
      hiddenCateBox: true,
    })
  },
  /**
   * 全部商户
   */
  selectedCateMenu: function (e) {
    const categoryID = e.currentTarget.dataset.key
    const index = e.currentTarget.dataset.index
    const cateData = this.data.cateData
    console.log(e)
   
    for (const item of cateData) {
      item.selected = false
    }
    cateData[index].selected = true;
    this.setData({
      categoryID,
      cateData,
      pageIndex:1,
      items: [], //；列表数据
    })
   
    this.getData(true);
  },

  /**
   * 获取分类数据
   */
  getCateData: function (event) {
    let self = this;
    if (self.data.cateData.length > 0) {
      let navBarItem = self.data.navBarData.find((item) => item.type == "cate")
      if (navBarItem.selected) { //判断“cate”的select的状态如果是选中的则变成不选中的
        navBarItem.selected = true;
        self.setData({
          hiddenCateBox: false,
          hiddenMask: false,
          navBarData: self.data.navBarData
        })
      } else //如果不是选中的则变成选中的
      {
        navBarItem.selected = true;
        self.setData({
          hiddenCateBox: false,
          hiddenMask: false,
          navBarData: self.data.navBarData
        })
      }
    }
  },
  /*积分排序 */
  getPointData: function () {
   
    this.data.navBarData.forEach(function (item, index) {
      if (item.type == 'integral') {
        item.selected = true;
        var order_selected = ''
        if (item.switchIcon == 'normal') {
          item.selected = true
          item.switchIcon = 'up'
          order_selected = '积分由高到低'
          bonusSort = 0
        } else if (item.switchIcon == 'up') {
          item.selected = true
          item.switchIcon = 'down'
          order_selected = '积分由低到高'
          bonusSort = 1
        } else if (item.switchIcon == 'down') {
          item.selected = false
          item.switchIcon = 'normal'
          order_selected = '积分由高到低'
          bonusSort = ''
        }
      } else if (item.type == 'sort') {
        item.selected = false;
        item.title = '默认';
      }
    })
    const {subMenu} = this.data;
    for (const item of subMenu) {
      item.selected = false
    }
    subMenu[0].selected = true
    let data = this.data.navBarData;
    let cname = "d-san";
    let bonusSort = "0";
    if (this.data.Cname == 'd-san') {
      cname = "s-san";
      bonusSort = "1";
    }
    this.setData({
      subMenu,
      st:'',
      Cname: cname,
      bonusSort: bonusSort,
      navBarData: data,
      hiddenSortBox: true,
      hiddenMask: true,
      
    })
    this.getData(true);
  },
  getNewData: function () {
    let b = this.data.hiddenSortBox
    let m = this.data.hiddenMask
    this.setData({
      hiddenSortBox: !b,
      hiddenMask: !m,
    })
  },
  /*默认排序*/
  getSortData: function () {
    let navBa_sort = this.data.navBarData.find((item) => item.type == "sort");
    let navBarsortSelect = navBa_sort.selected;
    this.data.navBarData.forEach(function (item, index) {
      if (item.type == 'sort') {
        item.selected = true;
      } else if (item.type == 'integral') {
        item.selected = false;
      }
    })
    let data = this.data.navBarData;
    this.setData({
      hiddenCateBox: true,
      hiddenMask: true,
      navBarData: data,
      Cname: "",
      bonusSort: ""
    })
    //判断"sort"是否选中
    if (!navBarsortSelect) {
      this.getData(true);
    }
  },
  /**
   * 选择排序-子项
   */
  selectedSortMenu: function (e) {

  },
  /**
   * 点击遮罩层时,重置显示状态
   */
  resetBoxStatus: function () {
    this.setData({
      hiddenFloorBox: true,
      hiddenCateBox: true,
      hiddenSortBox: true,
      hiddenMask: true
    })
    let navBarSelectItem = this.data.navBarData.filter(function (x) {
      return x.selected === true
    })
    if (navBarSelectItem.length > 0) {
      let navBarItem = navBarSelectItem.find((item) => item.type == "cate");
      if (navBarItem) {
        navBarItem.selected = false;
        let data = this.data.navBarData;
        this.setData({
          navBarData: data
        })
      }
    
    }
  },
  /**
   * 绑定选中的分类
   */
  filterCatekey: function (categoryID) {
    //更改分类的选择
    let cateDatas = this.data.cateData;
    cateDatas.forEach(function (item) {
      item.selected = false
    });
    let cateItem = cateDatas.find((item) => item.Code == categoryID);
    if (cateItem) {
      cateItem.selected = true;
      //更改分类选择之后的名称
      let navBarDatas = this.data.navBarData;
      let navBarItem = navBarDatas.find((item) => item.type == "cate");
      navBarItem.title = cateItem.Name;
      this.setData({
        cateData: cateDatas,
        navBarData: navBarDatas,
        categoryID: categoryID,
        hiddenMask: true
      })
    }
    //每次更改选中的分类都重新加载数据
    this.getData(true);
  },
  basicInit: function () {
    let _this = this;
    let postData = {
      mid: getApp().globalData.mallId
    };
    //获取分类
    common.invokeAPI(_this.data.giftAPIDomain + 'giftmanager/GetGiftCategoryList', postData, {
      successCallback: function (res) {
        let cateDatas = _this.data.cateData;
        let result = res.d;
        for (let i = 0; i < result.length; i++) {
          cateDatas.push({
            Code: result[i].ID,
            Name: result[i].n,
            imgURL: !res.isp ? "" : common.formatImgUrl(result[i].p, 150, 150, 4),
            selected: i == 0 ? true : false
          })
        }
        _this.setData({
          cateData: cateDatas,
          categoryImgCate: res.isp
        })
        //加载数据
        if (_this.options.cid) {
          _this.filterCatekey(_this.options.cid);
        } else {
          _this.getData(true);
        }
      },
      errorCallback: function (res) { }
    }, 1);
  },
  goAuthPage: function () {
    let pageUrl = this.pageUrl;
    common.goAuthPage(pageUrl);
  },
  //查询会员信息
  getMallCard: function () {
    let _this = this;
    let postData = {
      MallID: getApp().globalData.mallId,
      ISRealBonus: true
    };
    //获取分类
    common.invokeAPI(_this.data.giftAPIDomain + 'giftmanager/GetMallCard', postData, {
      successCallback: function (res) {
        let bonus = res.d.Bonus;
        _this.setData({
          perInforNum: bonus.toString().indexOf(".") > -1 ? bonus.toFixed(2) : bonus,
        })
      },
      errorCallback: function (res) {
        if (res.m == -1 || res.m == -909) // 超时
        {
          _this.setData({
            perInforNum: "0",
          })
        } else {
          _this.setData({
            perInforNum: "0",
          })
          if (res.m == 320) {
            let pageUrl = _this.pageUrl;
            common.goAuthPage(pageUrl);
            //common.goAuthPage()
          }
        }
      }
    }, 1)
  },

  handleSubMenu (e) {
    let st = e.currentTarget.dataset.st == 0 ? '' : e.currentTarget.dataset.st
    const name = e.currentTarget.dataset.name;
    const index = e.currentTarget.dataset.index
    const {navBarData,subMenu} = this.data;
    for (const item of subMenu) {
      item.selected = false;
    }
    navBarData[0].title = name;
    subMenu[index].selected = true
    navBarData.forEach(function (item, index) {
      if (item.type == 'integral') {
        item.selected = false
        item.switchIcon = 'normal'
      } else if (item.type == 'sort') {
        item.selected = true
      }
    })
    this.setData({
      bonusSort:'',
      subMenu,
      navBarData,
      st,
      pageIndex:1,
      hiddenSortBox: true,
      hiddenMask: true,
    })
    this.getData(true)
  },

  //获取可兑换
  getCanExchangeData: function () {
    if (!this.data.isLogin) {
      common.goAuthPage(this.pageUrl);
      return;
    }
    let navBa_sort = this.data.navBarData.find((item) => item.type == "canexchange");
    let navBarsortSelect = navBa_sort.selected;
    var canexchange = 0;
    this.data.navBarData.forEach(function (item, index) {
      if (item.type == 'canexchange') {
        item.selected = !item.selected;
        if (item.selected) {
          canexchange = 1;
        }
      }

      // else {
      // 	item.selected = false;
      // }
    })
    //this.resetInitdata();
    this.setData({
      hiddenfilterBox: true, //是否隐藏分类弹窗框
      hiddenMask: true, //是否隐藏遮罩层
      pageIndex: 1,
      pageSize: 10,
      loadText: '', //加载提醒文案
      loading: false, //加载状态   true表示加载中
      over: false, //是否加载完成  true表示加载全部
      dataNone: "none",
      items: [], //；列表数据
      st: '',
      Cname: '', //d-san:升序
      bonusSort: this.data.bonusSort, // 积分排序 0:asc,1:desc
      canexchange: canexchange,
      navBarData: this.data.navBarData
    })
    this.getData(true);
  },
  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () { },
  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    this.setData({
      isLogin: common.isLogin(),
      isShowRain: common.isLogin()
    })
    if (this.data.isLogin) {
      this.getMallCard();
    }
    this.getRecommend()
  },
  //去注册登录
  gotoauthPage: function () {
  
    common.goAuthPage(this.pageUrl);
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
  onPullDownRefresh: function () {

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {

  },

  getShareContent: function () {
    let _this = this;
    let postData = {
      MallID: getApp().globalData.mallId
    };
    //获取推荐图
    common.invokeAPI(_this.data.giftAPIDomain + 'giftmanager/GetShareContent', postData, {
      successCallback: function (res) {
        let result = res.d;
        if (result.Photo) {
          result.Photo = common.formatImgUrl(result.Photo, 500, 400, 1)
        }
        _this.setData({
          shareData: result
        })
      },
      errorCallback: function (res) { }
    });
  },
  getRecommend: function () {
    var self = this
    var postData = {
      MallID: getApp().globalData.mallId,
      ModuleID: 8,
      RefID: '',
      SubModuleID: 81,
    }
    common.invokeAPI(api.ApiRootUrl_Content + 'Recommend/GetRecommend', postData,
      {
        successCallback: function (res) {
          if (res != null && res.d != null) {
            res.d.Photo = common.formatImgUrl(res.d.Photo, 750, 200, 1, 100, '_raw')
            res.d.ResUrlModelList.forEach((item)=>{
              var imgUrl = common.formatImgUrl(item.Photo, 750, 200, 1, 100, '_raw')
              console.log(imgUrl,'imgUrl')
              item.Photo = imgUrl
            })
          
            if (common.isNullOrEmpty(res.d.ResUrl)) {
              res.d.ResUrl = ''
            }
            self.setData({
              recommendData: res.d,
            })
          }
        },
      }
    )
  },
  /**
   * 用户点击右上角分享
   */
  onShareAppMessage: function () {
    let shareUrl = this.shareUrl;
    let title = this.data.shareData && this.data.shareData.Title ? this.data.shareData.Title : getApp().globalData.jifen + "换礼"
    let photo = this.data.shareData && this.data.shareData.Photo ? this.data.shareData.Photo : ''
    return {
      title: title,
      path: shareUrl,
      imageUrl: photo,
    }
  },
  onShareTimeline: function () {
    let title = this.data.shareData && this.data.shareData.Title ? this.data.shareData.Title : getApp().globalData.jifen + "换礼"
    return {
      title: title,
    }
  },

}))
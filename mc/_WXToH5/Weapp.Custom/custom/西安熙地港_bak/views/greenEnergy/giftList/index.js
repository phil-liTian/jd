// views/integral/index/index.js
import { getGreenGiftPageConfig, getGreenUserInfo, getAmountExchangeRule } from '../../../extra/apis/greenEnergy/greenEnergy'
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');


Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    windowHeight: '',
    categoryID: 0, // 初始业态
    pageIndex: 1,
    pageSize: 100,
    loadText: '', //加载提醒文案
    loading: false, //加载状态   true表示加载中
    scrollTop: 0, //滚动条置顶,
    bonusSort: 0, // 积分排序 0:asc,1:desc
    canexchange: 0,//1时展示我可兑换 
    items: [], //；列表数据
    giftAPIDomain: api.ApiRootUrl_Gift, //api域名
    giftWebDomain: getApp().globalData.domain + "a/gift/", //web域名
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    over: false, //是否加载完成  true表示加载全部
    isLogin: true, //表示是否登录
    perInforNum: "", //积分
    recordHref: "",//兑换记录的链接
    dataNone: "none",
    isFixed: false,//筛选部分菜单是否吸顶
    top: 0,
    userInfo: {},
    exchangeUrl: '',
    giftCount: 0,
    proportion: -1,
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {

    var that = this;
    //顶部切换数据
    var defaultNavData = [{
      type: 'all',
      index: '0',
      title: '全部',
      eventName: 'getAllData',
      selected: true
    }, {
      type: 'canexchange',
      index: '1',
      title: '我可兑换',
      eventName: 'getCanExchangeData',
      selected: false
    }, {
      type: 'sort',
      index: '3',
      title: '升序排列',
      title2: '降序排列',
      sortType: '0', // 0,升序 1,降序
      eventName: 'getPointData',
      selected: false
    },
    ];
    this.setData({
      navBarData: defaultNavData,
      jifen: getApp().globalData.jifen,
      exchangeUrl: `${this.domain}a/custom/${getApp().globalData.mallId}/greenEnergy/jifenExchangeGreenEnergy`,
      recordHref: `${this.domain}a/gift/${getApp().globalData.mallId}/record`,
    }),
      //获取页面高度用于scroll分页加载
      wx.getSystemInfo({
        success: function (res) {
          that.setData({
            windowHeight: res.windowHeight - that.data.navigationBarHeight
          })
        },
      })
    this.getShareContent();
    this.getGreenGiftPageConfig()
    this.getGreenUserInfo()
    this.getGiftOrderCount()
  },
  async getGreenUserInfo() {
    await getGreenUserInfo().then(res => {
      if (res.d) {
        this.setData({
          userInfo: res.d.data,
        })
      }
    })
  },
  getGiftOrderCount() {
    let _this = this;
    let postData = {
      MallID: getApp().globalData.mallId,
    };
    common.invokeAPI(_this.data.giftAPIDomain + 'giftmanager/GetGiftOrderCount', postData, {
      successCallback: function (res) {
        _this.setData({
          giftCount: res.d,
        })
      },
      errorCallback: function (res) {
        common.showToast(res.e)
      }
    })
  },
  async getGreenGiftPageConfig() {
    await getGreenGiftPageConfig({
      MallID: getApp().globalData.mallId,
    }).then(res => {
      if (res.d.data) {
        let picture = res.d.data.Recommend.picture ? common.formatImgUrl(res.d.data.Recommend.picture, 750, 468, 0) : res.d.data.Recommend.picture
        this.setData({
          categoryID: res.d.data.GiftCategoryId,
          pictureUrl: res.d.data.Recommend.url,
          picture
        })
        this.getAmountExchangeRule();
      }
    }).catch(res => {
      this.getAmountExchangeRule();
    })
  },
  async getAmountExchangeRule() {
    await getAmountExchangeRule({
      MallID: getApp().globalData.mallId,
    }).then(res => {
      if (res.m == 1 && res.d.bizCode == 1) {
        this.setData({
          proportion: res.d.data.Proportion
        })
      }
      this.getData(true);
    }).catch(res => {
      this.getData(true);
    })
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
            var IsEnd = false
            var NowDate = new Date()
            var ExchangeEndTime = common.isNullOrEmpty(result[i].ExchangeEndTime)
              ? result[i].ExchangeEndTime
              : Date.parse(result[i].ExchangeEndTime.replace(/\-/g, '/'))
            IsEnd = ExchangeEndTime <= NowDate
            var marketPrice = result[i].MarketPrice
            list.push({
              id: result[i].id,
              img: imgUrl,
              title: result[i].n,
              integralOrg: integral,
              integral: common.numSeparateFormat(integral),
              href: _this.data.giftWebDomain + getApp().globalData.mallId + '/detail?gid=' + result[i].id + '&isgreen=true',
              stock: result[i].sc,
              payType: result[i].PayType,
              payMoney: payMoney,
              IsVipPrice: result[i].IsVipPrice,
              marketPrice: marketPrice,
              IsAboutBegin: result[i].IsAboutBegin,
              IsEnd
            });
            if (_this.data.proportion > 0 && _this.data.canexchange == 1 && payMoney * _this.data.proportion > _this.data.userInfo.UsableIntegral) {
              list.pop()
            }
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

  /*积分排序 */
  getPointData() {
    let navBarData = this.data.navBarData
    let sortType = navBarData[2].sortType
    navBarData[2].sortType = sortType == 0 ? 1 : 0
    this.setData({
      bonusSort: navBarData[2].sortType,
      navBarData
    })
    this.getData(true);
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
          }
        }
      }
    }, 1)
  },

  //获取全部
  getAllData() {
    this.data.navBarData.forEach(function (item, index) {
      item.selected = item.type == 'all'
    })
    this.setData({
      pageIndex: 1,
      pageSize: 100,
      loadText: '', //加载提醒文案
      loading: false, //加载状态   true表示加载中
      over: false, //是否加载完成  true表示加载全部
      dataNone: "none",
      items: [], //；列表数据
      st: '',
      bonusSort: this.data.bonusSort, // 积分排序 0:asc,1:desc
      canexchange: 0,
      navBarData: this.data.navBarData
    })
    this.getData(true);
  },

  //获取可兑换
  getCanExchangeData: function () {
    if (!this.data.isLogin) {
      common.goAuthPage(this.pageUrl);
      return;
    }
    this.data.navBarData.forEach(function (item, index) {
      item.selected = item.type == 'canexchange'
    })
    this.setData({
      pageIndex: 1,
      pageSize: 100,
      loadText: '', //加载提醒文案
      loading: false, //加载状态   true表示加载中
      over: false, //是否加载完成  true表示加载全部
      dataNone: "none",
      items: [], //；列表数据
      st: '',
      bonusSort: this.data.bonusSort, // 积分排序 0:asc,1:desc
      canexchange: 1,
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
    })
    if (this.data.isLogin) {
      this.getMallCard();
    }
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
      query: 'mallId=' + this.options.mallId +  '&changeMid=' + getApp().globalData.mallId + "&pageUrl=" + this.pageUrl
    }
  },

}))
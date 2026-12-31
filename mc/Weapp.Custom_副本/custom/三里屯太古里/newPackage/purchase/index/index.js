const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');
const app = getApp();
var $Domain_custom_WebSite = getApp().globalData.domain + 'a/custom/'

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    items: [], //列表数据
    loadText: '', //加载提醒文案
    pageIndex: 1,
    pageSize: 10,
    cid: '',
    loading: false, //加载状态   true表示加载中
    over: false, //是否加载完成  true表示加载全部
    dataNone: "none",
    giftAPIDomain: api.ApiRootUrl_Gift, //api域名
    giftWebDomain: app.globalData.domain + "a/gift/", //web域名
    windowHeight: '',
    GoodsTopImage: '',//头图
    gifarr: ["https://i1.mallcoo.cn/sp_mall/68q8239f-5a44-4be6-80f9-c07e34dcf63d.gif", "https://i1.mallcoo.cn/sp_mall/6fq82152-ce12-4b15-b484-7ed7de3b37f1.gif"],  //首页切换图
    gifImage: '',
    jifen: getApp().globalData.jifen,
  },

  /**
   * 加载更多
   */
  loadMore: function () {
    this.getData(false);
  },
  /**
   * 加载列表全部数据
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
      cid: _this.data.cid,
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
            _this.data.loadText = "";  //以上为全部 商场不需要显示用图片
          }
          _this.data.over = true;
        } else {
          for (let i = 0; i < result.length; i++) {
            let imgUrl = common.formatImgUrl(result[i].p, 750, 375, 4)
            if (result[i].iht) {
              imgUrl = common.formatImgUrl(result[i].tn, 750, 375, 4)
            }
            var integral = result[i].b;
            list.push({
              id: result[i].id,
              img: imgUrl,
              title: result[i].n,
              shopname: result[i].Remark,
              integral: common.numSeparateFormat(integral),
              href: $Domain_custom_WebSite + getApp().globalData.mallId + '/TGL/ClaimDetail?gid=' + result[i].id,
            });
          }
          _this.data.loadText = "";
          if (result.length < _this.data.pageSize) {
            _this.data.loadText = "";  //以上为全部 商场不需要显示用图片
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
        })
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

  //获取头图
  gethdpic() {
    let self = this
    let postData = {
      mallId: getApp().globalData.mallId,
    }
    common.invokeAPI(getApp().globalData.domain + 'api/custom/TGL/GetGoodsTopImage', postData, {
      successCallback: function (res) {
        if (!common.isNullOrEmpty(res.d.GoodsTopImage)) {
          let GoodsTopImage = common.formatImgUrl(res.d.GoodsTopImage, 750, 700, 1, 100)
          self.setData({
            GoodsTopImage: GoodsTopImage
          })
        }
      },
      errorCallback: function (res) {

      }
    })

    //根据时间切换gift
    var date = new Date().getHours()
    if (date >= 6 && date <= 18) {
      self.setData({
        gifImage: self.data.gifarr[0]
      })
    } else {
      self.setData({
        gifImage: self.data.gifarr[1]
      })
    }
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    var that = this;
    let cid = options.cid;
    if (!common.isNullOrEmpty(cid)) {
      this.setData({
        cid: cid
      })
    }
    //获取页面高度用于scroll分页加载
    wx.getSystemInfo({
      success: function (res) {
        that.setData({
          windowHeight: app.globalData.windowHeight - (app.globalData.statusBarHeight + 44),
        })
      },
    })
    this.getData(true); //加载列表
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
    this.gethdpic();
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

  /**
   * 用户点击右上角分享
   */
  onShareAppMessage: function () {

  }
}))
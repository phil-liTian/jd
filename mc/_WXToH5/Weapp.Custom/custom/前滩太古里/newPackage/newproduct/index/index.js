const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    pageSize: 8, //团购查询数量
    pageIndex: 1, //最后一个团购编号
    loading: false, //加载状态
    _loadTuan: true, //是否加载团购，如果团购列表已到达尾部，不需要再加载
    list: [],
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    windowHeight: getApp().globalData.windowHeight,
    loadmsg: "加载中",
    dataNone: "none",
    tuanUrl: "",
    orderUrl: "",
    quanUrl: "",
    shareData: {},
    _home_mDomain:`${getApp().globalData.domain}a/custom/`,
    mallId:`${getApp().globalData.mallId}`
  },

  getList: function(first) { //first:是否初次加载
    let self = this;
    let loading = this.data.loading;
    if (!this.data._loadTuan || loading) {
      return
    }
    wx.showLoading({
      mask: true,
      title: '加载中...',
    })

    var postData = {
      MallId: getApp().globalData.mallId,
      // MallId: 10296,
      PageIndex: this.data.pageIndex,
      PageSize: this.data.pageSize,
    }
   

    // 加载中
    this.setData({
      loading: true
    })
    common.invokeAPI(this.domain + "api/custom/TGL/GetNewProductList", postData, {
      successCallback: function(res) {
        let result = res.d;
       
        let pageIndex = self.data.pageIndex;

        if (result == null || result.length == 0) {
          let loadmsg;
          let dataNone = "none";
          if (first) {
            loadmsg = "";
            dataNone = "display";
          } else {
            loadmsg = "以上为全部";
          }
          self.setData({
            _loadTuan: false,
            loadmsg: loadmsg,
            dataNone: dataNone
          })
        } else {
          pageIndex += 1;
          if (result.length < self.data.pageSize) {
            self.setData({
              _loadTuan: false,
              loadmsg: "以上为全部",
            })
          }

          var list = self.data.list;
          for (let i = 0; i < result.length; i++) {
            result[i].ProductThumbnail = common.formatImgUrl(result[i].ProductThumbnail)
            list.push(result[i]);
          }
          self.setData({
            pageIndex: pageIndex,
            list: list
          });

        }
        self.setData({
          loading: false
        })
        wx.hideLoading();
      },
      errorCallback: function(res) {
        console.log("errorCallback = " + JSON.stringify(res));
        wx.hideLoading();
        self.setData({
          loading: false,
          loadmsg: ""
        })
      }
    });
  },
  
  
  
  //导航栏点击事件
  
 

  /**
   * 生命周期函数--监听页面加载
   */

  onLoad: function(options) {
    this.getList(true);
    let w = this.data.windowHeight;
    let n = this.data.navigationBarHeight;
    this.setData({
      windowHeight:w-n
    })
  },

  loadMore: function() {
    console.log("loadMore");
    this.getList(false);
  },

  //获取分享数据
  getShareData: function () {
    let self = this;
    var postData = {
      MallId: getApp().globalData.mallId,
    };
    common.invokeAPI(api.ApiRootUrl_Tuan  + 'Tuan/TuanHomeShare', postData, {
      successCallback: function (res) {
        if (res != null && res.d != null) {
          var data = res.d;
          if (data.Picture) {
            data.Picture = common.formatImgUrl(data.Picture, 300, 240, 1, 100, '_raw');
          } else {
            data.Picture = "";
          }

          self.setData({
            shareData: data,
          });
        }
      },
      errorCallback: function () {

      },
    });

  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function() {
    
  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function(options) {
    
  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function() {
   
  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function() {
  
  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function() {

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function() {

  },



  /**
  * 用户点击右上角分享
  */
  onShareAppMessage: function () {
   
  },
  onShareTimeline: function () {
    
  },

}))
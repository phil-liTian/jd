const master = require('../../../utils/app/master.js');
const common = require('../../../utils/common.js');
let expObjTuan = require('./template/tuan/order.js');
let expObjShopping = require('./template/shopping/order.js');
const app = getApp(),
  { statusBarHeight, windowHeight } = app.globalData;
//默认数据类型
const dataAttrObj = {
  statusBarHeight: "",
  backgroundValue: 'rgba(255, 255, 255, 0)',
  orderTabList: [{
    id: 0,
    Name: "团购",
    isShow: "true"
  },
  {
    id: 1,
    Name: "吾悦到家",
    isShow: "false"
  }],
  tabIndex: 0,
  isShow: "true",//只有两个tab的时候用
  infoTabHeight: "",
  prokindTuanHeight: "",
  prokindShoppingHeight: "",
  ...expObjTuan.data,
  ...expObjShopping.data,
  scrollListTuanHeight:"",
  scrollListShoppingHeight:"",
  first:true,
}

Page(master.build({
  data: JSON.parse(JSON.stringify(dataAttrObj)),
  //tab切换
  getTabList: common.throttle(function (e) {
    var self = this;
    var navigitionIndex = e != undefined ? e.currentTarget.dataset.index : self.data.tabIndex;
    var isShow = !(self.data.isShow);
    var first = this.data.first;
    self.setData({
      tabIndex: navigitionIndex,
      isShow
    })
    if(navigitionIndex == 1 && first){
      wx.createSelectorQuery()
      .select('#prokind-shopping')
      .boundingClientRect(res => {
        let infoTabHeight = self.data.infoTabHeight;
        self.setData({
          scrollListShoppingHeight: getApp().globalData.windowHeight - (getApp().globalData.statusBarHeight + 44) - infoTabHeight - res.height,
          first: false
        })
      })
      .exec()
    }
    // if (e != undefined) {
    //   this.getList_tuan(true);
    // }
  }, 300),
  ...expObjTuan.fn,
  ...expObjShopping.fn,

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      tuanUrl: this.domain + "a/tuan/" + getApp().globalData.mallId + "/tuan/index",
      orderUrl: this.domain + "a/tuan/" + getApp().globalData.mallId + "/order/index",
      quanUrl: this.domain + "a/coupon/" + getApp().globalData.mallId,
    })
    this.setData({
      statusBarHeight,
      windowHeight
    });
    this.setData({
      mnot: common.isNullOrEmpty(options._mnot) ? 0 : options._mnot
    })
    this.setData({ jifen: getApp().globalData.jifen })
    
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {
    this.getList_tuan(true);
    this.getList(true);
    let self = this;
      wx.createSelectorQuery()
      .select('#info-tab')
      .boundingClientRect(res1 => {
        self.setData({
          infoTabHeight: res1.height,
        })
        wx.createSelectorQuery()
          .select('#prokind-tuan')
          .boundingClientRect(res => {
            self.setData({
              scrollListTuanHeight: getApp().globalData.windowHeight - (getApp().globalData.statusBarHeight + 44) - res1.height - res.height,
            })
            console.log(self.data.scrollListTuanHeight+"scrollListTuanHeightscrollListTuanHeightscrollListTuanHeight");
          })
          .exec()
      })
      .exec()
    
  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    console.log("onShow");
    if (this.data.listdata_tuan != null && this.data.listdata_tuan.length > 0) {
      let timeDiff = this.data.timeDiff;
      let dateNow = Date.now() - timeDiff;
      this.setData({
        dateNow_tuan: dateNow
      })
      this.handleInterval_tuan();
    }
    //this.getList(true);
    console.log("onShow");
    this.getMallConfig();
    this.setData({
      indexNum: this.data.mnot,
      orderStatus: this.data.categories[this.data.mnot].Id,
      _loadlist: true,
      dataNone: "none",
      pi: 1,
      ps: 10,
      loadmsg: "",
      listdata: [] //清空列表
    })
    this.getList(true);
    if (this.data.listdata != null && this.data.listdata.length > 0) {
      let timeDiff = this.data.timeDiff;
      let dateNow = Date.now() - timeDiff;
      this.setData({
        dateNow: dateNow
      })
      this.handleInterval();
    }

  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {
    this.setData({
      intervalStarted: false,
    })
    clearInterval(this.data.setTimeInterval);
    this.setData({
      intervalStarted_tuan: false,
    })
    clearInterval(this.data.setTimeInterval_tuan);
  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {
    this.setData({
      intervalStarted: false
    })
    clearInterval(this.data.setTimeInterval);
    this.setData({
      intervalStarted_tuan: false
    })
    clearInterval(this.data.setTimeInterval_tuan);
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

  }

}));
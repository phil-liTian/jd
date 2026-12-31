const master = require("../../../../utils/app/master.js");
const common = require("../../../../utils/common.js");
const api = require('../../../../utils/config/api.js');
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    swiperlist: [],
    pi: 1,
    ps: 10,
    windowHeight: getApp().globalData.windowHeight - (getApp().globalData.statusBarHeight + 44),
    list: [],
    tabbarList: [],
    dataNone: "none"
  },
  getList() {
    let self = this;
    self.pullDownComponent.loadingStatus(1)
    let url = `${api.ApiRootUrl_Custom}THGC/TrialReportList`;
    let postData = {
      Mallid: getApp().globalData.mallId,
      pageinfo: {
        PageIndex: self.data.pi,
        PageSize: self.data.ps
      }
    }
    common.invokeAPI(url, postData, {
      successCallback: function (res) {
        if (res?.d?.length > 0) {
          var listN = self.data.list;
          res.d.forEach((item) => {
            item.Photo = common.formatImgUrl(item.Photo, 750, 500, 0, 100, 'jpg', 1);
            item.Avatar = common.formatImgUrl(item.Avatar, 66, 66, 0, 100, 'jpg', 1);
            item.detailURL = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/probation/report/detail?id=${item.TrialReportId}`
            listN.push(item);
          });
          var pageIndex = ++self.data.pi;
          self.setData({
            list: listN,
            pi: pageIndex,
          })
          self.pullDownComponent.loadingStatus(2, res.d.length === self.data.ps)
        } else {
          if (self.data.pageindex === 1) {
            self.setData({
              list: [],
              dataNone: 'block'
            })
          }
          self.pullDownComponent.loadingStatus(0, self.data.pi === 1)
        }
      },
      errorCallback: function (res) {
        self.pullDownComponent.loadingStatus(-1)
      }
    })

  },
  handleRefresh() {
    this.setData({
      pi: 1,
      list: [],
    })
    this.getList()
  },
  handleLoadMore() {
    this.getList()
  },
  getHeight() {
    let self = this;
    wx.createSelectorQuery()
      .in(self)
      .select("#bottom")
      .boundingClientRect(rect => {
        if (rect?.height) {
          self.setData({
            windowHeight: self.data.windowHeight - rect.height
          })
        }

      }).exec()
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    let self = this;
    self.pullDownComponent = this.selectComponent('#pulldown')
    self.setData({
      tabbarList: [
        {
          name: '我的订单',
          icon: 'https://i1.mallcoo.cn/sp_mall/6et5z5d4-2d2d-403b-888a-cb3079a50d5a.png',
          src: self.domain + 'a/custom/' + getApp().globalData.mallId + '/probation/order/list',
        },
      ],
    })
    self.getHeight();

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
    this.getList();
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
})
)
// views/promotion/couponRecords/couponRecords.js
const app = getApp();
const master = require("../../../utils/app/master.js");
const api = require('../../../utils/config/api.js');
const common = require('../../../utils/common.js');
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    loading: false,//加载状态
    pi: 1,
    ps: 10,
    loadmsg: "加载中",
    dataNone: "none",
    _loadlist: true, //是否加载列表，如果列表已到达尾部，不需要再加载
    listdata: [],//列表数据
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    windowHeight: getApp().globalData.windowHeight - (getApp().globalData.statusBarHeight + 44),
    listHeight: 0,
    myCouponListURL: '',
    pageType: '',//领券中心同样的领取记录样式
    navList: [{
      name: '全部',
      type: 0
    }, {
      name: '领取成功',
      type: 1
    }, {
      name: '领取中',
      type: 3
    }, {
      name: '领取失败',
      type: 2
    }],
    currentTab: 0,
    searchType: 0,//类型
    jhMallId:''
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      myCouponListURL: `${this.domain}a/coupon/${getApp().globalData.mallId}`,
      pageType: common.isNullOrEmpty(options.pageType) ? '' : options.pageType,
      jhMallId:options.jhMallId || getApp().globalData.mallId
    })
    this.getListHeight()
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
    this.setData({
      _loadlist: true,
      dataNone: "none",
      pi: 1,
      ps: 10,
      loadmsg: "",
      listdata: [] //清空列表
    })
    this.getList(true);
  },
  getListHeight() {
    let self = this
    wx.createSelectorQuery()
      .in(self)
      .select("#btm")
      .boundingClientRect(rect => {
        self.setData({
          listHeight: self.data.windowHeight - rect.height
        })
      }).exec()
  },
  loadMore: function () {
    this.getList(false);
  },
  //tab切换
  checkednav: function (e) {
    let index = e.currentTarget.dataset.index;
    if (this.data.currentTab != index) {
      let searchType = this.data.navList[index].type;
      this.setData({
        currentTab: index,
        searchType: searchType,
        _loadlist: true,
        dataNone: "none",
        pi: 1,
        ps: 10,
        loadmsg: "",
        listdata: [] //清空列表
      })
      this.getList(true)
      this.getListHeight()
    }
  },
  getList: function (first) { //first:是否初次加载
    let self = this;
    if (!this.data._loadlist) {
      return
    }

    self.setData({
      loading: true
    });
    let passData = {
      MallID: this.data.jhMallId,
      PageIndex: self.data.pi,
      PageSize: self.data.ps
    }
    if (self.data.pageType != 'couponCenter') {
      passData.PromotionID = ''
      passData.SearchType = self.data.searchType
    }
    var url = self.data.pageType == "couponCenter" ? api.ApiRootUrl_Cougethub + "order/getList" : api.ApiRootUrl_Hui_Promotion + 'GetUserReveiveRecordList';
    common.invokeAPI(url, passData, {
      successCallback: function (res) {
        var list = null;//订单List
        if (res != null && res.d != null)
          list = (self.data.pageType == 'couponCenter' ? (!!res.d.data ? res.d.data.orderList : null) : res.d.UserReceiveList);
        if (list == null || common.isNullOrEmpty(list)) {
          let loadmsg;
          let dataNone = "none";
          if (first) {
            loadmsg = "";
            dataNone = "display";
          } else {
            loadmsg = "- 以上为全部 -";
          }
          self.setData({
            _loadlist: false,
            loadmsg: loadmsg,
            dataNone: dataNone
          })
        } else {
          let loadmsg;
          let dataNone = "none";
          if (list.length == 0) {
            if (first) {
              loadmsg = "";
              dataNone = "display";
            } else {
              loadmsg = "- 以上为全部 -";
            }
            self.setData({
              loadmsg: loadmsg,
              dataNone: dataNone,
            })
          } else {
            if (list.length < self.data.ps) {
              self.setData({
                _loadlist: false,
                loadmsg: "- 以上为全部 -",
              })
            }
            self.handel(list);
            self.data.pi += 1;
          }
        }
        self.setData({
          loading: false,
          pi: self.data.pi
        })
      },
      errorCallback: function (err) {
        common.showToast(err.e);
      }
    })

  },

  handel(data) {
    let self = this;
    let list = self.data.listdata;
    data.forEach((item) => {
      if (self.data.pageType == 'couponCenter') {
        item.Photo = common.formatImgUrl(item.Photo, 80, 80, 1, 80, 'jpg');
        item.ReceiveTime = common.dateFormat(item.receiveTime, 'yyyy-MM-dd HH:mm:ss')
        let couponStatusClass = 'item-status--gray';
        let couponStatusText = '领取失败';
        switch (item.orderSendStatus) {
          case 1:
            couponStatusText = '领取中';
            couponStatusClass = 'item-status--gray'
            break;
          case 2:
            couponStatusText = '领取成功';
            couponStatusClass = 'item-status--green'
            break;
          case 3:
            couponStatusText = '领取失败';
            couponStatusClass = 'item-status--red'
            item.ReceiveStatus = 4;
            break;
        }
        item.couponStatusClass = couponStatusClass;
        item.couponStatusText = couponStatusText;
        item.PromotionName = common.isNullOrEmpty(item.cvrName) ? '' : item.cvrName;
        item.CVRName = common.isNullOrEmpty(item.cvrTypeName) ? '--' : item.cvrTypeName;
        let errStr = self.data.pageType == "couponCenter" ? item.note : item.ErrMess;

        item.ErrMess = common.isNullOrEmpty(errStr) ? '领取超时' : errStr;
        if (!!item.joinShopList && item.joinShopList.length > 0) {
          item.joinShopList.forEach((items) => {
            items.logo = common.formatImgUrl(items.logo, 80, 80, 1, 80, '_raw')
          })
        } else {
          item.joinShopList.push({ logo: common.formatImgUrl(item.mallLogo, 72, 72, 1, 80, 'png') })
        }
      } else {
        item.Photo = common.formatImgUrl(item.Photo, 80, 80, 1, 80, 'jpg');
        item.ReceiveTime = common.dateFormat(item.ReceiveTime, 'yyyy-MM-dd HH:mm:ss')
        let couponStatusClass = 'item-status--gray';
        let couponStatusText = '领取失败';
        switch (item.ReceiveStatus) {
          case 1:
          case 2:
            couponStatusText = '领取中';
            couponStatusClass = 'item-status--gray'
            break;
          case 3:
            couponStatusText = '领取成功';
            couponStatusClass = 'item-status--green'
            break;
          case 4:
          case 5:
            couponStatusText = '领取失败';
            couponStatusClass = 'item-status--red'
            break;
        }
        item.couponStatusClass = couponStatusClass;
        item.couponStatusText = couponStatusText;
        item.PromotionName = common.isNullOrEmpty(item.PromotionName) ? '' : item.PromotionName;
        item.CVRName = common.isNullOrEmpty(item.CVRName) ? '--' : item.CVRName;
        item.ErrMess = common.isNullOrEmpty(item.ErrMess) ? '领取超时' : item.ErrMess;
      }

      list.push(item);
    });

    self.setData({
      listdata: list
    })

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
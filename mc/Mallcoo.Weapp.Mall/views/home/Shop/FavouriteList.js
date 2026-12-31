// views/home/Shop/FavouriteList.js
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');
const app = getApp();
Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    scrollHeight: (getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44),
    list: [],
    over: false,
    loading: false, //加载中
    pageIndex: 1,
    pageSize: 10,
    noData: false,
    loadmsg: ''
  },

  getList: function () { //first:是否初次加载
    let self = this;
    let list = this.data.list;
    self.pullDownComponent.loadingStatus(1)
    let pageIndex = this.data.pageIndex;
    let pageSize = this.data.pageSize;
    var postData = {
      mallid: getApp().globalData.mallId,
      pageIndex: pageIndex,
      pageSize: pageSize
    }

    common.invokeAPI(api.ApiRootUrl_Home + 'shop/GetFavouriteList', postData, {
      successCallback: function (res) {
        var hasMap = res.d.HasMap;
        var result = res.d.ShopList;
        pageIndex += 1;
        if (result != null && result.length > 0) {
          for (var i = 0; i < result.length; i++) {
            let shoptags = [];
            if (result[i].HasGroupon) {
              shoptags.push("团购")
            }
            if (result[i].HasActivity) {
              shoptags.push("活动")
            }
            if (result[i].HasPromotion) {
              shoptags.push("优惠")
            }
            result[i].shoptags = shoptags;
            var imgUrl = common.formatImgUrl(result[i].Logo, 160, 160, 1, 100, '_raw');
            result[i].imgUrl = imgUrl;
            result[i].SubCommercialTypeName = common.isNullOrEmpty(result[i].SubCommercialTypeName) ? "" : result[i].SubCommercialTypeName;
            result[i].AddressExt = common.isNullOrEmpty(result[i].AddressExt) ? "" : result[i].AddressExt;
            if (hasMap && result[i].ShopMode != 2) {
              result[i].showMap = true;
              var floorID = result[i].FloorID == null ? 0 : result[i].FloorID;
              var mapURL = self.domain + 'a/map/' + getApp().globalData.mallId + "/shop/p0#p=p1&mode=shop&fid=" + floorID + "&searchType=3&searchVal=" + result[i].ID;
              result[i].mapURL = mapURL;
            }
            var dataHref = self.domain + 'a/home/' + getApp().globalData.mallId + '/shop/detail?id=' + result[i].ID;
            result[i].dataHref = dataHref;
            list.push(result[i]);
          }
          self.setData({
            list: list,
            pageIndex: pageIndex
          })
          self.pullDownComponent.loadingStatus(2, result.length === self.data.pageSize)

        } else {
          if (self.data.pageIndex === 1) {
            self.setData({
              list: [],
              dataNone: 'block'
            })
          }
          self.pullDownComponent.loadingStatus(0, self.data.pageIndex === 1)
        }

      },
      errorCallback: function (res) {
        self.pullDownComponent.loadingStatus(-1)
      }
    });
  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {
    console.log("loadMore");
    if (!this.data.loading) {
      this.getList();
    }
  },
  /**
   * 生命周期函数--监听页面显示
   */
  handleRefresh() {
    this.setData({
      list: [],
      pageIndex: 1,
    })
    this.getList();

  },
  handleLoadMore() {
    this.getList();
  },
  onShow: function () {
    this.initEleWidth();
    this.setData({
      list: [],
      pageIndex: 1,
      pageSize: 10,
    })
    this.pullDownComponent = this.selectComponent('#pulldown');
    this.getList();
  },

  //获取元素自适应后的实际宽度
  getEleWidth: function (w) {
    var real = 0
    try {
      var res = wx.getSystemInfoSync().windowWidth
      var scale = 750 / 2 / (w / 2) //以宽度750px设计稿做宽度的自适应
      real = Math.floor(res / scale)
      return real
    } catch (e) {
      return false
    }
  },
  initEleWidth: function () {
    var delBtnWidth = this.getEleWidth(this.data.delBtnWidth)
    this.setData({
      delBtnWidth: delBtnWidth,
    })
  },
  touchS: function (e) {
    if (e.touches.length == 1) {
      this.setData({
        //设置触摸起始点水平方向位置
        startX: e.touches[0].clientX,
      })
    }
  },
  touchM: function (e) {
    if (e.touches.length == 1) {
      //手指移动时水平方向位置
      var moveX = e.touches[0].clientX
      //手指起始点位置与移动期间的差值
      var disX = this.data.startX - moveX
      var delBtnWidth = this.data.delBtnWidth
      var txtStyle = ''
      if (disX == 0 || disX < 0) {
        //如果移动距离小于等于0，说明向右滑动，文本层位置不变
        txtStyle = 'left:0px'
      } else if (disX > 50) {
        //移动距离大于0，文本层left值等于手指移动距离
        txtStyle = 'left:-' + disX + 'px'
        if (disX >= delBtnWidth) {
          //控制手指移动距离最大值为删除按钮的宽度
          txtStyle = 'left:-' + delBtnWidth + 'px'
        }
      }
      //获取手指触摸的是哪一项
      var storeidx = e.currentTarget.dataset.storeidx
      var list = this.data.list
      list[storeidx].txtStyle = txtStyle
      this.setData({
        list: list,
      })
    }
  },
  touchE: function (e) {
    if (e.changedTouches.length == 1) {
      //手指移动结束后水平位置
      var endX = e.changedTouches[0].clientX
      //触摸开始与结束，手指移动的距离
      var disX = this.data.startX - endX
      var delBtnWidth = this.data.delBtnWidth
      //如果距离小于删除按钮的1/2，不显示删除按钮
      var txtStyle = disX > delBtnWidth / 2 ? 'left:-' + delBtnWidth + 'px' : 'left:0px'
      //获取手指触摸的是哪一项
      var storeidx = e.currentTarget.dataset.storeidx
      var list = this.data.list
      list[storeidx].txtStyle = txtStyle
      this.setData({
        list: list,
      })
    }
  },
  delShopItem: function (e) {
    //获取手指触摸的是哪一项
    var storeidx = e.currentTarget.dataset.storeidx
    var list = this.data.list
    list.splice(storeidx, 1)
    this.setData({
      list: list,
    })
  },
}))
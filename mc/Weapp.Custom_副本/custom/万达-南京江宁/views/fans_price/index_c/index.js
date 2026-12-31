// views/integral/index/index.js
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    windowHeight: '',
    headerHeight:'',
    tabList:[],
    Cid:"",
    pageIndex:1,
    pageSize:6,
    loading:false,
    loadText:"",
    over:false,
    contentList:[],
    tabCurrentList: [true],
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    let _this = this;
    this.getListMallCategory();
    this.getQueryGoods(true)
    wx.createSelectorQuery().select('#normal-header').boundingClientRect((rect) => {
      if (rect && rect.height) {
        _this.setData({
          headerHeight: rect.height
        })
      }
    }).exec()
    wx.getSystemInfo({
      success: function (res) {
        _this.setData({
          windowHeight: res.windowHeight - _this.data.navigationBarHeight
        })
      },
    })
  },
  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () { },
  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {},

  
  /**
   * 获取分类
   */
  getListMallCategory:function(){
    let _this = this;
    let postData = {
      MallID: getApp().globalData.mallId,
    };
    common.invokeAPI(getApp().globalData.domain + 'api/home/shop/GetListMallCategory', postData, {
      successCallback: function (res) {     
        if (res.d) {
          let resData = res.d.List;
          _this.setData({
            tabList:resData
          })
         
        }
      },
      errorCallback: function (res) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
    })
  },
  getTabList: function (e) {
    let index = e.currentTarget.dataset.index;
    let Code = e.currentTarget.dataset.item?e.currentTarget.dataset.item.Code:"";
    let tabCurrentList = [];
    tabCurrentList[index] = true;
    this.setData({
      tabCurrentList: tabCurrentList,
      Cid:Code,
      pageIndex:1,
      loading:false,
      loadText:"",
      over:false,
      contentList:[],
    })
    this.getQueryGoods(true);
  },
  getQueryGoods: function (first) {
    let _this = this;
    if (_this.data.loading) { //加载中
      return;
    }
    if (_this.data.over) { //加载完成
      return;
    }
    _this.setData({
      loading: true,
      loadText: '正在加载中...'
    })
    if (!first) {
      wx.showLoading({
        title: '加载中',
        mask: true
      })
    }
    let pageIndex = _this.data.pageIndex;
    let pageSize = _this.data.pageSize;
    let Cid = _this.data.Cid;
    let postData = {
      MallID: getApp().globalData.mallId,
      Cid: Cid,
      PageIndex: pageIndex,
      PageSize: pageSize,
    }
    common.invokeAPI(getApp().globalData.domain + 'api/custom/wd/QueryGoods', postData, {
      successCallback: function (res) {
        wx.hideLoading();
        if (res.d) {
          let resData = res.d;
          //console.log("resdddddddd"+JSON.stringify(resData));
          if (resData == null || resData.length == 0) {
            if (first) {
              _this.setData({
                loading: false,
                loadText: "暂无数据"
              })
            } else {
              _this.setData({
                loading: false,
                loadText: "以上为全部"
              })
            }
            _this.data.over = true;
          } else {
            // for (var i in resData) {
            //   resData[i].UserAvatar = common.formatImgUrl(resData[i].UserAvatar);
            //   resData[i].OriginalPhoto = common.formatImgUrl(resData[i].OriginalPhoto);
            // }
            if (first) {
              if (res.c > pageSize) {
                _this.setData({
                  contentList: resData,
                  loading: false,
                  loadText: "上拉加载"
                })
              } else {
                _this.setData({
                  contentList: resData,
                  loading: false,
                  loadText: "以上为全部"
                })
              }
            } else {
              let contentList = _this.data.contentList.concat(resData);
              _this.setData({
                contentList: contentList,
                loading: false
              })
            }
           // this.getWindowHeight
          }
        }
      },
      errorCallback: function (res) {
        wx.hideLoading();
        _this.setData({
          loading: false,
          loadText: ""
        })
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
    })
  },
  scrollToLower: function (e) {
    // console.log("this is to lower");
    let pageIndex = this.data.pageIndex+1;
    this.setData({
      pageIndex
    })
    //console.log(this.data.communityPageIndex);
    this.getQueryGoods(false);
  },
  // onPageScroll(e) {
  //   this.scrollToLower()
  // },
}))
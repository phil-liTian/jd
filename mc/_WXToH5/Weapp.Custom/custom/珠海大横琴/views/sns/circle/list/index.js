const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      indicatorDots: true,
      autoplay: true,
      interval: 5000,
      duration: 1000,
      // imgUrls: ['https://i1.mallcoo.cn/sp_mall/61k0m5b8-695f-488e-be84-2ca050b64a8b.png', 'https://i1.mallcoo.cn/sp_mall/61k0m5b8-695f-488e-be84-2ca050b64a8b.png', 'https://i1.mallcoo.cn/sp_mall/61k0m5b8-695f-488e-be84-2ca050b64a8b.png'],
      circleList: [],
      giftAPIDomain: getApp().globalData.domain + 'api/sns/', //api域名
      giftWebDomain: getApp().globalData.domain + 'a/custom/', //web域名
      listPageIndex: 1,
      listPageSize: 4,
      loading: false, //加载状态   true表示加载中
      loadText: "",
      showPage: true,
      over: false,
      windowHeight: getApp().globalData.windowHeight,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {

    },
    onPageScroll: function (e) {

    },
    onShow: function () {
      this.setData({
        over: false,
        listPageIndex: 1,
        circleList: []
      })
      this.getCircleList(true);
    },
    getCircleList: function (first) {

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
      let pageIndex = this.data.listPageIndex;
      let pageSize = this.data.listPageSize;
      let postData = {
        MallID: getApp().globalData.mallId,
        UID: common.getUid(),
        PageIndex: pageIndex,
        PageSize: pageSize
      }
      common.invokeAPI(this.domain + 'api/custom/Community/GetCircleList', postData, {
        successCallback: function (res) {
          console.log("loaddiddddddding me");
          wx.hideLoading();
          if (res.d) {
            let resData = res.d;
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
              for (let i in resData) {
                resData[i].BackGroundImage = common.formatImgUrl(resData[i].BackGroundImage, 686, 386, 0, 100, '_raw');
                for (let j in resData[i].UserAvatars) {
                  resData[i].UserAvatars[j] = common.formatImgUrl(resData[i].UserAvatars[j], 36, 36, 0, 100, '_raw');
                }
              }
              if (first) {
                _this.setData({
                  circleList: resData,
                  loading: false,
                  loadText: ""
                })
              } else {
                let circleList = _this.data.circleList.concat(resData);
                _this.setData({
                  circleList: circleList,
                  loading: false,
                  loadText: ""
                })
              }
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
    gotoCircleDetail: function (e) {
      let id = e.currentTarget.dataset.id;
      common.goRoutePage(this.data.giftWebDomain + getApp().globalData.mallId + '/circle/detail?ID=' + id);
    },
    scrollToLower: function (e) {
      // console.log("this is to lower");
      let pageIndex = this.data.listPageIndex;
      this.setData({
        listPageIndex: pageIndex + 1
      })
      //console.log(this.data.communityPageIndex);
      this.getCircleList(false);
    }
  })
)

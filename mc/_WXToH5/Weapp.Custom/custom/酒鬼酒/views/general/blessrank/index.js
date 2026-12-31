// views/shopping/winegroup/mygroup/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 124,
      tabdata: ['用户榜', '分享官榜'], //tab
      curtab: 0,
      isshowPage: false,
      bslist: [], //列表数据
      currentuser: {}, //当前排名
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      if (!common.isLogin()) {
        //未登录
        let url = `${this.domain}a/custom/${getApp().globalData.mallId}/shopping/blessrank/index`
        common.goAuthPage(url)
      }
      this.getmyrank()
      this.getranklist()
    },

    //获取排行榜列表数据
    getranklist() {
      var postData = {
        MallID: getApp().globalData.mallId,
        WineBlessRankType: 1,
      }
      var url = `${api.ApiRootUrl_Shopping}WineBlessActivity/BlessRank`
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res.m == 1 && !common.isNullOrEmpty(res.d)) {
            let result = res.d
            result.map((item)=>{
              item.HeadImg = common.formatImgUrl(item.HeadImg, 80, 80, 0, 100, 'jpg')
            })
            this.setData({
              bslist: result,
            })
          }
          this.setData({
            isshowPage: true,
          })
        },
      })
    },

    //获取我的榜单排名
    getmyrank() {
      var postData = {
        MallID: getApp().globalData.mallId,
      }
      var url = `${api.ApiRootUrl_Shopping}WineBlessActivity/MyBlessRank`
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res.m == 1 && !common.isNullOrEmpty(res.d)) {
            let result = res.d
            result.HeadImg = common.formatImgUrl(result.HeadImg, 80, 80, 0, 100, 'jpg')
            this.setData({
              currentuser: result,
            })
          }
        },
      })
    },

    handleRefresh() {
      this.setData({
        bslist: [],
        isshowPage:false,
      })
      this.getmyrank()
      this.getranklist()
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {
      wx.stopPullDownRefresh()
      
      this.handleRefresh()
    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {},
  }),
)

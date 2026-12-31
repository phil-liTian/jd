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
      windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 155,
      tabdata: ['我收到的', '我送出的'], //tab
      curtab: 0,
      isshowPage: 1, //1不显示页面 2 显示列表 3显示无数据
      isloading: false,
      pageIndex: 1,
      pageSize: 10,
      bslist: [], //列表数据
      currentuser: {}, //当前排名
      udata: {},
      SharePhoto: '', //分享图
      shareData: {},
      posterdata: {
        Name: '',
      },
      isShowpop: false,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      if (!common.isLogin()) {
        //未登录
        let url = `${this.domain}a/custom/${getApp().globalData.mallId}/shopping/mybless/index`
        common.goAuthPage(url)
      }
    },

    //切换tab
    changetab(e) {
      let idx = e.currentTarget.dataset.index
      let num = idx + 1
      this.setData({
        pageIndex: 1,
        curtab: idx,
        bslist: [],
      })
      this.getOrderlist(num)
    },

    //获取列表数据
    getOrderlist(num) {
      let pageIndex = this.data.pageIndex
      let pageSize = this.data.pageSize
      let bslist = this.data.bslist
      this.setData({
        isLoading: true,
      })
      wx.showLoading({
        mask: true,
        title: '加载中...',
      })
      var postData = {
        MallID: getApp().globalData.mallId,
        MyBlessType: num,
        PI: pageIndex,
        PS: pageSize,
      }
      var url = `${api.ApiRootUrl_Shopping}WineBlessActivity/MyBless`
      common.invokeAPI(url, postData, {
        successCallback: res => {
          wx.hideLoading()
          if (res.m == 1 && !common.isNullOrEmpty(res.d)) {
            let result = res.d
            pageIndex += 1
            result.map(item => {
              item.HeadImg = common.formatImgUrl(item.HeadImg, 40, 40, 0, 100, 'jpg')
              bslist.push(item)
            })

            this.setData({
              bslist,
              pageIndex,
              isshowPage: 2,
              isLoading: false,
            })
          } else {
            if (this.data.pageIndex === 1) {
              this.setData({
                bslist: [],
                isLoading: true,
                isshowPage: 3,
              })
            }
          }
        },
        errorCallback: function(res) {
          this.setData({
            isshowPage: 3,
          })
          wx.hideLoading()
          common.showToast(res?.e || '请求失败')
        },
      })
    },

    //点击发送给好友
    sharesend(e) {
      let idx = e.currentTarget.dataset.index
      let bslist = this.data.bslist
      if (bslist[idx].IsActFinished) {
        common.showToast('活动已结束')
        return
      } else {
        this.pollbless(bslist[idx].BlessCode)
      }
    },

    //查询祝福数据
    pollbless(code) {
      var postData = {
        MallID: getApp().globalData.mallId,
        BlessCode: code,
      }
      var url = `${api.ApiRootUrl_Shopping}WineBlessActivity/GetBless`
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res.m == 1 && !common.isNullOrEmpty(res.d)) {
            let result = res.d
            //发送好友分享地址
            let shareData = this.data.shareData
            let posterdata = this.data.posterdata
            posterdata.Name = result.NickName
            shareData.shareUrl = common.getShareUrl(
              `${this.domain}a/custom/${getApp().globalData.mallId}/shopping/accept/index?BlessCode=${code}&ivtuid=${common.getUid()}`,
            )
            shareData.title = result.NickName + '敬了您一杯新春祝福酒'

            this.selectComponent('#cposter').getCanvasImgOnly()
            console.log('posterdata', posterdata)
            this.setData({
              udata: result,
              shareData,
              posterdata,
            })
          }
        },
      })
    },

    shareImgeSuccess(e) {
      this.setData({
        SharePhoto: e.detail,
        isShowpop: true,
      })
      console.log('SharePhoto', this.data.SharePhoto)
    },

    sharesends() {
      this.setData({
        isShowpop: false,
      })
    },

    //关闭弹框
    closepop() {
      this.setData({
        isShowpop: false,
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
            this.setData({
              currentuser: result,
            })
          }
        },
      })
    },

    handleRefresh() {
      this.setData({
        pageIndex: 1,
        bslist: [],
        isloading: false,
      })
      let num = this.data.curtab + 1
      this.getOrderlist(num)
    },

    handleLoadMore() {
      //判断是否为true
      if (this.data.isLoading) return
      let num = this.data.curtab + 1
      this.getOrderlist(num)
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      this.handleRefresh(1)
      this.getmyrank()
    },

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
      this.handleRefresh()
      setTimeout(function() {
        // 不加这个方法真机下拉会一直处于刷新状态，无法复位
        wx.stopPullDownRefresh()
      }, 3000)
    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {
      this.handleLoadMore()
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {
      let shareData = this.data.shareData
      return {
        path: shareData.shareUrl,
        title: shareData.title,
        imageUrl: this.data.SharePhoto,
      }
    },
  }),
)

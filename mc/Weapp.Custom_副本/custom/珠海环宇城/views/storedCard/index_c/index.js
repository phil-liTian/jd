//const { lastRun } = require('gulp');
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js');


Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      // currentIndex: 0,
      cardStyleList: [],
      sHeight: getApp().globalData.windowHeight - (getApp().globalData.statusBarHeight + 44),
      walletUrl: `${getApp().globalData.domain}a/storedCard/${getApp().globalData.mallId}/mywallet`,
      agreeUrl: `${getApp().globalData.domain}a/storedCard/${getApp().globalData.mallId}/agreement`,
      pageIndex: 1,
      pageSize: 10,
      over: false,
      loading: false,
      hasLoadingText: false,
      hasNoDataText: false,
      loadText: "",
      baseInfo: {},//基础信息
      isshowuseRule: false,  //使用须知
      isshowAuth: false,  //授权弹框
      homeUrl: getApp().globalData.homePageUrl,
      czkName: '', //储值卡标题读接口可配置
      authdata: '',
    },

    onLoad() {
      this.getbaseinfo();
      this.getcardStyleList();
      this.getAuthState();
    },
    checkauth() {
      let self = this
      let baseInfo = self.data.baseInfo
      let authdata = self.data.authdata
      if (baseInfo.grantNeed && (authdata == null || authdata.grant == false)) {
        //出授权弹框
        self.setData({
          isshowAuth: true
        })
      }
    },
    //滚图
    // swiperChange: function (e) {
    //   this.setData({
    //     currentIndex: e.detail.current,
    //   })
    // },

    //获取卡样列表
    getcardStyleList() {
      let over = this.data.over;
      if (over) { return }
      this.setData({ loading: true });
      let pageIndex = this.data.pageIndex;
      let pageSize = this.data.pageSize;
      let loadText = this.data.loadText;
      let hasLoadingText = this.data.hasLoadingText;
      let hasNoDataText = this.data.hasNoDataText;
      let that = this;
      var requestData = { mallId: getApp().globalData.mallId };
      common.invokeAPI(api.ApiRootUrl_storedCard + "cardStyle/getStyleList", requestData, {
        successCallback: function (res) {
          var result = res.d.data.cardStyleList;
          if (result.length < pageSize) {
            over = true;
            loadText = "以上为全部";
            hasLoadingText = true;
            that.setData({
              over: over,
              loadText: loadText,
              hasLoadingText: hasLoadingText,
              hasNoDataText: false
            })
            if (result.length == 0) {
              if (pageIndex == 1) {
                hasLoadingText = false;
                hasNoDataText = true;
                that.setData({
                  hasNoDataText: hasNoDataText,
                  hasLoadingText: hasLoadingText
                })
              }
              return;
            }
          }
          pageIndex += 1;
          result.forEach((item) => {
            item.pic = common.formatImgUrl(item.pic, 316, 190)
            item.buyhref = `${getApp().globalData.domain}a/storedCard/${getApp().globalData.mallId}/buy?id=${item.id}&name=${that.data.czkName}&cname=${item.name}`
          })
          that.setData({
            cardStyleList: result,
            loading: false,
            pageIndex: pageIndex
          })
        }, errorCallback: function (res) {
          wx.showToast({ icon: 'none', duration: 2000, title: res.e ? res.e : res.errMsg, });
        }
      });
    },

    //获取海报
    getbaseinfo() {
      let postData = { mallId: getApp().globalData.mallId };
      let self = this
      common.invokeAPI(api.ApiRootUrl_storedCard + "baseConfig/get", postData, {
        successCallback: function (res) {
          let result = res.d.data
          if (!common.isNullOrEmpty(result)) {
            result.cardStorePostPic = common.formatImgUrl(result.cardStorePostPic, 686, 320)
          }
          self.data.czkName = result.name ? result.name : '储值卡'
          self.setData({
            baseInfo: result,
            czkName: self.data.czkName
          })
          self.checkauth()
        }
      })
    },

    //使用须知
    useRule() {
      this.setData({
        isshowuseRule: true
      })
    },

    //判断是否授权 一次性授权当点击授权后再进入就不会再弹框
    getAuthState() {
      let postData = {
        mallId: getApp().globalData.mallId,
      }
      let self = this
      common.invokeAPI(api.ApiRootUrl_storedCard + "grantRecord/getByUser", postData, {
        successCallback: function (res) {
          self.data.authdata = res.d.data
          self.checkauth()
        }
      })
    },

    //关闭授权弹框
    closepop() {
      this.setData({
        isshowAuth: false
      })
      //强制返回
      this.cancelAuth()
    },

    //不同意授权
    cancelAuth() {
      if (getCurrentPages().length == 1) {
        //说明当前是第一页
        common.goRoutePage(this.data.homeUrl, "reLaunch");
      } else {
        //返回上一页
        wx.navigateBack({
          delta: 1
        })
      }
    },

    //同意授权
    confirmAuth() {
      let postData = {
        mallId: getApp().globalData.mallId,
      }
      let self = this
      common.invokeAPI(api.ApiRootUrl_storedCard + "GrantRecord/Confirm", postData, {
        successCallback: function (res) {
          if (!(res.m == 1 && res.d.bizCode == 1)) {
            self.cancelAuth();
          }
        }
      })
    },

    /**
   * 用户点击右上角分享
   */
    onShareAppMessage: function (e) {
      return {
        title: `${this.data.czkName}商店`,
        path: this.shareUrl,
        imageUrl: '',//后期需要完善
      }
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {

    },

    /**
    * 生命周期函数--监听页面初次渲染完成
    */
    onReady: function () { },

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
  })
)

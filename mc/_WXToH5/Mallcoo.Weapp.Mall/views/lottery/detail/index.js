// views/activity/list/index.js
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const app = getApp();

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    windowHeight: '',
    activityDetail: {},
    _ID: "",

    backgroundValue: 'rgba(255, 255, 255, 0)',
    Bonus: "0",
    showConfirm: false,
    showConfirmJoined: false,
    APIDomain: getApp().globalData.domain + 'api/fun/', //api域名
    WebDomain: getApp().globalData.domain + 'a/fun/', //web域名
    tabCurrentList: [true, false, false],
    scrollIntoId: "scroll0",
    scrollTop0: "",
    scrollTop1: "",
    scrollTop2: "",
    tabInfoTop: "",
    tabInfoStyle: "",
    tabInfoHeight: "",
    normalHeaderHeigh: '',
    prizeDetail: '',
    winUser: [],
    JoinUser: [],
    jifen: getApp().globalData.jifen
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    let that = this;
    this.setData({
      _ID: options.ID
    })
    this.getDetail();
    //获取页面高度用于scroll分页加载

  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {

  },
  showQWCode () {
    this.selectComponent('#mcQyCode').init({
      businessConfigId: this.TriggerQrCode, // 配置id
      extend: {
        codeType: 3,
      },
    })
  },
  setHeight () {
    let that = this;
    wx.getSystemInfo({
      success: function (res) {
        that.setData({
          windowHeight: res.windowHeight - that.data.navigationBarHeight
        })
      },
    })
    this.getTopHeight();
  },
  //获取吸顶元素距离顶部的高度
  getTopHeight () {
    let that = this;
    const query = wx.createSelectorQuery();
    let len = this.data.tabCurrentList.length;
    for (let i = 0; i < len; i++) {
      query.select('#scroll' + i).boundingClientRect(function (res) {
        let key = "scrollTop" + i;
        that.setData({
          [key]: res.top
        })
        // that.data.scroll = res.top;
      }).exec();
    }
    query.select('#info-tab').boundingClientRect(function (res) {
      that.setData({
        tabInfoTop: res.top,
        tabInfoHeight: res.height
      })
    }).exec();
    query.select('#normal-header').boundingClientRect(function (res) {
      that.setData({
        normalHeaderHeigh: res.height,
      })
    }).exec();
  },
  /**
   * 获取详情页信息
   */
  getDetail: function () {
    let postData = {
      MallID: getApp().globalData.mallId,
      UserID: common.getUid(),
      FortuneID: this.data._ID,
    }
    let _this = this;
    common.invokeAPI(this.data.APIDomain + '/Lottery/V1/Fortune/GetDetail', postData, {
      successCallback: function (res) {
        if (res.d) {
          let resData = res.d;
          let Bonus = resData.Bonus;
          resData.Photo = common.formatImgUrl(resData.Photo, 750, 750, 0, 100, '_raw');
          _this.setData({
            activityDetail: resData,
            Bonus
          })
          _this.setHeight();
          _this.getPrizeDetail();
          _this.getWinUser();
          _this.getJoinUser();
        }
      },
      errorCallback: function (res) {
        //self.showError(res);
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
    })
  },
  /**
  * 获取奖品信息
  */
  getPrizeDetail: function () {
    let _this = this;
    let postData = {
      PrizeID: _this.data.activityDetail.PrizeID
    }
    common.invokeAPI(getApp().globalData.domain + 'api/fun/Lottery/V1/Prize/GetPrizeDetail', postData, {
      successCallback: function (res) {
        if (res.d) {
          let resData = res.d;
          for (let j in resData.Photos) {
            resData.Photos[j] = common.formatImgUrl(resData.Photos[j], 750, 750, 0, 100, '_raw');
          }
          _this.setData({
            prizeDetail: resData
          })
        }
      },
      errorCallback: function (res) {
        //self.showError(res);
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
    })
  },
  /**
   *获取中奖人
   */
  getWinUser: function () {
    let _this = this;
    let postData = {
      LotteryID: this.data._ID,
      PageSize: 100,
      PageIndex: 1,
    }
    common.invokeAPI(getApp().globalData.domain + 'api/fun/Lottery/V1/Record/GetWinUser', postData, {
      successCallback: function (res) {
        if (res.d) {
          let resData = res.d;
          let WinUser = resData.DataList;
          for (let j in WinUser) {
            WinUser[j].UserPhoto = common.getAvatar(WinUser[j].UserPhoto, 80, 80, 0, 100, '_raw');
          }
          _this.setData({
            WinUser
          })
        }
      },
      errorCallback: function (res) {
        //self.showError(res);
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg || '中奖人请求失败',
        })
      },
    })
  },
  /**
   *获取参与人
   */
  getJoinUser: function () {
    let _this = this;
    let postData = {
      LotteryID: this.data._ID,
      PageSize: 100,
      PageIndex: 1,
    }
    common.invokeAPI(getApp().globalData.domain + 'api/fun/Lottery/V1/Record/GetJoinUser', postData, {
      successCallback: function (res) {
        if (res.d) {
          let resData = res.d;
          let JoinUser = resData.DataList;
          for (let j in JoinUser) {
            JoinUser[j].UserPhoto = common.getAvatar(JoinUser[j].UserPhoto, 80, 80, 0, 100, '_raw');
          }
          _this.setData({
            JoinUser
          })
        }
      },
      errorCallback: function (res) {
        //self.showError(res);
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg || "参与人请求失败",
        })
      },
    })
  },
  checkJoinLimit () {
    return new Promise((resolve, reject) => {
      if (!this.data.activityDetail.IsOpenJoinThreshold) {
        resolve()
        return
      }
      let data = {
        mallID: getApp().globalData.mallId,
        lotteryID: this.data._ID,
        lotteryType: 1,
      }
      common.invokeAPI(getApp().globalData.domain + 'api/fun/Lottery/V1/Common/GetWeComJoinLimit', data, {
        successCallback: (res) => {
          if (res.m == 1 && res.d.IsTriggerPrompt) {
            let d = res.d
            if (d.TriggerType == 1 || d.TriggerType == 2) {
              this.TriggerQrCode = res.d.TriggerQrCode
              wx.showModal({
                title: '提示',
                content: d.Tips,
                confirmText: '去添加',
                success: (res) => {
                  if (res.confirm) {
                    this.showQWCode()
                  } else if (res.cancel) {
                    console.log('用户点击取消')
                  }
                }
              })
            } else {
              wx.showToast({
                title: d.Tips
              })
            }
            reject()
          } else if (res.m == 1 && !res.d.IsTriggerPrompt) {
            resolve()
          } else {
            wx.showToast({ title: res.e })
            reject()
          }
        }
      })
    })
  },
  join: function () {
    if (!common.isLogin()) {
      // let url = getApp().globalData.domain + 'a/user/'+ getApp().globalData.mallId +'/login?_ops_id=101&_ops_data=' + this.data._ID
      // common.goRoutePage(url)
      common.goAuthPage(this.pageUrl)
      return
    }
    this.checkJoinLimit().then(res => {
      let _this = this;
      let IsJoin = this.data.activityDetail.IsJoin;
      if (IsJoin) {
        _this.setData({
          showConfirmJoined: true
        })
      } else {
        _this.setData({
          showConfirm: true
        })
      }
    })

  },
  joinMethod: function () {
    let postData = {
      MallID: getApp().globalData.mallId,
      UserID: common.getUid(),
      FortuneID: this.data._ID,
    }
    let _this = this;
    common.invokeAPI(this.data.APIDomain + '/Lottery/V1/Fortune/Join', postData, {
      successCallback: function (res) {
        if (res.m == 1) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: "参与成功"
          })
          _this.setData({
            showConfirm: false
          })
          _this.getDetail();
        }
        if (res.m == 320) {
          let pageUrl = _this.pageUrl;
          common.goAuthPage(pageUrl);
          // common.goAuthPage();
        }
      },
      errorCallback: function (res) {
        //self.showError(res);
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
        _this.setData({
          showConfirm: false
        })
      },
    })
  },
  btnCancel () {
    this.setData({
      showConfirm: false
    })
  },
  btnConfirm () {
    this.joinMethod();
  },
  btnCancelJoined: function () {
    this.setData({
      showConfirmJoined: false
    })
  },
  btnConfirmJoined () {
    // console.log(this.data.WebDomain + getApp().globalData.mallId + '/lottery/mylottery');
    common.goRoutePage(this.data.WebDomain + getApp().globalData.mallId + '/lottery/mylottery');
    this.setData({
      showConfirmJoined: false
    })
  },
  handleCountDownEnd () {
    this.getDetail();
  },
  getTabList: function (e) {
    let index = e.currentTarget.dataset.index;
    let tabCurrentList = [false, false, false];
    tabCurrentList[index] = true;
    this.setData({
      tabCurrentList: tabCurrentList,
    })
    if (index == 0) {
      let scrollTop = this.data.scrollTop0 - this.data.navigationBarHeight - this.data.tabInfoHeight;
      wx.pageScrollTo({
        scrollTop: scrollTop,
        duration: 300
      })
    } else if (index == 1) {
      let scrollTop = this.data.scrollTop1 - this.data.navigationBarHeight - this.data.tabInfoHeight;
      wx.pageScrollTo({
        scrollTop: scrollTop,
        duration: 300
      })
    } else {
      let scrollTop = this.data.scrollTop2 - this.data.navigationBarHeight - this.data.tabInfoHeight;

      wx.pageScrollTo({
        scrollTop: scrollTop,
        duration: 300
      })
    }
  },
  //页面滚动控制navbar变化
  onPageScroll: function ({ scrollTop }) {
    let opacity = (scrollTop / 44) * 0.2,
      backgroundValue = 'rgba(255, 255, 255,' + opacity + ')';
    // backgroundValue = common.hexToRgba('#ffffff', opacity);
    if (opacity < 2) {
      this.setData({
        backgroundValue
      })
    }
    // console.log("tabInfoHeighttabInfoHeig" + this.data.tabInfoHeight);
    if (scrollTop >= this.data.normalHeaderHeigh - this.data.navigationBarHeight + 8) {
      let sty = "position:fixed;top:" + this.data.navigationBarHeight + "px;"
      this.setData({
        tabInfoStyle: sty
      })
    }
    if (scrollTop < this.data.normalHeaderHeigh - this.data.navigationBarHeight + 8) {
      let sty = ""
      this.setData({
        tabInfoStyle: sty
      })
    }
  },
  onShareAppMessage: function (options) {

    let url = getApp().globalData.domain + 'a/fun/' + getApp().globalData.mallId + '/lottery/detail?ID=' + this.data._ID

    return {
      title: this.data.activityDetail.WeixinRelay.Title,
      imageUrl: this.data.activityDetail.WeixinRelay.Photo ? common.formatImgUrl(this.data.activityDetail.WeixinRelay.Photo) : '',
      path: common.getShareUrl(url)
    }
  },
}))
const master = require("../../../../utils/app/master.js");
const common = require("../../../../utils/common.js");
const api = require('../../../../utils/config/api.js');

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    windowHeight: getApp().globalData.windowHeight - (getApp().globalData.statusBarHeight + 44),
    warp: getApp().globalData.statusBarHeight + 44,
    type: 0, //0,初始化 1,在黑名单 2,不在黑名单
    winCount: 0,//已获得的勋章个数
    list: [],//勋章列表
    listType: 0, //0，未分组模式、1，分组模式
    skinType: 0,//皮肤风格
    showHistoryUserMedal: false,//是否展示历史获得勋章数
    currentCount: 0,//当前获取勋章数
  },


  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.getIsInBlackList()
  },

  goback() {
    wx.navigateBack({
      delta: 1
    })
  },

  getIsInBlackList: function () {
    let self = this;
    var postData = {
      mallId: getApp().globalData.mallId,
    }
    common.invokeAPI(api.ApiRoutUrl_Medal + 'medal/isInBlackList', postData, {
      successCallback: function (res) {
        if (res.d !== null) {
          self.setData({
            type: res.d ? 1 : 2
          })
          if (!res.d) {
            self.getBasicConfig()
            self.getUserAndMallCard()
            self.getWinCount()
            self.getList()
          }
        }
      },
      errorCallback: function (res) {
      }
    });
  },

  getUserAndMallCard: function () {
    let self = this;
    var postData = {
      MallId: getApp().globalData.mallId,
    }
    common.invokeAPI(api.ApiRootUrl_User + 'user/GetUserAndMallCard', postData, {
      successCallback: function (res) {
        if (res.d !== null) {
          let userInfo = res.d;
          if (common.isNullOrEmpty(userInfo.Avatar)) {
            userInfo.Avatar = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
          } else if (userInfo.Avatar.indexOf('http') < 0) {
            userInfo.Avatar = common.formatImgUrl(userInfo.Avatar, 105, 105, 1, 100, '_raw');
          }
          self.setData({
            userInfo
          })
        }
      },
      errorCallback: function (res) {
        //self.showError(res);
      }
    });
  },

  //查询基础信息
  getBasicConfig: function () {
    let self = this;
    var postData = {
      mallId: getApp().globalData.mallId,
    }
    common.invokeAPI(api.ApiRoutUrl_Medal + 'medal/getBasicConfig', postData, {
      successCallback: function (res) {
        if (res.d !== null) {
          self.setData({
            skinType: res.d.skinType ? res.d.skinType : 1,
            bgImg: res.d.background ? common.formatImgUrl(res.d.background, 750, 1500, 1, 100, '_raw') : null,
            showHistoryUserMedal: res.d.showHistoryUserMedal
          })
        } else {
          self.setData({
            skinType: 1
          })
        }
      },
      errorCallback: function (res) {
      }
    });
  },

  //获取累积获得勋章个数
  getWinCount: function () {
    let self = this;
    var postData = {
      mallId: getApp().globalData.mallId,
    }
    common.invokeAPI(api.ApiRoutUrl_Medal + 'medal/getWinCountByUserID', postData, {
      successCallback: function (res) {
        if (res.d !== null) {
          let winCount = res.d
          self.setData({
            winCount
          })
        }
      },
      errorCallback: function (res) {
      }
    });
  },

  //获取勋章列表
  getList: function () {
    let self = this;
    var postData = {
      mallId: getApp().globalData.mallId,
    }
    common.invokeAPI(api.ApiRoutUrl_Medal + 'medalClassify/getListByUserID', postData, {
      successCallback: function (res) {
        if (res.d !== null) {
          let data = res.d
          let currentCount = 0
          self.setData({
            listType: data.length == 1 && data[0].medalClassifyId == -1 ? 0 : 1
          })
          for (var i in data) {
            currentCount += data[i].userWinCount
            if (!common.isNullOrEmpty(data[i].logo)) {
              data[i].logo = common.formatImgUrl(data[i].logo, 40, 40, 1, 100, '_raw');
            } else {
              data[i].logo = 'https://i1.mallcoo.cn/sp_mall/7106q84b-f0bf-4226-bbbe-3a222f488a43.png'
            }
            if (!common.isNullOrEmpty(data[i].background)) {
              data[i].background = common.formatImgUrl(data[i].background, 386, 61, 1, 100, '_raw');
            } else {
              data[i].background = 'https://i1.mallcoo.cn/sp_mall/7b01rd0c-7e9d-47ff-ab89-cf7e9bb203a8.png'
            }
            if (!common.isNullOrEmpty(data[i].backgroundColor)) {
              data[i].backgroundColor = 'background:' + data[i].backgroundColor
            }
            if (data[i].medalClassifyId == -1) {
              data[i].name = '其他'
            }
            data[i].medalList.forEach((element, index) => {
              let expireTime = element.expireTime
              let showEndTime = element.showEndTime
              let nowTime = new Date().getTime()
              let isExpireTimeUp = false
              let isShowEndTimeUp = false
              element.acquireTime = common.isNullOrEmpty(element.acquireTime) ? element.acquireTime : element.acquireTime = common.dateFormat(element.acquireTime, 'yyyy.MM.dd')
              if (!common.isNullOrEmpty(expireTime)) {
                let time = new Date(expireTime.replace(/\-/g, "/")).getTime()
                if (time <= nowTime) {
                  isExpireTimeUp = true
                }
                element.expireTime = common.dateFormat(expireTime, 'yyyy.MM.dd')
              }
              if (!common.isNullOrEmpty(showEndTime)) {
                let time = new Date(showEndTime.replace(/\-/g, "/")).getTime()
                if (time <= nowTime) {
                  isShowEndTimeUp = true
                }
              }

              let targetCount = element.targetCount
              let progressCount = element.progressCount
              element.progressNum = 0
              if (element.showProgress) {
                element.progressNum = Number(progressCount / targetCount * 100).toFixed(1);
              }
              if (element.showAcquireNum && element.obtainedCount) {
                let obtainedCount = element.obtainedCount
                if (obtainedCount >= 1000 && obtainedCount < 10000) {
                  if (obtainedCount > 9900) {
                    obtainedCount = 9.9
                  } else {
                    obtainedCount = Number(obtainedCount / 1000) + 0.1
                    obtainedCount = obtainedCount.toString().substring(0, 3)
                    if (obtainedCount.includes('0')) {
                      obtainedCount = obtainedCount.substring(0, 1)
                    }
                  }
                  obtainedCount += 'k'
                } else if (obtainedCount >= 10000) {
                  obtainedCount = Number(obtainedCount / 10000) + 0.1
                  obtainedCount = obtainedCount.toString().substring(0, obtainedCount.toString().indexOf('.') + 2)
                  if (obtainedCount.charAt(obtainedCount.length - 1) == '0') {
                    obtainedCount = obtainedCount.substring(0, obtainedCount.length - 2)
                  }
                  obtainedCount += 'w'
                }
              }
              element.greyPer = 100
              if (element.hasObtained) {
                element.greyPer = 0
                element.showPeople = false
                if (common.isNullOrEmpty(expireTime)) {
                  element.showTime = false
                  if (element.showAcquireNum) {
                    element.showPeople = true
                  }
                } else {
                  element.showTime = true
                  if (isExpireTimeUp && !isShowEndTimeUp) {
                    element.medalGray = true
                    element.greyPer = 100
                    if (element.showAcquireNum) {
                      element.showPeople = true
                    }
                  }
                }
              } else {
                if (element.showAcquireNum) {
                  element.showPeople = true
                }
                element.showTime = false
              }
              element.greyPer = element.photoType == 0 ? element.greyPer : 0
              let size = index == 0 ? 200 : 160
              let showPhoto = element.photoType == 0 ? element.photo : (element.medalGray || !element.hasObtained) ? element.greyPhoto : element.photo
              element.showPhoto = common.formatImgUrl(showPhoto, size, size, 1, 100, showPhoto.match(/[^.]+$/)[0]);
            });
          }
          let list = self.data.listType == 0 ? data[0].medalList : data
          self.setData({
            list,
            currentCount
          })
        }
      },
      errorCallback: function (res) {
        common.showToast(res.e)
      }
    });
  },

  gotoDetail: function (e) {
    let id = e.currentTarget.dataset.id
    let classifyid = e.currentTarget.dataset.classifyid
    let idx = e.currentTarget.dataset.idx
    let url = `${this.domain}a/medal/${getApp().globalData.mallId}/MedalDetail?id=${id}`
    if (classifyid) {
      url += `&cid=${classifyid}`
    }
    if (idx) {
      url += `&idx=${idx}`
    }
    common.goRoutePage(url);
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

  // /**
  //  * 用户点击右上角分享
  //  */
  // onShareAppMessage: function () {

  // }
}))
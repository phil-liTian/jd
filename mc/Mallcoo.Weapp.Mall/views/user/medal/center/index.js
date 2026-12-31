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
    recommendData: [], //推荐位数据
    medalCount: 0, //有效勋章个数
    winList: [],//已获得的勋章集合
    winCount: 0,//累计获得勋章个数
    finishCount: 0,//累计完成任务个数
    list: [],//任务列表
    listType: 0, //0，未分组模式、1，分组模式
    isOver: false,
    skinType: 0,//皮肤风格
    isDialogShow: false,//领取奖励对话框
    dialogTitle: '',
    dialogContent: '',
    medalWallUrl: '',
    subscribeMessageConfig: [
      {
        msgkey: 1300,
        template: null,
      },
      {
        msgkey: 1301,
        template: null,
      },
    ],
    missionDisplayForm: 1, //任务展示形式1 显示数量 2显示百分比
  },


  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.getIsInBlackList()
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
    if (this.data.type == 2) {
      //返回刷新
      this.setData({
        list: [],
      })
      this.getBasicConfig()
      this.getWinCount()
      this.getWinList()
      this.getFinishCount()
      this.getList()
    }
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
            type: res.d ? 1 : 2,
            medalWallUrl: self.domain + "a/medal/" + getApp().globalData.mallId + '/MedalList'
          })
          if (!res.d) {
            self.getBasicConfig()
            self.getUserAndMallCard()
            self.getMedalList()
            self.getWinCount()
            self.getWinList()
            self.getFinishCount()
            self.getList()
          }
        }
      },
      errorCallback: function (res) {
      }
    });
  },

  goback() {
    wx.navigateBack({
      delta: 1
    })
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
          let recommendData = res.d.scrollPhotos
          for (var i in recommendData) {
            recommendData[i].photo = common.formatImgUrl(recommendData[i].photo, 686, 180, 1, 100, '_raw');
          }
          self.setData({
            skinType: res.d.skinType ? res.d.skinType : 1,
            recommendData,
            bgImg: res.d.background ? common.formatImgUrl(res.d.background, 750, 1500, 1, 100, '_raw') : null,
            missionDisplayForm: res.d.missionDisplayForm ? res.d.missionDisplayForm : 1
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
  //获取勋章列表
  getMedalList: function () {
    let self = this;
    var postData = {
      mallId: getApp().globalData.mallId,
    }
    common.invokeAPI(api.ApiRoutUrl_Medal + 'medal/getEffectiveMedalCount', postData, {
      successCallback: function (res) {
        if (res.d !== null) {
          self.setData({
            medalCount: res.d.count
          })
        }
      },
      errorCallback: function (res) {
        //common.showToast(res.e)
      }
    });
  },
  //获取已获得勋章列表
  getWinList: function () {
    let self = this;
    var postData = {
      mallId: getApp().globalData.mallId,
    }
    common.invokeAPI(api.ApiRoutUrl_Medal + 'medal/getWinListByUserID', postData, {
      successCallback: function (res) {
        if (res.d !== null) {
          let winList = res.d
          for (var i in winList) {
            winList[i].photo = common.formatImgUrl(winList[i].photo, 100, 100, 1, 100, '_raw');
          }
          self.setData({
            winList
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
  //获得累积完成任务个数
  getFinishCount: function () {
    let self = this;
    var postData = {
      mallId: getApp().globalData.mallId,
    }
    common.invokeAPI(api.ApiRoutUrl_Medal + 'mission/getFinishCountByUserID', postData, {
      successCallback: function (res) {
        if (res.d !== null) {
          let finishCount = res.d
          self.setData({
            finishCount
          })
        }
      },
      errorCallback: function (res) {
      }
    });
  },
  //获取任務列表
  getList: function () {
    if (this.data.isOver) {
      return
    }
    let self = this;
    var postData = {
      mallId: getApp().globalData.mallId,
    }
    common.invokeAPI(api.ApiRoutUrl_Medal + 'missionGroup/getListByUserID', postData, {
      successCallback: function (res) {
        if (res.d !== null) {
          let data = res.d
          self.setData({
            listType: data.length == 1 && data[0].missionGroupID == -1 ? 0 : 1
          })

          for (var i in data) {
            data[i].show = data[i].missionGroupID == -1 ? true : false
            if (!common.isNullOrEmpty(data[i].missionGroupIcon)) {
              data[i].missionGroupIcon = common.formatImgUrl(data[i].missionGroupIcon, 50, 50, 1, 100, '_raw');
            }
            data[i].missionList.forEach(element => {
              let missionDesc = element.missionDesc
              if (self.getStringLength(missionDesc) > 28) {
                element.isDescOpen = false
                element.isDescOverFlow = true
              }
              if (!common.isNullOrEmpty(element.photo)) {
                element.photo = common.formatImgUrl(element.photo, 92, 92, 1, 100, '_raw');
              }
              let targetCount = element.targetCount
              let progressCount = element.progressCount
              let progressNum = Number(progressCount / targetCount * 100).toFixed()
              element.progressNum = progressNum > 100 ? 100 : progressNum
              let missionStatus = element.missionStatus
              switch (missionStatus) {
                case 1:
                  //未开始
                  element.missionStatusStr = "未开始"
                  element.missionStatusCss = 'grey'
                  break
                case 2:
                  //未完成
                  element.missionStatusStr = "未完成"
                  element.missionStatusCss = 'blue'
                  break
                case 3:
                  //去完成
                  element.missionStatusStr = "去完成>"
                  element.missionStatusCss = 'blue'
                  break
                case 4:
                  //领取奖励
                  element.missionStatusStr = "领取奖励"
                  break
                case 5:
                  //已领取
                  element.missionStatusStr = "已领取"
                  element.missionStatusCss = 'received'
                  break
                case 6:
                  //已结束
                  element.missionStatusStr = "已结束"
                  element.missionStatusCss = 'grey'
                  break
                case 7:
                  //为满足参与条件
                  element.missionStatusStr = "条件未满足"
                  element.missionStatusCss = 'grey'
                  break
                case 8:
                  //已完成
                  element.missionStatusStr = "已完成"
                  element.missionStatusCss = 'blue received'
                  break
              }
            });
          }
          let list = self.data.listType == 0 ? data[0].missionList : data
          self.setData({
            list
          })
        }
      },
      errorCallback: function (res) {
        common.showToast(res.e)
      }
    });
  },

  receivePrize: function (id, index, idx) {
    let self = this;
    var postData = {
      mallId: getApp().globalData.mallId,
      missionId: id,
    }
    wx.showLoading({
      title: '领取中',
      mask: true
    })
    common.invokeAPI(api.ApiRoutUrl_Medal + 'mission/receivePrize', postData, {
      successCallback: function (res) {
        wx.hideLoading();
        if (res.d) {
          let list = self.data.list
          if (self.data.listType == 0) {
            list[index].missionStatus = 5
            list[index].missionStatusStr = '已领取'
            list[index].missionStatusCss = 'received'
          } else {
            list[index].missionList[idx].missionStatus = 5
            list[index].missionList[idx].missionStatusStr = '已领取'
            list[index].missionList[idx].missionStatusCss = 'received'
          }

          self.setData({
            isDialogShow: true,
            dialogTitle: '恭喜您',
            dialogContent: '奖励领取成功，请注意查收',
            list
          })
        } else {
          self.setData({
            isDialogShow: true,
            dialogTitle: '很抱歉',
            dialogContent: '您来晚了，奖励已发放完'
          })
        }
      },
      errorCallback: function (res) {
        wx.hideLoading();
        common.showToast(res.e)
      }
    });
  },

  groupTap: function (e) {
    let index = e.currentTarget.dataset.index
    let obj = `list[${index}].show`
    this.setData({
      [obj]: !this.data.list[index].show
    })
  },

  async onMissionClick(e) {
    let item = e.currentTarget.dataset.item
    let index = e.currentTarget.dataset.index
    if (item.missionStatus == 3 && item.missionUrl) {
      common.goRoutePage(item.missionUrl);
    } else if (item.missionStatus == 4) {
      await this.requestSubscribeMessageByMsgkey(1301)
      if (this.data.listType == 0) {
        this.receivePrize(item.missionID, index)
      } else {
        let idx = e.currentTarget.dataset.idx
        this.receivePrize(item.missionID, index, idx)
      }
    }
  },

  onDescClick: function (e) {
    let index = e.currentTarget.dataset.index
    let list = this.data.list
    if (this.data.listType == 0) {
      if (list[index].isDescOverFlow) {
        let obj = `list[${index}].isDescOpen`
        this.setData({
          [obj]: !list[index].isDescOpen,
        })
      }
    } else {
      let idx = e.currentTarget.dataset.idx
      if (list[index].missionList[idx].isDescOverFlow) {
        let obj = `list[${index}].missionList[${idx}].isDescOpen`
        this.setData({
          [obj]: !list[index].missionList[idx].isDescOpen,
        })
      }
    }

  },

  getStringLength: function (str) {
    if (str == null) return 0;
    if (typeof str != "string") {
      str += "";
    }
    return str.replace(/[^\x00-\xff]/g, "01").length;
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
   * 加载更多
   */
  loadMore: function () {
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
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
    skinType: 0,//皮肤风格
    id: 0,//勋章id
    cid: 0,//勋章分类id
    detail: {},//勋章详情
    isDialogShow: false,//领取奖励对话框
    dialogTitle: '',
    dialogContent: '',
    list: [],
    swiperIndex: 0,
    shareBt: false,
    beginShare: false,
    level: false, //是否是分类勋章点级别跳转而来
    posterdata: {
      titType: 7,//团购 秒杀 拼团 储值卡 活动 优惠 勋章
      Bonus: 0,
      SkuPrice: 0,
      MarketPrice: 0,
      Name: '',
      MedalName: '',//勋章名称
      goodsImg: '',//勋章分享图片
      miniQrcode: '', //分享链接地址
      bImg: 'https://i1.mallcoo.cn/sp_mall/7505ud2b-9d6f-47db-aab8-9cabf91d4e50.png',//爆款图标
    },//海报分享数据
    missionDisplayForm: 1, //任务展示形式1 显示数量 2显示百分比
  },


  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      id: options.id,
      cid: options.cid ? options.cid : 0,
      swiperIndex: options.idx ? options.idx : 0,
      level: options.level ? options.level : false
    })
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
            self.data.level ? self.getDetail() : self.data.cid == 0 ? self.getDetail() : self.getDetailList()
          }
        }
      },
      errorCallback: function (res) {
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

  //勋章详情
  getDetail: function () {
    let self = this;
    var postData = {
      mallId: getApp().globalData.mallId,
      medalId: this.data.id,
    }
    common.invokeAPI(api.ApiRoutUrl_Medal + 'medal/getMedalDetail', postData, {
      successCallback: function (res) {
        if (res.d !== null) {
          if (self.data.level) {
            self.setData({
              detail: res.d
            })
            self.getDetailList()
            return
          }
          //res.d.photo = common.formatImgUrl(res.d.photo, 160, 160, 1, 100, '_raw');
          if (res.d.medalDescImg) {
            res.d.medalDescImg = common.formatImgUrl(res.d.medalDescImg, 544, 100, 3, 100, '_raw');
          }
          res.d.shareBanner = common.formatImgUrl(res.d.shareBanner, 686, 382, 1, 100, '_raw');
          res.d = self.initTimeAndPeople(res.d)
          if (res.d.missionList && res.d.missionList.length > 0) {
            res.d.missionList = self.initMissionList(res.d.missionList)
          }
          self.setData({
            detail: res.d,
            shareBt: res.d.isShare
          })
        }
      },
      errorCallback: function (res) {
        common.showToast(res.e)
      }
    });
  },

  //勋章详情列表
  getDetailList: function () {
    let self = this;
    var postData = {
      mallId: getApp().globalData.mallId,
      classifyId: this.data.cid,
    }
    common.invokeAPI(api.ApiRoutUrl_Medal + '/medalClassify/getListByClassifyId', postData, {
      successCallback: function (res) {
        if (res.d !== null) {
          let list = res.d
          for (var i in list) {
            if (self.data.level && i == self.data.swiperIndex) {
              list[i] = self.data.detail
            }
            list[i].show = list.length > 5 ? false : true
            list[i].size = ""
            //list[i].photo = common.formatImgUrl(list[i].photo, 160, 160, 1, 100, '_raw');
            if (list[i].medalDescImg) {
              list[i].medalDescImg = common.formatImgUrl(list[i].medalDescImg, 544, 100, 3, 100, '_raw');
            }
            list[i].shareBanner = common.formatImgUrl(list[i].shareBanner, 686, 382, 1, 100, '_raw');
            list[i] = self.initTimeAndPeople(list[i])
            if (list[i].missionList && list[i].missionList.length > 0) {
              list[i].missionList = self.initMissionList(list[i].missionList)
            }
          }
          self.setData({
            list
          })
          self.setIndicator(self.data.swiperIndex)
        }
      },
      errorCallback: function (res) {
        common.showToast(res.e)
      }
    });
  },

  initMissionList: function (missionList) {
    missionList.forEach(element => {
      element.photo = common.formatImgUrl(element.photo, 92, 92, 1, 100, '_raw');
      let targetCount = element.targetCount
      let progressCount = element.progressCount
      let progressNum = Number(progressCount / targetCount * 100).toFixed()
      element.progressNum = progressNum > 100 ? 100 : progressNum
      switch (element.missionStatus) {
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
    return missionList
  },

  initMedalLevels: function (data) {
    data.meadalLevels = []
    if (data.previousMedal) {
      data.previousMedal = this.initMedal(data.previousMedal)
    }
    data.meadalLevels.push(data.previousMedal)
    data.meadalLevels.push({
      acquireTime: data.acquireTime,
      desc: data.desc,
      expireTime: data.expireTime,
      hasObtained: data.hasObtained,
      isExpireTimeUp: data.isExpireTimeUp,
      id: data.id,
      level: data.level,
      name: data.name,
      showPhoto: data.showPhoto,
      greyPer: data.greyPer,
      isCurrent: true
    })
    if (data.nextMedal) {
      data.nextMedal = this.initMedal(data.nextMedal)
    }
    data.meadalLevels.push(data.nextMedal)
  },

  initMedal: function (data) {
    let expireTime = data.expireTime
    let nowTime = new Date().getTime()
    data.isExpireTimeUp = false
    if (!common.isNullOrEmpty(expireTime)) {
      let time = new Date(expireTime.replace(/\-/g, "/")).getTime()
      data.isExpireTimeUp = time <= nowTime
    }
    data.greyPer = data.photoType == 0 ? data.hasObtained && !data.isExpireTimeUp ? 0 : 100 : 0
    let showPhoto = data.photoType == 0 ? data.photo : (data.hasObtained && !data.isExpireTimeUp) ? data.photo : data.greyPhoto
    data.showPhoto = common.formatImgUrl(showPhoto, 92, 92, 1, 100, showPhoto.match(/[^.]+$/)[0]);
    data.isCurrent = false
    return data
  },

  initTimeAndPeople: function (data) {
    let expireTime = data.expireTime
    let showEndTime = data.showEndTime
    let nowTime = new Date().getTime()
    let isExpireTimeUp = false
    let isShowEndTimeUp = false
    let acquireTime = data.acquireTime
    data.acquireTime = common.isNullOrEmpty(acquireTime) ? data.acquireTime : common.dateFormat(data.acquireTime, 'yyyy.MM.dd')
    if (!common.isNullOrEmpty(expireTime)) {
      let time = new Date(expireTime.replace(/\-/g, "/")).getTime()
      if (time <= nowTime) {
        isExpireTimeUp = true
      }
      data.expireTime = common.dateFormat(expireTime, 'yyyy.MM.dd')
    }
    data.isExpireTimeUp = isExpireTimeUp
    if (!common.isNullOrEmpty(showEndTime)) {
      let time = new Date(showEndTime.replace(/\-/g, "/")).getTime()
      if (time <= nowTime) {
        isShowEndTimeUp = true
      }
    }
    if (data.showAcquireNum && data.obtainedCount) {
      let obtainedCount = data.obtainedCount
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
    if (data.hasObtained) {
      data.showPeople = false
      if (common.isNullOrEmpty(expireTime)) {
        data.showTime = false
        if (data.showAcquireNum) {
          data.showPeople = true
        }
      } else {
        data.showTime = true
        if (isExpireTimeUp && !isShowEndTimeUp) {
          data.medalGray = true
          if (data.showAcquireNum) {
            data.showPeople = true
          }
        }
      }
    } else {
      if (data.showAcquireNum) {
        data.showPeople = true
      }
      data.showTime = false
    }
    let showPhoto = data.photoType == 0 ? data.photo : (data.medalGray || !data.hasObtained) ? data.greyPhoto : data.photo
    data.showPhoto = common.formatImgUrl(showPhoto, 160, 160, 1, 100, showPhoto.match(/[^.]+$/)[0]);
    data.greyPer = data.photoType == 0 ? data.hasObtained && !data.isExpireTimeUp ? 0 : 100 : 0
    this.initMedalLevels(data)
    return data
  },

  onMissionClick: function (e) {
    let index = e.currentTarget.dataset.index
    if (this.data.cid == 0) {
      if (this.data.detail.missionList[index].missionStatus == 3 && this.data.detail.missionList[index].missionUrl) {
        common.goRoutePage(this.data.detail.missionList[index].missionUrl);
      } else if (this.data.detail.missionList[index].missionStatus == 4) {
        this.receivePrize(index)
      }
    } else {
      let idx = e.currentTarget.dataset.idx
      if (this.data.list[index].missionList[idx].missionStatus == 3 && this.data.list[index].missionList[idx].missionUrl) {
        common.goRoutePage(this.data.list[index].missionList[idx].missionUrl);
      } else if (this.data.list[index].missionList[idx].missionStatus == 4) {
        this.receivePrize(index, idx)
      }
    }

  },
  receivePrize: function (index, idx) {
    let self = this;
    var postData = {
      mallId: getApp().globalData.mallId,
      missionId: this.data.cid == 0 ? this.data.detail.missionList[index].missionID : this.data.list[index].missionList[idx].missionID
    }
    wx.showLoading({
      title: '领取中',
      mask: true
    })
    common.invokeAPI(api.ApiRoutUrl_Medal + 'mission/receivePrize', postData, {
      successCallback: function (res) {
        wx.hideLoading();
        if (res.d) {
          self.setData({
            isDialogShow: true,
            dialogTitle: '恭喜您',
            dialogContent: '奖励领取成功，请注意查收',
          })
          self.data.cid == 0 ? self.getDetail() : self.getDetailList()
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

  swiperChage: function (e) {
    let idx = e.detail.current
    this.setData({
      swiperIndex: idx
    })
    this.setIndicator(idx)
  },

  medalTap: function (e) {
    let index = e.currentTarget.dataset.index
    let detail = this.data.detail
    let id = detail.meadalLevels[index].id
    let isCurrent = detail.meadalLevels[index].isCurrent
    if (isCurrent) { return }
    let url = `${this.domain}a/medal/${getApp().globalData.mallId}/MedalDetail?id=${id}`
    common.goRoutePage(url, 'redirectTo')
  },

  listMedalTap: function (e) {
    let idx = e.currentTarget.dataset.idx
    let index = e.currentTarget.dataset.index
    let list = this.data.list
    let id = list[index].meadalLevels[idx].id
    let isCurrent = list[index].meadalLevels[idx].isCurrent
    if (isCurrent) { return }
    let url = `${this.domain}a/medal/${getApp().globalData.mallId}/MedalDetail?id=${id}&idx=${index}&level=true`
    url += this.data.cid > 0 ? `&cid=${this.data.cid}` : ''
    common.goRoutePage(url, 'redirectTo')
  },


  setIndicator: function (idx) {
    let list = this.data.list
    this.setData({
      shareBt: list[idx].isShare
    })
    if (list.length > 5) {
      list.forEach((element, index) => {
        if (idx >= 3) {
          if (idx >= list.length - 3) {
            element.show = true
            element.size = ""
            if (index < list.length - 1 - 4) {
              element.show = false
            }
            if (index == list.length - 1 - 4) {
              element.size = "s"
            }
          } else {
            element.show = true
            element.size = ""
            if (idx - index > 2 || index - idx > 2) {
              element.show = false
            }
            if (idx - index == 2 || index - idx == 2) {
              element.size = "s"
            }
          }
        } else {
          element.show = true
          element.size = ""
          if (index > 4) {
            element.show = false
          }
          if (index == 4) {
            element.size = "s"
          }
          console.log("element = ", element)
        }
      });
      this.setData({
        list
      })
    }
  },

  share: function () {
    let posterdata = this.data.posterdata
    let detail = {}
    let miniurl = ''
    if (this.data.cid == 0) {
      detail = this.data.detail
      miniurl = this.pageUrl
    } else {
      let swiperIndex = this.data.swiperIndex
      detail = this.data.list[swiperIndex]
      miniurl = `${this.domain}a/medal/${getApp().globalData.mallId}/MedalDetail?id=${this.data.id}&cid=${this.data.cid}&idx=${swiperIndex}`
    }
    if (detail) {
      posterdata.MedalName = detail.name
      posterdata.goodsImg = detail.shareBanner
      posterdata.miniQrcode = api.ApiRootUrl_LiteApp + 'WxMiniAppCode/GetWxaShortCodeV2?appId=' + getApp().globalData.appId + '&path=' + encodeURIComponent(miniurl) + "&mallId=" + getApp().globalData.mallId //分享链接地址
    }
    this.setData({
      beginShare: true,
      posterdata
    });
  },

  closepal: function () {
    this.setData({
      beginShare: false
    });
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
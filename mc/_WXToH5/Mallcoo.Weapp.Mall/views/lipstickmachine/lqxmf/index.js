const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    title: "京东小魔方",
    domain: getApp().globalData.domain,
    ruleStatus: false,
    details: {
      desc: ''
    },
    isShowModal: false,
    isDis: false,
    machineChannelId: '',
    dis: '0',
    la: '',
    noclick: false,
    list: [],
    currentObj: {},
    dis: '',
    location: {}
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      machineChannelId: options.machineChannelId
    })
  },
  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () { },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    this.pageIndex = 1
    this.setData({
      list: []
    })
    this.getList()
  },

  showRule () {
    this.setData({
      ruleStatus: !this.data.ruleStatus
    })
  },

  onShareAppMessage () {
    return {
      title: this.data.details.machineChannel.shareTitle,
      imageUrl: this.data.details.machineChannel.sharePic,
    }
  },

  joinActivity () {
    wx.showLoading({
      title: '加载中'
    })
    var that = this
    //参与积分兑换
    let postData = {
      mallId: getApp().globalData.mallId,
      activityId: this.data.currentObj.id,
      channelType: 1
    }
    common.invokeAPI(this.domain + 'api/smartvend/machine/join', postData, {
      successCallback (res) {
        wx.hideLoading()
        if (res.m == 1 && res.d.bizCode == 1) {
          wx.showToast({
            title: '兑换成功',
            duration: 1500
          })
          that.setData({
            noclick: true,
          })

          var timer = setTimeout(function () {
            //跳转
            clearTimeout(timer)
            that.gotoJD()
            that.setData({
              [`list[${that.data.currentObj.index}].hasJoined`]: true
            })
          }, 1500)

        } else {
          wx.showToast({
            title: res.d.msg,
            icon: 'error'
          })
        }
      },
      errorCallback (res) {
        wx.hideLoading()
      }
    })
  },

  cancel () {
    //取消积分兑换
  },

  getList () {
    console.log(common.isLogin())
    wx.showLoading({
      title: '加载中',
    })
    var that = this
    let postData = {
      mallId: getApp().globalData.mallId,
      machineChannelId: this.data.machineChannelId,
      pageIndex: this.pageIndex,
      pageSize: 10
    }
    common.invokeAPI(this.domain + 'api/smartvend/activity/getList', postData, {
      successCallback (res) {
        if (res.m == 1 && res.d && res.d.data) {
          that.setData({
            details: res.d.data,
            list: [...that.data.list, ...res.d.data.activityList]
          })
          //计算距离是否有两公里
          // that.computedDis(res.d.data.machine)
          wx.hideLoading()
        } else {
          wx.hideLoading()
        }
      },
      errorCallback (res) {
        wx.hideLoading()
      }
    })
  },

  computedDis (data) {
    var that = this
    let lo = this.data.location
    if (lo && lo.latitude) {
      // wx.hideLoading()
      let dis = common.getDistance(lo.latitude, lo.longitude, data.lat ? data.lat : data.latitude, data.lon ? data.lon : data.longitude)
      if (dis < this.data.details.scopeLimit) {
        that.setData({
          isDis: true,
          dis: dis,
          la: lo.latitude + '|' + lo.longitude + '////' + (data.lat ? data.lat : data.latitude) + '|' + (data.lon ? data.lon : data.longitude),
        })
      } else {
        that.setData({
          isDis: false,
          dis: dis,
          la: lo.latitude + '|' + lo.longitude + '////' + (data.lat ? data.lat : data.latitude) + '|' + (data.lon ? data.lon : data.longitude),
        })
      }
      this.locationStatus = true
    } else if (lo && lo.latitude === 0) {
      this.locationStatus = false
      Array.isArray(this.data.locationCallback) ? '' : this.data.locationCallback = []
      this.data.locationCallback.push(this.computedDis.bind(this))
    } else {
      Array.isArray(this.data.locationCallback) ? '' : this.data.locationCallback = []
      this.data.locationCallback.push(this.computedDis.bind(this))
    }
    wx.hideLoading()
  },
  //拿到当前点击数据，
  join ({ currentTarget: { dataset: { index } } }) {
    let index1 = -1
    let obj = this.data.list.find((res, index2) => {
      index1 = index2
      return res.id == index
    })
    obj.index = index1
    let that = this
    this.setData({
      currentObj: obj
    })

    //判断是否可以点击
    if (this.data.noclick) return

    if (this.data.location && this.data.location.latitude) {
      that.joinEnd(obj)
    } else {
      wx.getLocation({
        type: 'wgs84',
        success (res) {
          this.data.location = res
          that.joinEnd(obj)
        },
        fail (res) {
          wx.showModal({
            title: '提示',
            content: '请您打开地理位置授权',
            success (res) {
              if (res.confirm) {
                wx.openSetting({
                  success (res) {
                    if (res['scope.userLocation']) {

                    }
                  }
                })
              }
            }
          })
          common.logError(res.errMsg, 3);
        },
      })
    }
  },
  joinEnd (obj) {

    //判断是否登录
    if (!common.isLogin()) {
      common.goAuthPage(this.pageUrl)
      return
    }

    if (obj.hasJoined) {
      this.gotoJD()
      return
    }

    let lo = this.data.location, data = this.data.details.machine,
      dis = common.getDistance(lo.latitude, lo.longitude, data.lat ? data.lat : data.latitude, data.lon ? data.lon : data.longitude)
    this.setData({
      dis: dis
    })
    if (dis > data.scopeLimit) {
      wx.showToast({
        title: '超出设备领码区',
        icon: 'error',
        duration: 2000
      })
    } else if (obj.point == 0) {
      this.joinActivity()
    } else {
      this.setData({
        isShowModal: true
      })
    }
  },

  gotoJD () {
    wx.navigateToMiniProgram({
      appId: this.data.currentObj.miniAppId,
      path: this.data.currentObj.miniPath,
      extraData: {
        foo: 'bar'
      },
    })
    this.setData({
      noclick: false
    })
  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () { },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () { },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () { },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {
    this.pageIndex++
    this.getList()
  },

}))

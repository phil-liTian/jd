const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const { getWxOpenId } = require("../../../utils/util/util.js");
const app = getApp();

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
    machineId: '',
    dis: '0',
    la: '',
    noclick: false,
    jdState: '',
    targetUserInfo: {},
    targetMallId: 0,
    touchObj: {
      x: 0,
      y: 0,
      currentX: 0,
      currentY: 0
    },
    subscribeMessageConfig: [
      {
        msgkey: 1200,
        template: null,
      },
    ],
    location: {
      latitude: 0,

    },//地理位置
    isLogin: false,
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      machineId: options.machineId,
      machineChannelId: options.machineChannelId,
      targetMallId: options.targetMallId,
      isLogin: common.isLogin()
    })
  },
  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () { },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: async function () {
    if (this.data.targetMallId && common.isLogin()) {
      let d = await this.getBindInfo()
      if (d) {
        this.getList()
        this.getDetails()
      }
    } else {
      this.getList()
      this.getDetails()
    }
  },

  showRule () {
    this.setData({
      ruleStatus: !this.data.ruleStatus
    })
  },

  cancel () {
    //取消积分兑换
  },
  getBindInfo () {
    return new Promise((resolve, reject) => {
      let that = this
      let data = {
        dataSource: '11',
        mallId: getApp().globalData.mallId,
        specialId: this.data.specialId,
        targetMallId: this.data.targetMallId
      }
      common.invokeAPI(this.domain + 'api/smartvend/userBind/getBindInfo', data, {
        successCallback (res) {
          if (res.m == 1 && res.d && res.d.data) {
            that.setData({
              targetUserInfo: res.d.data
            })
            resolve(true)
            // wx.hideLoading()
          } else {
            // wx.hideLoading()
            wx.showToast({
              title: res.d.msg
            })
            resolve(false)
          }
        },
        errorCallback (res) {
          wx.hideLoading()
          resolve(false)
        }
      })
    })
  },

  getDetails () {
    var that = this
    let postData = {
      mallId: getApp().globalData.mallId,
      machineChannelId: this.data.machineChannelId
    }
    if (this.data.targetMallId) {
      postData.centralizationRequest = {
        isCentralization: true,
        mallId: this.data.targetMallId
      }
    }
    common.invokeAPI(this.domain + 'api/smartvend/machine/getByMachineChannelId', postData, {
      successCallback (res) {
        if (res.m == 1 && res.d && res.d.data) {
          that.setData({
            details: res.d.data
          })
        } else {
          wx.showToast({
            title: res.d.msg,
            duration: 2000,
            icon: 'none'
          })
          that.setData({
            noclick: true
          })
        }
        wx.hideLoading()
      },
      errorCallback (res) {

        wx.hideLoading()
      }
    })
  },

  getList () {
    wx.showLoading({
      title: '加载中',
    })
    var that = this
    let postData = {
      mallId: getApp().globalData.mallId,
      machineId: this.data.machineId
    }
    if (this.data.targetMallId) {
      postData.centralizationRequest = {
        isCentralization: true,
        mallId: this.data.targetMallId
      }
    }
    common.invokeAPI(this.domain + 'api/smartvend/machine/getById', postData, {
      successCallback (res) {
        if (res.m == 1 && res.d && res.d.data) {
          that.setData({
            details: res.d.data
          })
        } else {
          wx.showToast({
            title: res.d.msg,
            duration: 2000,
            icon: 'none'
          })
          that.setData({
            noclick: true
          })
        }
        wx.hideLoading()
      },
      errorCallback (res) {

        wx.hideLoading()
      }
    })
  },

  async join () {
    var that = this
    //判断是否登录
    if (!common.isLogin()) {
      common.goAuthPage(this.pageUrl)
      return
    }
    //判断是否可以点击
    if (this.data.noclick) return
    let result = await this.requestSubscribeMessageByMsgkey(1200)
    if (this.data.location && this.data.location.latitude) {
      this.joinFn()
    } else {
      wx.getLocation({
        type: 'wgs84',
        success (res) {
          that.data.location = res
          that.joinFn()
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
                      console.log('打开了')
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
  async joinFn () {
    var lo = this.data.location, data = this.data.details,
      dis = common.getDistance(lo.latitude, lo.longitude, data.lat ? data.lat : data.latitude, data.lon ? data.lon : data.longitude)
    this.setData({
      dis: dis
    })

    if (this.data.details.hasJoined) {
      this.gotoJD()
      return
    }

    if (dis > this.data.details.scopeLimit) {
      wx.showToast({
        title: '超出设备领码区',
        icon: 'error',
        duration: 2000
      })
    } else {
      if (this.data.details.point == 0) {
        this.joinActivity()
      } else {
        this.setData({
          isShowModal: true
        })
      }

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
      // machineId: this.data.machineId,
      channelType: 2,
      machineChannelId: this.data.machineChannelId
    }
    if (this.data.targetMallId) {
      postData.centralizationRequest = {
        isCentralization: true,
        mallId: this.data.targetMallId
      }
    }
    common.invokeAPI(this.domain + 'api/smartvend/machine/join', postData, {
      successCallback (res) {
        wx.hideLoading()
        if (res.m == 1 && res?.d?.bizCode == 1) {
          wx.showToast({
            title: '兑换成功',
            duration: 1500
          })
          that.setData({
            noclick: true,
            jdState: res.d.data
          })

          var timer = setTimeout(function () {
            //跳转
            clearTimeout(timer)
            that.gotoJD()
          }, 1500)

        } else {
          wx.showToast({
            icon: 'error',
            title: res.d.msg,
          })
        }
      },
      errorCallback (res) {
        wx.hideLoading()
      }
    })
  },

  gotoJD () {
    this.setData({
      noclick: false
    })
    let url = encodeURIComponent(`https://try-pyj.m.jd.com/?macId=60272B113A0085917B122E6AFDCDC2A4__${this.data.details.machineId}&state=${this.data.jdState}`)
    wx.navigateToMiniProgram({
      appId: 'wx91d27dbf599dff74',
      path: `pages/h5_wv/activity/index?encode_url=${url}`,
    })
    //云鼎
    // let url = `60272B113A0085917B122E6AFDCDC2A4__${this.data.details.machineId}&state=${this.data.jdState}`
    // wx.navigateToMiniProgram({
    //   appId: 'wx2ffed7e4ae6c7617',
    //   path: `pages/products/products?macId=${url}`,
    // })

  },
  onShareAppMessage: function () {
    return {
      title: this.data.details.shareTitle,
      imageUrl: this.data.details.sharePic
    }
  },
  touchstart (e) {
    this.setData({
      touchObj: {
        x: e.currentTarget.offsetLeft,
        y: e.currentTarget.offsetTop,
        currentX: e.touches[0].pageX,
        currentY: e.touches[0].pageY,
      }
    })
    this.isClick = true
  },
  touchmove (e) {
    if (!this.isClick) return
    this.setData({
      touchObj: {
        x: this.data.touchObj.x + (e.touches[0].pageX - this.data.touchObj.currentX),
        y: this.data.touchObj.y + (e.touches[0].pageY - this.data.touchObj.currentY),
        currentX: e.touches[0].pageX,
        currentY: e.touches[0].pageY,
      }
    })
  },
  touchend (e) {
    this.setData({
      touchObj: {
        x: 0,
        y: e.currentTarget.offsetTop,
        currentX: 0,
        currentY: 0,
      }
    })
    this.isClick = false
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

  },

}))

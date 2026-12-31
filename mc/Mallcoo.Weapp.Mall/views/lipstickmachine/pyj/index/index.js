
const master = require("../../../../utils/app/master.js");
const common = require("../../../../utils/common.js");

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    title: "派样机列表",
    domain: getApp().globalData.domain,
    ruleStatus: false,
    details: {
      desc: ''
    },
    isShowModal: false,
    isDis: false,
    machineChannelId: '',
    specialId: '',
    dis: '0',
    la: '',
    noclick: false,
    list: [],
    currentObj: {},
    dis: '',
    currentStatus: 1,
    targetUserInfo: {},
    targetMallId: 0,
    touchObj: {
      x: 0,
      y: 132,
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

    },
    userCode: '',
    isLogin: false,
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      machineChannelId: options.machineChannelId,
      specialId: options.specialId,
      targetMallId: options.targetMallId,
      userCode: options.userCode,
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
  async onShow () {
    if (this.data.targetMallId && this.data.isLogin) {
      let d = await this.getBindInfo()
      if (d) {
        this.pageIndex = 1
        this.setData({
          list: []
        })
        this.getList()
      }
    } else {
      this.pageIndex = 1
      this.setData({
        list: []
      })
      this.getList()
    }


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
  showRule () {
    this.setData({
      ruleStatus: !this.data.ruleStatus
    })
  },
  changeSelect ({ target: { dataset: { index } } }) {
    this.setData({
      currentStatus: index
    })
  },

  onShareAppMessage () {
    return {
      title: this.data.details.machineChannel.shareTitle,
      imageUrl: this.data.details.machineChannel.sharePic,
    }
  },

  async joinActivity () {
    wx.showLoading({
      title: '加载中'
    })
    var that = this
    //参与积分兑换
    let postData = {
      mallId: getApp().globalData.mallId,
      activityId: this.data.currentObj.id,
      channelType: 3,
      specialId: this.data.specialId,
      userRefId: this.data.userCode,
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
            that.gotoJD(1)
            that.setData({
              [`list[${that.data.currentObj.index}].hasJoined`]: true
            })
          }, 1500)

        } else if (res.d.bizCode == 6000) {
          wx.showModal({
            title: '提示',
            content: res.d.msg,
            confirmText: '去更新',
            success (res) {
              if (res.confirm) {
                common.goRoutePage(`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/cardinfo`)
              }
            },
          })
        } else if (res.d.bizCode == 403) {
          wx.showModal({
            title: '提示',
            content: res.d.msg,
            confirmText: '去开卡',
            success (res) {
              if (res.confirm) {
                common.goRoutePage(`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/obc`)
              }
            }
          })
        } else {
          wx.showModal({
            title: '提示',
            content: res.d.msg,
            showCancel: false,
            confirmText: '知道了'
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
    wx.showLoading({
      title: '加载中',
    })
    var that = this
    let postData = {
      mallId: getApp().globalData.mallId,
      machineChannelId: this.data.machineChannelId,
      specialId: this.data.specialId,
      pageIndex: this.pageIndex,
      pageSize: 10
    }
    if (this.data.targetMallId) {
      postData.centralizationRequest = {
        isCentralization: true,
        mallId: this.data.targetMallId
      }
    }
    common.invokeAPI(this.domain + 'api/smartvend/activity/getList', postData, {
      successCallback (res) {
        if (res.m == 1 && res.d && res.d.data) {
          console.log(res, '返回参数派样机')
          if (this.data.specialId) {
            res.d.data.machineChannel = res.d.data.special
          }
          if (res.d.data.activityList && res.d.data.activityList.length < 10) {
            that.isAll = true
          }
          that.setData({
            details: res.d.data,
            list: [...that.data.list, ...res.d.data.activityList]
          })
          wx.hideLoading()
        } else {
          wx.hideLoading()
          // wx.showToast({
          //   title: res.d.msg,
          //   icon: 'none'
          // })
        }
      },
      errorCallback (res) {
        wx.hideLoading()
      }
    })
  },

  computedDis () { },

  gotoDetail ({ currentTarget: { dataset: { index } } }) {
    let index1 = -1
    let obj = this.data.list.find((res, index2) => {
      index1 = index2
      return res.id == index
    })
    obj.index = index1
    this.setData({
      currentObj: obj
    })
    if (this.goType()) return
    let url = `${getApp().globalData.domain}a/sample/${getApp().globalData.mallId}/detail/index?id=${index}&type=2&productType=${obj.productType == 1?1: 0}`
    if (this.data.targetMallId) {
      url = `${url}&targetMallId=${this.data.targetMallId}`
    }
    common.goRoutePage(url)
  },
  async checkJoin (activityId) {
    let postData = {
      mallId: getApp().globalData.mallId,
      activityId: activityId,
    }
    if (this.data.targetMallId) {
      postData.centralizationRequest = {
        isCentralization: true,
        mallId: this.data.targetMallId
      }
    }
    return new Promise((resolve) => {
      common.invokeAPI(this.domain + 'api/smartvend/machine/userCanJoin', postData, {
        successCallback (res) {
          if (res.m == 1 && res.d && res.d.bizCode == 1) {
            resolve(res.d.data)
          } else {
            wx.showToast({
              title: res.d.msg || '不符合参与条件',
            })
            resolve(false)
          }
        },
        errorCallback (res) {
          wx.showToast({
            title: '不符合参与条件',
          })
          resolve(false)
        }
      })
    })
  },
  //拿到当前点击数据，
  async join ({ currentTarget: { dataset: { index } } }) {
    // 判断是否登录
    if (!common.isLogin()) {
      common.goRoutePage(`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/login?redirectUrl=${encodeURIComponent(this.pageUrl)}`)
      return
    } else {
      this.setData({
        isLogin: common.isLogin()
      })
    }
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
    let canJoin = await this.checkJoin(obj.id)
    if (!canJoin) {
      return false
    }
    if (this.data.targetUserInfo.mallCardStateError && obj.point != 0) {
      wx.showModal({
        title: '提示',
        content: '会员状态异常，仅支持参与免费领取活动',
      })
      return
    }
    //判断是否可以点击
    if (this.data.noclick) return
    let result = await this.requestSubscribeMessageByMsgkey(1200)
    if (this.data.location && this.data.location.latitude) {
      that.joinEnd(obj)
    } else {
      wx.getLocation({
        type: 'wgs84',
        success (res) {
          that.data.location = res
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
  async joinEnd (obj) {
    //判断是否登录
    if (!common.isLogin()) {
      common.goAuthPage(this.pageUrl)
      return
    }
    if (obj.hasJoined && !obj.supportExpiration) {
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
        icon: 'none',
        duration: 2000
      })
    } else if (obj.point == 0 || obj.supportExpiration) {
      this.joinActivity()
    } else {
      console.log(this.data.subscribeMessageConfig)
      this.setData({
        isShowModal: true
      })
    }
  },
  goType () {
    return false
  },

  gotoJD (status) {
    this.setData({
      noclick: false
    })
    console.log(this.goType())
    if (this.goType()) return
    let url = ''
    if (status == 1) {
      url = `${getApp().globalData.domain}a/sample/${getApp().globalData.mallId}/detail/index?id=${this.data.currentObj.id}&type=2&productType=${this.data.currentObj.productType == 1?1: 0}`
    } else {
      url = `${getApp().globalData.domain}a/sample/${getApp().globalData.mallId}/record/index?machineChannelId=${this.data.machineChannelId}`
    }
    if (this.data.targetMallId) {
      url = `${url}&targetMallId=${this.data.targetMallId}`
    }
    common.goRoutePage(url)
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
    if (this.isAll) return
    this.pageIndex++
    this.getList()
  },

}))

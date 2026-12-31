const master = require("../../../../utils/app/master.js");
const common = require("../../../../utils/common.js");

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    title: "兑换码详情",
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
    currentStatus: 1,
    qrCodeUrl: '',
    barCodeUrl: '',
    id: '',
    code: '',
    popStatus: false,
    targetMallId: 0,
    location: {},
    productType: 0,
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      id: options.id,
      type: options.type,
      targetMallId: options.targetMallId,
      productType: options.productType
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
  copyCode({ currentTarget: { dataset: { code } } }) {
    if(this.data.details.codeStatus == 1 && this.data.details.productType == 1) {
      wx.setClipboardData({
        data: code.replace(/\s+/g, ''),
        success (res) {
          wx.showToast({
            title: '复制成功',
            icon:'success',
            duration: 1500
          }) 
        }
      })
    }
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
  showPop () {
    this.setData({
      popStatus: !this.data.popStatus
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
      id: this.data.id,
      type: this.data.type ? this.data.type : 1,
      mallId: getApp().globalData.mallId,
      ProductType: this.data.productType
    }
    if (this.data.targetMallId) {
      postData.centralizationRequest = {
        isCentralization: true,
        mallId: this.data.targetMallId
      }
    }
    common.invokeAPI(this.domain + 'api/smartvend/code/detail', postData, {
      successCallback (res) {
        if (res.m == 1 && res.d && res.d.data) {
          that.setData({
            details: res.d.data
          })
          that.getCode(that.data.details.code)
          //如果码未使用 实时的拉取码的状态
          if (that.data.details.codeStatus == 1 && that.data.details.productType != 1) {
            that.getCodeStatus(that.data.details.code)
          }
          //计算距离是否有两公里
          // that.computedDis(res.d.data.machine)
          wx.hideLoading()
        } else {
          common.showToast(res.d.msg)
          wx.hideLoading()
        }
      },
      errorCallback (res) {
        wx.hideLoading()
      }
    })
  },
  getCode (code) {
    let qrCodeUrl = getApp().globalData.domain + "a/home/" + getApp().globalData.mallId + "/service/CreateQrCode?code=" + code + "&w=440&h=440";
    let barCodeUrl = getApp().globalData.domain + "a/home/" + getApp().globalData.mallId + "/service/CreateBarCode?code=" + code + "&w=524&h=134";
    this.setData({
      qrCodeUrl,
      barCodeUrl,
      code: code.replace(/(\d{4})/g, '$1 ').replace(/\s*$/, '')
    })

  },
  //实时查询码的状态
  getCodeStatus (code) {
    let that = this
    clearTimeout(this.timer)
    let postData = {
      code
    }
    common.invokeAPI(this.domain + 'api/smartvend/code/codeStatus', postData, {
      successCallback (res) {
        if (res.m == 1 && res.d && res.d.data) {
          if (res.d.data.codeStatus != 1) {
            that.setData({
              popStatus: true
            })
            that.getList()
            return
          }
          that.timer = setTimeout(that.getCodeStatus, 3000, code)
        }
      },
      errorCallback (res) {

      }
    })
  },

  computedDis (data) {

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
    if (this.data.details?.brandH5) {
      common.goRoutePage(this.data.details.miniAppId)
      return
    }
    wx.navigateToMiniProgram({
      appId: this.data.details.miniAppId,
      path: this.data.details.miniPath
    })
  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () { },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {
    clearTimeout(this.timer)
  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () { },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {
    // this.pageIndex++
    // this.getList()
  },

}))

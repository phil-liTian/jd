const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
import utils from '../../../extra/utils.js'
import jdUtils from '../../../extra/login/util.js'
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      title: '商品领取',
      domain: getApp().globalData.domain,
      location: {},
      details: {},
      isShowModal: false,
      isShowModal2: false,
      isShowModal3: false, // 扣减积分弹窗
      macId: 0,
      activityId: 0,
      mcCurrentObj: {},
      machine: {},
      location: {},
      joinRecordId: 415,
      openCardUrl: '',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      if (!getApp().globalData.jdOptionData) {
        getApp().globalData.jdOptionData = {}
      }
      this.setData({
        activityId: options.activityId || getApp().globalData.jdOptionData.activityId,
        macId: options.macId || getApp().globalData.jdOptionData.macId,
        targetMallId: options.targetMallId || getApp().globalData.jdOptionData.targetMallId,
        specialId: options.specialId || getApp().globalData.jdOptionData.specialId,
        machineChannelId: options.machineChannelId || getApp().globalData.jdOptionData.machineChannelId,
        from: options.from || getApp().globalData.jdOptionData.from,
      })

      getApp().globalData.jdOptionData = {
        activityId: options.activityId || getApp().globalData.jdOptionData.activityId,
        macId: options.macId || getApp().globalData.jdOptionData.macId,
        targetMallId: options.targetMallId || getApp().globalData.jdOptionData.targetMallId,
        specialId: options.specialId || getApp().globalData.jdOptionData.specialId,
        machineChannelId: options.machineChannelId || getApp().globalData.jdOptionData.machineChannelId,
        from: options.from || getApp().globalData.jdOptionData.from,
      }
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () { },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      this.getMcList()
      this.getDetail()
    },

    onShareAppMessage () {
      let url = `${getApp().globalData.domain}a/sample/${getApp().globalData.mallId}/jddetail/index?activityId=${this.data.activityId}&macId=${this.data.macId}&targetMallId=${this.data.targetMallId
        }&machineChannelId=${this.data.machineChannelId}&specialId=${this.data.specialId}`
      return {
        title: this.data.details.machineChannel.shareTitle,
        imageUrl: this.data.details.machineChannel.sharePic,
        path: `/pages/index/index?url=${encodeURIComponent(url)}`,
      }
    },
    cancel () {
      // 取消积分兑换
    },
    // 获取猫酷这边的活动列表过滤出当前活动
    getMcList () {
      wx.showLoading({
        title: '加载中',
      })
      var that = this
      let postData = {
        mallId: getApp().globalData.mallId,
        machineChannelId: this.data.machineChannelId,
        specialId: this.data.specialId,
        pageIndex: 1,
        pageSize: 100,
      }
      if (this.data.targetMallId) {
        postData.centralizationRequest = {
          isCentralization: true,
          mallId: this.data.targetMallId,
        }
      }
      common.invokeAPI(`${this.domain}api/smartvend/activity/getList`, postData, {
        successCallback (res) {
          if (res.m == 1 && res.d && res.d.data) {
            let mcCurrentObj = res.d.data.activityList.find(item => {
              return item.productCode == that.data.activityId
            })
            that.setData({
              mcCurrentObj,
              machine: res.d.data.machine,
            })
            wx.hideLoading()
          } else {
            wx.hideLoading()
          }
        },
        errorCallback (res) {
          wx.hideLoading()
        },
      })
    },
    // 获取京东侧商品详情
    getDetail () {
      let data = {
        appid: 'jd_mallcoo_smartvend',
        functionId: 'try_machineActivity',
        body: {
          macId: `60272B113A0085917B122E6AFDCDC2A4__${this.data.macId}`,
          activityId: this.data.activityId,
        },
        t: new Date().getTime(),
        loginType: 2,
      }
      utils.$http({ method: 'GET', data }).then(res => {
        this.setData({
          details: res.data.activity,
        })
      })
    },
    // 获取用户京东侧领取记录
    getJdList () {
      let data = {
        appid: 'jd_mallcoo_smartvend',
        functionId: 'try_machineMy',
        body: {},
        t: new Date().getTime(),
        loginType: 2,
      }
      return new Promise((resolve, reject) => {
        utils
          .$http({ method: 'GET', data })
          .then(res => {
            resolve(res)
          })
          .catch(error => {
            reject(error)
          })
      })
    },
    async trial () {
      await this.getJdList()
      let details = this.data.details
      if (!details.task || (details.task.taskId != 2 && details.task.taskId != 11)) {
        console.log('直接领取')
        // 判断是否需要扣减积分
        this.checkLocation()
      } else if (details.task.taskId == 2) {
        // 关注点铺
        let isFollow = await this.isShopHasFollow()
        if (isFollow) {
          // 已经关注直接领取
          console.log('已经关注，直接走猫酷流程')
          this.checkLocation()
        } else {
          // 没有关注弹出弹窗
          this.setData({
            isShowModal2: true,
          })
        }
      } else if (details.task.taskId == 11) {
        // 注册品牌会员
        let openCardUrl = await this.shopMemberCardReceive()
        if (!openCardUrl) {
          // 已经开卡直接领取
          console.log(openCardUrl)
          this.checkLocation()
        } else {
          this.setData({
            isShowModal: true,
            openCardUrl,
          })
        }
      }
    },
    // 跳转地址直接开卡
    toJdOpenCard () {
      jdUtils.redirectToH5({
        page: this.data.openCardUrl,
      })
    },
    checkLocation () {
      let that = this
      if (this.data.location && this.data.location.latitude) {
        that.checkDistance()
      } else {
        wx.getLocation({
          type: 'wgs84',
          success (res) {
            that.data.location = res
            that.checkDistance()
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
                    },
                  })
                }
              },
            })
          },
        })
      }
    },
    checkDistance () {
      let that = this
      // 判断是否登录
      if (!common.isLogin()) {
        common.goAuthPage(this.pageUrl)
        return
      }
      let lo = this.data.location,
        data = this.data.machine,
        dis = common.getDistance(lo.latitude, lo.longitude, data.lat ? data.lat : data.latitude, data.lon ? data.lon : data.longitude)
      this.setData({
        dis: dis,
      })
      if (dis > data.scopeLimit) {
        wx.showToast({
          title: '超出设备领码区',
          icon: 'none',
          duration: 2000,
        })
      } else if (this.data.mcCurrentObj.point == 0 || this.data.mcCurrentObj.supportExpiration) {
        this.joinActivity()
      } else {
        this.setData({
          isShowModal3: true,
        })
      }
    },
    async joinActivity () {
      wx.showLoading({
        title: '加载中',
      })
      var that = this
      // 参与积分兑换
      let postData = {
        mallId: getApp().globalData.mallId,
        activityId: this.data.mcCurrentObj.id,
        channelType: 6,
        specialId: this.data.specialId,
        userRefId: this.data.userCode,
        machineChannelId: this.data.machineChannelId,
      }
      if (this.data.targetMallId) {
        postData.centralizationRequest = {
          isCentralization: true,
          mallId: this.data.targetMallId,
        }
      }
      common.invokeAPI(`${this.domain}api/smartvend/machine/jdzyjoin`, postData, {
        successCallback (res) {
          wx.hideLoading()
          // that.receiveOfflineTrial()
          if (res.m == 1 && res.d.bizCode == 1) {
            that.data.joinRecordId = res.d.data.joinRecord.id
            if (that.data.details.orderId) {
              that.machineExchange(that.data.details.orderId)
            } else {
              that.receiveOfflineTrial()
            }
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
              },
            })
          } else {
            wx.showModal({
              title: '提示',
              content: res.d.msg,
              showCancel: false,
              confirmText: '知道了',
            })
          }
        },
        errorCallback (res) {
          wx.hideLoading()
        },
      })
    },
    // 是否关注店铺
    isShopHasFollow () {
      let data = {
        appid: 'jd_mallcoo_smartvend',
        functionId: 'try_shopHasFollow',
        body: {
          shopId: this.data.details.shopInfo.shopId,
        },
        t: new Date().getTime(),
        loginType: 2,
      }
      return new Promise((resolve, reject) => {
        utils.$http({ method: 'GET', data }).then(res => {
          resolve(res.data)
        })
      })
    },
    // 关注店铺
    shopFollow () {
      let data = {
        appid: 'jd_mallcoo_smartvend',
        functionId: 'try_shopFollow',
        body: {
          shopId: this.data.details.shopInfo.shopId,
        },
        t: new Date().getTime(),
        loginType: 2,
      }
      utils
        .$http({ method: 'GET', data })
        .then(res => {
          wx.showToast({ title: '关注成功', icon: 'none' })
        })
        .catch()
    },
    // 注册品牌会员
    shopMemberCardReceive () {
      let data = {
        appid: 'jd_mallcoo_smartvend',
        functionId: 'try_shopMemberCardReceive',
        body: {
          brandId: this.data.details.brandId,
          memberCardChannel: 2,
          memberCardReturnUrl: encodeURIComponent(`${getApp().globalData.domain}a/view/common/miniAppTransfer?url=${encodeURIComponent(this.pageUrl)}`),
        },
        t: new Date().getTime(),
        loginType: 2,
      }
      return new Promise((resolve, reject) => {
        utils
          .$http({ method: 'GET', data })
          .then(res => {
            resolve(res.data.openCardUrl)
          })
          .catch()
      })
    },
    // 申请试用接口
    receiveOfflineTrial () {
      let data = {
        appid: 'jd_mallcoo_smartvend',
        functionId: 'receiveOfflineTrial',
        body: {
          activityId: this.data.details.id,
          macId: `60272B113A0085917B122E6AFDCDC2A4__${this.data.macId}`,
          latitude: this.data.machine.lat,
          longitude: this.data.machine.lon,
          memberCardReturnUrl: encodeURIComponent(`${getApp().globalData.domain}a/view/common/miniAppTransfer?url=${this.pageUrl}`),
          clientType: 2,
          state: '',
        },
        t: new Date().getTime(),
        loginType: 2,
      }
      utils
        .$http({ method: 'GET', data })
        .then(res => {
          if (res.success) {
            let orderId = res.data.orderId
            // 284617822860
            // 核销码获取
            console.log(res, '核销码领取成功')
            // this.machineExchange(orderId)
            this.gotoJdCode({ orderId, currentTime: res.data.currentTime })
          }
        })
        .catch(error => {
          console.log('核销码领取失败', '-------', error)
          this.correlation({
            success: false,
            error,
          })
        })
    },
    test () {
      this.correlation({
        success: true,
        jd_orderId: 284831937798,
        code: 11103755609,
      })
    },
    async trialCode () {
      await this.getJdList()
      this.joinActivity()
    },
    // 核销码获取
    machineExchange (orderId) {
      let data = {
        appid: 'jd_mallcoo_smartvend',
        functionId: 'try_machineExchange',
        body: {
          orderId: orderId,
          activityId: this.data.details.id,
        },
        t: new Date().getTime(),
        loginType: 2,
      }
      utils
        .$http({ method: 'GET', data })
        .then(res => {
          console.log(res, '核销码成功')
          // 成功以后去做关联
          this.correlation({
            success: true,
            code: res.data.exchangeCode,
            jd_orderId: orderId,
          })
        })
        .catch(error => {
          console.log(error, '核销码失败')
          this.correlation({
            success: false,
            error,
          })
        })
    },
    // 京东订单id和猫酷订单做关联
    correlation ({ code, jd_orderId, success, error }) {
      // 参与积分兑换
      let postData = {
        joinRecordId: this.data.joinRecordId,
        mallId: getApp().globalData.mallId,
        success,
        channelType: 6,
        code,
        jd_orderId,
      }
      let that = this
      if (this.data.targetMallId) {
        postData.centralizationRequest = {
          isCentralization: true,
          mallId: this.data.targetMallId,
        }
      }
      common.invokeAPI(`${this.domain}api/smartvend/machine/correlation`, postData, {
        successCallback (res) {
          wx.hideLoading()
          if (res.m == 1 && res.d.bizCode == 1 && res.d.data && success) {
            wx.showToast({ title: '领取成功', icon: 'none' })
          } else {
            wx.showToast({ title: error.message, icon: 'none' })
          }
        },
        errorCallback (res) {
          wx.hideLoading()
        },
      })
    },
    // 去兑换码详情页
    gotoJdCode ({ orderId, currentTime }) {
      let url = `${getApp().globalData.domain}a/sample/${getApp().globalData.mallId}/jdcode/index?id=${this.data.mcCurrentObj.id
        }&type=2&jd_orderId=${orderId}&joinId=${this.data.joinRecordId}&jdActivityId=${this.data.details.id}&jd_currentTime=${currentTime}&machineId=${this.data.macId}`
      if (this.data.from === 'mix') {
        url = `${url}&from=mix`
      }
      if (this.data.targetMallId) {
        url = `${url}&targetMallId=${this.data.targetMallId}`
      }
      console.log(url)
      common.goRoutePage(url)
    },
    // 收银台页面
    paymentCheckout () {
      let data = {
        appid: 'jd_mallcoo_smartvend',
        functionId: 'try_paymentCheckout',
        body: {
          orderId: '',
          backUrl: '',
          quitUrl: '',
        },
        t: new Date().getTime(),
        loginType: 2,
      }
      utils.$http({ method: 'GET', data }).then(res => {
        console.log(res)
      })
    },
    gotoJDShop () {
      let url = encodeURIComponent(`${this.data.details.shopInfo.appName}`)
      wx.navigateToMiniProgram({
        appId: 'wx91d27dbf599dff74',
        path: `pages/h5_wv/activity/index?encode_url=${url}`,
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
  })
)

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
      title: '兑换码详情',
      domain: getApp().globalData.domain,
      mallId: getApp().globalData.mallId,
      ruleStatus: false,
      details: {
        desc: '',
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
      id: '', // 猫酷侧活动id
      code: '',
      popStatus: false,
      targetMallId: 0,
      location: {},
      joinId: '', // 猫酷侧参与id
      jdActivityId: '', // 京东侧活动id
      jd_orderId: '', // 京东侧订单id
      jd_currentTime: 0, // 京东侧券发放订单时间
      from: '',
      machineId: 0,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.setData({
        id: options.id,
        type: options.type,
        targetMallId: options.targetMallId,
        joinId: options.joinId,
        jdActivityId: options.jdActivityId,
        jd_orderId: options.jd_orderId,
        jd_currentTime: options.jd_currentTime,
        from: options.from,
        machineId: options.machineId,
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
      this.getList()
    },

    showRule () {
      this.setData({
        ruleStatus: !this.data.ruleStatus,
      })
    },
    changeSelect ({
      target: {
        dataset: { index },
      },
    }) {
      this.setData({
        currentStatus: index,
      })
    },
    showPop () {
      this.setData({
        popStatus: !this.data.popStatus,
      })
    },

    onShareAppMessage () {
      return {
        title: this.data.details.machineChannel.shareTitle,
        imageUrl: this.data.details.machineChannel.sharePic,
      }
    },

    joinActivity () { },

    cancel () {
      // 取消积分兑换
    },
    copyCode ({ currentTarget: { dataset: { code } } }) {
      if (this.data.details.codeStatus == 1 && this.data.details.productType == 1) {
        wx.setClipboardData({
          data: code.replace(/\s+/g, ''),
          success (res) {
            wx.showToast({
              title: '复制成功',
              icon: 'success',
              duration: 1500
            })
          }
        })
      }
    },

    getList () {
      wx.showLoading({
        title: '加载中',
      })
      var that = this
      let postData = {
        id: this.data.id,
        type: this.data.type ? this.data.type : 1,
        mallId: getApp().globalData.mallId,
      }
      if (this.data.targetMallId) {
        postData.centralizationRequest = {
          isCentralization: true,
          mallId: this.data.targetMallId,
        }
      }
      common.invokeAPI(`${this.domain}api/smartvend/code/detail`, postData, {
        successCallback (res) {
          if (res.m == 1 && res.d && res.d.data) {
            that.setData({
              details: res.d.data,
            })
            that.getCode(that.data.details.code)
            // 如果码未使用 实时的拉取码的状态
            if (that.data.details.codeStatus == 1 && that.data.details.productType != 1) {
              that.getCodeStatus(that.data.details.code)
            }
            wx.hideLoading()
          } else {
            // 没有码，走关联方法
            that.machineExchange()
          }
        },
        errorCallback (res) {
          wx.hideLoading()
        },
      })
    },
    getCode (code) {
      let qrCodeUrl = `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/service/CreateQrCode?code=${code}&w=440&h=440`
      let barCodeUrl = `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/service/CreateBarCode?code=${code}&w=524&h=134`
      this.setData({
        qrCodeUrl,
        barCodeUrl,
        code: code.replace(/(\d{4})/g, '$1 ').replace(/\s*$/, ''),
      })
    },
    // 实时查询码的状态
    getCodeStatus (code) {
      let that = this
      clearTimeout(this.timer)
      let postData = {
        code,
      }
      common.invokeAPI(`${this.domain}api/smartvend/code/codeStatus`, postData, {
        successCallback (res) {
          if (res.m == 1 && res.d && res.d.data) {
            if (res.d.data.codeStatus != 1 && this.data.joinId) {
              that.setData({
                popStatus: true,
              })
              that.getList()
              return
            }
            if ((!this.data.joinId || this.data.joinId == 'null') && that.data.type == 2) {
              that.setData({
                id: res.d.data.id,
                type: '1',
              })
              that.getList()
            }
            that.timer = setTimeout(that.getCodeStatus, 3000, code)
          }
        },
        errorCallback (res) { },
      })
    },

    computedDis (data) { },
    // 拿到当前点击数据，
    join () { },
    // 核销码获取
    machineExchange () {
      let data = {
        appid: 'jd_mallcoo_smartvend',
        functionId: 'try_machineExchange',
        body: {
          orderId: this.data.jd_orderId,
          activityId: this.data.jdActivityId,
        },
        t: new Date().getTime(),
        loginType: 2,
      }
      utils
        .$http({ method: 'GET', data })
        .then(res => {
          console.log(res, '核销码成功')
          if (this.data.joinId && this.data.joinId != 'null') {
            // 有joinId
            // 成功以后去做关联
            this.correlation({
              success: true,
              code: res.data.exchangeCode,
              jd_orderId: this.data.jd_orderId,
              jd_currentTime: this.data.jd_currentTime,
            })
          } else {
            // 没有joinId 说明猫酷用户和京东用户做过切换 先查码
            this.getCodeStatus(res.data.exchangeCode)
          }
        })
        .catch(error => {
          console.log(error, '核销码失败, 重新获取')
          clearTimeout(this.timer)
          this.timer = setTimeout(this.machineExchange, 2000)
        })
    },
    // 京东订单id和猫酷订单做关联
    correlation ({ code, jd_orderId, jd_currentTime, success, error = { message: '获取失败！' } }) {
      // 参与积分兑换
      let postData = {
        joinRecordId: this.data.joinId,
        mallId: getApp().globalData.mallId,
        success,
        channelType: 6,
        code,
        jd_orderId,
        jd_currentTime,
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
          if (res.m == 1 && res.d.bizCode == 1 && res.d.data && success) {
            that.getList()
          } else {
            wx.showToast({ title: error.message, icon: 'none' })
          }
        },
        errorCallback (res) {
          wx.hideLoading()
        },
      })
    },

    gotoJD () {
      if (this.data.details?.brandH5) {
        common.goRoutePage(this.data.details.miniAppId)
        return
      }
      wx.navigateToMiniProgram({
        appId: this.data.details.miniAppId,
        path: this.data.details.miniPath,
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
  })
)

const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const IncentiveDesc = require("../utils/IncentiveDesc");
const CouponType = require("../utils/CouponType");
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    // 订单ID
    id: '',
    // 满赠基础信息
    baseInfo: {},
    // 领取信息
    sendAll: {},
    // 重新领取/一键补领按钮点击控制
    btnProcess: false,
    // 消费记录信息
    useRecordInfo: {},
    // 消费记录 - 是否显示展开按钮
    useRecordIsShowExpand: false,
    // 消费记录 - 是否展开
    useRecordIsExpand: false,

    domain: getApp().globalData.domain,
    mid: getApp().globalData.mallId,
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad(options) {
    const id = options.id
    this.setData({
      id
    })
    this.getBaseInfo()
  },

  // 查询基础信息
  getBaseInfo() {
    const that = this
    const para = {
      MallID: getApp().globalData.mallId,
      ID: this.data.id,
    }
    common.invokeAPI(`${getApp().globalData.domain}a/incentive/API/Order/GetOrderBaseInfo?_type=3`, para, {
      successCallback: function (res) {
        if (res.d) {
          res.d.joinCondition = IncentiveDesc.JoinConditionDesc(res.d)
          res.d.createTime = common.dateFormat(res.d.CreateTime, 'yyyy.MM.dd HH:mm:ss')
          that.setData({
            baseInfo: res.d
          })
          // 关联埋点
          const _sa = that.data._sa
          that.setData({
            '_sa': {
              ..._sa,
              tit: res.d.IBRName,
              id: res.d.ID
            },
          })
          // 只有当订单状态处于参与成功时，才会展示“赠品明细”和“参与此活动的消费记录”
          if (res.d.OrderState === 1) {
            that.handleReceiveInfo()
            that.getUseRecord()
          }
        }
      }
    })
  },

  // 处理领取信息
  handleReceiveInfo() {
    const sendAll = {
      IsSameSubGroup: this.data.baseInfo.IsSameSubGroup, // 是否相同子集团
      IsCurrentMall: this.data.baseInfo.IsCurrentMall, // 是否本商场
      sendScoreList_OK: [], // 积分成功列表
      sendScoreList_Wait: [], // 积分等待列表
      sendScoreList_Fail: [], // 积分失败列表
      sendCouponList_OK: [], // 发券成功列表
      sendCouponList_Wait: [], // 发券等待列表
      sendCouponList_Fail: [], // 发券失败列表
      sendLotterList_OK: [], // 发抽奖成功列表
      sendLotterList_Wait: [], // 发抽奖等待列表
      sendLotterList_Fail: [], // 发抽奖失败列表
      OK_isExpand: true, // 成功列表是否展开
      Wait_isExpand: true, // 等待列表是否展开
      Fail_isExpand: true, // 失败列表是否展开
    }
    // 积分
    if (this.data.baseInfo.SendScoreList && this.data.baseInfo.SendScoreList.length > 0) {
      for (let i = 0; i < this.data.baseInfo.SendScoreList.length; i++) {
        const sendScore = this.data.baseInfo.SendScoreList[i]
        if (sendScore.SendState == 2) { // 发送成功
          sendAll.sendScoreList_OK.push(sendScore)
        } else if (sendScore.SendState == 1) { // 等待发送
          sendAll.sendScoreList_Wait.push(sendScore)
        } else if (sendScore.SendState == 3) { // 发送失败
          sendAll.sendScoreList_Fail.push(sendScore)
        }
      }
    }
    // 卡券
    if (this.data.baseInfo.SendCouponList && this.data.baseInfo.SendCouponList.length > 0) {
      for (let i = 0; i < this.data.baseInfo.SendCouponList.length; i++) {
        const sendCoupon = this.data.baseInfo.SendCouponList[i]
        sendCoupon.couponTypeShortName = CouponType.getDesc(sendCoupon.Type)
        sendCoupon.couponTypeClassName = CouponType.getClass(sendCoupon.Type)
        if (sendCoupon.SendState == 2) { // 发送成功
          sendAll.sendCouponList_OK.push(sendCoupon)
        } else if (sendCoupon.SendState == 1) { // 等待发送
          sendAll.sendCouponList_Wait.push(sendCoupon)
        } else if (sendCoupon.SendState == 3) { // 发送失败
          sendAll.sendCouponList_Fail.push(sendCoupon)
        }
      }
    }
    // 抽奖
    if (this.data.baseInfo.SendLotteryList && this.data.baseInfo.SendLotteryList.length > 0) {
      for (let i = 0; i < this.data.baseInfo.SendLotteryList.length; i++) {
        const sendLotter = this.data.baseInfo.SendLotteryList[i]
        if (sendLotter.SendState == 2) { // 发送成功
          sendAll.sendLotterList_OK.push(sendLotter)
        } else if (sendLotter.SendState == 1) { // 等待发送
          sendAll.sendLotterList_Wait.push(sendLotter)
        } else if (sendLotter.SendState == 3) { // 发送失败
          sendAll.sendLotterList_Fail.push(sendLotter)
        }
      }
    }
    this.setData({
      sendAll
    })
  },

  // 赠品明细面板toggle
  handleReceiveInfoToggle(e) {
    const { key } = e.currentTarget.dataset
    this.setData({
      [`sendAll.${key}`]: !this.data.sendAll[key]
    })
  },

  // 重新领取
  handleResetReceive(e) {
    const { arrname: arrName, index, type, sendid, biid = 0, picmid = 0 } = e.currentTarget.dataset
    if (this.data.btnProcess) {
      wx.showModal({
        title: '提示',
        content: "正在提交数据，请稍后再试！",
        showCancel: false,
      })
      return
    }
    this.data.btnProcess = true
    const that = this
    const para = {
      MallID: getApp().globalData.mallId,
      OrderID: this.data.id,
      SendID: sendid,
      SendType: type,
      BIID: biid,
      PICMID: picmid,
    }
    common.invokeAPI(`${getApp().globalData.domain}a/incentive/API/Order/GetSendOneFail?_type=3`, para, {
      successCallback: function (res) {
        if (res.d) {
          if (res.d.SendState == 3) { // 发放失败
            wx.showModal({
              title: '补领失败',
              content: res.d.SendMsg,
              showCancel: false,
            })
            that.setData({
              [`sendAll[${arrName}][${index}].SendMsg`]: res.d.SendMsg
            })
          } else { // 发放成功
            wx.showModal({
              title: '补领成功',
              content: '恭喜，该赠品已补领成功',
              showCancel: false,
            })
            // 重新加载赠品列表数据
            that.getBaseInfo()
          }
        }
        that.setData({
          btnProcess: false
        })
      },
      errorCallback: function (res) {
        console.log(res);
        that.setData({
          btnProcess: false
        })
      }
    })
  },

  // 一键补领
  handleOneKeyReceive() {
    if (this.data.btnProcess) {
      wx.showModal({
        title: '提示',
        content: "正在提交数据，请稍后再试！",
        showCancel: false,
      })
      return
    }
    this.data.btnProcess = true
    const that = this
    const para = {
      MallID: getApp().globalData.mallId,
      OrderID: this.data.id,
    }
    common.invokeAPI(`${getApp().globalData.domain}a/incentive/API/Order/GetSendAllFail?_type=3`, para, {
      successCallback: function (res) {
        if (res.d) {
          if (res.d.IsAllSuccess) {
            wx.showModal({
              title: '补领成功',
              content: '恭喜，所有发放失败的赠品已全部补领成功',
              showCancel: false,
            })
          } else if (res.d.IsAllFail) {
            wx.showModal({
              title: '补领失败',
              content: '抱歉，所有发放失败的赠品全部补领失败',
              showCancel: false,
            })
          } else {
            wx.showModal({
              title: '补领完成',
              content: res.d.Msg,
              showCancel: false,
            })
          }
          // 重新加载赠品列表数据
          that.getBaseInfo()
        }
        that.setData({
          btnProcess: false
        })
      },
      errorCallback: function (res) {
        console.log(res);
        that.setData({
          btnProcess: false
        })
      }
    })
  },

  // 查询消费记录
  getUseRecord() {
    const that = this
    const para = {
      MallID: getApp().globalData.mallId,
      ID: this.data.id,
    }
    common.invokeAPI(`${getApp().globalData.domain}a/incentive/API/Order/GetOrderSMTList?_type=3`, para, {
      successCallback: function (res) {
        if (res.d) {
          res.d.OrderSMTList = res.d.OrderSMTList?.map((item) => {
            item.tradeTime = common.dateFormat(item.TradeTime, 'yyyy.MM.dd HH:mm:ss')
            return item
          }) || []
          that.setData({
            useRecordInfo: res.d
          })
          wx.nextTick(async () => {
            // 计算得出 消费记录 - 是否显示展开按钮
            const recordBodyHeight = (await common.queryElementInfoSync(`#recordBody`, that))?.height
            that.setData({
              useRecordIsShowExpand: recordBodyHeight >= 100
            })
          })
        }
      }
    })
  },

  // 消费记录toggle
  handleUseRecordToggle() {
    this.setData({
      useRecordIsExpand: !this.data.useRecordIsExpand
    })
  },

  // 页面跳转
  gotoPageLimit(e) {
    const { url, isgotopage } = e.currentTarget.dataset
    isgotopage && common.goRoutePage(url);
  },
}))
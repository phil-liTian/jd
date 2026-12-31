const master = require("../../../../utils/app/master.js");
const common = require("../../../../utils/common.js");
const api = require('../../../../utils/config/api.js');
const msgtem = require('../../../../utils/page/msgTemplate.js');
const tdSdk = require('../../../../utils/util/tdSdk.js');
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    _tid: 0, //团购id
    payTypeDict: {}, //支付类型
    btnCommit: false, //是否提交了订单
    maxLimit: 100,
    minLimit: 1,
    _r: common.Guid.newGuid(), //订单生成码
    orderData: {}, //订单数据
    orderPostData: {},
    version: 0,
    buyCount: 0,
    allPrice: '', //总价
    captchkey: '',
    inputText: '', //用户输入的验证码
    showCaptchkey: false,
    captch: '',
    buyerMsg: '',
    payButtonStatus: false, //按钮状态
    payButtonTitle: '确认下单',
    isShow: false, //支付弹框是否显示
    orderId: "", //生成订单号
    showMask: true,
    isOn: false, //开关
    isShowpop: false, //显示手动调节弹框
    isScroeLack: false,//是否积分不够最小积分抵扣
    limitStr: '',
    subscribeMessageConfig: [
      {
        msgkey: 102,
        template: null,
      },
    ],
    cardId: '',
    isVipCard: false,
    discountData: null,
    riskBusinessId: '',
    riskVerificationMethod: 0,
    riskPostData: null,
    riskVerifyData: null,
    riskNeedsCaptch: false,
    riskCreatedAt: 0,
    isRiskVerifying: false
  },

  mAdjust: function () {
    this.setData({
      isShowpop: true
    })
    console.log("data.Tuan.scoreInfo  = ", this.data.orderData.Tuan)
  },

  cancelact: function () {
    let orderData = this.data.orderData
    orderData.Tuan.amountPayTemp = orderData.Tuan.amountPay;
    orderData.Tuan.scorePayTemp = orderData.Tuan.scorePay;
    this.setData({
      orderData: orderData,
      isShowpop: false
    })
  },

  confirmact: function () {
    this.clearRiskVerifyData(true)
    let orderData = this.data.orderData
    orderData.Tuan.amountPay = orderData.Tuan.amountPayTemp
    orderData.Tuan.scorePay = orderData.Tuan.scorePayTemp
    if (orderData.Tuan && this.data.cardId && orderData.Tuan.MemberCardDiscountParams.IsOpenMemberLevelDiscount) {
      let discountScore = orderData.Tuan.scorePayTemp > 0 ? `-¥${(orderData.Tuan.scorePayTemp / orderData.Tuan.MinDeductScore * orderData.Tuan.MinDeductAmount).toFixed(2)} (${orderData.Tuan.scorePayTemp}${this.data.jifen})` : '-¥0'
      this.setData({
        discountScore
      })
    }
    this.setData({
      orderData: orderData,
      isShowpop: false,
      allPrice: orderData.Tuan.amountPay
    })
  },


  //开关
  switchOn: function () {
    if (this.data.isScroeLack) { return }
    this.clearRiskVerifyData(true)
    let buyCount = this.data.buyCount
    if (this.data.orderData.Tuan.IsCompatFullScore) {
      if (this.data.orderData.TotalScore == 0) {
        return;
      }
      var price = Object.keys(this.data.orderData).length > 0 ? this.data.type == 2 ? this.data.orderData.Tuan.isHaveGMPrice ? this.data.orderData.Tuan.GroupMasterPrice : this.data.orderData.Tuan.GroupPrice : this.data.orderData.Tuan.Price : "";
      let orderData = this.data.orderData;
      let discountData = this.data.discountData
      if (orderData.Tuan && this.data.cardId && orderData.Tuan.MemberCardDiscountParams.IsOpenMemberLevelDiscount) {
        price = orderData.Tuan.IsAllowScoreDeduct && !orderData.Tuan.IsAllowDynamicDeduct ? discountData.PayAmount : discountData.Price
      }
      var total = (buyCount * price).toFixed(2);
      this.setData({
        isOn: !this.data.isOn
      })
      let discountScore = '-¥0'
      if (this.data.isOn) {
        total = this.data.orderData.Tuan.amountPay
        if (orderData.Tuan && this.data.cardId && orderData.Tuan.MemberCardDiscountParams.IsOpenMemberLevelDiscount) {
          discountScore = orderData.Tuan.scorePay > 0 ? `-¥${(orderData.Tuan.scorePay / orderData.Tuan.MinDeductScore * orderData.Tuan.MinDeductAmount).toFixed(2)} (${orderData.Tuan.scorePay}${this.data.jifen})` : '-¥0'
        }
      }
      this.setData({
        allPrice: total,
        discountScore
      })
    } else {
      if (this.data.orderData.TotalScore >= this.data.orderData.Tuan.MinDeductScore) {
        this.setData({
          isOn: !this.data.isOn
        })
      }
      this.calculate(buyCount);
    }
  },

  getdata: function () {
    let self = this;
    var postData = {
      MallID: getApp().globalData.mallId,
      TuanId: self.data._tid,
      DataSource: 10
    };
    let type = this.data.type;
    let discountData = this.data.discountData
    if (type == 2) {
      postData.IsGroupOrder = true;
      if (self.data.gid == 0) {
        postData.IsMasterGroupOrder = true;
      }
    }
    common.invokeAPI(api.ApiRootUrl_Tuan + 'Tuan/DetailConfirm', postData, {
      successCallback: function (res) {
        if (res != null && res.d != null) {
          var data = res.d
          self.data.version = res.d.Tuan.Version
          var imgSrc = '';
          if (!common.isNullOrEmpty(data.Tuan.SmallImage))
            imgSrc = common.formatImgUrl(data.Tuan.SmallImage, 160, 160, 1, 80, 'jpg');
          else
            imgSrc = common.formatImgUrl(data.Tuan.BigImage, 160, 160, 1, 80, 'jpg');
          data.Tuan.imgSrc = imgSrc;
          data.Tuan.Price = data.Tuan.Price.toFixed(2);

          if (!(data.Tuan.BuyerMsgTitle != null && data.Tuan.BuyerMsgTitle != ''))
            data.Tuan.BuyerMsgTitle = "买家留言";
          if (!(data.Tuan.BuyerMsgTip != null && data.Tuan.BuyerMsgTip != ''))
            data.Tuan.BuyerMsgTip = '请输入您想要留言的消息';
          data.Tuan.datahref = self.domain + 'a/tuan/' + getApp().globalData.mallId + '/tuan/detail?tid=' + data.Tuan.Id + '&_st_rid' + data.Tuan.Id
          let bLiParams = data.Tuan.BuyLimitParams
          if (bLiParams.IsOpenLimit) {
            if (data.IsBuyChanceLimit) {
              let max = data.CanUseBuyChance < bLiParams.BuyableQuantity ? data.CanUseBuyChance : bLiParams.BuyableQuantity;
              self.setData({
                maxLimit: max > 100 ? 100 : max
              })
            } else {
              self.setData({
                maxLimit: bLiParams.BuyableQuantity > 100 ? 100 : bLiParams.BuyableQuantity
              })
            }
            let limitStr = bLiParams.DayBuyLimit > 0 ? '每日限购' + bLiParams.DayBuyLimit + '件' : ''
            limitStr = bLiParams.WeekBuyLimit > 0 ? '每周限购' + bLiParams.WeekBuyLimit + '件' : limitStr
            limitStr = bLiParams.MonthBuyLimit > 0 ? '每月限购' + bLiParams.MonthBuyLimit + '件' : limitStr
            limitStr += bLiParams.SingleBuyLimit > 0 ? limitStr ? '，单笔限购' + bLiParams.SingleBuyLimit + '件' : '单笔限购' + bLiParams.SingleBuyLimit + '件' : ''
            let max = '最多可购买' + bLiParams.GeneralBuyLimit + '件'
            limitStr += bLiParams.GeneralBuyLimit > 0 ? limitStr ? '，' + max : max : ''
            self.setData({
              limitStr: limitStr
            })
          } else if (bLiParams.GeneralBuyLimit == 0) {
            let max = data.IsBuyChanceLimit ? data.CanUseBuyChance > 100 ? 100 : data.CanUseBuyChance : 100
            self.setData({
              maxLimit: max,
              limitStr: data.IsBuyChanceLimit ? '最多可购买' + max + '件' : ''
            })
          }
          if (self.data.cardId && data.Tuan.MemberCardDiscountParams.IsOpenMemberLevelDiscount) {
            let discountList = self.data.isVipCard ? data.Tuan.MemberCardDiscountParams.PaidMemberCardDiscount : data.Tuan.MemberCardDiscountParams.MallCardDiscount
            discountList.forEach(element => {
              discountData = element.Id == self.data.cardId ? element : discountData
            })
            self.setData({
              discountData,
            })
          }
          var minLimit = data.Tuan.BuyMinLimit;
          let isScroeLack = false;
          if (data.TotalScore < data.Tuan.MinDeductScore) {
            isScroeLack = true
          }
          //console.log(self);
          if (data.Tuan.IsAllowScoreDeduct && !data.Tuan.IsCompatFullScore) {
            if (data.TotalScore < data.Tuan.MinDeductScore) {
              data.Tuan.scoreInfo = data.Tuan.MinDeductScore;
            } else {
              if (data.TotalScore >= data.Tuan.MaxDeductScore) {
                data.Tuan.scoreInfo = data.Tuan.MaxDeductScore;
                data.Tuan.amountInfo = data.Tuan.MaxDeductAmount.toFixed(2);
                data.Tuan.scoreNum = data.Tuan.MaxDeductScore;
                data.Tuan.amountNum = data.Tuan.amountInfo;
              } else {
                let num = parseInt(data.TotalScore / data.Tuan.MinDeductScore);
                data.Tuan.scoreInfo = data.Tuan.MinDeductScore * num;
                data.Tuan.amountInfo = (data.Tuan.MinDeductAmount * num).toFixed(2);
                data.Tuan.scoreNum = data.Tuan.MinDeductScore * num;
                data.Tuan.amountNum = data.Tuan.MinDeductAmount * num;
              }
            }
          }
          if (type == 2) {
            data.Tuan.showPrice = data.Tuan.GroupPrice
            if (data.Tuan.GroupMasterPrice > 0 && self.data.gid == 0) {
              data.Tuan.isHaveGMPrice = true
              data.Tuan.showPrice = data.Tuan.GroupMasterPrice

            } else {
              data.Tuan.isHaveGMPrice = false
            }
          } else {
            data.Tuan.showPrice = data.Tuan.Price
          }
          console.log("data.Tuan.scoreInfo  = ", data.Tuan)
          self.setData({
            orderData: data,
            maxLimit: self.data.maxLimit,
            minLimit: minLimit,
            isScroeLack: isScroeLack,
          })
          self.calculate(minLimit)
        }
      },
      errorCallback: function (res) {
        if (res != null) {
          if (res.m == 1601 || res.m == 1602 || res.m == 1607) {
            common.goRoutePage(self.domain + 'a/tuan/' + getApp().globalData.mallId + '/tuan/index');
          }
        }
      }
    })
  },
  sliding(e) {
    var price = Object.keys(this.data.orderData).length > 0 ? this.data.type == 2 ? this.data.orderData.Tuan.isHaveGMPrice ? this.data.orderData.Tuan.GroupMasterPrice : this.data.orderData.Tuan.GroupPrice : this.data.orderData.Tuan.Price : "";
    let orderData = this.data.orderData;
    let discountData = this.data.discountData
    if (orderData.Tuan && this.data.cardId && orderData.Tuan.MemberCardDiscountParams.IsOpenMemberLevelDiscount) {
      price = discountData.Price
    }
    let score = e.detail.value
    let buyCount = this.data.buyCount
    var total = (buyCount * price).toFixed(2)
    let num = parseInt(score / orderData.Tuan.MinDeductScore)
    orderData.Tuan.amountPayTemp = (total - (orderData.Tuan.MinDeductAmount * num)).toFixed(2)
    orderData.Tuan.scorePayTemp = score
    this.setData({
      orderData: orderData
    })
  },

  //创建订单
  createOrder: common.throttle(function () {
    let self = this;
    if (common.isNullOrEmpty(common.getAuthToken)) {
      // 去登陆界面
      wx.showModal({
        title: '请先登录',
        showCancel: true,
        cancelText: "取消",
        confirmText: '登陆',
        success: function (res) {
          if (res.confirm) {
            //common.goAuthPage();
            common.goRoutePage(self.domain + 'a/user/' + getapp().getdata.mallId + '/login')
          }
        },
      });
    }
    if (self.data.btnCommit)
      return;
    self.data.btnCommit = true
    self.setData({ btnCommit: true })
    if (self.data.riskPostData) {
      self.submitRiskOrder()
      return
    }
    //下单
    if (this.data.type == 2) {
      this.subscribeMessage()
    } else {
      this.createOrderHandle()
    }
  }),
  async subscribeMessage() {
    try {
      await this.requestSubscribeMessageByMsgkey(102)
      this.createOrderHandle()
    } catch (error) {
      this.data.btnCommit = false
      this.setData({ btnCommit: false })
    }
  },
  createOrderHandle: async function () {
    const self = this
    var postData = {
      Count: self.data.buyCount,
      TuanId: self.data._tid,
      TuanPrice: self.data.orderData.Tuan.Price,
      Channel: '', //$('.Sicon-radio').parent().parent().data('paytype')'',
      MallId: getApp().globalData.mallId,
      //datasource: _type,
      TuanVersion: self.data.version,
      SSL: true,
      BuyerMessage: self.data.buyerMsg,
      IsSupportShareProfit: true
    };
    let type = this.data.type;
    if (type == 2) {
      postData.TuanPrice = self.data.orderData.Tuan.GroupPrice;
      if (self.data.orderData.Tuan.isHaveGMPrice) {
        postData.TuanPrice = self.data.orderData.Tuan.GroupMasterPrice;
      }
      postData.IsGroupOrder = true;
      postData.GroupId = this.data.gid;
    }
    let isOn = this.data.isOn;
    if (self.data.orderData.Tuan.IsCompatFullScore) {
      if ((self.data.orderData.Tuan.IsAllowDynamicDeduct && isOn) || !self.data.orderData.Tuan.IsAllowDynamicDeduct) {
        postData.IsUseScroe = true;
        postData.UsedScore = self.data.orderData.Tuan.scorePay;
        postData.ScorePrice = (self.data.orderData.Tuan.scorePay / self.data.orderData.Tuan.MinDeductScore * self.data.orderData.Tuan.MinDeductAmount).toFixed(2);
      }
    } else {
      if (isOn) {
        postData.IsUseScroe = true;
        postData.UsedScore = self.data.orderData.Tuan.scoreInfo;
        postData.ScorePrice = self.data.orderData.Tuan.amountInfo;
      }
    }
    if (!self.isObjectValueEqual(postData, self.data.orderPostData)) { //订单数据不一样
      self.data._r = common.Guid.newGuid().toString();
      self.data.orderPostData = common.extend({}, postData);
    }
    if (self.data.cardId) {
      self.data.isVipCard ? postData.PaidMemberCardLevelId = self.data.cardId : postData.MemberCardLevelId = self.data.cardId
      postData.TuanPrice = self.data.discountData.Price
    }
    postData._R = self.data._r
    const tdRes = await tdSdk.getTdTerminalInfo(self)
    if (tdRes && tdRes.black_box) {
      postData.BlackBox = tdRes.black_box
    }
    self.submitCreateOrder(postData)
  },
  submitCreateOrder: function (postData) {
    const self = this
    common.invokeAPI(api.ApiRootUrl_Tuan + 'Order/CreateNew', postData, {
      successCallback: function (res) {
        if (res != null && res.d != null && res.m == 1) {
          self.clearRiskVerifyData(false)
          if (res.d.PayOrderCreated) {
            self.setData({
              payButtonStatus: true,
              orderId: res.d.OrderId
            })
            self.popPay.accquireOrderInfo(res.d.PayOrderId);
            self.paytab();

          } else {

            if (res.d.IsFullScorePayment) {
              //全积分支付直接跳结果页
              self.setData({
                payButtonStatus: true
              })
              let url = self.domain + "a/tuan/" + getApp().globalData.mallId + "/order/payresult?oid=" + res.d.OrderId;
              common.goRoutePage(url)
            } else {
              //支付单创建失败，底部下单按钮变成支付
              self.data.btnCommit = false;
              self.setData({
                payButtonTitle: '支付',
              })
              common.showToast('创建支付单失败');
            }

          }
          self.setData({
            btnCommit: self.data.btnCommit
          })
        }
      },
      errorCallback: function (res) {
        if (res && res.m) {
          if (res.m == 1539) { //需要风控核验，可能同时要求防刷图片
            self.data.btnCommit = false
            self.handleRiskVerify(res, postData)
          } else if (res.m == 1540) { //风控拦截
            self.data.btnCommit = false
            self.clearRiskVerifyData(true)
            wx.showModal({
              title: '提示',
              content: res.e || '当前操作存在风险，暂时无法下单',
              showCancel: false,
            })
          } else if (res.m == 1541) { //风控事件失效或不匹配
            self.data.btnCommit = false
            self.clearRiskVerifyData(true)
            common.showToast(res.e || '验证已失效，请重新提交订单')
          } else if (res.m == 1407) { //风控服务异常，保留待核验事件
            self.data.btnCommit = false
            common.showToast(res.e || '验证服务异常，请稍后重试')
          } else if (res.m == 1529) { //需要防刷图片
            self.data.btnCommit = false;
            self.handleCaptchVerify(res, postData)
          } else if (res.m == 1530) { //防刷图片错误
            self.data.btnCommit = false;
            common.showToast(res.e);
            self.handleCaptchVerify(res, postData)
          } else if (res.m == 1602 || res.m == 1603 || res.m == 1604 || res.m == 1601 || res.m == 1605) { //团购（不存在、冻结、未开始、结束、卖光）
            common.showToast(res.e);
          } else if (res.m == 1502 || res.m == 1501) { //团购库存不足，团购价格变更
            self.data.btnCommit = false;
            common.showToast(res.e);
            setTimeout(function () {
              self.getdata();
            }, 3000); //页面刷新
          } else if (res.m == 1405) { //用户未验证手机号

            wx.showModal({
              title: '你尚未验证手机号',
              showCancel: true,
              cancelText: '取消',
              confirmText: '登陆',
              success: function (res) {
                if (res.confirm) {
                  var local = self.domain + "a/order/" + getApp().globalData.mallId + "/order/confirm?tid=" + self.data._tid; //跳转链接
                  common.goRoutePage(self.domain + 'a/user/' + getApp().globalData.mallId + '/bindmobile?redirectUrl=' + encodeURIComponent(local))
                }
              },
            });

          } else {
            common.showToast(res.e);
            self.data.btnCommit = false;

          }
        } else {
          common.showToast(res.e);
          self.data.btnCommit = false;

        }
        self.setData({
          btnCommit: self.data.btnCommit
        })

      }
    })
  },
  saveRiskContext: function (postData, data) {
    if (!this.data.riskPostData) {
      const basePostData = common.extend({}, postData)
      delete basePostData.IsVerify
      delete basePostData.BusinessId
      delete basePostData.RiskVerify
      delete basePostData.CaptchKey
      delete basePostData.Captch
      this.data.riskPostData = basePostData
      this.data.riskCreatedAt = Date.now()
    }
    if (data && data.BusinessId) {
      this.data.riskBusinessId = data.BusinessId
    }
  },
  updateRiskCaptch: function (data) {
    if (!data || !data.Captch || !data.CaptchKey) return false
    this.data.riskNeedsCaptch = true
    this.setData({
      captchkey: data.CaptchKey,
      captch: data.Captch,
      inputText: '',
    })
    return true
  },
  handleRiskVerify: function (res, postData) {
    const data = res.d || {}
    this.saveRiskContext(postData, data)
    this.data.riskVerificationMethod = Number(data.VerificationMethod || this.data.riskVerificationMethod)
    this.data.riskVerifyData = null
    // 每次以服务端最新响应为准，避免重复使用上一轮已通过或已失效的图片
    this.data.riskNeedsCaptch = false
    this.setData({
      captchkey: '',
      captch: '',
      inputText: '',
    })
    this.updateRiskCaptch(data)

    if (!this.data.riskBusinessId || !this.data.riskVerificationMethod) {
      common.showToast(res.e || '获取验证信息失败，请重新提交')
      this.clearRiskVerifyData(true)
      return
    }
    this.openRiskVerify()
  },
  openRiskVerify: function () {
    if (this.data.isRiskVerifying) return
    const riskPop = this.selectComponent('#mcRiskPop')
    if (!riskPop) {
      this.data.btnCommit = false
      this.setData({ btnCommit: false })
      common.showToast('安全验证组件加载失败，请稍后重试')
      return
    }

    const verificationMethod = Number(this.data.riskVerificationMethod)
    this.setData({ isRiskVerifying: true })
    const options = {
      mobileScene: 'BuyTuan',
      versionScene: 'BuyTuan',
      bizType: 'MEMBER',
      graphicVcodeImg: this.data.riskNeedsCaptch ? this.data.captch : '',
      graphicVcodeKeyword: this.data.riskNeedsCaptch ? this.data.captchkey : '',
      skipGraphicCheck: this.data.riskNeedsCaptch,
      refreshGraphicVcode: () => this.requestRefreshCaptch(),
      success: e => {
        this.setData({ isRiskVerifying: false })
        if (!e || e.type !== 'success') {
          this.clearRiskVerifyData(true)
          return
        }
        const verifyResult = this.buildRiskVerifyData(e.data)
        if (!verifyResult) {
          common.showToast('暂不支持当前验证方式，请稍后重试')
          this.clearRiskVerifyData(true)
          return
        }
        if (verifyResult.captch) {
          this.data.riskNeedsCaptch = false
          this.setData({
            captchkey: verifyResult.captch.CaptchKey,
            inputText: verifyResult.captch.Captch,
            showCaptchkey: false,
            showMask: true,
          })
        } else {
          this.data.riskVerifyData = verifyResult.riskVerify
        }
        if (this.data.riskNeedsCaptch) {
          this.setData({ showCaptchkey: true, showMask: false })
        } else {
          this.submitRiskOrder()
        }
      },
      fail: () => {
        this.setData({ isRiskVerifying: false })
        this.clearRiskVerifyData(true)
      },
      sendError: error => {
        if (error && error.code == 1541) {
          riskPop.closeVCode()
          this.setData({ isRiskVerifying: false })
          this.clearRiskVerifyData(true)
        }
      },
    }

    if (verificationMethod === 2) {
      options.riskCheckType = 3
      options.sendCodeUrl = api.ApiRootUrl_Tuan + 'Order/SendSmsVCode'
      options.sendCodeParams = {
        MallId: getApp().globalData.mallId,
        BusinessId: this.data.riskBusinessId,
      }
    } else if (verificationMethod !== 1) {
      this.setData({ isRiskVerifying: false })
      common.showToast('未知的安全验证方式，请重新提交')
      this.clearRiskVerifyData(true)
      return
    }
    riskPop.init(options)
  },
  buildRiskVerifyData: function (data) {
    const version = data && data.version
    const detail = data && data.detail
    if (version === 1 && detail) {
      return {
        captch: {
          CaptchKey: detail.graphicVcodeKeyword,
          Captch: detail.graphicVcode,
        },
      }
    }
    if (version === 2 && detail && detail.verifySlideTokenCRequest) {
      const slide = detail.verifySlideTokenCRequest
      return {
        riskVerify: {
          SlideVerifyToken: slide.VerifyToken,
          SlideSessionId: slide.SessionId,
          SlideAppId: slide.AppId,
          SlideSceneId: slide.SceneId,
          SlideUserAgent: slide.UserAgent,
          SlideClientType: slide.ClientType,
        },
      }
    }
    if (version === 3 && detail) {
      return {
        riskVerify: {
          SmsVcode: String(detail.VerifyCode),
        },
      }
    }
    return null
  },
  handleCaptchVerify: function (res, postData) {
    const data = res.d || {}
    this.saveRiskContext(postData, data)
    this.data.riskVerificationMethod = 0
    this.data.riskVerifyData = null
    if (!this.updateRiskCaptch(data)) {
      common.showToast(res.e || '获取验证码失败，请重新提交')
      this.clearRiskVerifyData(true)
      return
    }
    this.setData({ showCaptchkey: true, showMask: false })
  },
  submitRiskOrder: function () {
    if (!this.data.riskPostData) {
      common.showToast('验证信息已失效，请重新提交订单')
      this.clearRiskVerifyData(true)
      return
    }
    if (Date.now() - this.data.riskCreatedAt >= 10 * 60 * 1000) {
      common.showToast('验证已超时，请重新提交订单')
      this.clearRiskVerifyData(true)
      return
    }
    const postData = common.extend({}, this.data.riskPostData)
    if (this.data.riskBusinessId) {
      postData.IsVerify = true
      postData.BusinessId = this.data.riskBusinessId
    } else {
      postData.IsVerify = false
    }
    if (this.data.riskVerifyData) {
      postData.RiskVerify = this.data.riskVerifyData
    }
    if (this.data.captchkey && this.data.inputText) {
      postData.CaptchKey = this.data.captchkey
      postData.Captch = this.data.inputText
    }
    this.data.btnCommit = true
    this.setData({ btnCommit: true })
    this.submitCreateOrder(postData)
  },
  clearRiskVerifyData: function (renewOrderCode) {
    this.data.riskBusinessId = ''
    this.data.riskVerificationMethod = 0
    this.data.riskPostData = null
    this.data.riskVerifyData = null
    this.data.riskNeedsCaptch = false
    this.data.riskCreatedAt = 0
    const resetData = {
      isRiskVerifying: false,
      captchkey: '',
      captch: '',
      inputText: '',
      showCaptchkey: false,
      showMask: true,
    }
    if (renewOrderCode) {
      this.data.btnCommit = false
      resetData.btnCommit = false
      this.data._r = common.Guid.newGuid().toString()
      this.data.orderPostData = {}
    }
    this.setData(resetData)
  },
  //创建支付单
  createpayorder: function () {
    let self = this;
    if (common.isNullOrEmpty(common.getAuthToken)) {
      // 去登陆界面
      wx.showModal({
        title: '请先登录',
        showCancel: true,
        cancelText: "取消",
        confirmText: '登陆',
        success: function (res) {
          if (res.confirm) {
            common.goRoutePage(self.domain + 'a/user/' + getapp().getdata.mallId + '/login')
          }
        },
      });
    }
    if (self.data.btnCommit)
      return;
    var postData = {
      MallId: $mid,
      SSL: true,
      Id: self.data._tid,
    };
    // self.setData({
    //   payButtonStatus: true,
    // });
    common.invokeAPI(api.ApiRootUrl_Tuan + "Order/CreatePayOrder", postData, {
      successCallback: function (res) {
        if (res != null && res.m == 1) {
          var href = self.domain + 'a/pay/' + getApp().globalData.mallId + "/Pay/PayOrder?id=" + res.d.OrderId;
          common.goRoutePage(href);
        } else {
          self.data.btnCommit = false;
          //$(btn).removeAttr("style");
        }
      },
      errorCallback: function (res) {
        self.data.btnCommit = false;
        //$(btn).removeAttr("style");
      }
    });

  },
  requestRefreshCaptch: function () {
    return new Promise((resolve, reject) => {
      common.invokeAPI(api.ApiRootUrl_Tuan + 'Order/RefreshCaptch', {
        MallId: getApp().globalData.mallId,
      }, {
        successCallback: res => {
          if (!res || !res.d || !res.d.Captch || !res.d.CaptchKey) {
            reject(new Error('获取验证码失败'))
            return
          }
          this.data.riskNeedsCaptch = true
          this.setData({
            captchkey: res.d.CaptchKey,
            captch: res.d.Captch,
            inputText: '',
          })
          resolve(res.d)
        },
        errorCallback: res => {
          reject(new Error((res && res.e) || '获取验证码失败'))
        },
      })
    })
  },
  refreshCaptch: function () {
    this.requestRefreshCaptch().catch(error => {
      common.showToast(error.message)
    })
  },

  showCaptch: function (res) {
    let self = this;
    self.setData({
      captchkey: res.d.CaptchKey,
      captch: res.d.Captch,
      showCaptchkey: true,
      showMask: false
    });
  },
  //验证码提交
  cancel: function () {
    this.clearRiskVerifyData(true)
  },
  confirm: function (e) {
    let self = this;
    if (common.isNullOrEmpty(self.data.inputText)) {
      common.showToast('请输入验证码')
      return
    }
    self.data.riskNeedsCaptch = false
    self.setData({
      showCaptchkey: false,
      showMask: true
    });
    if (self.data.riskPostData) {
      self.submitRiskOrder()
    } else {
      self.createOrder()
    }

  },
  CaptchTextarea: function (e) {
    let self = this;
    var msg = e.detail.value;
    self.setData({
      inputText: msg
    });
  },

  //检查对象是否相等
  isObjectValueEqual: function (a, b) {
    var aProps = Object.getOwnPropertyNames(a);
    var bProps = Object.getOwnPropertyNames(b);
    if (aProps.length != bProps.length) {
      return false;
    }
    for (var i = 0; i < aProps.length; i++) {
      var propName = aProps[i];
      if (a[propName] !== b[propName]) {
        return false;
      }
    }
    return true;
  },

  calculate: function (count) {
    let self = this;
    var price = Object.keys(self.data.orderData).length > 0 ? this.data.type == 2 ? this.data.orderData.Tuan.isHaveGMPrice ? self.data.orderData.Tuan.GroupMasterPrice : self.data.orderData.Tuan.GroupPrice : self.data.orderData.Tuan.Price : "";
    let orderData = self.data.orderData
    let discountData = self.data.discountData
    let isDiscount = false
    if (orderData.Tuan && self.data.cardId && orderData.Tuan.MemberCardDiscountParams.IsOpenMemberLevelDiscount) {
      price = orderData.Tuan.IsAllowScoreDeduct && !orderData.Tuan.IsAllowDynamicDeduct ? discountData.PayAmount : discountData.Price
      isDiscount = true
    }
    console.log("price = " + price)
    var total = (count * price).toFixed(2)
    if (orderData.Tuan && orderData.Tuan.IsAllowScoreDeduct) {
      if (orderData.Tuan.IsCompatFullScore) {
        var scorePay = this.data.type == 2 ? this.data.orderData.Tuan.isHaveGMPrice ? self.data.orderData.Tuan.GroupMasterPayScore : self.data.orderData.Tuan.GroupPayScore : self.data.orderData.Tuan.TuanPayScore;
        var amountPay = this.data.type == 2 ? this.data.orderData.Tuan.isHaveGMPrice ? self.data.orderData.Tuan.GroupMasterPayAmount : self.data.orderData.Tuan.GroupPayAmount : self.data.orderData.Tuan.TuanPayAmount;
        orderData.Tuan.scorePayBase = scorePay
        orderData.Tuan.amountPayBase = amountPay
        scorePay = isDiscount ? discountData.PayScore : scorePay
        amountPay = isDiscount ? discountData.PayAmount : amountPay
        if (orderData.TotalScore >= scorePay * count) {
          orderData.Tuan.scorePay = scorePay * count
          orderData.Tuan.scorePayTemp = scorePay * count
          orderData.Tuan.maxScorePay = scorePay * count
          orderData.Tuan.amountPay = (amountPay * count).toFixed(2)
          orderData.Tuan.amountPayTemp = orderData.Tuan.amountPay
          if (this.data.isOn || !orderData.Tuan.IsAllowDynamicDeduct) {
            total = orderData.Tuan.amountPay;
          }
          self.setData({
            payButtonStatus: false, //按钮状态
            payButtonTitle: '确认下单',
          })
        } else {
          if (orderData.Tuan.IsAllowDynamicDeduct) {
            if (orderData.TotalScore >= orderData.Tuan.MinDeductScore) {
              let num = parseInt(orderData.TotalScore / orderData.Tuan.MinDeductScore);
              orderData.Tuan.scorePay = orderData.Tuan.MinDeductScore * num
              orderData.Tuan.scorePayTemp = orderData.Tuan.MinDeductScore * num
              orderData.Tuan.maxScorePay = orderData.Tuan.MinDeductScore * num
              orderData.Tuan.amountPay = (total - (orderData.Tuan.MinDeductAmount * num)).toFixed(2)
              orderData.Tuan.amountPayTemp = orderData.Tuan.amountPay;
              if (this.data.isOn) {
                total = orderData.Tuan.amountPay
              }
            } else {
              //isOn = false;
            }
          } else {
            orderData.Tuan.scorePay = scorePay * count
            orderData.Tuan.amountPay = (amountPay * count).toFixed(2)
            total = orderData.Tuan.amountPay
            self.setData({
              payButtonStatus: true, //按钮状态
              payButtonTitle: '积分不足',
            })
          }
        }
      } else {
        if (orderData.TotalScore >= orderData.Tuan.MinDeductScore) {
          if (orderData.TotalScore >= orderData.Tuan.MaxDeductScore) {
            if (orderData.Tuan.MaxDeductScore * count <= orderData.TotalScore) {
              orderData.Tuan.scoreInfo = orderData.Tuan.MaxDeductScore * count;
              orderData.Tuan.amountInfo = (orderData.Tuan.MaxDeductAmount * count).toFixed(2);
              if (this.data.isOn) {
                total = (total - orderData.Tuan.amountInfo).toFixed(2);
              }
              if (orderData.Tuan.MaxDeductScore * (count + 1) > orderData.TotalScore) {
                orderData.Tuan.maxDeductCount = count;
                let num = parseInt((orderData.TotalScore - orderData.Tuan.scoreInfo) / orderData.Tuan.MinDeductScore);
                orderData.Tuan.scoreNum = orderData.Tuan.MinDeductScore * num;
                orderData.Tuan.amountNum = orderData.Tuan.MinDeductAmount * num;
              }
            } else {
              let maxDeductScoreAll = orderData.Tuan.MaxDeductScore * orderData.Tuan.maxDeductCount;
              let minDeductScoreAll = orderData.Tuan.scoreNum * (count - orderData.Tuan.maxDeductCount)
              if (maxDeductScoreAll + minDeductScoreAll <= orderData.TotalScore) {
                let maxDeductAmountAll = orderData.Tuan.MaxDeductAmount * orderData.Tuan.maxDeductCount;
                let minDeductAmountAll = orderData.Tuan.amountNum * (count - orderData.Tuan.maxDeductCount)
                orderData.Tuan.scoreInfo = maxDeductScoreAll + minDeductScoreAll;
                orderData.Tuan.amountInfo = (maxDeductAmountAll + minDeductAmountAll).toFixed(2);
              } else {
                let maxDeductAmountAll = orderData.Tuan.MaxDeductAmount * orderData.Tuan.maxDeductCount;
                let num = parseInt((orderData.TotalScore - maxDeductScoreAll) / orderData.Tuan.scoreNum);
                orderData.Tuan.scoreInfo = maxDeductScoreAll + orderData.Tuan.scoreNum * num;
                orderData.Tuan.amountInfo = (maxDeductAmountAll + orderData.Tuan.amountNum * num).toFixed(2);
              }
              if (this.data.isOn) {
                total = (total - orderData.Tuan.amountInfo).toFixed(2);
              }
            }
          } else {
            if (orderData.Tuan.scoreNum * count <= orderData.TotalScore) {
              orderData.Tuan.scoreInfo = orderData.Tuan.scoreNum * count;
              orderData.Tuan.amountInfo = (orderData.Tuan.amountNum * count).toFixed(2);
            } else {
              let num = parseInt(orderData.TotalScore / orderData.Tuan.scoreNum);
              orderData.Tuan.scoreInfo = orderData.Tuan.scoreNum * num;
              orderData.Tuan.amountInfo = (orderData.Tuan.amountNum * num).toFixed(2);
            }
            if (this.data.isOn) {
              total = (total - orderData.Tuan.amountInfo).toFixed(2);
            }
          }
        }
      }
    }
    if (orderData.Tuan && self.data.cardId && orderData.Tuan.MemberCardDiscountParams.IsOpenMemberLevelDiscount) {
      let price = orderData.Tuan.IsAllowScoreDeduct && !orderData.Tuan.IsAllowDynamicDeduct ? orderData.Tuan.amountPayBase : orderData.Tuan.showPrice
      let disPrice = orderData.Tuan.IsAllowScoreDeduct && !orderData.Tuan.IsAllowDynamicDeduct ? discountData.PayAmount : discountData.Price
      let disScore = orderData.Tuan.IsAllowScoreDeduct && !orderData.Tuan.IsAllowDynamicDeduct ? discountData.PayScore : 0
      let discountScore = disScore > 0 ? `-¥${(disScore / orderData.Tuan.MinDeductScore * orderData.Tuan.MinDeductAmount * count).toFixed(2)} (${disScore * count}${self.data.jifen})` : '-¥0'
      let discountScoreTemp = disScore * count
      if (self.data.isOn) {
        discountScore = orderData.Tuan.scorePay > 0 ? `-¥${(orderData.Tuan.scorePay / orderData.Tuan.MinDeductScore * orderData.Tuan.MinDeductAmount).toFixed(2)} (${orderData.Tuan.scorePay}${this.data.jifen})` : '-¥0'
      }
      let discountPrice = price > disPrice ? `-¥${((price - disPrice) * count).toFixed(2)}` : ''
      if (!orderData.Tuan.IsAllowDynamicDeduct) {
        discountPrice = price > disPrice ? `-¥${((price - disPrice) * count).toFixed(2)}` : ''
        discountPrice += orderData.Tuan.scorePayBase * count > discountScoreTemp ? `-${orderData.Tuan.scorePayBase * count - discountScoreTemp}${self.data.jifen}` : ''
        if (orderData.Tuan.scorePayBase * count < discountScoreTemp || price < disPrice) {
          let disScorePrice = (orderData.Tuan.scorePayBase * count - discountScoreTemp) / orderData.Tuan.MinDeductScore * orderData.Tuan.MinDeductAmount
          discountPrice = `-¥${((price - disPrice) * count + disScorePrice).toFixed(2)}`
        }
      }
      let discountSubTotal = (price * count).toFixed(2)
      self.setData({
        discountData,
        discountPrice,
        discountScore,
        discountScoreTemp,
        discountSubTotal
      })
    }
    self.setData({
      orderData: orderData,
      allPrice: total
    });
  },
  //数量获取
  callbackA: function (e) {
    let self = this;
    var count = e.detail.count;
    if (count !== self.data.buyCount) {
      self.clearRiskVerifyData(true)
    }
    self.calculate(count)
    self.setData({
      buyCount: count
    });
  },
  //输入框内容获取
  textarea: function (e) {
    let self = this;
    var msg = e.detail.value;
    if (msg !== self.data.buyerMsg) {
      self.clearRiskVerifyData(true)
    }
    console.log("" + msg)
    self.setData({
      buyerMsg: msg
    });

  },
  //弹框
  paytab: function () {
    let self = this;
    console.log(self);
    this.setData({
      isShow: true,
      showMask: false,
    });
  },
  closepal: function () {
    let self = this;
    this.setData({
      isShow: false,
      showMask: true,
    });

    if (!common.isNullOrEmpty(this.data.orderId)) {
      common.goRoutePage(this.domain + 'a/tuan/' + getApp().globalData.mallId + "/order/detail?oid=" + this.data.orderId);
    }
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (option) {
    if (option.type) {
      this.setData({
        type: option.type,
        gid: option.gid
      })
    }
    this.setData({
      _tid: option.tid,
      cardId: option.cardId ? option.cardId : null,
      isVipCard: option.IsVipCard == 'true',
      jifen: getApp().globalData.jifen
    })
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {
    //this.getdata();
    this.popPay = this.selectComponent("#popPay");
  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    this.getdata();
    this.setData({
      payButtonStatus: false,
      btnCommit: false
    });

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

  }
}))

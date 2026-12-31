// views/tuan/refund/index.js
import { getAmountExchangeRule } from '../../../extra/apis/greenEnergy/greenEnergy'
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      hiddenmodalput: true,
      // 可以通过hidden是否掩藏弹出框的属性，来指定那个弹出框
      giftInfo: {},
      coinName: '积分',
      address: null,
      bonus: 0,
      maxLimit: 50,
      giftAPIDomain: `${getApp().globalData.domain}api/gift/`, // api域名
      giftWebDomain: `${getApp().globalData.domain}a/gift/`, // web域名
      giftGreenDomain: `${getApp().globalData.domain}a/custom/`, // 绿能web域名
      payBonus: 0,
      payMoney: 0,
      isDisabled: true, // 按钮是否可用   true表示不可用
      btnText: '确认兑换', // 按钮的文字
      buyCount: 1,
      recordInfo: null,
      islimite: false,
      isComfirm: false,
      routePageUrl: '', // 当前页面地址
      discountID: '',// 优惠id
      isgreen: '',
      refreshData: {},
      extraData: {},
      mallID: 0,
      discountModal: '',
      discountList: [],
      discountAmount: 0,
      proportion: -1,
      subscribeMessageConfig: [
        {
          msgkey: 800,
          template: null,
        },
      ],
    },
    // 取消按钮
    cancel: function () {
      this.setData({
        hiddenmodalput: true,
      })
    },
    // 确认
    confirm: function () {
      this.setData({
        hiddenmodalput: true,
      })
    },
    // 弹框
    poparch() {
      this.setData({
        hiddenmodalput: false,
      })
    },
    // 加减控件
    calculate: function (v) {
      if (!v) {
        v = 1
      }
      let newpayBonus = (v * this.data.giftInfo.DiscountPrice.Bonus).toFixed(2).replace(/\.?0+$/, '') // 积分
      let payMoney = this.data.giftInfo.PayType == 1 ? (v * this.data.giftInfo.DiscountPrice.Price).toFixed(2).replace(/\.?0+$/, '') : 0
      let discountAmount = this.data.discountAmount
      let priceDec = payMoney - discountAmount < 0 ? 0 : (payMoney - discountAmount).toFixed(2)
      if (parseInt(this.data.bonus) < parseInt(newpayBonus)) {
        this.setData({
          payBonus: common.numSeparateFormat(newpayBonus),
          payMoney: common.numSeparateFormat(payMoney),
          isDisabled: true, // 按钮是否可用
          btnText: '积分不足', //
          buyCount: parseInt(v),
          payBonusOrg: newpayBonus,
          payMoneyOrg: payMoney,
          priceDec,
        })
      } else {
        this.setData({
          payBonus: common.numSeparateFormat(newpayBonus),
          payMoney: common.numSeparateFormat(payMoney),
          isDisabled: false, // 按钮是否可用
          btnText: '确认兑换', //
          buyCount: parseInt(v),
          payBonusOrg: newpayBonus,
          payMoneyOrg: payMoney,
          priceDec,
        })
      }
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.setData({
        discountID: common.isNullOrEmpty(this.options.did) ? '' : this.options.did,
        bonus: common.isNullOrEmpty(this.options.b) ? 0 : parseInt(this.options.b),
        jifen: getApp().globalData.jifen,
        coinName: getApp().globalData.jifen,
        isgreen: common.isNullOrEmpty(this.options.isgreen) ? '' : this.options.isgreen,
        mallID: getApp().globalData.mallId,
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {
      this.popPay = this.selectComponent('#popPay')
      this.discountModal = this.selectComponent('#discountModal')
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      this.getAmountExchangeRule()
    },

    async getAmountExchangeRule() {
      await getAmountExchangeRule({
        MallID: getApp().globalData.mallId,
      }).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.setData({
            proportion: res.d.data.Proportion,
          })
        }
        this.getGiftInfoDetail()
      }).catch(err => {
        this.getGiftInfoDetail()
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
    onReachBottom: function () { },
    /**
     * 数量加减的回调
     */
    callbackA(e) {
      if (JSON.stringify(this.data.giftInfo) === '{}') {
        return
      }
      this.calculate(e.detail.count)
    },
    /**
     * 获取礼品详情
     */
    getGiftInfoDetail: function () {
      let _this = this
      var postData = {
        mid: getApp().globalData.mallId,
        gid: _this.options.gid,
        m: common.getUid(),
        did: _this.data.discountID,
      }
      common.invokeAPI(`${_this.data.giftAPIDomain}giftmanager/GetGiftInfoDetail`, postData, {
        successCallback: function (res) {
          let giftInfo = res.d
          giftInfo.p = common.formatImgUrl(giftInfo.p, 750, 375, 4)
          if (giftInfo.iht) {
            giftInfo.tn = common.formatImgUrl(giftInfo.tn, 750, 375, 4)
          }
          // 单次可以购买的数量
          var max = giftInfo.sec
          if (giftInfo.mcc > 0) {
            max = Math.min(giftInfo.mcc, max)
          }
          giftInfo.BonusOrg = giftInfo.DiscountPrice.Bonus
          giftInfo.PriceOrg = giftInfo.DiscountPrice.Price
          giftInfo.formatBonus = common.numSeparateFormat(giftInfo.DiscountPrice.Bonus)
          giftInfo.formatPayMoney = common.numSeparateFormat(giftInfo.DiscountPrice.Price)
          giftInfo.mcc = giftInfo.sec > 1 || giftInfo.mcc > 0 ? max : 1
          let tempE = { GiftID: _this.options.gid }
          let tempData = {
            MallID: getApp().globalData.mallId,
            NeedPayAmount: common.signFigures(giftInfo.DiscountPrice.Price * 100),
            canUse: true,
            ExtendFields: JSON.stringify(tempE),
            mType: 0,
            timetip: (new Date().valueOf()),
          }
          _this.setData({
            giftInfo: res.d, // 礼品数据
            coinName: res.d.cn, // 单位名称
            maxLimit: giftInfo.mcc, // 单次可以购买的最大数量
            islimite: giftInfo.mcc <= 1 ? true : false,
            extraData: tempData,
          })
          _this.calculate(_this.data.buyCount)
          // 地址管理
          if (giftInfo.ExpressType == 1) {
            var cookie_address = common.getCookie('_SelShippingAddress') // 获取存储的地址
            if (cookie_address != null) {
              var addObj = JSON.parse(cookie_address)
              // addObj.Mobile = _this.formatMobile(addObj.Mobile);
              _this.setData({
                address: addObj,
              })
              return
            }
            _this.getDefaultShippingAddress()
          }
        },
        errorCallback: function (res) {
          if (res.m == 320) {
            let pageUrl = this.pageUrl
            common.goAuthPage(encodeURIComponent(pageUrl))
            // common.goAuthPage();
          }
          common.showToast(typeof res.e === 'undefined' ? '网络异常,请重试' : res.e)
        },
      })
    },
    /**
     * 影藏电话号码中间四位
     */
    formatMobile: function (mobile) {
      if (common.isNullOrEmpty(mobile)) {
        return mobile
      } else {
        let reg = /(\d{3})\d{4}(\d{4})/
        return mobile.replace(reg, '$1****$2')
      }
    },
    /**
     * 刷新默认地址
     */
    getDefaultShippingAddress: function () {
      let _this = this
      common.invokeAPI(
        `${_this.data.giftAPIDomain}giftmanager/GetDefaultShippingAddress`,
        {},
        {
          successCallback: function (res) {
            if (res.d.ID > 0) {
              // 有默认地址
              _this.setData({
                address: res.d,
              })
            } else {
              _this.setData({
                address: null,
                isDisabled: true,
              })
            }
          },
          errorCallback: function (res) {
            if (res.m == 320) {
              let pageUrl = this.pageUrl
              common.goAuthPage(encodeURIComponent(pageUrl))
            } else {
              common.showToast(typeof res.e === 'undefined' ? '网络异常,请重试' : res.e)
            }
          },
        },
        1
      )
    },
    // 优惠核心回调
    discountRefresh(e) {
      let discountAmount = e.detail.data.Amount / 100
      let priceDec = this.data.payMoneyOrg
      priceDec = priceDec - discountAmount < 0 ? 0 : (priceDec - discountAmount).toFixed(2)
      this.setData({
        discountAmount,
        priceDec,
      })
    },
    /**
     * 确认兑换
     */
    click: async function () {
      var _this = this
      if (!common.getAuthToken()) {
        // 判断是否登录
        let pageUrl = this.pageUrl
        common.goAuthPage(encodeURIComponent(pageUrl))
        return
      }
      if (_this.data.isDisabled) {
        // 判断按钮是否是disabled
        return
      }
      if (parseInt(_this.data.payBonus) > parseInt(_this.data.bonus)) {
        // 判断积分是否够
        common.showToast(`${getApp().globalData.jifen}不足，无法兑换`)
        return
      }
      if (_this.data.giftInfo.ExpressType == 1 && _this.data.address == null) {
        // 判断需要快递的，地址有没有选择
        common.showToast('请先选择收货地址!')
        return
      }
      if (_this.data.proportion > 0 && _this.data.priceDec > 0) {
        common.showToast('当前不足以完成本次兑换，请选择其它方式')
        return
      }
      _this.setData({
        isDisabled: true,
      }) // 兑换中的时候设置为true，防止多次提交
      const AuthApplyId = await this.requestSubscribeMessageByMsgkey(800)
      let result = this.discountModal.getRightsModelList()
      var postData = {
        mid: getApp().globalData.mallId,
        gid: _this.options.gid,
        c: _this.data.buyCount,
        s: '11',
        cbu: `${_this.data.giftWebDomain + getApp().globalData.mallId}/result?oid=`,
        exp: _this.data.address,
        RightsList: result.list,
        did: _this.data.discountID,
      }
      common.invokeAPI(
        `${_this.data.giftAPIDomain}giftmanager/DoExchange`,
        postData,
        {
          successCallback: function (res) {
            // 清掉cookie
            wx.removeStorage({
              key: '_SelShippingAddress',
              success(res) {
                console.log(res.data)
              },
            })
            _this.setData({
              recordInfo: res,
            })
            let result = res
            if (result.pid != '' && result.pid != null) {
              _this.popPay.accquireOrderInfo(result.pid)
              _this.paytab()
              // common.goRoutePage(getApp().globalData.domain + "a/pay/" + getApp().globalData.mallId + "/pay/payorder?id=" + result.pid, "navigateTo", false, true);
            } else {
              // 纯积分兑换埋点
              common.saAddEventArg(
                `${JSON.stringify({
                  eventKey: 40,
                  eventData: {
                    gift_name: _this.data.giftInfo.n,
                    gift_points: _this.data.giftInfo.b,
                    gift_money: _this.data.giftInfo.PayType == 1 ? _this.data.giftInfo.PayMoney : 0,
                    gift_id: _this.data.giftInfo.id,
                    sold_qty: _this.data.giftInfo.ec,
                    vip_condition: _this.getvipCondition(),
                    is_success: true,
                    fail_reason: '',
                  },
                })}`
              )
              _this.setData({
                isDisabled: false,
              })
              let modal_info = {
                title: '提示',
                content: '礼品兑换成功!',
                cancel: 'confirmfunction',
                confirm: 'cancelfunction',
                cancelText: '查看详情',
                confirmText: '确定',
              }
              _this.setData({
                isComfirm: true,
                modal: modal_info,
              })
            }
          },
          errorCallback: function (res) {
            _this.setData({
              isDisabled: false,
            })
            if (res.m == 320) {
              let pageUrl = this.pageUrl
              common.goAuthPage(encodeURIComponent(pageUrl))
            } else if (res.m == -909) {
              let modal_info = {
                title: '系统服务繁忙',
                content: '积分兑换服务繁忙（CRM），请稍后重试!!',
                cancel: 'cancelRefreshfunction',
                confirm: 'confirmRefreshfunction',
                confirmText: '点击重试',
                cancelText: '取消',
              }
              _this.setData({
                isComfirm: true,
                modal: modal_info,
              })
            } else {
              common.showToast(typeof res.e === 'undefined' ? '网络异常,请重试' : res.e)
              common.saAddEventArg(
                `${JSON.stringify({
                  eventKey: 40,
                  eventData: {
                    gift_name: _this.data.giftInfo.n,
                    gift_points: _this.data.giftInfo.b,
                    gift_money: _this.data.giftInfo.PayType == 1 ? _this.data.giftInfo.PayMoney : 0,
                    gift_id: _this.data.giftInfo.id,
                    sold_qty: _this.data.giftInfo.ec,
                    vip_condition: _this.getvipCondition(),
                    is_success: false,
                    fail_reason: typeof res.e === 'undefined' ? '网络异常,请重试' : res.e,
                  },
                })}`
              )
            }
          },
        },
        1
      )
    },
    // 获取领取条件
    getvipCondition: function () {
      // 格式化埋点数据start
      var vip_condition = ''
      try {
        let mtlStr = ''
        if (this.data.giftInfo.mtl.length > 0) {
          this.data.giftInfo.mtl.forEach(function (item, index, array) {
            mtlStr += `${item.Name}、`
          })
          mtlStr = mtlStr.substr(0, mtlStr.length - 1)
          vip_condition = vip_condition + mtlStr
        }
        if (this.data.giftInfo.IsNeedVIPCard) {
          vip_condition = vip_condition + this.data.giftInfo.VipCardName
        }
      } catch (e) {
        console.log('构建埋点数据失败')
      }
      return vip_condition
      // 格式化埋点数据end
    },
    shippingAddressSelect: function () {
      common.goRoutePage(`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/ShippingAddressSelect`)
    },
    // 弹框
    paytab: function () {
      let self = this
      this.setData({
        isShow: true,
      })
    },
    // 关闭
    closepal: function () {
      this.setData({
        isShow: false,
      })
      if (this.data.recordInfo != null) {
        common.goRoutePage(`${this.data.giftWebDomain + getApp().globalData.mallId}/recorddetail?rid=${this.data.recordInfo.oid}`)
      }
    },
    cancelfunction: common.throttle(function () {
      this.setData({
        isComfirm: false,
      })
      let url = this.data.isgreen == 'true' ? `${this.data.giftGreenDomain}${getApp().globalData.mallId}/greenEnergy/giftList` : `${this.data.giftWebDomain}${getApp().globalData.mallId}`
      common.goRoutePage(url, 'navigateTo')
    }),
    confirmfunction: common.throttle(function () {
      this.setData({
        isComfirm: false,
      })
      common.goRoutePage(`${this.data.giftWebDomain + getApp().globalData.mallId}/recorddetail?rid=${this.data.recordInfo.oid}`)
    }),
    cancelRefreshfunction: common.throttle(function () {
      this.setData({
        isComfirm: false,
      })
    }),
    confirmRefreshfunction: common.throttle(function () {
      this.setData({
        isComfirm: false,
      })
      this.click()
    }),
    // 支付成功回调
    paySuccessEvent: function () {
      var _this = this
      common.saAddEventArg(
        `${JSON.stringify({
          eventKey: 40,
          eventData: {
            gift_name: _this.data.giftInfo.n,
            gift_points: _this.data.giftInfo.b,
            gift_money: _this.data.giftInfo.PayType == 1 ? _this.data.giftInfo.PayMoney : 0,
            gift_id: _this.data.giftInfo.id,
            sold_qty: _this.data.giftInfo.ec,
            vip_condition: _this.getvipCondition(),
            is_success: true,
            fail_reason: '',
          },
        })}`
      )
    },
    // 支付失败回调
    payFailEvent: function (e) {
      var _this = this
      var errMsg = '网络异常,请重试'
      if (e && e.detail) {
        errMsg = e.detail.errMsg
      }
      common.saAddEventArg(
        `${JSON.stringify({
          eventKey: 40,
          eventData: {
            gift_name: _this.data.giftInfo.n,
            gift_points: _this.data.giftInfo.b,
            gift_money: _this.data.giftInfo.PayType == 1 ? _this.data.giftInfo.PayMoney : 0,
            gift_id: _this.data.giftInfo.id,
            sold_qty: _this.data.giftInfo.ec,
            vip_condition: _this.getvipCondition(),
            is_success: false,
            fail_reason: errMsg,
          },
        })}`
      )
    },
  })
)

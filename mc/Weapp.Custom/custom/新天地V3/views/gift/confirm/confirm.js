// views/tuan/refund/index.js
import { getAmountExchangeRule } from '../../../extra/apis/greenEnergy/greenEnergy'
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      hiddenmodalput: true,
      //可以通过hidden是否掩藏弹出框的属性，来指定那个弹出框
      giftInfo: {},
      coinName: '积分',
      address: null,
      bonus: 0,
      maxLimit: 50,
      giftAPIDomain: api.ApiRootUrl_Gift, //api域名
      giftWebDomain: getApp().globalData.domain + 'a/gift/', //web域名
      payBonus: 0,
      payMoney: 0,
      isDisabled: true, //按钮是否可用   true表示不可用
      btnText: '确认兑换', //按钮的文字
      buyCount: 1,
      recordInfo: null,
      islimite: false,
      isComfirm: false,
      routePageUrl: '', //当前页面地址
      discountID: '', //优惠id
      isgreen: '',
      giftGreenDomain: getApp().globalData.domain + 'a/custom/', //绿能web域名
      proportion: -1,
      modal: null, //弹框的数据
      ispopshow: true, //是否显示弹框true表示不显示
      isNotVipConfirm: false, //开卡弹框
      subscribeMessageConfig: [
        {
          msgkey: 800, // key值根据msg.js中的来
          template: null,
        },
      ],
      isShowAddressConfirm: false,
      refreshData: {},
      extraData: {},
      mallID: 0,
      discountModal: '',
      discountList: [],
      discountAmount: 0,
      showCaptchkey: false,
      codeImage: '',
      imageKeyword: '',
    },
    //取消按钮
    cancel: function() {
      this.setData({
        hiddenmodalput: true,
      })
    },
    //确认
    confirm: function() {
      this.setData({
        hiddenmodalput: true,
      })
    },
    //弹框
    poparch() {
      this.setData({
        hiddenmodalput: false,
      })
    },
    //加减控件
    calculate: function(v) {
      if (!v) {
        v = 1
      }
      let newpayBonus = (v * this.data.giftInfo.DiscountPrice.Bonus).toFixed(2).replace(/\.?0+$/, '') //积分
      let payMoney = this.data.giftInfo.PayType == 1 ? (v * this.data.giftInfo.DiscountPrice.Price).toFixed(2).replace(/\.?0+$/, '') : 0
      let discountAmount = this.data.discountAmount
      let priceDec = payMoney - discountAmount < 0 ? 0 : (payMoney - discountAmount).toFixed(2)
      if (parseInt(this.data.bonus) < parseInt(newpayBonus)) {
        this.setData({
          payBonus: common.numSeparateFormat(newpayBonus),
          payMoney: common.numSeparateFormat(payMoney),
          isDisabled: true, //按钮是否可用
          btnText: getApp().globalData.jifen + '不足，无法兑换', //
          buyCount: parseInt(v),
          payBonusOrg: newpayBonus,
          payMoneyOrg: payMoney,
          priceDec,
        })
      } else {
        this.setData({
          payBonus: common.numSeparateFormat(newpayBonus),
          payMoney: common.numSeparateFormat(payMoney),
          isDisabled: false, //按钮是否可用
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
    onLoad: function(options) {
      this.setData({
        discountID: common.isNullOrEmpty(this.options.did) ? '' : this.options.did,
        isgreen: common.isNullOrEmpty(this.options.isgreen) ? '' : this.options.isgreen,
        jifen: getApp().globalData.jifen,
        coinName: getApp().globalData.jifen,
        mallID: getApp().globalData.mallId,
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {
      this.popPay = this.selectComponent('#popPay')
      this.discountModal = this.selectComponent('#discountModal')
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      this.getAmountExchangeRule()
    },

    async getAmountExchangeRule() {
      this.setData({
        discountAmount: 0,
        priceDec: this.data.payMoneyOrg,
      })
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
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},
    /**
     * 数量加减的回调
     */
    callbackA(e) {
      if (JSON.stringify(this.data.giftInfo) === '{}') {
        return
      }
      // 判断值是否改变，执行
      if (e.detail.count !== this.data.buyCount) {
        this.calculate(e.detail.count)
      }
    },
    /**
     * 获取礼品详情
     */
    getGiftInfoDetail: function() {
      let _this = this
      var postData = {
        mid: getApp().globalData.mallId,
        gid: _this.options.gid,
        m: common.getUid(),
        did: _this.data.discountID,
      }
      common.invokeAPI(_this.data.giftAPIDomain + 'giftmanager/GetGiftInfoDetail', postData, {
        successCallback: function(res) {
          let giftInfo = res.d
          giftInfo.p = common.formatImgUrl(giftInfo.p, 750, 375, 4)
          if (giftInfo.iht) {
            giftInfo.tn = common.formatImgUrl(giftInfo.tn, 750, 375, 4)
          }
          if (giftInfo.IsCaptcha) {
            _this.getCaptch()
          }
          //单次可以购买的数量
          var max = giftInfo.sec
          if (giftInfo.mcc > 0) {
            max = Math.min(giftInfo.mcc, max)
          }
          // if (giftInfo.IsVipPrice) {
          giftInfo.BonusOrg = giftInfo.DiscountPrice.Bonus
          giftInfo.PriceOrg = giftInfo.DiscountPrice.Price
          giftInfo.formatBonus = common.numSeparateFormat(giftInfo.DiscountPrice.Bonus)
          giftInfo.formatPayMoney = common.numSeparateFormat(giftInfo.DiscountPrice.Price)
          // }
          giftInfo.mcc = giftInfo.sec > 1 || giftInfo.mcc > 0 ? max : 1
          let tempE = { GiftID: _this.options.gid }
          let tempData = {
            MallID: getApp().globalData.mallId,
            NeedPayAmount: giftInfo.DiscountPrice.Price * 100,
            canUse: true,
            ExtendFields: JSON.stringify(tempE),
            mType: 0,
            timetip: new Date().valueOf(),
          }
          _this.setData({
            giftInfo: res.d, //礼品数据
            coinName: res.d.cn, //单位名称
            maxLimit: giftInfo.mcc, //单次可以购买的最大数量
            islimite: giftInfo.mcc <= 1 ? true : false,
            extraData: tempData,
          })
          _this.getMallCard()
          // 地址管理
          if (giftInfo.ExpressType == 1) {
            var cookie_address = common.getCookie('_SelShippingAddress') //获取存储的地址
            if (cookie_address != null) {
              var addObj = JSON.parse(cookie_address)
              addObj.formatMobile = _this.formatMobile(addObj.Mobile)
              _this.setData({
                address: addObj,
              })
              return
            }
            _this.getDefaultShippingAddress()
          }
        },
        errorCallback: function(res) {
          if (res.m == 320) {
            let pageUrl = _this.pageUrl
            common.goAuthPage(pageUrl)
            // common.goAuthPage();
          }
          common.showToast(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
        },
      })
    },
    //优惠核心回调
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
     * 获取会员卡信息
     */
    getMallCard: function() {
      let _this = this
      let postData = {
        MallID: getApp().globalData.mallId,
        ISRealBonus: true,
      }
      wx.showLoading({
        title: '',
        mask: true,
      })
      common.invokeAPI(
        _this.data.giftAPIDomain + 'giftmanager/GetMallCard',
        postData,
        {
          successCallback: function(res) {
            wx.hideLoading()
            var checkBouns = Math.max(res.d.Bonus, res.d.CacheBonus)
            _this.setData({
              bonus: checkBouns,
            })
            _this.calculate(1)
          },
          errorCallback: function(res) {
            wx.hideLoading()

            if (res.e == '未开通线上会员卡或已冻结') {
              _this.notVip()
            } else {
              common.showToast(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
            }
          },
        },
        1
      )
    },
    /**
     * 没有开通会员，提醒框
     */
    notVip: function() {
      let modal_info = {
        title: '提示',
        content: '您未开通线上会员卡，是否现在去开通？',
      }
      this.setData({
        isNotVipConfirm: true,
        modal: modal_info,
      })
    },
    confirmNotVipfunction: common.throttle(function() {
      this.setData({
        isNotVipConfirm: false,
      })
      common.goRoutePage(getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/obc?' + 'redirectUrl=' + encodeURIComponent(this.pageUrl))
    }),
    /**
     * 影藏电话号码中间四位
     */
    formatMobile: function(mobile) {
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
    getDefaultShippingAddress: function() {
      let _this = this
      common.invokeAPI(
        _this.data.giftAPIDomain + 'giftmanager/GetDefaultShippingAddress',
        {},
        {
          successCallback: function(res) {
            if (res.d.ID > 0) {
              // 有默认地址
              let address = res.d
              address.formatMobile = _this.formatMobile(address.Mobile)
              _this.setData({
                address,
              })
            } else {
              _this.setData({
                address: null,
                isDisabled: true,
              })
            }
          },
          errorCallback: function(res) {
            if (res.m == 320) {
              let pageUrl = _this.pageUrl
              common.goAuthPage(pageUrl)
            } else {
              common.showToast(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
            }
          },
        },
        1
      )
    },
    /**
     * 确认兑换
     */
    click: function() {
      let isShowAddressConfirm = this.data.giftInfo.istp && this.data.giftInfo.IsNeedConfirmTakePlace
      if (isShowAddressConfirm) {
        this.setData({
          isShowAddressConfirm,
        })
      } else {
        this.confirmChange()
      }
    },
    /**
     * 取消确认兑换地址弹框
     */
    cancelAddressConfirm() {
      this.setData({
        isShowAddressConfirm: false,
      })
    },
    /**
     * 确认兑换地址弹框
     */
    confirmAddressConfirm() {
      this.confirmChange()
      this.setData({
        isShowAddressConfirm: false,
      })
    },
    captchTextarea: function(e) {
      var msg = e.detail.value
      this.setData({
        inputText: msg,
      })
    },
    captchkeyConfirm: function() {
      this.confirmChange()
    },
    captchkeyCancel: function() {
      this.setData({
        showCaptchkey: false,
        inputText: '',
      })
    },
    getCaptch: function() {
      var postData = {
        MallID: getApp().globalData.mallId,
      }
      let that = this
      common.invokeAPI(this.data.giftAPIDomain + 'GiftManager/GetVCode', postData, {
        successCallback: function(res) {
          that.setData({
            codeImage: res.d.Image,
            imageKeyword: res.d.Keyword,
          })
        },
        errorCallback: function(res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },
    /**
     * 确认兑换
     */
    async confirmChange() {
      var _this = this
      if (!common.getAuthToken()) {
        //判断是否登录
        let pageUrl = _this.pageUrl
        common.goAuthPage(pageUrl)
        return
      }
      if (_this.data.isDisabled) {
        //判断按钮是否是disabled
        return
      }
      if (parseInt(_this.data.payBonus) > parseInt(_this.data.bonus)) {
        //判断积分是否够
        common.showToast(getApp().globalData.jifen + '不足，无法兑换')
        return
      }
      if (_this.data.giftInfo.ExpressType == 1 && _this.data.address == null) {
        //判断需要快递的，地址有没有选择
        common.showToast('请先选择收货地址!')
        return
      }
      if (_this.data.proportion > 0 && _this.data.priceDec > 0) {
        common.showToast('当前不足以完成本次兑换，请选择其它方式')
        return
      }
      if (_this.data.giftInfo.IsCaptcha && common.isNullOrEmpty(_this.data.inputText)) {
        _this.setData({
          showCaptchkey: true,
        })
        return
      }
      _this.setData({
        isDisabled: true,
      }) //兑换中的时候设置为true，防止多次提交
      const AuthApplyId = await this.requestSubscribeMessageByMsgkey(800)
      let result = this.discountModal ? this.discountModal.getRightsModelList() : { list: [] }
      var postData = {
        mid: getApp().globalData.mallId,
        gid: _this.options.gid,
        c: _this.selectComponent('#mcCount').getInput(),
        s: '11',
        cbu: _this.data.giftWebDomain + getApp().globalData.mallId + '/result?oid=',
        exp: _this.data.address,
        did: _this.data.discountID,
        RightsList: result.list,
        IsSplitOrder: true,
        AuthApplyId,
      }
      if (_this.data.giftInfo.IsCaptcha) {
        postData.CaptchaVCode = this.data.inputText
        postData.CaptchaKeyword = this.data.imageKeyword
      }
      common.invokeAPI(
        _this.data.giftAPIDomain + 'giftmanager/DoExchange',
        postData,
        {
          successCallback: function(res) {
            // 清掉cookie
            wx.removeStorage({
              key: '_SelShippingAddress',
              success(res) {
                console.log(res.data)
              },
            })
            _this.setData({
              recordInfo: res,
              showCaptchkey: false,
              inputText: '',
            })
            let result = res
            if (result.pid != '' && result.pid != null) {
              _this.popPay.accquireOrderInfo(result.pid)
              _this.paytab()
              // common.goRoutePage(getApp().globalData.domain + "a/pay/" + getApp().globalData.mallId + "/pay/payorder?id=" + result.pid, "navigateTo", false, true);
            } else {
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
          errorCallback: function(res) {
            _this.setData({
              isDisabled: false,
              showCaptchkey: false,
              inputText: '',
            })
            if (res.m == 320) {
              let pageUrl = _this.pageUrl
              common.goAuthPage(pageUrl)
            } else if (res.m == -909) {
              let modal_info = {
                title: '系统服务繁忙',
                content: getApp().globalData.jifen + '兑换服务繁忙（CRM），请稍后重试!!',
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
              common.showToast(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
            }
          },
        },
        1
      )
    },
    shippingAddressSelect: function() {
      common.goRoutePage(getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/ShippingAddressSelect')
    },
    //弹框
    paytab: function() {
      let self = this
      this.setData({
        isShow: true,
      })
    },
    //关闭
    closepal: function() {
      this.setData({
        isShow: false,
      })
      if (this.data.recordInfo != null) {
        common.goRoutePage(this.data.giftWebDomain + getApp().globalData.mallId + '/recorddetail?rid=' + this.data.recordInfo.oid)
      }
    },
    cancelfunction: common.throttle(function() {
      this.setData({
        isComfirm: false,
      })
      let url = this.data.isgreen == 'true' ? this.data.giftGreenDomain + getApp().globalData.mallId + '/greenEnergy/giftList' : this.data.giftWebDomain + getApp().globalData.mallId
      common.goRoutePage(url, 'navigateTo')
    }),
    confirmfunction: common.throttle(function() {
      this.setData({
        isComfirm: false,
      })
      common.goRoutePage(this.data.giftWebDomain + getApp().globalData.mallId + '/recorddetail?rid=' + this.data.recordInfo.oid)
    }),
    cancelRefreshfunction: common.throttle(function() {
      this.setData({
        isComfirm: false,
      })
    }),
    confirmRefreshfunction: common.throttle(function() {
      this.setData({
        isComfirm: false,
      })
      this.click()
    }),
  })
)

// views/tuan/refund/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
const RSA = require('./jsencrypt.min')
import {getIdCheck} from '../../../extra/apis/realName'
import {getUserAndMallCard2} from '../../../extra/apis/common'
import key from './key'
const jsEncrypt = new RSA()
jsEncrypt.setPublicKey(key)

Page(master.build({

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
    giftWebDomain: `${getApp().globalData.domain}a/gift/`, //web域名
    payBonus: 0,
    payMoney: 0,
    isDisabled: true,//按钮是否可用   true表示不可用
    btnText: '确认兑换',//按钮的文字
    buyCount: 1,
    recordInfo: null,
    islimite: false,
    isComfirm: false,
    routePageUrl: '',//当前页面地址
    discountID: '',//优惠id
    modal: null, //弹框的数据
    ispopshow: true, //是否显示弹框true表示不显示
    isNotVipConfirm: false, //开卡弹框
    subscribeMessageConfig: [
      {
        msgkey: 800, // key值根据msg.js中的来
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
    // 实名认证相关数据
    realName: '',
    idCard: '',
    isRealNameValid: false, // 实名认证信息是否有效
    mallName: '', // 商场名称（api/home/Mall/Get 返回的 Name）
  },
  //取消按钮  
  cancel: function () {
    this.setData({
      hiddenmodalput: true,
    })
  },
  //确认  
  confirm: function () {
    this.setData({
      hiddenmodalput: true,
    })
  },
  //弹框
  poparch () {
    this.setData({
      hiddenmodalput: false,
    })
  },
  //加减控件
  calculate: function (v) {
    if (!v) {
      v = 1
    }
    let newpayBonus = (v * this.data.giftInfo.DiscountPrice.Bonus).toFixed(2).replace(/\.?0+$/, '') // 积分
    let payMoney = this.data.giftInfo.PayType === 1 ? (v * this.data.giftInfo.DiscountPrice.Price).toFixed(2).replace(/\.?0+$/, '') : 0
    let discountAmount = this.data.discountAmount
    let priceDec = payMoney - discountAmount < 0 ? 0 : (payMoney - discountAmount).toFixed(2)
    
    this.setData({
      payBonus: common.numSeparateFormat(newpayBonus),
      payMoney: common.numSeparateFormat(payMoney),
      buyCount: parseInt(v),
      payBonusOrg: newpayBonus,
      payMoneyOrg: payMoney,
      priceDec,
    })
    
    // 使用统一的按钮状态更新方法
    this.updateButtonStatus()
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      discountID: common.isNullOrEmpty(this.options.did) ? '' : this.options.did,
      jifen: getApp().globalData.jifen,
      coinName: getApp().globalData.jifen,
      mallID: getApp().globalData.mallId,
    })
    this.getMallInfo()
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {
    this.popPay = this.selectComponent('#popPay')
  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    this.getGiftInfoDetail()
    this.setData({
      discountAmount: 0,
      priceDec: this.data.payMoneyOrg,
    })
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

  },
  /**
   * 数量加减的回调
   */
  callbackA (e) {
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
          timetip: (new Date().valueOf()),
        }
        _this.setData({
          giftInfo: res.d,//礼品数据
          coinName: res.d.cn,//单位名称
          maxLimit: giftInfo.mcc,//单次可以购买的最大数量
          islimite: giftInfo.mcc <= 1 ? true : false,
          extraData: tempData,
        })
        // 初始化实名认证状态
        _this.validateRealNameInput()
        _this.getMallCard()
        // 地址管理
        if (giftInfo.ExpressType == 1) {
          var cookie_address = common.getCookie('_SelShippingAddress')//获取存储的地址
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
      errorCallback: function (res) {
        if (res.m == 320) {
          let pageUrl = _this.pageUrl
          common.goAuthPage(pageUrl)
          // common.goAuthPage();
        }
        common.showToast(typeof (res.e) === 'undefined' ? '网络异常,请重试' : res.e)
      },
    })
  },
  //优惠核心回调
  discountRefresh (e) {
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
  getMallCard: function () {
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
      `${_this.data.giftAPIDomain}giftmanager/GetMallCard`,
      postData,
      {
        successCallback: function (res) {
          wx.hideLoading()
          var checkBouns = Math.max(
            res.d.Bonus,
            res.d.CacheBonus
          )
          _this.setData({
            bonus: checkBouns,
          })
          _this.calculate(1)
        },
        errorCallback: function (res) {
          wx.hideLoading()

          if (res.e == '未开通线上会员卡或已冻结') {
            _this.notVip()
          } else {
            common.showToast(
              typeof res.e === 'undefined' ? '网络异常,请重试' : res.e
            )
          }
        },
      },
      1
    )
  },
  /**
   * 获取商场信息（取商场名称）
   */
  getMallInfo: function () {
    let _this = this
    common.invokeAPI(
      api.ApiRootUrl_Home + 'Mall/Get',
      { ID: getApp().globalData.mallId },
      {
        successCallback: function (res) {
          if (res != null && res.d != null) {
            _this.setData({
              mallName: res.d.Name || '',
            })
          }
        },
      }
    )
  },
  /**
     * 没有开通会员，提醒框
     */
  notVip: function () {
    let modal_info = {
      title: '提示',
      content: '您未开通线上会员卡，是否现在去开通？',
    }
    this.setData({
      isNotVipConfirm: true,
      modal: modal_info,
    })
  },
  confirmNotVipfunction: common.throttle(function () {
    this.setData({
      isNotVipConfirm: false,
    })
    common.goRoutePage(
      `${getApp().globalData.domain 
      }a/user/${ 
        getApp().globalData.mallId 
      }/obc?` +
      `redirectUrl=${ 
        encodeURIComponent(this.pageUrl)}`
    )
  }),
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
    common.invokeAPI(`${_this.data.giftAPIDomain}giftmanager/GetDefaultShippingAddress`, {}, {
      successCallback: function (res) {
        if (res.d.ID > 0)// 有默认地址
        {
          let address = res.d
          address.formatMobile = _this.formatMobile(address.Mobile)
          _this.setData({
            address,
          })
        }
        else {
          _this.setData({
            address: null,
            isDisabled: true,
          })
        }
      },
      errorCallback: function (res) {
        if (res.m == 320) {
          let pageUrl = _this.pageUrl
          common.goAuthPage(pageUrl)
        }
        else {
          common.showToast(typeof (res.e) === 'undefined' ? '网络异常,请重试' : res.e)
        }
      },
    }, 1)
  },
  /**
   * 确认兑换
   */
  click: function () {
    // 提交订单时统一弹出二次确认弹窗：
    // - 不支持退款(IsRefund===false)的礼品显示"兑换后不可退"
    // - 开启兑换地点且勾选提交时确认(IsNeedConfirmTakePlace)的礼品额外显示兑换地址
    this.setData({
      isShowAddressConfirm: true,
    })
  },
  /**
   * 取消确认兑换地址弹框
   */
  cancelAddressConfirm () {
    this.setData({
      isShowAddressConfirm: false,
    })
  },
  /**
   * 确认兑换地址弹框
   */
  confirmAddressConfirm () {
    this.confirmChange()
    this.setData({
      isShowAddressConfirm: false,
    })
  },
  captchTextarea: function (e) {
    var msg = e.detail.value
    this.setData({
      inputText: msg,
    })
  },
  captchkeyConfirm: function () {
    this.confirmChange(true) // 传递参数表示来自验证码确认
  },
  captchkeyCancel: function () {
    this.setData({
      showCaptchkey: false,
      inputText: '',
    })
  },
  getCaptch: function () {
    var postData = {
      MallID: getApp().globalData.mallId,
    }
    let that = this
    common.invokeAPI(`${this.data.giftAPIDomain}GiftManager/GetVCode`, postData, {
      successCallback: function (res) {
        that.setData({
          codeImage: res.d.Image,
          imageKeyword: res.d.Keyword,
        })
      },
      errorCallback: function (res) {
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
  async confirmChange (fromCaptcha = false) {
    var _this = this
    if (!common.getAuthToken()) { // 判断是否登录
      let pageUrl = _this.pageUrl
      common.goAuthPage(pageUrl)
      return
    }
    if (_this.data.isDisabled) { // 判断按钮是否是disabled
      return
    }
    if (parseInt(_this.data.payBonus) > parseInt(_this.data.bonus)) { // 判断积分是否够
      common.showToast(`${getApp().globalData.jifen}不足，无法兑换`)
      return
    }
    if (_this.data.giftInfo.ExpressType === 1 && _this.data.address === null) { // 判断需要快递的，地址有没有选择
      common.showToast('请先选择收货地址!')
      return
    }
    
    // 实名认证校验 - 只有在需要验证码且来自验证码确认时，或者不需要验证码时才进行实名认证
    if (_this.data.giftInfo.IsIdCheck) {
      const {realName, idCard} = _this.data
      
      // 基础校验
      if (!realName || !realName.trim()) {
        common.showToast('请输入真实姓名')
        return
      }
      
      if (!_this.validateIdCard(idCard)) {
        common.showToast('请输入正确的身份证号码')
        return
      }
      
      // 只有在以下情况才调用实名认证接口：
      // 1. 不需要验证码 (!IsCaptcha)
      // 2. 需要验证码且来自验证码确认 (IsCaptcha && fromCaptcha)
      if (!_this.data.giftInfo.IsCaptcha || (_this.data.giftInfo.IsCaptcha && fromCaptcha)) {
        try {
          wx.showLoading({
            title: '实名认证中...',
            mask: true,
          })
          
          const userRes = await getUserAndMallCard2()
          const idCheckResult = await getIdCheck({
            CardNo: userRes.d.CardNo,
            IdCard: jsEncrypt.encrypt(idCard),
            Name: jsEncrypt.encrypt(realName),
            checkMember: true,
          })
          
          wx.hideLoading()
          
          // 检查接口返回结果
          if (idCheckResult && idCheckResult.m !== 1) {
            // 如果有验证码弹框，需要关闭
            if (_this.data.giftInfo.IsCaptcha) {
              _this.setData({
                showCaptchkey: false,
                inputText: '',
              })
            }
            // 显示错误提示
            const errorMsg = idCheckResult.e || '实名认证失败，请重试'
            common.showToast(errorMsg)
            return
          }
          
        } catch (error) {
          wx.hideLoading()
          console.error('实名认证失败:', error)
          
          // 如果有验证码弹框，需要关闭
          if (_this.data.giftInfo.IsCaptcha) {
            _this.setData({
              showCaptchkey: false,
              inputText: '',
            })
          }
          
          // 处理错误信息
          let errorMsg = '实名认证失败，请重试'
          if (error && typeof error === 'object') {
            if (error.e) {
              errorMsg = error.e
            } else if (error.message) {
              errorMsg = error.message
            }
          }
          common.showToast(errorMsg)
          return
        }
      }
    }
    
    if (_this.data.giftInfo.IsCaptcha && common.isNullOrEmpty(_this.data.inputText)) {
      _this.setData({
        showCaptchkey: true,
      })
      return
    }
    _this.setData({
      isDisabled: true,
    }) // 兑换中的时候设置为true，防止多次提交
    const AuthApplyId = await this.requestSubscribeMessageByMsgkey(800)
    var postData = {
      mid: getApp().globalData.mallId,
      gid: _this.options.gid,
      c: _this.selectComponent('#mcCount').getInput(),
      s: '11',
      cbu: `${_this.data.giftWebDomain + getApp().globalData.mallId}/result?oid=`,
      exp: _this.data.address,
      did: _this.data.discountID,
      IsSplitOrder: true,
      AuthApplyId,
    }
    if (_this.data.giftInfo.IsCaptcha) {
      postData.CaptchaVCode = this.data.inputText
      postData.CaptchaKeyword = this.data.imageKeyword
    }
    common.invokeAPI(`${_this.data.giftAPIDomain}giftmanager/DoExchange`, postData, {
      successCallback: function (res) {
        // 清掉cookie
        wx.removeStorage({
          key: '_SelShippingAddress',
          success (res) {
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
        }
        else {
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
          showCaptchkey: false,
          inputText: '',
        })
        if (res.m == 320) {
          let pageUrl = _this.pageUrl
          common.goAuthPage(pageUrl)
        }
        else if (res.m == -909) {
          let modal_info = {
            title: '系统服务繁忙',
            content: `${getApp().globalData.jifen}兑换服务繁忙（CRM），请稍后重试!!`,
            cancel: 'cancelRefreshfunction',
            confirm: 'confirmRefreshfunction',
            confirmText: '点击重试',
            cancelText: '取消',
          }
          _this.setData({
            isComfirm: true,
            modal: modal_info,
          })
        }
        else {
          common.showToast((typeof (res.e) === 'undefined' ? '网络异常,请重试' : res.e))
        }
      },
    }, 1)
  },
  shippingAddressSelect: function () {
    common.goRoutePage(`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/ShippingAddressSelect`)
  },
  //弹框
  paytab: function () {
    let self = this
    this.setData({
      isShow: true,
    })
  },
  //关闭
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
    common.goRoutePage(this.data.giftWebDomain + getApp().globalData.mallId, 'navigateTo')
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
  
  // 实名认证相关方法
  inputHandler: function ({currentTarget: {dataset: {name}}, detail: {value}}) {
    this.setData({
      [name]: value,
    })
    // 实时校验实名认证信息
    this.validateRealNameInput()
  },

  // 身份证号基础校验方法
  validateIdCard: function (idCard) {
    if (!idCard) return false
    // 校验18位纯数字（最后一位可以是X）
    const idCardRegex = /^[0-9]{17}[0-9X]$/i
    return idCardRegex.test(idCard)
  },

  // 实名认证输入校验
  validateRealNameInput: function () {
    const {realName, idCard, giftInfo} = this.data
    
    // 如果不需要实名认证，设置为有效状态并更新按钮
    if (!giftInfo || !giftInfo.IsIdCheck) {
      this.setData({
        isRealNameValid: true,
      })
      this.updateButtonStatus()
      return
    }

    // 校验姓名和身份证号
    const isNameValid = realName && realName.trim().length > 0
    const isIdCardValid = this.validateIdCard(idCard)
    const isRealNameValid = isNameValid && isIdCardValid

    this.setData({
      isRealNameValid,
    })

    // 更新按钮状态
    this.updateButtonStatus()
  },

  // 更新按钮状态
  updateButtonStatus: function () {
    const {giftInfo, bonus, payBonusOrg, address, isRealNameValid} = this.data
    
    // 积分不足检查
    if (parseInt(bonus) < parseInt(payBonusOrg)) {
      this.setData({
        isDisabled: true,
        btnText: `${getApp().globalData.jifen}不足，无法兑换`,
      })
      return
    }

    // 需要收货地址但未选择
    if (giftInfo.ExpressType === 1 && address === null) {
      this.setData({
        isDisabled: true,
        btnText: '请先选择收货地址',
      })
      return
    }

    // 需要实名认证但未通过基础校验
    if (giftInfo.IsIdCheck && !isRealNameValid) {
      this.setData({
        isDisabled: true,
        btnText: '请完善实名认证信息',
      })
      return
    }

    // 所有条件都满足
    this.setData({
      isDisabled: false,
      btnText: '确认兑换',
    })
  },
  
})) 
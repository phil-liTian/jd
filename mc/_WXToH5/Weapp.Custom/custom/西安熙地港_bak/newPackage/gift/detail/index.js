// views/gift/detail/detail.js
import { getAmountExchangeRule } from '../../../extra/apis/greenEnergy/greenEnergy'
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      giftInfo: null, //礼品详情数据
      cards: null,
      step: 1,
      coinName: '积分',
      shareData: {},
      memberRight: false, //是否会员专享
      giftAPIDomain: getApp().globalData.domain + 'api/gift/', //api域名
      giftWebDomain: getApp().globalData.domain + 'a/gift/', //web域名
      couponIcon: '', //投放券类型icon
      modal: null, //弹框的数据
      ispopshow: true, //是否显示弹框true表示不显示
      isShowDiscountMcComfirm: false,
      hideDiscountMcConModel: false,
      isShowMcComfirm: false,
      isGoodsComfirm: false,
      customdata: '',
      beginShare: false,
      isArrivalNotice: false, //是否正在执行到货提醒的通知操作
      isComfirm: false, //返回弹框
      isRefreshComfirm: false, //刷新弹框
      isNotVipConfirm: false, //开卡弹框
      Shoplist: [], //适用商铺
      CouponInfo: null, //券相关
      IsBonus: false, //积分是否足够  true表示不足
      proportion: -1,
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.setData({
        signid: options.gid,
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
      this.getAmountExchangeRule()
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

    async getAmountExchangeRule() {
      await getAmountExchangeRule({
        MallID: getApp().globalData.mallId,
      }).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.setData({
            proportion: res.d.data.Proportion
          })
        }
        this.getGiftInfoDetail();
      }).catch(err => {
        this.getGiftInfoDetail();
      })
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      let _this = this
      let shareUrl = _this.shareUrl
      return {
        title: _this.data.shareData.Title,
        path: shareUrl, // "/views/gift/detail/detail?gid=" + _this.options.gid + "&mallId=" + getApp().globalData.mallId,
        imageUrl: _this.data.shareData.Picture,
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
      }
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      common.invokeAPI(
        _this.data.giftAPIDomain + 'giftmanager/GetGiftInfoDetail',
        postData,
        {
          successCallback: function (res) {
            wx.hideLoading()
            let giftInfo = res.d
            giftInfo.p = common.formatImgUrl(giftInfo.p, 750, 320, 4)
            giftInfo.closeDropdown = false
            giftInfo.showtoggleBtn = false
            let coinName = res.d.cn
            let memberCount = giftInfo.mtl.length
            let memberRight = false
            if (memberCount > 0 || giftInfo.IsNeedVIPCard) {
              memberRight = true
            }
            //分享相关
            let shareData = {
              Picture: giftInfo.p,
              Title: giftInfo.n,
              Content: '',
            }
            if (res.d.ShareContent != null && !common.isNullOrEmpty(res.d.ShareContent.Title)) {
              shareData.Title = res.d.ShareContent.Title
            }
            if (res.d.ShareContent != null && !common.isNullOrEmpty(res.d.ShareContent.Photo)) {
              shareData.Picture = common.formatImgUrl(res.d.ShareContent.Photo, 500, 400, 4)
            }
            if (res.d.ShareContent != null && !common.isNullOrEmpty(res.d.ShareContent.Content)) {
              shareData.Content = res.d.ShareContent.Content
            }
            //券相关
            if (giftInfo.ExpressType != 1 && giftInfo.CRMGiftNoCoupon == 0 && !common.isNullOrEmpty(giftInfo.CardVoucherRealID)) {
              _this.GetRuleByPutIDs([giftInfo.CardVoucherRealID])
            }
            if (common.isNullOrEmpty(giftInfo.ExchangeStartTime) || common.isNullOrEmpty(giftInfo.ExchangeEndTime)) {
              giftInfo.ExchangeTime = common.dateFormat(giftInfo.OnlineTime, 'yyyy.MM.dd HH:mm') + ' - ' + common.dateFormat(giftInfo.OfflineTime, 'yyyy.MM.dd HH:mm')
            } else {
              giftInfo.ExchangeTime =
                common.dateFormat(giftInfo.ExchangeStartTime, 'yyyy.MM.dd HH:mm') + ' - ' + common.dateFormat(giftInfo.ExchangeEndTime, 'yyyy.MM.dd HH:mm')
            }
            giftInfo.ct = common.formatRichText(giftInfo.ct)
            _this.setData({
              giftInfo: giftInfo,
              coinName: coinName,
              memberRight: memberRight,
              shareData: shareData,
              cards: giftInfo.mtl,
              couponIcon: common.isNullOrEmpty(giftInfo.cpt) ? '' : _this.getCouponTypeIcon(giftInfo.cpt.substring(0, 1)),
              Shoplist: _this.getShoplist(giftInfo.CouponShoplistdic),
            })
            if (common.getAuthToken()) {
              _this.getMallCard()
            }
            // 地址管理
            if (giftInfo.ExpressType == 1) {
              _this.getDefaultShippingAddress()
            }
            _this.showInvalidCardGrade(false)
          },
          errorCallback: function (res) {
            wx.hideLoading()
            if (res.m == 320) {
              let pageUrl = this.pageUrl
              common.goAuthPage(encodeURIComponent(pageUrl))
              //common.goAuthPage();
            }
            common.showToast(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
          },
        },
        1
      )
    },
    //获取投放掉的券基本信息
    GetRuleByPutIDs: function (result) {
      let that = this
      var postData = {
        PICMIDList: result,
        MallID: that.mallId,
      }
      common.invokeAPI(that.domain + 'a/coupon/api/CouponRule/GetRuleByPutIDs', postData, {
        successCallback: function (res) {
          if (res.d.length > 0) {
            res.d.forEach((item, index) => {
              let data = item
              data.href = that.domain + 'a/home/' + that.mallId + '/shop/detail?id='
              //计算是否一行显示,设置是否展示toggle按钮
              if (item.JoinShopList.length > 3) {
                data.isShow = true
              } else {
                data.isShow = false
              }
            })
            that.setData({
              CouponInfo: res.d,
            })
          }
        },
        errorCallback: function (res) { },
      })
    },
    checkapply: function (e) {
      var index = e.currentTarget.dataset.index
      this.setData({
        [`CouponInfo[${index}].isShow`]: false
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
      common.invokeAPI(
        _this.data.giftAPIDomain + 'giftmanager/GetMallCard',
        postData,
        {
          successCallback: function (res) {
            let data = res.d
            console.log(data.Bonus < _this.data.giftInfo.b)
            _this.setData({
              mallCard: res.d,
              IsBonus: data.Bonus < _this.data.giftInfo.b,
            })
            console.log(_this.data.IsBonus)
            //检查卡等级是否符合
            _this.checkCardGrade()
          },
          errorCallback: function (res) {
            _this.setData({
              mallCard: res.d,
            })
            if (res.m == -909) {
              // 超时
              let modal_info = {
                title: '系统服务繁忙',
                content: '积分兑换服务繁忙（CRM），请稍后重试',
                cancel: 'returnfunction',
                confirm: 'refreshfunction',
                confirmText: '点击重试',
                cancelText: '返回',
              }
              _this.setData({
                isComfirm: true,
                modal: modal_info,
              })
            } else if (res.e == '未开通线上会员卡') {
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
    /**
     * 等级不够的提示
     */
    showInvalidCardGrade: function (isShowMcComfirm) {
      let modalData = {}
      let mtlStr = ''
      if (this.data.giftInfo.mtl.length > 0) {
        this.data.giftInfo.mtl.forEach(function (item, index, array) {
          mtlStr += item.Name + '、'
        })
        mtlStr = mtlStr.substr(0, mtlStr.length - 1)
        modalData.mallCardType = mtlStr
      }
      modalData.isNeedVIPCard = this.data.giftInfo.IsNeedVIPCard
      if (this.data.giftInfo.IsNeedVIPCard) {
        modalData.vipCardName = this.data.giftInfo.VipCardName
      }
      modalData.title = '以下卡等级可购买'
      this.setData({
        modal: modalData,
        isShowMcComfirm: isShowMcComfirm == false ? false : true,
      })
    },
    /**
     * 到货通知和取消到货通知
     */
    arrivalNotice: common.throttle(function (evet) {
      let _this = this
      if (_this.data.isArrivalNotice) {
        return
      }
      if (!common.getAuthToken()) {
        let pageUrl = this.pageUrl
        common.goAuthPage(encodeURIComponent(pageUrl))
        //common.goAuthPage();
      }
      let ia = evet.currentTarget.dataset.ia
      let modal_info = {
        ia: evet.currentTarget.dataset.ia,
        gds: ia == 1 ? 5 : 3,
        title: ia == 1 ? '到货通知' : '取消到货通知',
        content: ia == 1 ? '该礼品到货时，我们会第一时间推送消息给您。' : '您确定取消到货通知？取消后，礼品到货时将不会推送消息给您。',
        msg: ia == 1 ? '设置成功' : '已取消到货通知',
      }
      this.setData({
        ia: evet.currentTarget.dataset.ia,
        isGoodsComfirm: true,
        modal: modal_info,
        isArrivalNotice: true,
      })
    }),
    CancelGoodsModal: common.throttle(function () {
      this.setData({
        isGoodsComfirm: false,
        isArrivalNotice: false,
      })
    }),
    hideGoodsModel: common.throttle(function () {
      let _this = this,
        ia = _this.data.ia
      _this.setData({
        isGoodsComfirm: false,
      })
      _this.doArrivalNotice(ia, function () {
        let giftInfo = _this.data.giftInfo
        giftInfo.gds = _this.data.modal.gds
        _this.setData(
          {
            giftInfo: giftInfo,
          },
          function () {
            _this.setData({
              isArrivalNotice: false,
            })
          }
        )
        common.showToast(_this.data.modal.msg)
      })
    }),
    /**
     * 更改到货通知的数据
     */
    doArrivalNotice: function (ia, callback) {
      let _this = this
      let postData = {
        mid: getApp().globalData.mallId,
        gid: _this.options.gid,
        m: common.getUid(),
        ia: parseInt(ia),
      }
      common.invokeAPI(
        _this.data.giftAPIDomain + 'giftmanager/ArrivalNotice',
        postData,
        {
          successCallback: function (res) {
            callback()
          },
          errorCallback: function (res) {
            let modal_info = {
              title: '提示',
              content: typeof res.e == 'undefined' ? '网络异常,请重试' : res.e,
              cancel: 'cancelRefreshfunction',
              confirm: 'confirmRefreshfunction',
              confirmText: '重新加载',
              cancelText: '取消',
            }
            _this.setData({
              isComfirm: true,
              modal: modal_info,
            })
          },
        },
        1
      )
    },
    /**
     * 刷新默认地址
     */
    getDefaultShippingAddress: function () {
      let _this = this
      common.invokeAPI(
        _this.data.giftAPIDomain + 'giftmanager/GetDefaultShippingAddress',
        {},
        {
          successCallback: function (res) {
            if (res.d.ID > 0) {
              // 有默认地址
              // 写入cookie
              common.setCookie('_SelShippingAddress', JSON.stringify(res.d))
            } else {
              // 清掉cookie
              wx.removeStorage({
                key: '_SelShippingAddress',
                success(res) {
                  console.log(res.data)
                },
              })
            }
          },
          errorCallback: function (res) {
            if (res.m == 320) {
              let pageUrl = this.pageUrl
              common.goAuthPage(encodeURIComponent(pageUrl))
              //common.goAuthPage();
            } else {
              common.showToast(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
            }
          },
        },
        1
      )
    },
    /**
     * 检查卡等级
     */
    checkCardGrade: function () {
      var _this = this
      var canExchange = false
      canExchange = _this.checkVipCard()
      if (canExchange) {
        return !canExchange
      }
      if (_this.data.cards.length > 0) {
        var count = _this.data.cards.filter(function (item) {
          return item.ID == _this.data.mallCard.CardTypeID
        }).length
        if (count > 0) canExchange = true
      } else canExchange = true
      if (!canExchange) {
        _this.showInvalidCardGrade()
      }
      return canExchange
    },
    checkVipCard: function () {
      var _this = this
      var canExchange = _this.data.giftInfo.IsNeedVIPCard && !_this.data.giftInfo.UserIsVipCard
      if (canExchange) {
        _this.showInvalidCardGrade()
      }
      return canExchange
    },
    /**
     * 自己兑换
     */
    click: function () {
      var _this = this
      if (!common.getAuthToken()) {
        let pageUrl = this.pageUrl
        common.goAuthPage(encodeURIComponent(pageUrl))
        //common.goAuthPage();
      }
      //检查卡等级
      if (!_this.checkCardGrade()) return false
      // 积分
      var checkBouns = Math.max(_this.data.mallCard.Bonus, _this.data.mallCard.CacheBonus)
      ///添加埋点
      try {
        //格式化埋点数据start
        var vip_condition = ''
        let mtlStr = ''
        if (_this.data.giftInfo.mtl.length > 0) {
          _this.data.giftInfo.mtl.forEach(function (item, index, array) {
            mtlStr += item.Name + '、'
          })
          mtlStr = mtlStr.substr(0, mtlStr.length - 1)
          vip_condition = vip_condition + mtlStr
        }
        if (_this.data.giftInfo.IsNeedVIPCard) {
          vip_condition = vip_condition + _this


            .data.giftInfo.VipCardName
        }
        common.saAddEventArg(
          `${JSON.stringify({
            eventKey: 39,
            eventData: {
              gift_name: _this.data.giftInfo.n,
              gift_points: _this.data.giftInfo.b,
              gift_money: _this.data.giftInfo.PayType == 1 ? _this.data.giftInfo.PayMoney : 0,
              gift_id: _this.data.giftInfo.id,
              sold_qty: _this.data.giftInfo.ec,
              vip_condition: vip_condition,
            },
          })}`
        )
      } catch (e) {
        console.log('构建埋点数据失败')
      }
      // 直接跳转至兑换页面
      common.goRoutePage(
        this.data.giftWebDomain + getApp().globalData.mallId + '/Exchange?gid=' + _this.options.gid + '&b=' + checkBouns,
        'navigateTo',
        false,
        true
      )
      return false
    },
    confirm: function () {
      this.setData({
        ispopshow: true,
      })
    },
    showCouponDetails: common.throttle(function () {
      this.setData({
        isShowDiscountMcComfirm: true,
      })
    }),
    hideDiscountMcComformModel: function () {
      this.setData({
        isShowDiscountMcComfirm: false,
      })
    },
    hideDiscountMcConModel: function () {
      this.setData({
        isShowMcComfirm: false,
      })
    },
    //点击分享操作
    shareThis: function () {
      this.setData({
        beginShare: true,
      })
    },
    //关闭分享
    closepal: function () {
      this.setData({
        beginShare: false,
      })
    },
    // <!-- icon-1 代 icon-2 折 icon-3 兑 icon-4 惠 icon-5 停 icon-7 入  -->
    getCouponTypeIcon: function (couponType) {
      switch (couponType) {
        case '代':
          return 'icon-1'
        case '折':
          return 'icon-2'
        case '兑':
          return 'icon-3'
        case '优':
          return 'icon-4'
        case '停':
          return 'icon-5'
        case '入':
          return 'icon-7'
        default:
          return 'icon-3'
      }
    },
    returnfunction: common.throttle(function () {
      this.setData({
        isComfirm: false,
      })
      common.goRoutePage(this.data.giftWebDomain + getApp().globalData.mallId)
    }),
    refreshfunction: common.throttle(function () {
      this.setData({
        isComfirm: false,
      })
      this.getGiftInfoDetail()
    }),
    confirmNotVipfunction: common.throttle(function () {
      this.setData({
        isNotVipConfirm: false,
      })
      common.goRoutePage(getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/center')
    }),
    cancelRefreshfunction: common.throttle(function () {
      this.setData({
        isRefreshComfirm: false,
        isArrivalNotice: false,
      })
    }),
    confirmRefreshfunction: common.throttle(function () {
      this.setData({
        isRefreshComfirm: false,
        isArrivalNotice: false,
      })
      this.getGiftInfoDetail()
    }),
    getShoplist: function (shoplistdic) {
      var shoplist = []
      if (shoplistdic == null) {
        return shoplist
      }
      for (let value of Object.values(shoplistdic)) {
        var valueItem = value.split('、')
        shoplist.push(...valueItem)
      }
      return shoplist
    },
    toggleDropDown() {
      this.setData({
        'giftInfo.closeDropdown': !this.data.giftInfo.closeDropdown,
      })
    },
  })
)

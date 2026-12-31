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
      paddingTop: getApp().globalData.statusBarHeight + 44,
      giftInfo: null, // 礼品详情数据
      cards: null,
      step: 1,
      coinName: '积分',
      shareData: {},
      memberRight: false, // 是否会员专享
      giftAPIDomain: `${getApp().globalData.domain}api/gift/`, // api域名
      giftWebDomain: `${getApp().globalData.domain}a/gift/`, // web域名
      couponIcon: '', // 投放券类型icon
      modal: null, // 弹框的数据
      ispopshow: true, // 是否显示弹框true表示不显示
      isShowDiscountMcComfirm: false,
      hideDiscountMcConModel: false,
      isShowMcComfirm: false,
      isGoodsComfirm: false,
      customdata: '',
      beginShare: false,
      isArrivalNotice: false, // 是否正在执行到货提醒的通知操作
      isComfirm: false, // 返回弹框
      isRefreshComfirm: false, // 刷新弹框
      isNotVipConfirm: false, // 开卡弹框
      Shoplist: [], // 适用商铺
      CouponInfo: null, // 券相关
      IsBonus: false, // 积分是否足够  true表示不足
      isLevel: false, // 是否显示会员优惠信息弹框
      nowSelectDiscountData: {}, // 选中的优惠
      discountData: [], // 等级优惠
      showName: '',
      isgreen: '',
      proportion: -1,
      subscribeMessageConfig: [
        {
          msgkey: 801,
          template: null,
        },
      ],
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.setData({
        signid: options.gid,
        isgreen: common.isNullOrEmpty(options.isgreen) ? '' : options.isgreen,
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      wx.hideShareMenu()
      this.getAmountExchangeRule()
    },

    async getAmountExchangeRule() {
      await getAmountExchangeRule({
        MallID: getApp().globalData.mallId,
      })
        .then(res => {
          if (res.m == 1 && res.d.bizCode == 1) {
            this.setData({
              proportion: res.d.data.Proportion,
            })
          }
          this.getGiftInfoDetail()
        })
        .catch(err => {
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
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {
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
    getGiftInfoDetail: function() {
      let _this = this
      let proportion = _this.data.proportion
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
        `${_this.data.giftAPIDomain}giftmanager/GetGiftInfoDetail`,
        postData,
        {
          successCallback: function(res) {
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
            // 分享相关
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
            // 券相关
            if (giftInfo.ExpressType != 1 && giftInfo.CRMGiftNoCoupon == 0 && !common.isNullOrEmpty(giftInfo.CouponList)) {
              let quanList = giftInfo.CouponList.map(item => {
                return {
                  ID: item.CardVoucherRealID,
                  showCustomText: true,
                  quanText: `X${item.Count || 1}`,
                }
              })
              _this.setData({
                customQuanData: {
                  quanList,
                  maxDisplay: 1,
                },
              })
            }
            // 会员兑换
            giftInfo.cardCondition = ''
            let cardData = []
            if (giftInfo.mtl && giftInfo.mtl.length > 0) {
              giftInfo.mtl.forEach(function(item, index, array) {
                giftInfo.cardCondition += `${item.Name}、`
                cardData.push({
                  ID: item.ID,
                  IsVipCard: item.IsVipCard,
                })
              })
            }
            if (giftInfo.vmtl && giftInfo.vmtl.length > 0) {
              giftInfo.vmtl.forEach(function(item, index, array) {
                giftInfo.cardCondition += `${item.Name}、`
                cardData.push({
                  ID: item.ID,
                  IsVipCard: item.IsVipCard,
                })
              })
            }
            giftInfo.cardCondition = giftInfo.cardCondition.substr(0, giftInfo.cardCondition.length - 1)
            // 优惠价
            giftInfo.discountPricesExplain = ''
            if (giftInfo.DiscountPrices != null) {
              if (cardData && cardData.length > 0) {
                // 排序
                giftInfo.DiscountPrices.sort((a, b) => {
                  var item1 = cardData.find(item => item.ID == a.ID && item.IsVipCard == a.IsVipCard)
                  var item2 = cardData.find(item => item.ID == b.ID && item.IsVipCard == b.IsVipCard)
                  return cardData.indexOf(item1) - cardData.indexOf(item2)
                })
              } else {
                var cardName = ['银卡', '金卡', '白金卡']
                giftInfo.DiscountPrices.sort((a, b) => {
                  var item1 = cardName.find(item => item == a.Name)
                  var item2 = cardName.find(item => item == b.Name)
                  return cardName.indexOf(item1) - cardName.indexOf(item2)
                })
              }

              console.log(giftInfo.DiscountPrices, 'giftInfo.DiscountPrices')
              giftInfo.DiscountPrices.forEach(function(item, index, array) {
                giftInfo.discountPricesExplain += `${item.Name}:${item.Bonus > 0 ? `${item.Bonus}积分` : ''}${
                  item.Bonus > 0 && giftInfo.PayType == 1 && item.Price > 0 ? '+' : ''
                }${giftInfo.PayType == 1 && item.Price > 0 ? (proportion > 0 ? `${(proportion * (item.Price * 1000)) / 1000}绿心` : `${item.Price}元`) : ''}；`
              })
              giftInfo.discountPricesExplain = giftInfo.discountPricesExplain.substr(0, giftInfo.discountPricesExplain.length - 1)
            }
            if (common.isNullOrEmpty(giftInfo.ExchangeStartTime) || common.isNullOrEmpty(giftInfo.ExchangeEndTime)) {
              giftInfo.ExchangeTime = `${common.dateFormat(giftInfo.OnlineTime, 'yyyy.MM.dd HH:mm')} - ${common.dateFormat(
                giftInfo.OfflineTime,
                'yyyy.MM.dd HH:mm',
              )}`
            } else {
              giftInfo.ExchangeStartTimeData = common.dateFormat(giftInfo.ExchangeStartTime, 'yyyy-MM-dd HH:mm')
              giftInfo.ExchangeTime = `${common.dateFormat(giftInfo.ExchangeStartTime, 'yyyy.MM.dd HH:mm')} - ${common.dateFormat(
                giftInfo.ExchangeEndTime,
                'yyyy.MM.dd HH:mm',
              )}`
            }
            giftInfo.ct = common.formatRichText(giftInfo.ct)

            giftInfo.DiscountPrice.Name = common.isNullOrEmpty(giftInfo.DiscountPrice.Name) ? '' : giftInfo.DiscountPrice.Name
            giftInfo.DiscountPrice.BonusOrg = giftInfo.DiscountPrice.Bonus
            giftInfo.DiscountPrice.Bonus = common.numSeparateFormat(giftInfo.DiscountPrice.Bonus)
            giftInfo.DiscountPrice.PriceOrg = giftInfo.DiscountPrice.Price
            giftInfo.DiscountPrice.Price =
              proportion > 0
                ? common.numSeparateFormat((giftInfo.DiscountPrice.Price * 1000 * proportion) / 1000)
                : common.numSeparateFormat(giftInfo.DiscountPrice.Price)
            if (!common.isNullOrEmpty(giftInfo.MarketPrice)) {
              giftInfo.MarketPrice = common.numSeparateFormat(giftInfo.MarketPrice)
            }
            giftInfo.IsShare ? wx.showShareMenu() : wx.hideShareMenu()
            _this.setData({
              giftInfo: giftInfo,
              coinName: coinName,
              memberRight: memberRight,
              shareData: shareData,
              cards: giftInfo.mtl,
              nowSelectDiscountData: giftInfo.DiscountPrice,
              couponIcon: common.isNullOrEmpty(giftInfo.cpt) ? '' : _this.getCouponTypeIcon(giftInfo.cpt.substring(0, 1)),
              Shoplist: _this.getShoplist(giftInfo.CouponShoplistdic),
            })

            if (giftInfo.DiscountPrices != null) {
              var data = giftInfo.DiscountPrices
              for (var i in data) {
                if (data[i].ID == giftInfo.DiscountPrice.ID) {
                  data[i].ischoosed = true
                } else {
                  data[i].ischoosed = false
                }
                data[i].url = `${_this.data.goPayVIP}?paymemberID=${data[i].ID}`
                data[i].BonusOrg = data[i].Bonus
                data[i].Bonus = common.numSeparateFormat(data[i].Bonus)
                data[i].PriceOrg = data[i].Price
                data[i].Price = proportion > 0 ? common.numSeparateFormat((data[i].Price * 1000 * proportion) / 1000) : common.numSeparateFormat(data[i].Price)
              }
              var showName = data.length > 0 ? _this.dealName(data[0].Name) : ''
              _this.setData({
                discountData: data,
                showName: showName,
              })
            }
            if (common.getAuthToken()) {
              _this.getMallCard()
            }
            // 地址管理
            if (giftInfo.ExpressType == 1) {
              _this.getDefaultShippingAddress()
            }
            _this.showInvalidCardGrade(false)
          },
          errorCallback: function(res) {
            wx.hideLoading()
            if (res.m == 320) {
              let pageUrl = this.pageUrl
              common.goAuthPage(pageUrl)
              // common.goAuthPage();
            }
            common.showToast(typeof res.e === 'undefined' ? '网络异常,请重试' : res.e)
          },
        },
        1,
      )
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
      common.invokeAPI(
        `${_this.data.giftAPIDomain}giftmanager/GetMallCard`,
        postData,
        {
          successCallback: function(res) {
            let data = res.d
            console.log(data.Bonus < _this.data.giftInfo.DiscountPrice.BonusOrg)
            _this.setData({
              mallCard: res.d,
              IsBonus: data.Bonus < _this.data.giftInfo.DiscountPrice.BonusOrg,
            })
            console.log(_this.data.IsBonus)
            // 检查卡等级是否符合
            _this.checkCardGrade()
          },
          errorCallback: function(res) {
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
              common.showToast(typeof res.e === 'undefined' ? '网络异常,请重试' : res.e)
            }
          },
        },
        1,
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
    /**
     * 等级不够的提示
     */
    showInvalidCardGrade: function(isShowMcComfirm) {
      let modalData = {}
      let mtlStr = ''
      if (this.data.giftInfo.mtl.length > 0) {
        this.data.giftInfo.mtl.forEach(function(item, index, array) {
          mtlStr += `${item.Name}、`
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
    arrivalNotice: common.throttle(function(evet) {
      let _this = this
      if (_this.data.isArrivalNotice) {
        return
      }
      if (!common.getAuthToken()) {
        let pageUrl = this.pageUrl
        common.goAuthPage(pageUrl)
        // common.goAuthPage();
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
    CancelGoodsModal: common.throttle(function() {
      this.setData({
        isGoodsComfirm: false,
        isArrivalNotice: false,
      })
    }),
    hideGoodsModel: common.throttle(function() {
      let _this = this,
        ia = _this.data.ia
      _this.setData({
        isGoodsComfirm: false,
      })
      _this.doArrivalNotice(ia, function() {
        let giftInfo = _this.data.giftInfo
        giftInfo.gds = _this.data.modal.gds
        _this.setData(
          {
            giftInfo: giftInfo,
          },
          function() {
            _this.setData({
              isArrivalNotice: false,
            })
          },
        )
        common.showToast(_this.data.modal.msg)
      })
    }),
    /**
     * 更改到货通知的数据
     */
    doArrivalNotice: async function(ia, callback) {
      console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', ia)
      if (ia == 1) {
        const AuthApplyId = await this.requestSubscribeMessageByMsgkey(801)
      }
      let _this = this
      let postData = {
        mid: getApp().globalData.mallId,
        gid: _this.options.gid,
        m: common.getUid(),
        ia: parseInt(ia),
      }
      common.invokeAPI(
        `${_this.data.giftAPIDomain}giftmanager/ArrivalNotice`,
        postData,
        {
          successCallback: function(res) {
            callback()
          },
          errorCallback: function(res) {
            let modal_info = {
              title: '提示',
              content: typeof res.e === 'undefined' ? '网络异常,请重试' : res.e,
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
        1,
      )
    },
    /**
     * 刷新默认地址
     */
    getDefaultShippingAddress: function() {
      let _this = this
      common.invokeAPI(
        `${_this.data.giftAPIDomain}giftmanager/GetDefaultShippingAddress`,
        {},
        {
          successCallback: function(res) {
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
          errorCallback: function(res) {
            if (res.m == 320) {
              let pageUrl = this.pageUrl
              common.goAuthPage(pageUrl)
              // common.goAuthPage();
            } else {
              common.showToast(typeof res.e === 'undefined' ? '网络异常,请重试' : res.e)
            }
          },
        },
        1,
      )
    },
    /**
     * 检查卡等级
     */
    checkCardGrade: function() {
      var _this = this
      var canExchange = false
      canExchange = _this.checkVipCard()
      if (canExchange) {
        return !canExchange
      }
      if (_this.data.cards.length > 0) {
        var count = _this.data.cards.filter(function(item) {
          return item.ID == _this.data.mallCard.CardTypeID
        }).length
        if (count > 0) canExchange = true
      } else canExchange = true
      if (!canExchange) {
        _this.showInvalidCardGrade()
      }
      return canExchange
    },
    checkVipCard: function() {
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
    click: function() {
      var _this = this
      if (!common.getAuthToken()) {
        let pageUrl = this.pageUrl
        common.goAuthPage(pageUrl)
        // common.goAuthPage();
      }
      // 检查卡等级
      if (!_this.checkCardGrade()) return false
      // 积分
      var checkBouns = Math.max(_this.data.mallCard.Bonus, _this.data.mallCard.CacheBonus)
      // /添加埋点
      try {
        // 格式化埋点数据start
        var vip_condition = ''
        let mtlStr = ''
        if (_this.data.giftInfo.mtl.length > 0) {
          _this.data.giftInfo.mtl.forEach(function(item, index, array) {
            mtlStr += `${item.Name}、`
          })
          mtlStr = mtlStr.substr(0, mtlStr.length - 1)
          vip_condition = vip_condition + mtlStr
        }
        if (_this.data.giftInfo.IsNeedVIPCard) {
          vip_condition = vip_condition + _this.data.giftInfo.VipCardName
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
          })}`,
        )
      } catch (e) {
        console.log('构建埋点数据失败')
      }
      // 直接跳转至兑换页面
      common.goRoutePage(
        `${this.data.giftWebDomain}${getApp().globalData.mallId}/Exchange?gid=${_this.options.gid}&b=${checkBouns}&did=${
          _this.data.nowSelectDiscountData.DiscountID
        }&isgreen=${this.data.isgreen}`,
        'navigateTo',
        false,
        true,
      )
      return false
    },
    confirm: function() {
      this.setData({
        ispopshow: true,
      })
    },
    showCouponDetails: common.throttle(function() {
      this.setData({
        isShowDiscountMcComfirm: true,
      })
    }),
    hideDiscountMcComformModel: function() {
      this.setData({
        isShowDiscountMcComfirm: false,
        isShowCouponDetailMore: false,
      })
    },
    hideDiscountMcConModel: function() {
      this.setData({
        isShowMcComfirm: false,
      })
    },
    // 点击分享操作
    shareThis: function() {
      this.setData({
        beginShare: true,
      })
    },
    // 关闭分享
    closepal: function() {
      this.setData({
        beginShare: false,
      })
    },
    // <!-- icon-1 代 icon-2 折 icon-3 兑 icon-4 惠 icon-5 停 icon-7 入  -->
    getCouponTypeIcon: function(couponType) {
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
    returnfunction: common.throttle(function() {
      this.setData({
        isComfirm: false,
      })
      common.goRoutePage(this.data.giftWebDomain + getApp().globalData.mallId)
    }),
    refreshfunction: common.throttle(function() {
      this.setData({
        isComfirm: false,
      })
      this.getGiftInfoDetail()
    }),
    confirmNotVipfunction: common.throttle(function() {
      this.setData({
        isNotVipConfirm: false,
      })
      common.goRoutePage(`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/center`)
    }),
    cancelRefreshfunction: common.throttle(function() {
      this.setData({
        isRefreshComfirm: false,
        isArrivalNotice: false,
      })
    }),
    confirmRefreshfunction: common.throttle(function() {
      this.setData({
        isRefreshComfirm: false,
        isArrivalNotice: false,
      })
      this.getGiftInfoDetail()
    }),
    getShoplist: function(shoplistdic) {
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
    toggleDropDown(e) {
      let i = e.currentTarget.dataset.index
      let arr = this.data.CouponInfo
      arr.forEach(function(item, index) {
        if (i == index) {
          item.closeDropdown = !item.closeDropdown
        } else {
          if (!item.closeDropdown && item.showtoggleBtn) {
            item.closeDropdown = true
          }
        }
      })
      this.setData({
        CouponInfo: arr,
      })
    },
    /**
     * 选中某一行优惠
     */
    chooseItem: function(e) {
      var self = this
      var itemindex = e.currentTarget.dataset.itemdata
      var choosedata = self.data.discountData[itemindex]
      // choosedata.Name = self.dealName(choosedata.Name);
      if (choosedata.IsOpen) {
        self.data.discountData.forEach(item => {
          if (choosedata.ID == item.ID) {
            item.ischoosed = true
          } else {
            item.ischoosed = false
          }
        })
        self.setData({
          nowSelectDiscountData: choosedata,
          discountData: self.data.discountData,
          isLevel: false,
          ['posterdata.Bonus']: choosedata.Bonus,
          ['posterdata.SkuPrice']: choosedata.Price,
        })
      }
    },
    // 优惠列表弹框
    levelpop: function() {
      if (this.data.discountData.length > 1) {
        this.setData({
          isLevel: !this.data.isLevel,
        })
      }
    },
    popmask: function() {
      this.setData({
        isLevel: false,
      })
    },
    dealName: function(name) {
      if (!common.isNullOrEmpty(name)) {
        name = name.substring(0, name.indexOf('('))
      }
      return name
    },
    // 切换查看收起优惠券
    showMoreCoupon() {
      const that = this
      const flag = this.data.isShowMoreCoupon
      this.setData({
        isShowMoreCoupon: !flag,
      })
      let result = this.data.CouponInfo
      result.forEach(function(item, index, arr) {
        if (item.JoinShopList.length > 1) {
          let firstOne = 0
          wx.createSelectorQuery()
            .select('#shopItem_0')
            .boundingClientRect(rect => {
              if (rect != null) {
                firstOne = rect.top
              }
            })
            .exec()
          wx.createSelectorQuery()
            .select(`#shopItem_${item.JoinShopList.length - 1}`)
            .boundingClientRect(rect => {
              if (rect != null) {
                if (rect.top - firstOne > 0) {
                  item.showtoggleBtn = true
                  item.closeDropdown = true
                  that.setData({
                    CouponInfo: arr,
                  })
                }
              }
            })
            .exec()
        } else {
          wx.createSelectorQuery()
            .select('#shopItem_0')
            .boundingClientRect(rect => {
              if (rect != null) {
                if (rect.height > 22) {
                  item.shopLengthMax = true
                } else {
                  item.shopLengthMax = false
                }

                that.setData({
                  CouponInfo: arr,
                })
              }
            })
            .exec()
        }
      })
    },
    showCouponDetail(e) {
      this.GetRuleTemplate(e.currentTarget.dataset.id)
      const index = e.currentTarget.dataset.index
      this.setData({
        isShowDiscountMcComfirm: true,
        couponDetail: this.data.CouponInfo[index],
      })
    },
    showCouponDetailMore() {
      this.setData({
        isShowCouponDetailMore: true,
      })
    },
    // 券详情
    GetRuleTemplate(id) {
      let _this = this
      let groupId = this.data.customQuanData.groupId
      let postData = {
        RuleID: id,
      }
      if (groupId && groupId > 0) {
        postData.GroupID = groupId
      } else {
        postData.MallID = getApp().globalData.mallId
      }
      common.invokeAPI(`${getApp().globalData.domain}a/coupon/API` + '/CouponRule/GetRuleTemplate', postData, {
        successCallback: res => {
          console.log('/CouponRule/GetRuleTemplate', res)
          if (res.d != null) {
            let list = res.d

            // 商户logo处理(用的logo在)
            list.LogoList = _this.GetLogo(list)
            // 使用时间段
            list.PartTimeList = list.PartTimeList || []
            list.DPTList = list.DPTList || []
            let resPartTime = _this.GetUseTimeObj(list.PartTimeList, list.DPTList)
            list.resPartTime = resPartTime

            list.JoinShopList = list.JoinShopList || []
            if (!common.isNullOrEmpty(list.JoinShopList)) {
              list.JoinShopList.forEach(function(item, index) {
                item.shopUrl = `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/shop/detail?id=${item.ID}`
              })
            }
            let joinMallList = list.JoinMallList
            if (!common.isNullOrEmpty(joinMallList)) {
              joinMallList.sort(function(a, b) {
                if (a.ID == getApp().globalData.mallId) {
                  return -1
                }
              })
              for (var i in joinMallList) {
                joinMallList[i].JoinShopList = []
                if (i == 0) {
                  joinMallList[i].firisOpen = true
                }
                for (var n in list.JoinShopList) {
                  if (joinMallList[i].ID == list.JoinShopList[n].MallID) {
                    joinMallList[i].JoinShopList.push(list.JoinShopList[n])
                  }
                }
              }
              for (var n in joinMallList) {
                // 将同一类型商户分类
                var map = {},
                  dest = []
                for (var i = 0; i < joinMallList[n].JoinShopList.length; i++) {
                  var ai = joinMallList[n].JoinShopList[i]
                  if (!map[ai.CommercialTypeID]) {
                    dest.push({
                      ID: ai.CommercialTypeID,
                      Name: ai.CommercialTypeName,
                      shopList: [ai],
                    })
                    map[ai.CommercialTypeID] = ai
                  } else {
                    for (var j = 0; j < dest.length; j++) {
                      var dj = dest[j]
                      if (dj.ID == ai.CommercialTypeID) {
                        dj.shopList.push(ai)
                        break
                      }
                    }
                  }
                }
                joinMallList[n].JoinShopList = dest
              }
              list.copyJoinShopList = joinMallList
            }

            list.iconName = this.getIconName(list.Type, true, list.PlatformType)
            list.TypeDesc = this.getIconName(list.Type, false, list.PlatformType)

            // 特定券类型添加描述字段
            let descObj = _this.GetRightDesc(list)
            list.isSupportMulti = descObj.isSupportMulti
            list.isShowRight = descObj.isShowRight
            list.text = descObj.text
            list.unit = descObj.unit
            list.toastType = 1
            // 备用字段
            list.RemarkList = _this.GetRemarkList(list)
            if (this.data.isnewToast) {
              this.triggerEvent('showQuanToast', list)
            } else {
              this.setData({
                _home_mDomain: home_mDomain,
                quanDetailData: list,
                hiddenDetailModal: false,
                scrollTop: 0,
              })
              // setTimeout(() => {
              this.initHeight()
              // },500)
              if (!common.isNullOrEmpty(list.copyJoinShopList)) {
                list.copyJoinShopList.forEach((item, index, arr) => {
                  if (item.JoinShopList && item.JoinShopList.length > 0) {
                    item.JoinShopList.forEach((item, index, arr) => {
                      if (item.shopList.length > 1) {
                        let firstOne = 0
                        let firstHeight = 0
                        wx.createSelectorQuery()
                          .in(_this)
                          .select(`#sbord_${item.shopList[0].ID}`)
                          .boundingClientRect(rect => {
                            if (rect != null) {
                              firstOne = rect.top
                              firstHeight = rect.height
                            }
                          })
                          .exec()

                        wx.createSelectorQuery()
                          .in(_this)
                          .select(`#sbord_${item.shopList[item.shopList.length - 1].ID}`)
                          .boundingClientRect(rect => {
                            if (rect != null) {
                              let maxH = 2 * firstHeight
                              item.isShow = rect.top - firstOne >= maxH
                            }
                            console.log('list.copyJoinShopList=', list.copyJoinShopList)
                            _this.setData({
                              'quanDetailData.copyJoinShopList': list.copyJoinShopList,
                            })
                          })
                          .exec()
                      }
                    })
                  }
                })
              }
            }
          }
        },
        errorCallback: function(res) {
          console.log('/CouponRule/GetRuleTemplate', res)
        },
      })
    },
  }),
)

const giftPageRefresh = require('../utils/pageRefresh')
const { formatNonZeroMoney } = require('../../../extra/extraUtils/money')
/// views/gift/detail/detail.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js');
const { getGiftIdentityStatus, hasGiftIdentityRequirement, canReceiveGift } = require('../utils/identity')


Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      giftInfo: null, //礼品详情数据
      currentSwiper: 0,
      autoplay: true, //是否自动切换
      interval: 2000, //切换间隔
      picList: [],
      cards: null,
      step: 1,
      coinName: '积分',
      shareData: {},
      memberRight: false, //是否会员专享
      giftAPIDomain: api.ApiRootUrl_Gift, //api域名
      giftWebDomain: getApp().globalData.domain + 'a/gift/', //web域名
      modal: null, //弹框的数据
      ispopshow: true, //是否显示弹框true表示不显示
      isShowDiscountMcComfirm: false,
      hideDiscountMcConModel: false,
      isShowMcComfirm: false,
      giftIdentityChecking: false,
      giftIdentityDenied: false,
      isGoodsComfirm: false,
      customdata: '',
      beginShare: false,
      isArrivalNotice: false, //是否正在执行到货提醒的通知操作
      isComfirm: false, //返回弹框
      isRefreshComfirm: false, //刷新弹框
      isNotVipConfirm: false, //开卡弹框
      customQuanData: {}, //券组件数据
      isLevel: false, //优惠列表弹框
      memerPlusData: {}, //付费会员包含名字是否是付费会员等
      discountData: [], //等级优惠
      goPayVIP: '', //付费会员页面
      nowSelectDiscountData: {}, //选中的优惠
      showName: '',
      isShare: false,
      detailRemainingText: '',
      detailExchangePeriod: '',
      detailBonusInsufficient: false,
      couponDetailOpen: false,
      posterdata: {},
      subscribeMessageConfig: [
        {
          msgkey: 801, // key值根据msg.js中的来
          template: null,
        },
      ],
      isShowPics: false,
      checkToken: '',
      dateNow: 0, //服务器当前时间
      timeDiff: 0, //服务器当前时间与手机当前时间差
      intervalStarted: false, //定时器是否开启
      setTimeInterval: "",
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      // 直接打开分享路径时也补齐业务地址，供登录后回到同一礼品。
      this.pageUrl = this.pageUrl || this.domain + 'a/gift/' + getApp().globalData.mallId + '/detail?gid=' + encodeURIComponent(options.gid)
      this.shareUrl = common.getShareUrl(this.pageUrl)
      this.setData({
        signid: options.gid,
        coinName: getApp().globalData.jifen,
        jifen: getApp().globalData.jifen,
        goPayVIP: this.domain + 'a/vip/' + getApp().globalData.mallId + '/order/confirm',
      })
    },

    //优惠列表弹框
    levelpop: function () {
      if (this.data.discountData.length > 1) {
        this.setData({
          isLevel: !this.data.isLevel,
        })
      }
    },
    popmask: function () {
      this.setData({
        isLevel: false,
      })
    },
    updateDetailPresentation() {
      const gift = this.data.giftInfo
      if (!gift) return
      const remainingTo = this.data.dateNow < gift.startTime ? gift.startTime : gift.endTime
      const remainingMinutes = Math.ceil((remainingTo - this.data.dateNow) / 60000)
      let remainingText = ''
      if (gift.IsShowCountdown && Number.isFinite(remainingMinutes) && remainingMinutes > 0) {
        const days = Math.floor(remainingMinutes / 1440)
        const hours = Math.floor(remainingMinutes / 60)
        const duration = days > 0 ? `${days}天` : hours > 0 ? `${hours}小时` : `${remainingMinutes}分钟`
        remainingText = `${this.data.dateNow < gift.startTime ? '距离开始时间' : '距离结束时间'} ${duration}`
      }
      const card = this.data.mallCard
      const formatExchangeDate = value => {
        const match = /^(\d{4})[-/](\d{1,2})[-/](\d{1,2})(?:[ T]|$)/.exec(String(value || ''))
        return match ? `${match[1]}年${Number(match[2])}月${Number(match[3])}日` : ''
      }
      const exchangeStart = formatExchangeDate(gift.ExchangeStartTime)
      const exchangeEnd = formatExchangeDate(gift.ExchangeEndTime)
      const required = Number(this.data.nowSelectDiscountData.BonusOrg)
      const balance = card ? Math.max(Number(card.Bonus), Number(card.CacheBonus == null ? card.Bonus : card.CacheBonus)) : NaN
      this.setData({
        detailRemainingText: remainingText,
        detailExchangePeriod: exchangeStart && exchangeEnd ? `${exchangeStart} - ${exchangeEnd}` : '',
        detailBonusInsufficient: Number.isFinite(balance) && Number.isFinite(required) && required > balance,
      })
    },
    onCouponDetailVisibility(e) {
      this.setData({ couponDetailOpen: e.detail.open })
    },
    /**
     * 处理头图轮播图的加载
     */
    handloadImage(e) {
      this.setData({
        isShowPics: true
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
      this.cancelGiftIdentityCheck()
      this.setData({ giftIdentityDenied: false })
      // Figma 6206:122189: the gift module requires a signed-in user.
      if (!common.isLogin()) {
        common.goAuthPage(this.pageUrl)
        return
      }
      if (giftPageRefresh.shouldRefresh(this)) {
        this.getGiftInfoDetail()
      } else if (this.data.giftInfo && this.data.giftInfo.startTime) {
        this.setData({ dateNow: Date.now() - this.data.timeDiff })
        this.updateDetailPresentation()
        this.countDown()
        this.handleInterval()
      }
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {
      this.cancelGiftIdentityCheck()
      this.setData({
        intervalStarted: false,
      })
      clearInterval(this.data.setTimeInterval);
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      this.cancelGiftIdentityCheck()
      this.setData({
        intervalStarted: false
      })
      clearInterval(this.data.setTimeInterval);
    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () { },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () { },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      this.closepal();
      let _this = this
      let shareUrl = _this.shareUrl
      return {
        title: _this.data.shareData.Title,
        path: shareUrl, // "/views/gift/detail/detail?gid=" + _this.options.gid + "&mallId=" + getApp().globalData.mallId,
        imageUrl: _this.data.shareData.Picture,
      }
    },
    onShareTimeline: function () {
      return {
        title: this.data.shareData.Title,
        query: 'gid=' + this.data.signid + '&changeMid=' + getApp().globalData.mallId + "&pageUrl=" + encodeURIComponent(this.pageUrl)
      }
    },

    /**
     * 获取礼品详情
     */
    getGiftInfoDetail: function () {
      let _this = this
      this.setData({
        checkToken: common.getAuthToken(),
        mallCard: null,
        detailBonusInsufficient: false,
      })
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
        postData, {
        successCallback: function (res) {
          wx.hideLoading()
          let giftInfo = res.d
          //新版礼品详情，头图可以轮播
          var photos = []
          _this.setData({
            picList: []
          })
          let posterGoodsImg = giftInfo.p
          if (giftInfo.Photos && giftInfo.Photos.length > 0) {
            posterGoodsImg = giftInfo.Photos[0]
            giftInfo.Photos.map(function (item) {
              photos.push({
                src: common.formatImgUrl(item, 750, 0, 3, 80, 'jpg'),
              })
            })
          } else {
            photos.push({
              src: common.formatImgUrl(giftInfo.p, 750, 0, 3, 80, 'jpg'),
            })
          }

          if ( giftInfo.ShareContent?.Photo ) {
            posterGoodsImg = giftInfo.ShareContent?.Photo
          }

          _this.setData({
            picList: photos,
            interval: giftInfo.WheelPlantingRate <= 0 ? 5000 : giftInfo.WheelPlantingRate * 1000,
            autoplay: giftInfo.IsWheelPlanting,
          })
          // picList = photos;
          //giftInfo.p = common.formatImgUrl(giftInfo.p, 750, 320, 4);
          let coinName = res.d.cn
          let memberCount = giftInfo.mtl.length
          let memberRight = false
          if (memberCount > 0 || giftInfo.IsNeedVIPCard) {
            memberRight = true
          }
          //分享相关
          let shareData = {
            Picture: common.formatImgUrl(giftInfo.p, 500, 400, 1, 80, 'jpg'),
            Title: giftInfo.n,
            Content: '',
          }
          if (
            res.d.ShareContent != null &&
            !common.isNullOrEmpty(res.d.ShareContent.Title)
          ) {
            shareData.Title = res.d.ShareContent.Title
          }
          if (
            res.d.ShareContent != null &&
            !common.isNullOrEmpty(res.d.ShareContent.Photo)
          ) {
            shareData.Picture = common.formatImgUrl(res.d.ShareContent.Photo, 300, 240, 1, 80, "jpg")
          }
          if (
            res.d.ShareContent != null &&
            !common.isNullOrEmpty(res.d.ShareContent.Content)
          ) {
            shareData.Content = res.d.ShareContent.Content
          }
          if (giftInfo.CouponList && giftInfo.CouponList.length > 0) {
            let quanList = giftInfo.CouponList.map(item => {
              return {
                ID: item.CardVoucherRealID,
                showCustomText: true,
                quanText: `X${item.Count || 1}`,
              }
            })
            _this.setData({
              customQuanData: {
                maxDisplay: 2, //最大展示条数
                quanList,
              },
            })
          } else {
            _this.setData({ customQuanData: {} })
          }
          giftInfo.DiscountPrice.Name = common.isNullOrEmpty(giftInfo.DiscountPrice.Name) ? '' : giftInfo.DiscountPrice.Name;
          giftInfo.DiscountPrice.BonusOrg = giftInfo.DiscountPrice.Bonus;
          giftInfo.DiscountPrice.Bonus = common.numSeparateFormat(giftInfo.DiscountPrice.Bonus);
          giftInfo.DiscountPrice.PriceOrg = giftInfo.DiscountPrice.Price;
          giftInfo.DiscountPrice.Price = common.numSeparateFormat(formatNonZeroMoney(giftInfo.DiscountPrice.Price));
          if (!common.isNullOrEmpty(giftInfo.MarketPrice)) {
            giftInfo.MarketPrice = common.numSeparateFormat(formatNonZeroMoney(giftInfo.MarketPrice));
          }
          if (giftInfo.DiscountPrices != null) {
            var data = giftInfo.DiscountPrices
            for (var i in data) {
              data[i].ischoosed = data[i].ID == giftInfo.DiscountPrice.ID
              data[i].url = _this.data.goPayVIP + '?paymemberID=' + data[i].ID;
              data[i].BonusOrg = data[i].Bonus;
              data[i].Bonus = common.numSeparateFormat(data[i].Bonus);
              data[i].PriceOrg = data[i].Price;
              data[i].Price = common.numSeparateFormat(formatNonZeroMoney(data[i].Price));
            }
            var showName = data.length > 0 ? _this.dealName(data[0].Name) : ''
            _this.setData({
              discountData: data,
              showName: showName,
            })
          }
          let miniurl = '/' + getApp().globalData.mallId + '/gift/det?gid=' + _this.data.signid;
          giftInfo.IsShare ? wx.showShareMenu() : wx.hideShareMenu()
          giftInfo.startTime = new Date(giftInfo.ExchangeStartTime.replace(/-/g, "/")).getTime()
          giftInfo.endTime = new Date(giftInfo.ExchangeEndTime.replace(/-/g, "/")).getTime()
          let dateNow = new Date(giftInfo.CurrentTime.replace(/-/g, "/")).getTime()
          let timeDiff = Date.now() - dateNow;
          wx.getImageInfo({
            src: common.formatImgUrl(posterGoodsImg, null, null, 0, 80, 'jpg'),
            success(res) {
              let w = res.width
              let h = res.height
              let goodsImg = common.formatImgUrl(posterGoodsImg, 686, 382, 1, 80, 'jpg')
              let isSquareGoodsImg = false
              if(w == h || w < h) {
                //如果是方形图或者高度大于宽度裁剪为方图
                goodsImg = common.formatImgUrl(posterGoodsImg, 686, 686, 1, 80, 'jpg')
                isSquareGoodsImg = true
              }
              _this.setData({
                posterdata: {
                  Bonus: giftInfo.DiscountPrice.Bonus,
                  SkuPrice: giftInfo.DiscountPrice.Price,
                  MarketPrice: giftInfo.MarketPrice,
                  Name: shareData.Title,//商品名称
                  miniQrcode: api.ApiRootUrl_LiteApp + 'WxMiniAppCode/GetWxaShortCodeV2?appId=' + getApp().globalData.appId + '&path=' + encodeURIComponent(miniurl) + "&mallId=" + getApp().globalData.mallId, //分享链接地址
                  goodsImg,//商品图片
                  isSquareGoodsImg, // 分享海报图片是否是方形
                },
              })
            }
          })
          _this.setData({
            giftInfo: giftInfo,
            isShare: giftInfo.IsShare,
            coinName: coinName,
            memberRight: memberRight,
            shareData: shareData,
            cards: giftInfo.mtl,
            nowSelectDiscountData: giftInfo.DiscountPrice,
            dateNow,
            timeDiff
          })
          // 兑换期使用接口起止日期。
          _this.updateDetailPresentation()
          if (common.getAuthToken()) {
            _this.getMallCard()
          }

          // 地址管理
          if (giftInfo.ExpressType == 1) {
            _this.getDefaultShippingAddress()
          }
        },
        errorCallback: function (res) {
          wx.hideLoading()
          if (res.m == 320) {
            let pageUrl = _this.pageUrl
            common.goAuthPage(pageUrl)
            //common.goAuthPage();
          }
          if (res.m == -1000) {
            _this.setData({
              serviceGiftContent: res.e,
              isServiceGift: true
            })
            return
          }
          common.showToast(
            typeof res.e == 'undefined' ? '网络异常,请重试' : res.e
          )
        },
      },
        1
      )
    },
    //处理定时器
    handleInterval: function () {
      if (!this.data.giftInfo) {
        return;
      }
      if (this.data.intervalStarted) {
        return;
      }
      this.setData({
        intervalStarted: true,
      });
      //todo 开启定时器
      this.timeInterval();
    },
    timeInterval: function () {
      var self = this;
      var setTimeInterval = setInterval(function () {
        self.countDown();
      }, 1000);
      self.setData({
        setTimeInterval: setTimeInterval
      });
    },
    wen: function (leftTime) {
      let s = leftTime % 60;
      let m = parseInt(leftTime / 60 % 60);
      let h = parseInt(leftTime / 3600 % 24);

      let ss = s < 10 ? ('0' + s) : s;
      let mm = m < 10 ? ('0' + m) : m;
      let hh = h < 10 ? ('0' + h) : h;

      let time = {
        hour: hh,
        minute: mm,
        second: ss
      };

      return time;
    },
    countDown: function () {
      let giftInfo = this.data.giftInfo;
      let dateNow = this.data.dateNow;
      if (!giftInfo)
        return;
      if (dateNow < giftInfo.startTime) { //未开始
        var leftTime = parseInt((giftInfo.startTime - dateNow) / 1000);
        var day = parseInt(leftTime / 3600 / 24);
        if (day == 0) { //开始倒计时
          giftInfo.time = this.wen(leftTime);
        }
        giftInfo.day = day;
      } else if (dateNow < giftInfo.endTime) { //进行中
        var endTime = parseInt((giftInfo.endTime - dateNow) / 1000);
        var endday = parseInt(endTime / 3600 / 24);
        if (endday == 0) { //开始倒计时
          giftInfo.time = this.wen(endTime);
        }
        giftInfo.endday = endday;
      }
      dateNow += 1000;
      this.setData({
        giftInfo,
        dateNow
      });
    },
    serGiftConfirm: function () {
      wx.navigateBack({
        delta: 1
      })
    },
    // 付费会员名字处理
    dealName: function (name) {
      if (!common.isNullOrEmpty(name)) {
        name = name.substring(0, name.indexOf('('))
      }
      return name
    },
    // },

    /**
     * 选中某一行优惠
     */
    chooseItem: function (e) {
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
          [`posterdata.Bonus`]: choosedata.Bonus,
          [`posterdata.SkuPrice`]: choosedata.Price,
        })
        self.updateDetailPresentation()
      }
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
      });
      common.invokeAPI(_this.data.giftAPIDomain + 'giftmanager/GetMallCard', postData, {
        successCallback: function (res) {
          wx.hideLoading();
          _this.setData({
            mallCard: res.d,
          })
          _this.updateDetailPresentation()
          // _this.getMemberPlusCard();//是否开通付费会员
          // 保留原有会员等级校验及提示时机。
          _this.checkCardGrade()
        },
        errorCallback: function (res) {
          wx.hideLoading();
          _this.setData({
            mallCard: res.d,
          })
          if (res.m == -909) {
            // 超时
            let modal_info = {
              title: '系统服务繁忙',
              content: getApp().globalData.jifen + '兑换服务繁忙（CRM），请稍后重试',
              cancel: 'returnfunction',
              confirm: 'refreshfunction',
              confirmText: '点击重试',
              cancelText: '返回',
            }
            _this.setData({
              isComfirm: true,
              modal: modal_info,
            })
          } else if (res.e == '未开通线上会员卡或已冻结') {
            _this.notVip()
          } else {
            common.showToast(
              typeof res.e == 'undefined' ? '网络异常,请重试' : res.e
            )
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
    showInvalidCardGrade: function () {
      let modalData = {}
      let mtlStr = ''
      if (this.data.giftInfo.mtl.length > 0) {
        this.data.giftInfo.mtl.forEach(function (item, index, array) {
          mtlStr += item.Name + ','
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
        isShowMcComfirm: true,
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
        let pageUrl = _this.pageUrl
        common.goAuthPage(pageUrl)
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
        _this.setData({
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
    async doArrivalNotice(ia, callback) {
      let _this = this
      let postData = {}
      if (ia == 1) {
        const AuthApplyId = await this.requestSubscribeMessageByMsgkey(801)
        postData = {
          mid: getApp().globalData.mallId,
          gid: _this.options.gid,
          m: common.getUid(),
          ia: parseInt(ia),
          AuthApplyId
        }
      } else {
        postData = {
          mid: getApp().globalData.mallId,
          gid: _this.options.gid,
          m: common.getUid(),
          ia: parseInt(ia)
        }
      }
      common.invokeAPI(
        _this.data.giftAPIDomain + 'giftmanager/ArrivalNotice',
        postData, {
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
        _this.data.giftAPIDomain + 'giftmanager/GetDefaultShippingAddress', {}, {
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
              },
            })
          }
        },
        errorCallback: function (res) {
          if (res.m == 320) {
            let pageUrl = _this.pageUrl
            common.goAuthPage(pageUrl)
            //common.goAuthPage();
          } else {
            common.showToast(
              typeof res.e == 'undefined' ? '网络异常,请重试' : res.e
            )
          }
        },
      },
        1
      )
    },
    /**
     * 沿用积分换礼的会员身份／卡级校验。
     * CanExchange 为礼品接口返回的当前会员资格结果。
     */
    checkCardGrade: function () {
      return this.checkVipCard()
    },
    checkVipCard: function () {
      const canExchange = this.data.giftInfo.CanExchange
      if (!canExchange) {
        this.showInvalidCardGrade()
      }
      return canExchange
    },
    checkForExchangeGift: function () {
      return new Promise((resolve, rejected) => {
        let postData = {
          "MallID": getApp().globalData.mallId, //商场ID 
          "GID": this.options.gid,//礼品ID
          "UID": common.getUid(),//用户ID
        }
        common.invokeAPI(
          this.data.giftAPIDomain + 'giftmanager/CheckForExchangeGift',
          postData, {
          successCallback: function (res) {
            if (res.m == 1) {
              let m = res.m
              resolve({ m })
            } else {
              wx.showToast({
                icon: 'none',
                duration: 2000,
                title: res.e ? res.e : res.errMsg
              })
              try {
                rejected(res)
              } catch (res) {
                // 忽略此处异常，继续后续流程
              }
            }
          },
          errorCallback: function (res) {
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg
            })
            rejected(res)
          }
        }
        )
      })
    },
    /**
     * 自己兑换
     */
    click: async function () {
      if (this.data.giftIdentityChecking) return
      var _this = this
      if (!common.getAuthToken() || this.data.checkToken != common.getAuthToken()) {
        let pageUrl = _this.pageUrl
        common.goAuthPage(pageUrl)
        return
        //common.goAuthPage();
      }
      //检查卡等级
      if (!_this.checkCardGrade()) return false
      if (!this.data.giftInfo.NewPeopleCanBuy) {
        this.setData({
          modal: {
            title: '提示',
            mallCardType: '抱歉，本礼品仅限新注册会员可购买',
          },
          isShowMcComfirm: true,
        })
        return
      }
      const requestId = this._giftIdentityRequestId = (this._giftIdentityRequestId || 0) + 1
      const token = common.getAuthToken()
      const mallId = getApp().globalData.mallId
      const isCurrent = () => requestId === this._giftIdentityRequestId
        && token === common.getAuthToken() && mallId === getApp().globalData.mallId
      if (hasGiftIdentityRequirement(this.data.giftInfo.Labels)) {
        this.setData({ giftIdentityChecking: true, giftIdentityDenied: false })
        wx.showLoading({ title: '身份校验中', mask: true })
        try {
          const identity = await getGiftIdentityStatus()
          if (!isCurrent()) return
          if (!canReceiveGift(this.data.giftInfo.Labels, identity)) {
            this.setData({ giftIdentityDenied: true })
            return
          }
        } catch (err) {
          if (isCurrent()) common.showToast(err && err.e ? err.e : '身份查询失败，请重试')
          return
        } finally {
          if (requestId === this._giftIdentityRequestId) {
            wx.hideLoading()
            this.setData({ giftIdentityChecking: false })
          }
        }
      }
      if (!isCurrent()) return
      // 直接跳转至兑换页面
      this.checkForExchangeGift().then((res) => {
        if (!isCurrent()) return
        if (res.m == 1) {
          var url = this.data.giftWebDomain + getApp().globalData.mallId + '/Exchange?gid=' + _this.options.gid
          if (_this.data.nowSelectDiscountData.DiscountID != 0 && !common.isNullOrEmpty(_this.data.nowSelectDiscountData.DiscountID)) {
            url += '&did=' + _this.data.nowSelectDiscountData.DiscountID
          }
          common.goRoutePage(url, 'navigateTo', false, true)
        }
      }).catch(() => {
        // 下单预校验失败时，checkForExchangeGift 已展示接口提示。
      })

      return false
    },
    cancelGiftIdentityCheck: function () {
      this._giftIdentityRequestId = (this._giftIdentityRequestId || 0) + 1
      if (this.data.giftIdentityChecking) wx.hideLoading()
      this.setData({ giftIdentityChecking: false })
    },
    closeGiftIdentityDenied: function () {
      this.setData({ giftIdentityDenied: false })
    },
    confirm: function () {
      this.setData({
        ispopshow: true,
      })
    },
    blockMemberModalTouch: function () {},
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
      common.goRoutePage(getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/obc?' + 'redirectUrl=' + encodeURIComponent(this.pageUrl)
      )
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
    //  banner切换
    swiperChange: function (e) {
      this.setData({
        currentSwiper: e.detail.current,
      })
    },
  })
)

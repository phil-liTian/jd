/// views/gift/detail/detail.js
import { getAmountExchangeRule } from '../../../extra/apis/greenEnergy/greenEnergy'
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js');
const extraCommon = require('../../../extra/utilsv3/common.js');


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
      isGoodsComfirm: false,
      customdata: '',
      beginShare: false,
      isArrivalNotice: false, //是否正在执行到货提醒的通知操作
      isComfirm: false, //返回弹框
      isRefreshComfirm: false, //刷新弹框
      isNotVipConfirm: false, //开卡弹框
      customQuanData: {}, //券组件数据
      CouponInfo: null, //券信息（包含适用店铺）
      isLevel: false, //优惠列表弹框
      memerPlusData: {}, //付费会员包含名字是否是付费会员等
      discountData: [], //等级优惠
      goPayVIP: '', //付费会员页面
      nowSelectDiscountData: {}, //选中的优惠
      showName: '',
      isgreen: '',
      proportion: -1,
      isShare: false,
      IsBonus: false, // 积分是否足够  true表示不足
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
      showEllipsis: false, //是否显示店铺列表省略号
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      // 根据平台设置底部安全边距
      const app = getApp();
      let payFooterPaddingBottom = '45rpx';
      if (app.globalData.isIos) {
        payFooterPaddingBottom = 'calc(50rpx)';
      }
      this.setData({
        signid: options.gid,
        isgreen: common.isNullOrEmpty(options.isgreen) ? '' : options.isgreen,
        coinName: getApp().globalData.jifen,
        jifen: getApp().globalData.jifen,
        goPayVIP: this.domain + 'a/vip/' + getApp().globalData.mallId + '/order/confirm',
        payFooterPaddingBottom,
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
    /**
     * 处理头图轮播图的加载
     */
    handloadImage(e) {
      const { height, width } = e.detail
      const { index } = e.currentTarget.dataset
      this.setData({
        [`picList[${index}].width`]: 750,
        [`picList[${index}].height`]: height * (750 / width),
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
    onHide: function () {
      this.setData({
        intervalStarted: false,
      })
      clearInterval(this.data.setTimeInterval);
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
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
      let proportion = _this.data.proportion
      this.setData({
        checkToken: common.getAuthToken()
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
          }
          giftInfo.DiscountPrice.Name = common.isNullOrEmpty(giftInfo.DiscountPrice.Name) ? '' : giftInfo.DiscountPrice.Name;
          giftInfo.DiscountPrice.BonusOrg = giftInfo.DiscountPrice.Bonus;
          giftInfo.DiscountPrice.Bonus = common.numSeparateFormat(giftInfo.DiscountPrice.Bonus);
          giftInfo.DiscountPrice.PriceOrg = giftInfo.DiscountPrice.Price;
          giftInfo.DiscountPrice.Price = proportion > 0
            ? common.numSeparateFormat((giftInfo.DiscountPrice.Price * 1000 * proportion) / 1000)
            : common.numSeparateFormat(giftInfo.DiscountPrice.Price);
          if (!common.isNullOrEmpty(giftInfo.MarketPrice)) {
            giftInfo.MarketPrice = common.numSeparateFormat(giftInfo.MarketPrice);
          }
          if (giftInfo.DiscountPrices != null) {
            var data = giftInfo.DiscountPrices
            for (var i in data) {
              data[i].ischoosed = data[i].ID == giftInfo.DiscountPrice.ID
              data[i].url = _this.data.goPayVIP + '?paymemberID=' + data[i].ID;
              data[i].BonusOrg = data[i].Bonus;
              data[i].Bonus = common.numSeparateFormat(data[i].Bonus);
              data[i].PriceOrg = data[i].Price;
              data[i].Price = proportion > 0
                ? common.numSeparateFormat((data[i].Price * 1000 * proportion) / 1000)
                : common.numSeparateFormat(data[i].Price);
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
              console.log(res.width)
              console.log(res.height)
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
          giftInfo.Labels = _this._formatLabels(giftInfo.Labels);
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
          if (giftInfo.IsShowCountdown) {
            _this.handleInterval()
          }
          if (common.getAuthToken()) {
            _this.getMallCard()
          }

          // 地址管理
          if (giftInfo.ExpressType == 1) {
            _this.getDefaultShippingAddress()
          }

          // 获取适用店铺信息
          if (giftInfo.ExpressType != 1 && giftInfo.CRMGiftNoCoupon == 0 && !common.isNullOrEmpty(giftInfo.CardVoucherRealID)) {
            _this.GetRuleByPutIDs([giftInfo.CardVoucherRealID])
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

    /**
     * 获取券规则信息（包含适用店铺）
     */
    GetRuleByPutIDs: function (putIDs) {
      let _this = this
      let postData = {
        PICMIDList: putIDs,
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(_this.domain + 'a/coupon/api/CouponRule/GetRuleByPutIDs', postData, {
        successCallback: function (res) {
          try {
            if (res.d && res.d.length > 0 && res.d[0].JoinShopList && res.d[0].JoinShopList.length > 0) {
              var shopList = res.d[0].JoinShopList;
              // 先渲染所有标签，DOM 完成后检查是否溢出
              res.d[0].ShowShopList = shopList;
              _this.setData({ CouponInfo: res.d, showEllipsis: false }, function () {
                _this.checkStoreListOverflow();
              });
              return;
            }
            _this.setData({ CouponInfo: res.d })
          } catch (e) {
            _this.setData({ CouponInfo: res.d })
          }
        },
        errorCallback: function (res) { },
      })
    },

    // 检查店铺列表是否溢出
    checkStoreListOverflow: function () {
      var _this = this;
      var query = wx.createSelectorQuery();
      // 查询容器宽度
      query.select('.coupon-use-store-list-wrap').boundingClientRect();
      // 查询所有标签
      query.selectAll('.coupon-use-store-list').boundingClientRect();
      query.exec(function (res) {
        if (!res || !res[0] || !res[1]) return;
        var containerWidth = res[0].width;
        var tags = res[1];
        var shopList = _this.data.CouponInfo[0].ShowShopList;
        // 省略号宽度（实测36.15px），标签 margin-right（16rpx转px）
        var ellipsisWidth = 36.15;
        var marginRight = 16 * (wx.getSystemInfoSync().windowWidth / 750);
        // 遍历标签，计算累计宽度
        var showList = [];
        var totalWidth = 0;
        var hasOverflow = false;
        for (var i = 0; i < shopList.length; i++) {
          if (i >= tags.length) break;
          // 标签实际占用宽度 = 自身宽度 + margin-right
          var tagWidth = tags[i].width + marginRight;
          // 如果加上当前标签会超出容器（预留省略号空间），则标记溢出
          if (totalWidth + tagWidth > containerWidth - (ellipsisWidth + marginRight)) {
            hasOverflow = true;
            break;
          }
          totalWidth += tagWidth;
          showList.push(shopList[i]);
        }
        // 只有溢出时才更新显示列表并显示省略号
        if (hasOverflow && showList.length < shopList.length) {
          var couponInfo = _this.data.CouponInfo;
          couponInfo[0].ShowShopList = showList;
          _this.setData({ CouponInfo: couponInfo, showEllipsis: true });
        } else {
          _this.setData({ showEllipsis: false });
        }
      });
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
          let data = res.d
          _this.setData({
            mallCard: data,
            IsBonus: data.Bonus < _this.data.giftInfo.DiscountPrice.BonusOrg,
          })
          // _this.getMemberPlusCard();//是否开通付费会员
          //检查卡等级是否符合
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
                console.log(res.data)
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
     * 检查卡等级
     */
    checkCardGrade: function () {
      var _this = this
      var canExchange = false
      canExchange = _this.checkVipCard()
      // if (canExchange) {
      //   return !canExchange;
      // }
      // if (_this.data.cards.length > 0) {
      //   var count = _this.data.cards.filter(function(item) {
      //     return item.ID == _this.data.mallCard.CardTypeID
      //   }).length;
      //   if (count > 0)
      //     canExchange = true;
      // } else
      //   canExchange = true;
      // if (!canExchange) {
      //   _this.showInvalidCardGrade();
      // }
      return canExchange
    },
    checkVipCard: function () {
      var _this = this
      var canExchange = _this.data.giftInfo.CanExchange //_this.data.giftInfo.IsNeedVIPCard && !_this.data.giftInfo.UserIsVipCard;
      if (!canExchange) {
        _this.showInvalidCardGrade()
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
                console.log(res + "ressssss");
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
    click: function () {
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
        common.showToast("抱歉，本礼品仅限新注册会员可购买");
        return
      }
      // 积分
      // var checkBouns = Math.max(
      //   _this.data.mallCard.Bonus,
      //   _this.data.mallCard.CacheBonus
      // )
      // 直接跳转至兑换页面
      this.checkForExchangeGift().then((res) => {
        if (res.m == 1) {
          var url = this.data.giftWebDomain + getApp().globalData.mallId + '/Exchange?gid=' + _this.options.gid
          if (_this.data.nowSelectDiscountData.DiscountID != 0 && !common.isNullOrEmpty(_this.data.nowSelectDiscountData.DiscountID)) {
            url += '&did=' + _this.data.nowSelectDiscountData.DiscountID
          }
          url += '&isgreen=' + this.data.isgreen
          common.goRoutePage(url, 'navigateTo', false, true)
        }
      })

      return false
    },
    confirm: function () {
      this.setData({
        ispopshow: true,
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

    // 格式化 Labels(与 activity-item / gift-waterfall 规则一致)
    // 命中特殊前缀(业主/办公/黑金/白金/金卡)的标签显示图标,不参与 3 色循环;
    // 其余普通标签按从左到右的顺序独立做 3 色循环(F7BF89 / F7D0A9 / FEE8D3)
    // @returns {Array<{text:string, icon:string, typeIndex:number}>}
    _formatLabels: function (labels) {
      return extraCommon.formatLabels(labels);
    },

  })
)
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
var $Domain_custom_WebSite = getApp().globalData.domain + 'a/custom/'
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      giftInfo: null, //礼品详情数据
      autoplay: true, //是否自动切换
      picList: [],
      currentIndex: 0,
      coinName: '积分',
      bonus: '',
      giftAPIDomain: api.ApiRootUrl_Gift, //api域名
      giftWebDomain: getApp().globalData.domain + 'a/gift/', //web域名
      isLogin: true, //表示是否登录
      beginShare: false,
      shareData: {},
      posterdata: {},
      customQuanData: {}, //券组件数据
      gid: '', //获取gid
    },

    //滚图
    swiperChange: function(e) {
      this.setData({
        currentIndex: e.detail.current,
      })
    },
    /* 获取礼品详情 */
    getGiftInfoDetail: function() {
      let _this = this
      var postData = {
        mid: getApp().globalData.mallId,
        gid: _this.options.gid,
        m: common.getUid(),
      }
      wx.showLoading({
        title: '',
        mask: true,
      })
      common.invokeAPI(_this.data.giftAPIDomain + 'giftmanager/GetGiftInfoDetail', postData, {
        successCallback: function(res) {
          wx.hideLoading()
          let giftInfo = res.d
          giftInfo.ct = giftInfo.ct.replace(/\<img/gi, '<img style="width:100%;height:auto;display:block;"')
          giftInfo.desc = giftInfo.desc.replace(/\<img/gi, '<img style="width:100%;height:auto;display:block;"')
          //新版礼品详情，头图可以轮播
          var photos = []
          let posterGoodsImg = giftInfo.p
          let mtlStr = '' //会员专属
          if (res.d.mtl.length > 0) {
            res.d.mtl.forEach(function(item, index, array) {
              mtlStr += item.Name + ','
            })
            mtlStr = mtlStr.substr(0, mtlStr.length - 1)
            giftInfo.mallCardType = mtlStr
          }

          if (giftInfo.Photos && giftInfo.Photos.length > 0) {
            posterGoodsImg = giftInfo.Photos[0]
            giftInfo.Photos.map(function(item) {
              photos.push({
                src: common.formatImgUrl(item, 750, 750, 1),
              })
            })
          } else {
            photos.push({
              src: common.formatImgUrl(giftInfo.p, 750, 750, 1),
            })
          }

          _this.setData({
            picList: photos,
            autoplay: giftInfo.IsWheelPlanting,
          })
          let coinName = res.d.cn
          let shopjf = res.d.b

          if (!common.isNullOrEmpty(shopjf)) {
            giftInfo.shopjf = common.numSeparateFormat(shopjf)
            giftInfo.shopjf1 = shopjf
          }

          //分享相关
          let shareData = {
            Picture: common.formatImgUrl(giftInfo.p, 500, 400, 1, 100, 'jpg'),
            Title: giftInfo.n,
            Content: '',
          }
          if (res.d.ShareContent != null && !common.isNullOrEmpty(res.d.ShareContent.Title)) {
            shareData.Title = res.d.ShareContent.Title
          }
          if (res.d.ShareContent != null && !common.isNullOrEmpty(res.d.ShareContent.Photo)) {
            shareData.Picture = res.d.ShareContent.Photo // common.formatImgUrl(res.d.ShareContent.Photo, 300, 240, 1, 100, "_raw")
          }
          if (res.d.ShareContent != null && !common.isNullOrEmpty(res.d.ShareContent.Content)) {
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
            let gid = _this.options.gid
            _this.setData({
              customQuanData: {
                maxDisplay: 2, //最大展示条数
                quanList,
                gid: gid,
              },
            })
          }

          let miniurl = '/' + getApp().globalData.mallId + '/gift/det?gid=' + _this.data.signid
          _this.setData({
            giftInfo: giftInfo,
            coinName: coinName,
            cards: giftInfo.mtl,
            shareData: shareData,
            posterdata: {
              Bonus: giftInfo.DiscountPrice.Bonus,
              SkuPrice: giftInfo.DiscountPrice.Price,
              MarketPrice: giftInfo.MarketPrice,
              Name: shareData.Title, //商品名称
              goodsImg: common.formatImgUrl(posterGoodsImg, 750, 750, 4, 80, 'jpg'), //商品图片
              miniQrcode:
                api.ApiRootUrl_LiteApp +
                'WxMiniAppCode/GetWxaShortCode?appId=' +
                getApp().globalData.appId +
                '&path=' +
                encodeURIComponent(miniurl) +
                '&mallId=' +
                getApp().globalData.mallId, //分享链接地址
            },
          })
          if (common.getAuthToken()) {
            _this.getMallCard()
          }
        },
        errorCallback: function(res) {
          wx.hideLoading()
          if (res.m == 320) {
            let pageUrl = _this.pageUrl
            common.goAuthPage(pageUrl)
            //common.goAuthPage();
          }
          common.showToast(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
        },
      })
    },
    //点击分享操作
    shareThis: function() {
      this.setData({
        beginShare: true,
      })
    },
    //关闭分享
    closepal: function() {
      this.setData({
        beginShare: false,
      })
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.setData({
        coinName: getApp().globalData.jifen,
        jifen: getApp().globalData.jifen,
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
      this.setData({
        isLogin: common.isLogin(),
      })
      this.getGiftInfoDetail()
    },

    //去注册登录
    gotoauthPage: function() {
      common.goAuthPage(this.pageUrl)
    },

    /*** 自己兑换*/
    click: function() {
      var _this = this
      if (!common.getAuthToken()) {
        let pageUrl = _this.pageUrl
        common.goAuthPage(pageUrl)
        //common.goAuthPage();
      }
      if (_this.data.bonus < _this.data.giftInfo.shopjf1 || _this.data.giftInfo.gds != 1) return false
      //检查卡等级
      if (!_this.checkCardGrade()) return false
      if (!this.data.giftInfo.NewPeopleCanBuy) {
        common.showToast('抱歉，本礼品仅限新注册会员可购买')
        return
      }
      // 直接跳转至兑换页面
      var url = this.data.giftWebDomain + getApp().globalData.mallId + '/Exchange?gid=' + _this.options.gid
      common.goRoutePage(url, 'navigateTo', false, true)
      return false
    },

    checkCardGrade: function() {
      var _this = this
      var canExchange = false
      canExchange = _this.checkVipCard()
      return canExchange
    },
    checkVipCard: function() {
      var _this = this
      var canExchange = _this.data.giftInfo.CanExchange //_this.data.giftInfo.IsNeedVIPCard && !_this.data.giftInfo.UserIsVipCard;
      if (!canExchange) {
        _this.showInvalidCardGrade()
      }
      return canExchange
    },
    /**
     * 等级不够的提示
     */
    showInvalidCardGrade: function() {
      let modalData = {}
      let mtlStr = ''
      if (this.data.giftInfo.mtl.length > 0) {
        this.data.giftInfo.mtl.forEach(function(item, index, array) {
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

    //查询会员信息
    getMallCard: function() {
      let _this = this
      let postData = {
        MallID: getApp().globalData.mallId,
        ISRealBonus: true,
      }
      //获取分类
      common.invokeAPI(
        _this.data.giftAPIDomain + 'giftmanager/GetMallCard',
        postData,
        {
          successCallback: function(res) {
            let bonus = res.d.Bonus
            _this.setData({
              perInforNum: bonus.toString().indexOf('.') > -1 ? bonus.toFixed(2) : bonus,
              bonus: bonus,
            })
            //检查卡等级是否符合
            _this.checkCardGrade()
          },
          errorCallback: function(res) {
            if (res.m == -1 || res.m == -909) {
              // 超时
              _this.setData({
                perInforNum: '0',
              })
            } else {
              _this.setData({
                perInforNum: '0',
              })
              if (res.m == 320) {
                let pageUrl = _this.pageUrl
                common.goAuthPage(pageUrl)
                //common.goAuthPage()
              }
              if (res.m == 403) {
                var redirect = _this.pageUrl
                var obcUrl = _this.domain + 'a/user/' + getApp().globalData.mallId + '/obc?redirectUrl=' + encodeURIComponent(redirect)
                common.goRoutePage(obcUrl, 'redirectTo')
              }
            }
          },
        },
        1,
      )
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
      this.closepal()
      let _this = this
      let shareUrl = _this.shareUrl
      return {
        title: _this.data.shareData.Title,
        path: shareUrl, // "/views/gift/detail/detail?gid=" + _this.options.gid + "&mallId=" + getApp().globalData.mallId,
        imageUrl: _this.data.shareData.Picture,
      }
    },
    onShareTimeline: function() {
      return {
        title: this.data.shareData.Title,
      }
    },
  }),
)

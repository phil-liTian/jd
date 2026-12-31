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
      giftInfo: {},
      address: null,
      giftAPIDomain: api.ApiRootUrl_Gift, //api域名
      giftWebDomain: getApp().globalData.domain + 'a/gift/', //web域名
      isDisabled: '', //按钮是否可用   true表示不可用
      isshowpop: false, //默认不显示弹框
      buyCount: 1,
      maxLimit: 50,
      islimite: false,
      bonus_o: '',
      btnText: '确认兑换',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.setData({
        discountID: common.isNullOrEmpty(this.options.did) ? '' : this.options.did,
        jifen: getApp().globalData.jifen,
      })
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
          giftInfo.p = common.formatImgUrl(giftInfo.p, 750, 750, 4)
          if (giftInfo.iht) {
            giftInfo.tn = common.formatImgUrl(giftInfo.tn, 750, 750, 4)
          }
          //单次可以购买的数量
          var max = giftInfo.sec
          if (giftInfo.mcc > 0) {
            max = Math.min(giftInfo.mcc, max)
          }
          // if (giftInfo.IsVipPrice) {
          giftInfo.formatBonus = common.numSeparateFormat(giftInfo.DiscountPrice.Bonus)
          giftInfo.mcc = giftInfo.sec > 1 || giftInfo.mcc > 0 ? max : 1
          _this.setData({
            giftInfo: res.d, //礼品数据
            maxLimit: giftInfo.mcc, //单次可以购买的最大数量
            islimite: giftInfo.mcc <= 1 ? true : false,
          })
          _this.getMallCard()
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

    /*** 获取会员卡信息*/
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
            let checkBouns1 = common.numSeparateFormat(checkBouns)
            _this.setData({
              bonus: checkBouns1,
              bonus_o: checkBouns,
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
        1,
      )
    },

    //点击出弹框
    popclick() {
      this.setData({
        isshowpop: true,
      })
    },
    hidepop() {
      this.setData({
        isshowpop: false,
      })
    },
    //加减控件
    calculate: function(v) {
      if (!v) {
        v = 1
      }
      let newpayBonus = (v * this.data.giftInfo.DiscountPrice.Bonus).toFixed(2).replace(/\.?0+$/, '') //积分
      let payMoney = this.data.giftInfo.PayType == 1 ? (v * this.data.giftInfo.DiscountPrice.Price).toFixed(2).replace(/\.?0+$/, '') : 0
      if (parseInt(this.data.bonus_o) < parseInt(newpayBonus)) {
        this.setData({
          payBonus: common.numSeparateFormat(newpayBonus),
          payMoney: common.numSeparateFormat(payMoney),
          isDisabled: true, //按钮是否可用
          btnText: getApp().globalData.jifen + '不足，无法兑换', //
          buyCount: parseInt(v),
          payBonusOrg: newpayBonus,
          payMoneyOrg: payMoney,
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
        })
      }
    },
    /*** 确认兑换*/
    click: function() {
      var _this = this

      //判断是否登录
      if (!common.getAuthToken()) {
        let pageUrl = _this.pageUrl
        common.goAuthPage(pageUrl)
        return
      }
      if (parseInt(_this.data.payBonus) > parseInt(_this.data.bonus_o)) {
        //判断积分是否够
        common.showToast(getApp().globalData.jifen + '不足，无法兑换')
        return
      }

      if (_this.data.isDisabled) {
        //判断按钮是否是disabled
        return
      }

      _this.setData({
        isDisabled: true,
      }) //兑换中的时候设置为true，防止多次提交

      var postData = {
        mid: getApp().globalData.mallId,
        gid: _this.options.gid,
        c: _this.selectComponent('#mcCount').getInput(),
        s: '11',
        cbu: _this.data.giftWebDomain + getApp().globalData.mallId + '/result?oid=',
        exp: _this.data.address,
        did: _this.data.discountID,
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
            let result = res
            if (common.isNullOrEmpty(result.pid)) {
              _this.setData({
                isDisabled: false,
              })
              // 直接跳转至兑换结果页面
              var oid = result.oid
              var url = _this.data.giftWebDomain + getApp().globalData.mallId + '/result?gid=' + _this.options.gid + '&oid=' + oid
              common.goRoutePage(url, 'navigateTo', false, true)
            }
          },
          errorCallback: function(res) {
            _this.setData({
              isDisabled: false,
            })
            // if (res.m == 0) {
            //   common.showToast(res.e)
            // }
            var url = _this.data.giftWebDomain + getApp().globalData.mallId + '/result?error=' + encodeURIComponent(res.e)
            common.goRoutePage(url, 'navigateTo')
          },
        },
        1,
      )
    },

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
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      this.getGiftInfoDetail()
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
    onShareAppMessage: function() {},
  }),
)

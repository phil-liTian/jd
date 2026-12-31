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
      giftAPIDomain: api.ApiRootUrl_Gift, //api域名
      giftWebDomain: getApp().globalData.domain + 'a/gift/', //web域名
      customQuanData: {}, //券组件数据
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

    //获取兑换详情
    giftOrderDetail: function() {
      let _this = this
      var postData = {
        mid: getApp().globalData.mallId,
        id: _this.options.rid,
        m: common.getUid(),
      }
      common.invokeAPI(
        _this.data.giftAPIDomain + 'giftmanager/GiftOrderDetail',
        postData,
        {
          successCallback: function(res) {
            var giftInfo = res.d
            giftInfo.Photo = common.formatImgUrl(giftInfo.Photo, 270, 270, 4)
            if (giftInfo.Thumbnail) {
              giftInfo.Thumbnail = common.formatImgUrl(giftInfo.Thumbnail, 270, 270, 4)
            }
            giftInfo.RealFee = common.numSeparateFormat(giftInfo.RealFee)

            //兑换状态
            let statusName = ''
            switch (giftInfo.Status) {
              case 1:
                statusName = '兑换成功'
                if (giftInfo.RefundCount > 0) {
                  statusName += '(部分券发放失败)'
                }
                break
              case 2:
                if (giftInfo.GiftPayType == 0) {
                  statusName = '兑换中'
                } else {
                  statusName = '待支付'
                }
                break
              case -3:
                statusName = '已取消'
                break
              default:
                statusName = '兑换失败'
                break
            }
            giftInfo.statusName = statusName
            _this.handleQuanData(giftInfo)
            _this.setData({
              giftInfo: giftInfo,
            })
          },
          errorCallback: function(res) {
            if (res.Code == 320) {
              let pageUrl = _this.pageUrl
              common.goAuthPage(pageUrl)
              return false
            }
            common.showToast(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
          },
        },
        1,
      )
    },

    //处理券组件数据
    handleQuanData(data, order_status) {
      var GoodsInfos = data.GoodsInfos
      var order_status = data.Status
      if (order_status == 1) {
        if (data.CouponList && data.CouponList.length > 0) {
          this.setData({
            customQuanData: {
              BusinessIDList: [data.OrderNo],
              showCustomCode: true,
              pageRef: this,
              pageUrl: this.pageUrl,
              maxDisplay: 2,
              // quanList
            },
          })
        }
      } else {
        // if (data.GiftCoupons && data.GiftCoupons.length > 0){
        // 	let quanList = data.GiftCoupons.map(item => {
        // 		return {
        // 			ID: item.CardVoucherRealID,
        // 			showCustomText: true,
        // 			quanText: `X${item.Count || 1}`,
        // 		}
        // 	})
        // 	this.setData({
        // 		customQuanData: {
        // 			maxDisplay: 2, //最大展示条数
        // 			quanList
        // 		}
        // 	})
        // }
        //三里屯券兑换失败就不显示
        this.setData({
          customQuanData: null,
        })
      }
    },

    goback: function() {
      wx.navigateBack()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      this.giftOrderDetail()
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

const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const CUtil = require('../utils/CUtil.js')
const SiteDomain_Home_WebSite = getApp().globalData.domain + 'a/home/'
var $SiteDomain_API = getApp().globalData.domain + 'api/custom/'
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      ...(function() {
        const { domain, mallId } = getApp().globalData
        return {
          usedUrl: `${domain}a/custom/${mallId}/couponUsedLog?id=`,
        }
      })(),
      SiteDomain_Home_WebSite: SiteDomain_Home_WebSite,
      tid: null,
      detail_usage_desc: '',
      simple_usage_rule: '',
      coupon_no: '',
      eff_date: '',
      exp_date: '',
      amount: '',
      qrurl: '',
      status: '',
      //埋点信息
      _st_data: {
        _cp: 'wsk_coupon/',
        _signid: 0,
        _tit: '',
      },
    },
    /* 3mis券 2中台 */
    GetCouponDetails: function() {
      let that = this
      if (!this.data.tid) {
        common.showToast('未获取有效券码！')
      }
      var postData = {
        MallID: getApp().globalData.mallId,
        CouponNo: this.data.tid,
      }
      common.invokeAPI(
        `${$SiteDomain_API}WS/${+this.options.couponChannel === 3 ? 'WSGetMISCouponDetail' : ''}${
          +this.options.couponChannel === 2 ? 'WSGetCouponDetails' : ''
        }${+this.options.couponChannel === 4 ? 'AJGetCouponDetails' : ''}`,
        postData,
        {
          successCallback: function(res) {
            if (res.d) {
              // if (res.d.detail_usage_desc) {
              //   $('#desc').html(res.d.detail_usage_desc);
              // }
              // if (res.d.simple_usage_rule) {
              //   $('#rule').html(res.d.simple_usage_rule);
              // }
              if (res.d.coupon_no && res.d.coupon_no.length > 8) {
                res.d.coupon_no = res.d.coupon_no
                  .match(/(.{4})(.*)(.{4})/)
                  .slice(1)
                  .reduce(function(value, item, index) {
                    return index === 1 ? value + '****' : value + item
                  })
                // $("#coupon_no").text(coupon_no)
              }
              // $('#eff_date').text("生效日期：" + res.d.eff_date);
              // $('#exp_date').text("失效日期：" + res.d.exp_date);
              // if (!util.isNullOrEmpty(res.d.amount)) {
              //   $('.dworditem').show();
              //   $('.cost').text(res.d.amount);
              // }
              var qrurl = SiteDomain_Home_WebSite + getApp().globalData.mallId + '/service/CreateQrCode?code=' + res.d.qrcode + '&w=184&h=184'
              that.setData({
                detail_usage_desc: res.d.detail_usage_desc,
                simple_usage_rule: res.d.simple_usage_rule,
                coupon_no: res.d.coupon_no,
                eff_date: common.dateFormat(res.d.eff_date, 'yyyy-MM-dd HH:mm:ss'),
                exp_date: res.d.exp_date,
                amount: res.d.amount,
                qrurl: qrurl,
                status: res.d.status,
                usertype: res.d.usertype || '0',
              })
            }
          },
          errorCallback: function(res) {
            // lib.showError(res.e);
          },
        },
      )
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.setData({
        tid: options.coupon_no,
        couponChannel: options.couponChannel,
      })
      this.GetCouponDetails()
    },

    onShow: function() {},
  }),
)

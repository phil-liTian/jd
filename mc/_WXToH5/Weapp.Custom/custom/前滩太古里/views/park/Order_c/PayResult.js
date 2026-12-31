import { getMallExtentionConfig } from '../../../extra/apis/common'
import { getNotAboutToExpireCoupon } from '../../../extra/apis/coupon'
var util = require('../utils/util.js')
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const app = getApp()
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      adv: {
        url: '',
        img: '',
      },
      parkType: 0,
      headTitle: '缴费结果',
      isShowPhone: false,
      infoItem: null,
      orShow: false,
      minu: 0,
      orMove: false,
      isOper: false,

      isShow_modal: false,
      content_modal: '',
      bindCarGet: false,
      // 埋点信息
      _st_data: {
        _cp: 'Order/PayResult',
        _tit: '缴费结果',
      },
      authChannels: [],
      shareData: {
        ShareTitle: '缴费结果',
      },

      isOpenInvoice: false,
      isShowAd: false,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad (options) {
      if (!this.options.parkType) {
        this.options.parkType = 0
      }
      this.setData({
        mallID: getApp().globalData.mallId,
        pid: parseInt(options.pid || 0),
        orderid: options.orderid,
        orderNo: options.orderNo,
        plateNo: options.plateNo,
        parkType: options.parkType,
      })
      this.getInvocieSet()
      this.getAdv()
      this.getOrder()
      this.setIsShowAd()
    },
    setIsShowAd () {
      if(!common.isLogin()) {
        return
      }
      Promise.all([
        getMallExtentionConfig({
          ConfigKey: 'parkPayResultShowCouponRuleIds',
        }),
        this.getUserCoupon(),
      ]).then(([configRes, couponRes]) => {
        if (!configRes.d?.ConfigValue) {
          this.setData({
            isShowAd: true,
          })
          return
        }

        const configList = configRes.d?.ConfigValue?.split(';')
        const couponList = couponRes.d || []
        const isShowAd = couponList.some(n => configList?.includes(n.RuleNo))
        this.setData({
          isShowAd,
        })
      })
    },
    getUserCoupon () {
      return getNotAboutToExpireCoupon({
        MinID: 0,
        PageSize: 999,
      })
    },

    getAdv () {
      const curHandle = this
      let postData = {
        RefID: 0,
        MallID: curHandle.data.mallID,
        ModuleID: 2, // 车场
        SubModuleID: 21, // 车场缴费详情
      }
      util.invokeAPI_Util(`${curHandle.data.park_content_api_url}/Recommend/GetRecommend`, postData).then(res => {
        if (res.d != null) {
          let recommand = res.d
          curHandle.data.adv.img = common.formatImgUrl(recommand.Photo, 750, 240, 3, 80, '_raw')
          curHandle.data.adv.url = recommand.ResUrl
          curHandle.setData({
            adv: curHandle.data.adv,
          })
        }
      })
    },
    getOrder () {
      this.setData({
        orShow: true,
        orMove: true,
      })

      const postData = {
        mallID: this.data.mallID,
        uuid: common.getLigthUID(),
        orderID: this.data.orderid,
        parkType: this.options.parkType,
        orderNo: this.data.orderNo,
      }
      const api = `${getApp().globalData.domain}api/taikooli/ParkOrder/ParkOrderResult`
      common.invokeAPI(api, postData, {
        successCallback: res => {
          if (res.d) {
            const data = res.d
            this.setData({
              infoItem: data,
            })
          }
          this.loadingMoveHide()
        },
        errorCallback: err => {
          this.getContractTel()
          const data = {
            orderStatusStr: '缴费失败',
            failReason: err.e || '',
            plateNo: this.data.plateNo,
          }
          this.setData({
            infoItem: data,
          })
          this.loadingMoveHide()
        },
      })
    },

    // 失败情况下获取车场电话
    getContractTel () {
      if (this.data.pid) {
        const postData = {
          mallID: getApp().globalData.mallId,
          parkID: this.data.pid,
          parkType: this.options.parkType,
        }
        const api = `${getApp().globalData.domain}api/taikooli/Park/ParkInfo`
        common.invokeAPI(api, postData, {
          successCallback: res => {
            const data = res.d
            this.setData({
              ['infoItem.contractTel']: data.contractTel,
            })
          },
          errorCallback: err => {},
        })
      } else {
        const postData = {
          mallID: getApp().globalData.mallId,
          parkType: this.options.parkType,
        }
        const api = `${getApp().globalData.domain}api/taikooli/Park/ParkInfoList`
        common.invokeAPI(api, postData, {
          successCallback: res => {
            if (res.d) {
              this.setData({
                ['infoItem.contractTel']: res.d[0].contractTel,
              })
            }
          },
          errorCallback: err => {},
        })
      }
    },

    loadingMoveHide () {
      const curHandle = this
      curHandle.setData({
        orShow: false,
        orMove: false,
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage () {
      let shareUrl = this.shareUrl
      return {
        path: `${shareUrl.includes('?') ? `${shareUrl}&` : `${shareUrl}?`}parkType=${this.options.parkType}`,
      }
    },
    onShareTimeline: function () {
      return {
        title: this.data.shareData.ShareTitle,
      }
    },
    closePhoneBox (e) {
      this.setData({
        isShowPhone: false,
      })
    },
    showPhoneBox (e) {
      this.setData({
        isShowPhone: true,
      })
    },
    getInvocieSet () {
      const self = this
      const postData = {
        mallID: getApp().globalData.mallId,
        uuid: common.getLigthUID(),
        parkType: this.options.parkType,
      }

      const api = `${getApp().globalData.domain}api/taikooli/Invoice/InvoiceSet`
      common.invokeAPI(api, postData, {
        successCallback: res => {
          if (res.m == 1) {
            self.setData({
              isOpenInvoice: true,
            })
          }
        },
        errorCallback: err => {},
      })
    },
    openInvoice () {
      let self = this
      self.gotoInvoiceCenter()
      // this.getInvocieSet();
    },
    gotoInvoice: function () {
      let self = this

      if (self.data.loading) {
        return
      }
      self.setData({
        loading: true,
      })

      let orderIds = []
      orderIds.push(self.data.orderid)
      if (orderIds.length == 0) {
        return
      }
      var postData = {
        MallID: self.data.mallID,
        OrderIDs: orderIds?.filter(n => n),
        OrderNos: [self.data.orderNo],
        ReturnUrl: `${self.data.mDomain}/${self.data.mallID}/Order/List?parkType=${self.options.parkType}&pid=${self.data.pid}`,
        UUID: common.getLigthUID(),
        parkType: self.options.parkType,
      }

      util
        .invokeAPI_Util(util.apiPrefix('/Invoice/Apply'), postData)
        .then(res => {
          self.setData({
            loading: false,
          })
          if (res != null && res.d != null) {
            if (res.m != 1) {
              let url = util.createWholeUrl(`/${self.data.mallID}/Error/Error?parkType=${self.options.parkType}&msg=${res.e}`)
              util.newGoToPage(url)
              return
            } else {
              let url = util.createWholeUrl(`/${self.data.mallID}/Invoice/Details?parkType=${self.options.parkType}&msg=${res.e}`)
              util.newGoToPage(url)
              return
            }
          }
        })
        .catch(res => {
          if (res.m != undefined && res.m != null) {
            let url = util.createWholeUrl(`/${self.data.mallID}/Error/Error?parkType=${self.options.parkType}&msg=${res.e}`)
            util.newGoToPage(url)
            return
          }
          wx.showToast({
            icon: 'none',
            title: '开票失败',
          })
          self.setData({
            loading: false,
          })
        })
    },
    gotoInvoiceCenter: function () {
      let self = this

      if (self.data.loading) {
        return
      }
      self.setData({
        loading: true,
      })

      let orderIds = []

      orderIds.push(self.data.orderid)
      if (orderIds.length == 0) {
        return
      }
      var PkIds = []
      PkIds.push(self.data.pid)
      // var postData = {
      //   UID: self.uid || 0,
      //   MallID: self.data.mallID,
      //   OrderIDs: orderIds,
      //   ReturnUrl: `${self.data.mDomain}/${self.data.mallID}/Order/List?pid=${self.data.pid}`,
      //   IsPark: self.data.IsPark,
      //   PkIds: PkIds,
      //   UUID: common.getLigthUID()
      // };
      const postData = {
        mallID: self.data.mallID,
        orderIDs: orderIds?.filter(n => n),
        orderNos: [self.data.orderNo],
        parkType: self.options.parkType,
        returnUrl: `${self.data.mDomain}/${self.data.mallID}/Order/List?parkType=${self.options.parkType}&pid=${self.data.pid}`,
        uuid: common.getLigthUID(),
      }

      const api = `${getApp().globalData.domain}api/taikooli/Invoice/InvoiceApply`
      common.invokeAPI(api, postData, {
        successCallback: res => {
          self.setData({
            loading: false,
          })
          if (res != null && res.d != null) {
            if (res.m != 1) {
              self.setData({
                isShow_modal: true,
                content_modal: res.e || '',
              })
              return
            }
            let data = res.d
            if (!common.isNullOrEmpty(data.returnUrl)) {
              util.newGoToPage(data.returnUrl)
              return
            } else if (!common.isNullOrEmpty(data.invoiceOrderNo)) {
              util.newGoToPage(
                `${self.data.siteDomain_invoiceCenter}/${self.data.mallID}/Invoice/Apply?parkType=${self.options.parkType}&orderno=${data.invoiceOrderNo}`
              )
              return
            }
          }
        },
        errorCallback: err => {
          self.setData({
            loading: false,
          })
          if (err.m != undefined && err.m != null) {
            self.setData({
              isShow_modal: true,
              content_modal: err.e || '',
            })
            return
          }
          wx.showToast({
            icon: 'none',
            title: '开票失败',
          })
        },
      })
      // util.invokeAPI_Util(util.apiPrefix("/Invoice/ApplyIC"), postData).then(res => {
      //   self.setData({
      //     loading: false,
      //   })
      //   if (res != null && res.d != null) {
      //     if (res.m != 1) {
      //       self.setData({
      //         isShow_modal: true,
      //         content_modal: res.e || ''
      //       })
      //       return;
      //     }
      //     let data = res.d
      //     if (!common.isNullOrEmpty(data.ReturnUrl)) {
      //       util.newGoToPage(data.ReturnUrl);
      //       return;
      //     }
      //     else if (!common.isNullOrEmpty(data.InvoiceOrderNo)) {
      //       util.newGoToPage(siteDomain_invoiceCenter + '/' + self.data.mallID + "/Invoice/Apply?orderno=" + data.InvoiceOrderNo);
      //       return;
      //     }
      //   }
      // }).catch(res => {
      //   self.setData({
      //     loading: false,
      //   })
      //   if (res.m != undefined && res.m != null) {
      //     self.setData({
      //       isShow_modal: true,
      //       content_modal: res.e || ''
      //     })
      //     return;
      //   }
      //   wx.showToast({
      //     icon: 'none',
      //     title: '开票失败'
      //   })
      // });
    },

    modal_confirm (e) {
      this.setData({
        isShow_modal: false,
      })
    },
  })
)

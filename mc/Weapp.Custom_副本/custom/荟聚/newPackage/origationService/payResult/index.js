const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const QRcode = require('./util/weapp-qrcode-img.js')
Page(
  master.build({
    data: {
      isSuccess: 1,
      type: '1',
      id: '',
      orderNo: '',
      payOrderID: '',
      address: '',
      isShowPay: false,
      adverseConfig: {},
      showPopup: false,
      tipTitle: '',
      from: '',
      counponList: [],
      activeIndex: 0,
    },

    onUnload () {
      wx.removeStorageSync('payOrderInfo')
    },

    onLoad (options) {
      console.log('options', options)
      this.setData({
        type: options?.type,
        id: options?.id,
        orderNo: options?.orderNo,
        isSuccess: options?.isSuccess || 1,
        address: options?.address || '',
        payOrderID: options?.payOrderID || '',
        broadCategoryId: options?.broadCategoryId || '',
        from: options?.from || '',
      })
      console.log('from', options?.from)
      const type = this.data.type
      if (type == 3 && this.options?.show == 1) {
        //广播
        this.setData({
          tipTitle: '是否需要进行失物登记?',
          showPopup: true,
        })
      } else if (type == 4 && this.options.from != 'lost_broad') {
        //失物
        this.setData({
          tipTitle: '是否需要进行场内失物广播?',
          showPopup: true,
        })
      }
      if (type == 1 || type == 2) {
        this._getAdverseConfig(type)
        this.getOrderDetail(options.orderNo)
      } else if (type == 3 || type == 4) {
        //广播
        this._getBroadAdverseConfig(type)
      }
    },
    closePopup () {
      this.setData({
        showPopup: false,
      })
    },
    changeSwip (e) {
      console.log(e)
      const current = e.detail.current
      this.setData({
        activeIndex: current,
      })
    },
    getOrderDetail (orderNO) {
      const params = {
        MallID: getApp().globalData.mallId,
        orderNO,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/HJ/orderDetail`, params, {
        successCallback: res => {
          console.log('订单详情', res)
          //查询券
          const id = res.d.data.id
          const orderStatus = res.d.data.orderStatus

          if (orderStatus === 1) {
            this._queryCoupons(id)
          }
        },
      })
    },
    _queryCoupons (id) {
      const params = {
        MallID: getApp().globalData.mallId,
        id,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/HJ/orderCoupons`, params, {
        successCallback: res => {
          if (res.d.data) {
            const counponList = res.d.data
            for (const item of counponList) {
              item.qrCode = QRcode.drawImg(item.vCode, {
                typeNumber: 4,
                errorCorrectLevel: 'M',
                size: 92,
              })
            }
            this.setData({
              counponList,
            })
          }
        },
      })
    },
    bindConfirm () {
      const { type } = this.data
      if (type == 3) {
        const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/wxhj/lost-registration?from=broad`
        common.goRoutePage(url)
      } else if (type == 4) {
        const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/wxhj/broadcast-registration?from=lost&broadCategoryId=${
          this.data.broadCategoryId
        }`
        common.goRoutePage(url)
      }
    },
    _getBroadAdverseConfig (Type) {
      const params = {
        MallID: getApp().globalData.mallId,
        Type,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/HJ/GetServiceRegisterConfig`, params, {
        successCallback: res => {
          const adverseConfig = {}
          const photo = common.formatImgUrl(res.d?.data?.AdvertPhoto)
          const url = res.d?.data?.AdvertUrl
          adverseConfig.photo = photo
          adverseConfig.url = url
          this.setData({
            adverseConfig,
          })
        },
      })
    },
    _getAdverseConfig (type) {
      const params = {
        MallID: getApp().globalData.mallId,
        type,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/HJ/getAdvertisement`, params, {
        successCallback: res => {
          console.log('广告配置', res)
          const adverseConfig = res.d.data
          if (adverseConfig) {
            adverseConfig.photo = common.formatImgUrl(adverseConfig.photo)
            this.setData({
              adverseConfig,
            })
          }
        },
      })
    },
    onReady () {
      this.popPay = this.selectComponent('#popPay')
    },

    againPay () {
      const { payOrderID } = this.data
      this.popPay.accquireOrderInfo(payOrderID)

      this.setData({
        isShowPay: true,
      })
    },

    goBack () {
      wx.navigateBack()
    },
    goOrderDetail () {
      wx.removeStorageSync('payOrderInfo')
      const { type, orderNo, id } = this.data
      const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/wxhj/orderDetail?type=${type}&orderNo=${orderNo}&id=${id}`
      common.goRoutePage(url)
    },
  })
)

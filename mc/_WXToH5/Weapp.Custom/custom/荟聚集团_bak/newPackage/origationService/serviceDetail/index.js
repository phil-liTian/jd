const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const siteCommon = require('../../../utils/config/site.js')
Page(
  master.build({
    data: {
      mallId: getApp().globalData.mallId,
      serviceCount: 1,
      showPopup: false,
      userInfo: {},
      serviceDetail: {},
      itemNo: '',
      activeIndex: -1,
      memberCardConfigList: [],
      totalPrice: 0,
      telPhone: '',
      contacts: '',
      quotaType: 0,
      isShowPay: false,
      orderNo: '',
      payOrderID: '',
      bannerPhoto: '',
      cardTypeID: '',
      showMemberList: true,
      pageTit: '',
      signid: '',
      subscribeMessageConfig: [
        {
          msgkey: 10004,
          template: null,
        },
        {
          msgkey: 10005,
          template: null,
        },
      ],
    },
    onLoad(options) {
      // type 1  物品领取   2  礼品包装
      const cookieMobile = common.getCookie(siteCommon.Cookie_Mobile)

      const id = options.id
      this.setData({
        signid: id,
        itemNo: id,
        telPhone: cookieMobile,
      })
      if (!common.isLogin()) {
        let _ops_id = ''
        let type = options.type
        if (type == 1) {
          _ops_id = 20007
        } else {
          _ops_id = 20008
        }
        let url = `${this.pageUrl}`
        //物品领取  20007
        //礼品   20008
        common.goAuthPageParamter(`_ops_id=${_ops_id}`, url)
        return
      } else {
        this._getuerinfo()
      }
    },
    onShow() {},
    onReady() {
      this.popPay = this.selectComponent('#popPay')
    },
    goAgreement() {
      const agreement = this.data.serviceDetail.agreement
      wx.setStorageSync('_agreementInfo', agreement)
      const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/wxhj/agreement`
      common.goRoutePage(url)
    },

    bindPhone(e) {
      const telPhone = e.detail.value
      this.setData({
        telPhone,
      })
    },
    bindContact(e) {
      const contacts = e.detail.value
      this.setData({
        contacts,
      })
    },
    _getuerinfo() {
      const params = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/common/GetMallCard`, params, {
        successCallback: res => {
          const cardTitle = res.d.CardTitle
          this.setData({
            userInfo: res.d,
            cardTypeID: res.d.CardTypeID,
          })
          this._getDetail(cardTitle)
        },
      })
    },
    _getDetail(cardTitle) {
      console.log()
      const params = {
        MallID: getApp().globalData.mallId,
        id: this.data.itemNo,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/HJ/getReveiveInfoById`, params, {
        successCallback: res => {
          console.log('详情', res)
          const serviceDetail = res.d.data
          const serviceType = serviceDetail.type
          let pageTit = ''
          if (serviceType == 2) {
            pageTit = `服务详情-礼品包装`
          } else {
            pageTit = `服务详情-物品领取`
          }
          this.setData({
            pageTit,
          })
          if (serviceDetail.photo) {
            const bannerPhoto = common.formatImgUrl(serviceDetail.photo)
            this.setData({
              bannerPhoto,
            })
          }
          const memberCardConfigList = res.d.data.memberCardConfigList
          for (const item of memberCardConfigList) {
            item.isuseMoney = false
            item.isusePoints = false
            if (!item.amount) {
              item.amount = 0
            }
            if (!item.bonus) {
              item.bonus = 0
            }
          }
          const zeros = memberCardConfigList.filter(ele => ele.amount === 0 && ele.bonus === 0)
          console.log('zeros', zeros.length)
          console.log('memberCardConfigList le', memberCardConfigList.length)
          if (zeros.length === memberCardConfigList.length) {
            //全部0元
            this.setData({
              showMemberList: false,
            })
          } else {
            this.setData({
              showMemberList: true,
            })
          }
          const activeIndex = memberCardConfigList.findIndex(ele => ele.title === cardTitle)
          memberCardConfigList[activeIndex].isusePoints = true
          this.setData({
            memberCardConfigList,
            serviceDetail,
            activeIndex,
          })
          this._caluatePrice()
        },
      })
    },
    _caluatePrice() {
      const { serviceCount, activeIndex, memberCardConfigList } = this.data
      if (activeIndex !== -1) {
        const useMoney = memberCardConfigList[activeIndex].isuseMoney
        const usePoints = memberCardConfigList[activeIndex].isusePoints
        console.log('useMoney', useMoney)
        console.log('usePoints', usePoints)

        let total = 0
        if (useMoney) {
          total = memberCardConfigList[activeIndex].amount * serviceCount
        }
        if (usePoints) {
          total = memberCardConfigList[activeIndex].bonus * serviceCount
        }
        this.setData({
          totalPrice: total,
        })
      }
    },
    _chooseCardPayType(index, cardlevel, type) {
      const { memberCardConfigList } = this.data
      const userCardLevel = this.data.userInfo.CardLevel
      if (cardlevel > userCardLevel) {
        this.setData({
          showPopup: true,
        })
        return
      } else {
        for (const iterator of memberCardConfigList) {
          iterator.isuseMoney = false
          iterator.isusePoints = false
        }
        if (type == 1) {
          memberCardConfigList[index].isuseMoney = true
          memberCardConfigList[index].isusePoints = false
        } else {
          memberCardConfigList[index].isuseMoney = false
          memberCardConfigList[index].isusePoints = true
        }
        this.setData({
          activeIndex: index,
          memberCardConfigList: this.data.memberCardConfigList,
          quotaType: type,
        })
        this._caluatePrice()
      }
    },
    choosePayMoney(e) {
      const { index, cardlevel, cardid } = e.currentTarget.dataset
      this.setData({
        cardTypeID: cardid,
      })
      this._chooseCardPayType(index, cardlevel, 1)
    },
    choosePayPoints(e) {
      const { index, cardlevel, cardid } = e.currentTarget.dataset
      this.setData({
        cardTypeID: cardid,
      })
      this._chooseCardPayType(index, cardlevel, 0)
    },
    closePopup() {
      this.setData({
        showPopup: false,
      })
    },
    bindConfirm() {
      console.log('确认')
      const upGradeUrl = this.data.serviceDetail.upgradeUrl
      common.goRoutePage(upGradeUrl)
    },
    checkMax(e) {
      console.log('最多', e)
      const value = e.detail
      common.showToast(`最多购买${value}张`)
    },
    callbackA(e) {
      const count = e.detail.count
      console.log('count', count)
      if (count !== 0) {
        this.setData({
          serviceCount: count,
        })
        this._caluatePrice()
      }
    },
    //取消支付
    closepayToast() {
      const orderNo = this.data.orderNo
      const payOrderID = this.data.payOrderID
      const type = this.data.serviceDetail.type
      const url = `${getApp().globalData.domain}a/custom/${
        getApp().globalData.mallId
      }/wxhj/payResult?type=${type}&orderNo=${orderNo}&payOrderID=${payOrderID}&isSuccess=2`
      common.goRoutePage(url)
    },
    async subData() {
      const address = this.data.serviceDetail.address
      const type = this.data.serviceDetail.type
      const contacts = this.data.contacts
      const telPhone = this.data.telPhone
      const quotaType = this.data.quotaType //0：积分 ，1：金额
      const Bonus = this.data.userInfo.Bonus
      if (quotaType == 0) {
        if (Bonus < this.data.totalPrice) {
          common.showToast('积分不足')
          return
        }
      }
      if (type === 1) {
        //  物品领取
        const authApplyId = await this.requestSubscribeMessageByMsgkey(10005)
      } else {
        //礼品包装
        const authApplyId = await this.requestSubscribeMessageByMsgkey(10004)
      }
      wx.showLoading({
        title: '提交中',
        mask: true,
      })
      const params = {
        MallID: getApp().globalData.mallId,
        callbackUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/wxhj/payResult?address=${address}&type=${type}&orderNo=`, //支付成功或失败跳转页面
        cardTypeID: this.data.cardTypeID, //会员卡id
        count: this.data.serviceCount,
        quotaType,
        reveiveInfoId: this.data.itemNo, //数据id
        total: this.data.totalPrice,
      }
      console.log('params', params)
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/HJ/createReveiveInfoOrder`, params, {
        successCallback: res => {
          console.log('下单', res)
          wx.hideLoading()
          if (res.d.msg) {
            common.showToast(res.d.msg)
          } else {
            const payOrderID = res.d.data.payOrderID
            const orderNo = res.d.data.orderNo
            const orderID = res.d.data.orderID
            if (this.data.totalPrice <= 0) {
              const type = this.data.serviceDetail.type
              const url = `${getApp().globalData.domain}a/custom/${
                getApp().globalData.mallId
              }/wxhj/payResult?type=${type}&orderNo=${orderNo}&id=${orderID}&payOrderID=${payOrderID}&address=${address}`
              common.goRoutePage(url)
              return
            }
            if (quotaType == 1) {
              //金额支付
              this.popPay.accquireOrderInfo(res.d.data.payOrderID)
              this.setData({
                payOrderID,
                isShowPay: true,
                orderNo,
              })
            } else {
              const type = this.data.serviceDetail.type
              const url = `${getApp().globalData.domain}a/custom/${
                getApp().globalData.mallId
              }/wxhj/payResult?type=${type}&orderNo=${orderNo}&id=${orderID}&payOrderID=${payOrderID}&address=${address}`
              common.goRoutePage(url)
            }
          }
        },
        errorCallback: error => {
          common.showToast(error.e)
          wx.hideLoading()
        },
      })
    },
  }),
)

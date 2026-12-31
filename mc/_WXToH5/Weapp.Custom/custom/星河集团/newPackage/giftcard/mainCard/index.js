const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

const app = getApp()

Page(
  master.build({
    data: {
      showcharge: true,
      curidx: null,
      totalcount: null,
      displaycount: null,
      payButtonStatus: false,
      isShow: false,
      isregister: false,
      shopdata: [],
      shophidenum: 0, // 隐藏商户
      isShowPhoneModal: false,
      shoplistUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/suitshop?cardActivityID=0`,
      deductionCouponInfoList: null,  //可用优惠券
      pointDeductionModelListnew: null,  // 可用积分
      isshowfree: false,//显示优惠弹框
      isshowpoint: false, //显示积分弹框
      pointchosed: '请选择',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.GetCardRechargeConfig()
      this.getshoplist()
    },

    // 查询主卡充值配置
    GetCardRechargeConfig () {
      let postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/GetCardRechargeConfig`, postData, {
        successCallback: res => {
          if (res.d.bizCode == 1) {
            let result = res.d.data
            if (!common.isNullOrEmpty(result)) {
              let str = `**** *** ${result.cardNo.substring(result.cardNo.length - 12)}`
              const reg = /(\d)(?=(?:\d{4})+$)/g
              const newNumber = str.toString().replace(reg, '$1 ')
              result.cardNonew = newNumber
              result.rechargeAmountConfig.map(item => {
                item.displayAmount = item.displayAmount.toFixed(2)
              })
              this.setData({
                maindata: result,
              })
              this.GetStoredCardDetail()
            }
          }
        },
      })
    },

    // 查询购物卡卡详情
    GetStoredCardDetail () {
      let maindata = this.data.maindata
      let postData = {
        MallID: getApp().globalData.mallId,
        cardNo: maindata.cardNo,
        cardLever: 'P',
        cardName: maindata.cardName,
      }

      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/GetStoredCardDetail`, postData, {
        successCallback: res => {
          if (res.d.bizCode == 1) {
            let result = res.d.data
            this.setData({
              detaildata: result,
            })
          }
        },
      })
    },

    // 选择某个卡
    choosetap (e) {
      let idx = e.currentTarget.dataset.index
      let totalcount = this.data.totalcount
      let displaycount = this.data.displaycount
      let maindata = this.data.maindata
      let plusprice = this.data.plusprice
      let payButtonStatus = this.data.payButtonStatus
      let deductionCouponInfoList = this.data.deductionCouponInfoList
      let pointDeductionModelListnew = this.data.pointDeductionModelListnew
      let hasCouponDeduction = this.data.hasCouponDeduction
      let hasPointDeduction = this.data.hasPointDeduction
      let archchosed = this.data.archchosed
      let pointchosed = this.data.pointchosed
      let reducearchsum = this.data.reducearchsum
      let reducpointsum = this.data.reducpointsum
      let carchvCode = this.data.carchvCode
      let cpointuseBonus = this.data.cpointuseBonus

      // 优惠价充值 - 售, 膨胀金充值 - 赠
      totalcount = Number(maindata.rechargeAmountConfig[idx].salesAmount)
      if (maindata.rechargeType == 1) {
        // 当前余额 = 账户总额 + 当前选择的卡面售价
        plusprice = Number(maindata.totalAmount) + Number(maindata.rechargeAmountConfig[idx].displayAmount)
      } else {
        // 当前余额 = 账户总额 + 当前选择的卡面售价 + 赠送价格
        plusprice = Number(maindata.totalAmount) + totalcount + Number(maindata.rechargeAmountConfig[idx].expansionAmount)
      }
      displaycount = maindata.rechargeAmountConfig[idx].displayAmount
      payButtonStatus = plusprice >= 10000 ? true : false
      console.log('plusprice', plusprice)
      console.log('payButtonStatus', payButtonStatus)

      //当前选择的充值块对应的优惠和积分
      deductionCouponInfoList = maindata?.rechargeAmountConfig[idx].deductionCouponInfoList || []
      pointDeductionModelListnew = maindata?.rechargeAmountConfig[idx].pointDeductionModelList || []
      hasCouponDeduction = maindata?.rechargeAmountConfig[idx].hasCouponDeduction || false
      hasPointDeduction = maindata?.rechargeAmountConfig[idx].hasPointDeduction || false
      //tab切换时显示内容重置
      if (deductionCouponInfoList.length > 0) {
        deductionCouponInfoList.forEach((item) => {
          item.curfree = false
        })
        archchosed = `请选择，${deductionCouponInfoList.length}张券可使用`
        reducearchsum = 0
        carchvCode = []
      }
      if (pointDeductionModelListnew.length > 0) {
        pointchosed = '请选择'
        reducpointsum = 0
        cpointuseBonus = ''
        pointDeductionModelListnew.map((item) => {
          item.pointtext = `${item.bonus}积分抵扣${item.amount}元`
          item.curpoint = false
        })
        pointDeductionModelListnew = [...pointDeductionModelListnew, { pointtext: '不使用' }]
      }

      this.setData({
        curidx: idx,
        totalcount,
        totalcountnew: totalcount,
        displaycount,
        plusprice,
        payButtonStatus,
        deductionCouponInfoList,
        pointDeductionModelListnew,
        hasCouponDeduction,
        hasPointDeduction,
        archchosed,
        pointchosed,
        reducearchsum,
        reducpointsum,
        carchvCode,
        cpointuseBonus
      })
    },

    // 点击充值
    gotocharge () {
      this.setData({
        showcharge: false,
      })
    },

    //点击选择优惠券或积分
    choosefee (e) {
      let idx = e.currentTarget.dataset.ctype
      let isshowfree = this.data.isshowfree
      let isshowpoint = this.data.isshowpoint
      isshowfree = idx == 1 ? true : false
      isshowpoint = idx == 2 ? true : false
      this.setData({
        isshowfree,
        isshowpoint,
        choosetype: idx,
      })
    },

    //选择具体的优惠
    tapfree (e) {
      let idx = e.currentTarget.dataset.index
      let deductionCouponInfoList = this.data.deductionCouponInfoList
      deductionCouponInfoList[idx].curfree = !deductionCouponInfoList[idx].curfree
      this.setData({
        deductionCouponInfoList,
      })
    },

    //选择具体的积分
    tappoint (e) {
      let idx = e.currentTarget.dataset.index
      let pointDeductionModelListnew = this.data.pointDeductionModelListnew
      pointDeductionModelListnew.forEach((item) => {
        item.curpoint = false
      })
      pointDeductionModelListnew[idx].curpoint = true
      this.setData({
        pointDeductionModelListnew,
        curpoint: idx,
      })
    },

    //关闭优惠弹框
    closepalfree () {
      this.setData({
        isshowfree: false,
      })
    },

    //关闭积分弹框
    closepalpoint () {
      this.setData({
        isshowpoint: false,
      })
    },

    //确定优惠券抵扣
    confirmfree () {
      let deductionCouponInfoList = this.data.deductionCouponInfoList
      let str = ''
      let arr2 = []
      let arr3 = []
      let arr1 = deductionCouponInfoList.filter((item) => {
        return item.curfree == true
      })
      if (arr1.length > 0) {
        arr1.map((item) => {
          arr2.push(item.couponName)
          arr3.push(item.vCode)
        })
        //选中的券名称
        str = arr2.join(',')
      } else {
        arr3 = []
        str = `请选择，${deductionCouponInfoList.length}张券可使用`
      }

      this.setData({
        isshowfree: false,
        archchosed: str,
        carchvCode: arr3,
      })
      this.caculetfree()
    },

    //确定积分抵扣
    confirmpoint () {
      let pointDeductionModelListnew = this.data.pointDeductionModelListnew
      let pointchosed = this.data.pointchosed
      let curpoint = this.data.curpoint
      if (pointDeductionModelListnew[curpoint].pointtext == "不使用") {
        pointchosed = '请选择'
        this.setData({
          cpointuseBonus: 0,
        })
      } else {
        pointchosed = pointDeductionModelListnew[curpoint].pointtext
        this.setData({
          cpointuseBonus: pointDeductionModelListnew[curpoint].bonus
        })
      }
      this.setData({
        isshowpoint: false,
        pointchosed,
      })
      this.caculetfree()
    },

    // 去充值
    chargeclick () {
      if(common.isNullOrEmpty(this.data.totalcount)){
        common.showToast('请先选择充值金额')
        return
      }else{
        if (this.data.plusprice >= 1000) {
          // 如果卡内余额大于1000要登记,显示登记弹框
          this.setData({
            isregister: true,
          })
          return
        } else {
          // 不足1000直接支付
          this.gocharge()
        }
      }
    },

    //计算优惠积分支付后的价格
    caculetfree () {
      let totalcount = this.data.totalcount
      let deductionCouponInfoList = this.data.deductionCouponInfoList
      let pointDeductionModelListnew = this.data.pointDeductionModelListnew
      let reducearchsum = 0
      let reducpointsum = 0

      //筛选选中的优惠券
      if (this.data.hasCouponDeduction) {
        let arr1 = deductionCouponInfoList.filter((item) => {
          return item.curfree == true
        })
        //如果有勾选优惠券
        if (arr1.length > 0) {
          arr1.forEach((item) => {
            reducearchsum += Number(item.reduceMoney)
          })
        }
      }

      //选中的积分扣减
      if (this.data.hasPointDeduction) {
        if (!common.isNullOrEmpty(this.data.pointchosed) && this.data.pointchosed != '请选择') {
          let arr2 = pointDeductionModelListnew.filter((item) => {
            return item.curpoint == true
          })
          //如果有勾选积分抵扣
          if (arr2.length > 0) {
            reducpointsum = arr2[0].amount
          }
        }
      }

      //最后的价格
      let sumtotal = (totalcount - (reducearchsum + reducpointsum)).toFixed(2)
      let sumcount = sumtotal < 0 ? 0 : sumtotal
      this.setData({
        totalcountnew: sumcount,
      })
    },

    // 去充值
    gocharge (e) {
      let maindata = this.data.maindata
      let registrationNo = this.data.plusprice >= 1000 && !common.isNullOrEmpty(e.detail) ? e.detail : ''
      console.log('registrationNo', registrationNo)
      let postData = {
        MallID: getApp().globalData.mallId,
        callbackUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/payResult?orderNo=`,
        cardName: maindata.cardName,
        cardNo: maindata.cardNo,
        displayAmount: this.data.displaycount,
        payAmount: this.data.totalcountnew,
        registrationNo: registrationNo,
        salesAmount: this.data.totalcount,
        useBonus: this.data.hasPointDeduction && !common.isNullOrEmpty(this.data.cpointuseBonus) ? this.data.cpointuseBonus : '',
        vCodeList: this.data.hasCouponDeduction && !common.isNullOrEmpty(this.data.carchvCode) ? this.data.carchvCode : [],
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/CardRecharge`, postData, {
        successCallback: res => {
          if (res.d.bizCode == 1) {
            let result = res.d.data
            this.setData({
              isShow: true,
              payButtonStatus: true,
            })
            if (result.orderStatus == 3) {
              //充值成功，不用拉起支付，跳走
              let url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/payResult?orderNo=${result.orderNo}`
              common.goRoutePage(url)
              return
            } else {
              this.popPay.accquireOrderInfo(result.payOrderID)
            }

          } else {
            common.showToast(res.d.msg)
          }
        },
      })
    },

    // 关闭支付弹框
    closepal1: function () {
      this.setData({
        isShow: false,
      })
      // 如果没有支付则直接跳转到订单页
      let orderUrl = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/myorderlist`
      common.goRoutePage(orderUrl, "reLaunch")
    },

    // 关闭登记弹框
    closepal2: function () {
      this.setData({
        isregister: false,
      })
    },

    // 适用商家
    getshoplist () {
      let postData = {
        MallID: getApp().globalData.mallId,
        cardActivityID: this.data.cardActivityID,
        cardNo: this.data.cardNo,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/GetShopList`, postData, {
        successCallback: res => {
          if (res.d.bizCode == 1) {
            let result = res.d.data
            let shophidenum = this.data.shophidenum
            if (!common.isNullOrEmpty(result)) {
              result.map(item => {
                item.logo = common.formatImgUrl(item.logo, 80, 80, 1, 100, '_raw')
              })
              if (result.length > 5) {
                shophidenum = result.length - 5
              }
              let shopdatanew = result.length > 5 ? result.slice(0, 5) : result
              this.setData({
                shopdata: result,
                shopdatanew,
                shophidenum,
              })
            }
          }
        },
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      this.setData({
        showcharge: true,
        payButtonStatus: false,
      })
      this.popPay = this.selectComponent('#popPay')
    },

    // 打开电话弹窗
    openPhoneModal: function () {
      this.setData({
        isShowPhoneModal: true,
      })
    },
    // 关闭电话弹窗
    closePhoneModal: function () {
      this.setData({
        isShowPhoneModal: false,
      })
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () { },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () { },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () { },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () { },
  })
)

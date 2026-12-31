const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

const app = getApp()

Page(
  master.build({
    data: {
      orderdetail: {},
      isshowtip: false, // 面值超额提示
      isshowalltip: false,
      isShow: false, // 支付组件
      buynum: 1, // 购买数量
      payButtonStatus: false,
      isregister: false,
      cardinfo: {},
      deductionCouponInfoList: null,  //可用优惠券
      pointDeductionModelList: null,  // 可用积分
      isshowfree: false,//显示优惠弹框
      isshowpoint: false, //显示积分弹框
      pointchosed: '请选择',
      archchosed:'',
      carchvCode:[],
      cpointuseBonus:'',
      reducearchsum:'',
      reducpointsum:'',
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.data.cardActivityID = options?.cardActivityID
    },

    // 查询顶部轮播文案和待领取卡
    getPurchaseCardDetail () {
      let postData = {
        MallID: getApp().globalData.mallId,
        cardActivityID: this.data.cardActivityID,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/getPurchaseCardDetail`, postData, {
        successCallback: res => {
          if (res.d.bizCode == 1) {
            let result = res.d.data
            let isshowtip = this.data.isshowtip
            let isshowalltip = this.data.isshowalltip

            if (!common.isNullOrEmpty(result)) {
              result.cardImage = common.formatImgUrl(result.cardDetailImage, 670, 375, 1, 100, '_raw')
              result.totalpriceold = result.salesAmount * 1
              result.freeprice = result.expansionAmount * 1
              result.totalpricenew = result.salesAmount * 1
              //默认数量为1个时的应付价格
              result.totalpricelast = result.salesAmount * 1
              result.totalpricenew1 = result.displayAmount * 1
              isshowtip = result.totalpricenew1 > 1000 && result.totalpricenew1 <= 10000 ? true : false
              isshowalltip = result.totalpricenew1 >= 10000 ? true : false

              this.setData({
                orderdetail: result,
                isshowtip,
                isshowalltip,
              })
            }
          }
        },
      })
    },

    //获取购卡抵扣配置
    getPurchaseConfig () {
      let postData = {
        MallID: getApp().globalData.mallId,
        cardActivityID: this.data.cardActivityID,
        num: this.data.buynum,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/GetPurchaseCardDeductionConfig`, postData, {
        successCallback: res => {
          if (res.d.bizCode == 1) {
            let result = res.d.data
            let pointDeductionModelList = this.data.pointDeductionModelList
            let deductionCouponInfoList = this.data.deductionCouponInfoList
            let archchosed = this.data.archchosed
            pointDeductionModelList = result.pointDeductionModelList || []
            deductionCouponInfoList = result.deductionCouponInfoList || []
            if (deductionCouponInfoList.length > 0) {
              archchosed = `请选择，${deductionCouponInfoList.length}张券可使用`
            }

            if (pointDeductionModelList.length > 0) {
              pointDeductionModelList.map((item) => {
                item.pointtext = `${item.bonus}积分抵扣${item.amount}元`
              })
              pointDeductionModelList = [...pointDeductionModelList, { pointtext: '不使用' }]
            }
            this.setData({
              deductionCouponInfoList,
              pointDeductionModelList,
              hasCouponDeduction: result.hasCouponDeduction,
              hasPointDeduction: result.hasPointDeduction,
              archchosed,
            })
          }
        }
      })
    },

    // 加减控件
    callbackA (e) {
      let orderdetail = this.data.orderdetail
      let addnum = parseInt(e.detail.count)
      let isshowtip = this.data.isshowtip
      let isshowalltip = this.data.isshowalltip
      let payButtonStatus = this.data.payButtonStatus
      let archchosed = this.data.archchosed
      let pointchosed = this.data.pointchosed
      let reducearchsum = this.data.reducearchsum
      let reducpointsum = this.data.reducpointsum
      let deductionCouponInfoList = this.data.deductionCouponInfoList
      let pointDeductionModelList = this.data.pointDeductionModelList
      let carchvCode = this.data.carchvCode
      let cpointuseBonus = this.data.cpointuseBonus
      orderdetail.totalpriceold = (orderdetail.displayAmount * addnum).toFixed(2)
      orderdetail.freeprice = (orderdetail.expansionAmount * addnum).toFixed(2)
      orderdetail.totalpricenew = (orderdetail.salesAmount * addnum).toFixed(2)
      orderdetail.totalpricelast = (orderdetail.salesAmount * addnum).toFixed(2)
      // 总面值
      orderdetail.totalpricenew1 = (orderdetail.displayAmount * addnum).toFixed(2)
      isshowtip = orderdetail.totalpricenew1 > 1000 && orderdetail.totalpricenew1 <= 10000 ? true : false
      isshowalltip = orderdetail.totalpricenew1 >= 10000 ? true : false

      //如果选择了优惠券和积分扣减后购买数量有变则充值
      if (addnum != this.data.buynum) {
        if (this.data.hasCouponDeduction) {
          archchosed = `请选择，${this.data.deductionCouponInfoList.length}张券可使用`
          reducearchsum = 0
          carchvCode = []
          deductionCouponInfoList.forEach((item) => {
            item.curfree = false
            item.disabled = false
          })
        }
        if (this.data.hasPointDeduction) {
          pointchosed = "请选择"
          reducpointsum = 0
          cpointuseBonus = ''
          pointDeductionModelList.forEach((item) => {
            item.curpoint = false
            item.disabled = false
          })
        }
      }
      //大于5000 按钮置灰
      payButtonStatus = orderdetail.totalpricenew1 >= 10000 ? true : false
      this.setData({
        orderdetail,
        buynum: addnum,
        isshowtip,
        isshowalltip,
        payButtonStatus,
        archchosed,
        pointchosed,
        carchvCode,
        cpointuseBonus,
        reducearchsum,
        reducpointsum,
        deductionCouponInfoList,
        pointDeductionModelList
      })
      this.getPurchaseConfig()
      // this.caculetfree()
    },

    // 去充值
    chargeclick () {
      let orderdetail = this.data.orderdetail
      let cardinfo = this.data.cardinfo
      cardinfo.num = this.data.buynum
      cardinfo.cardNo = orderdetail.cardActivityNo
      cardinfo.cardActivityID = orderdetail.cardActivityID
      if (this.data.orderdetail.totalpricenew1 >= 10000) {
        //大于10000 按钮置灰
        this.setData({
          payButtonStatus: true,
        })
        return
      } else if (this.data.orderdetail.totalpricenew1 > 1000 && this.data.orderdetail.totalpricenew1 < 10000) {
        // 如果单笔订单金额大于1000要登记,显示登记弹框
        this.setData({
          isregister: true,
          cardinfo,
        })
        return
      } else {
        // 不足1000直接支付
        this.gocharge()
      }
    },

    // 去支付
    gocharge () {
      let postData = {
        MallID: getApp().globalData.mallId,
        callbackUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/payResult?orderNo=`,
        cardActivityID: this.data.cardActivityID,
        num: this.data.buynum,
        registrationNo: this.data.orderdetail.cardActivityNo,
        useBonus: this.data.hasPointDeduction && !common.isNullOrEmpty(this.data.cpointuseBonus) ? this.data.cpointuseBonus : '',
        vCodeList: this.data.hasCouponDeduction && !common.isNullOrEmpty(this.data.carchvCode) ? this.data.carchvCode : [],
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/PurchaseCard`, postData, {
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

    // 关闭支付
    closepal: function () {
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

    //点击选择优惠券或积分
    choosefee (e) {
      let idx = e.currentTarget.dataset.ctype
      let isshowfree = this.data.isshowfree
      let isshowpoint = this.data.isshowpoint
      if(this.data.orderdetail.totalpricelast=="0.00"){
        if(idx==2){
          if(this.data.pointchosed.includes('请选择')){
            //如果选择了优惠券足够抵扣金额，则不需要再选择积分
            common.showToast("优惠券已足够抵用金额，无需使用积分")
          }else{
            this.setData({
              isshowpoint:true,
            })
          }
        }else{
          console.log('archchosed',this.data.archchosed)
          if(this.data.archchosed.includes('请选择')){
            //如果选择了积分足够抵扣金额，则不需要再选择优惠券
            common.showToast("积分已足够全部抵用金额，无需使用优惠券")
          }else{
            this.setData({
              isshowfree:true,
            })
          }
        }
        return
      }else{
        isshowfree = idx == 1 ? true : false
        isshowpoint = idx == 2 ? true : false
        this.setData({
          isshowfree,
          isshowpoint,
        })
      }
    },

    //选择具体的优惠
    tapfree (e) {
      let idx = e.currentTarget.dataset.index
      let deductionCouponInfoList = this.data.deductionCouponInfoList
      if(!deductionCouponInfoList[idx].disabled){
        deductionCouponInfoList[idx].curfree = !deductionCouponInfoList[idx].curfree
      }
      this.setData({
        deductionCouponInfoList,
      })
      this.caculetfree()
    },

    //选择具体的积分
    tappoint (e) {
      let idx = e.currentTarget.dataset.index
      let pointDeductionModelList = this.data.pointDeductionModelList
      pointDeductionModelList.forEach((item) => {
        item.curpoint = false
      })
      if(!pointDeductionModelList[idx].disabled){
        pointDeductionModelList[idx].curpoint = true
      }
      this.setData({
        pointDeductionModelList,
        curpoint: idx,
      })
      this.caculetfree()
    },

    //关闭优惠弹框
    closepalfree () {
      let deductionCouponInfoList = this.data.deductionCouponInfoList
      deductionCouponInfoList.forEach((item) => {
        item.curfree = false
      })
      this.setData({
        isshowfree: false,
        deductionCouponInfoList
      })
      this.caculetfree()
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
        this.setData({
          reducearchsum: 0
        })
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
      let pointDeductionModelList = this.data.pointDeductionModelList
      let pointchosed = this.data.pointchosed
      let curpoint = this.data.curpoint
      if (pointDeductionModelList[curpoint].pointtext == "不使用") {
        pointchosed = '请选择'
        this.setData({
          cpointuseBonus: 0,
          reducpointsum: 0,
        })
      } else {
        pointchosed = pointDeductionModelList[curpoint].pointtext
        this.setData({
          cpointuseBonus: pointDeductionModelList[curpoint].bonus
        })
      }
      this.setData({
        isshowpoint: false,
        pointchosed,
      })
      this.caculetfree()
    },

    //计算优惠积分支付后的价格
    caculetfree () {
      let orderdetail = this.data.orderdetail
      let deductionCouponInfoList = this.data.deductionCouponInfoList
      let pointDeductionModelList = this.data.pointDeductionModelList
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
        } else {
          reducearchsum = 0
        }
      }

      //选中的积分扣减
      if (this.data.hasPointDeduction) {
        if (!common.isNullOrEmpty(this.data.pointchosed) && this.data.pointchosed != '请选择') {
          let arr2 = pointDeductionModelList.filter((item) => {
            return item.curpoint == true
          })
          //如果有勾选积分抵扣
          if (arr2.length > 0) {
            reducpointsum = arr2[0].amount
          }
        }
      }

      //最后的价格
      let oldprice = Number(orderdetail.totalpricenew)
      let sumtotal = oldprice - (reducearchsum + reducpointsum)
      let sumcount = sumtotal < 0 ? 0 : sumtotal
      orderdetail.totalpricelast = sumcount.toFixed(2)

      if(orderdetail.totalpricelast=='0.00'){
        //如果选择了一个优惠券金额已经抵扣完，则其它优惠券灰掉
        deductionCouponInfoList.forEach((ditem)=>{
          if(!ditem.curfree){
            ditem.disabled=true
          }else{
            ditem.disabled=false
          }
        })

        pointDeductionModelList.forEach((pitem)=>{
          if(pitem.curpoint){
            pitem.disabled=false
          }
        })
      }else{
        deductionCouponInfoList.forEach((ditem)=>{
          if(!ditem.curfree){
            ditem.disabled=false
          }
        })
        pointDeductionModelList.forEach((pitem)=>{
          if(!pitem.curpoint){
            pitem.disabled=false
          }
        })
      }
      this.setData({
        orderdetail,
        reducearchsum,
        reducpointsum,
        deductionCouponInfoList,
        pointDeductionModelList,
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
      this.setData({
        payButtonStatus: false,
        pointchosed: '请选择',
      })
      this.popPay = this.selectComponent('#popPay')
      this.getPurchaseCardDetail()
      this.getPurchaseConfig()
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

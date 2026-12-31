const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const md5 = require('md5.js');
const app = getApp()
Page(
  master.build({

    /**
     * 页面的初始数据
     */
    data: {
      nickName:'',
      mobile:'',
      cardNo:'',
      avator:'',
      backgroundValue:'rgb(2,24,29)',
      showModal:false,
      showPop:false,
      isNotUseCoupon:true,
      shopInfo:{},
      ReduceMoney:'',  //折扣金额
      Amount:'',//输入金额
      couponList:[],
      VCode:'',
      CouponRuleNo:'',
      CouponID:'',
      CouponName:'',
      ShopID:'',
      ShopName:'',
      Pwd:'',
      PayAmount:'',
      showBoard:false,
      showCoupon:false,
      couponType:'',
      couponList2:[],
      balanceAmount:''

    },

    closeModal () {
      this.setData({
        showModal:false
      })
    },
    inputChange (e) {
      const value = e.detail;
      this.setData({
        Amount:value
      })
    },
    inputClick (e) {
      const value = e.detail;
      const disCoupon = this.data.couponList2.filter(ele => ele.Type == 2)   //折扣券
     
      const fullCounpon = this.data.couponList2.filter(ele => ele.Type == 1)   //代金券和满减券
      const filCounpon = fullCounpon.filter(ele => {
        if (ele.Deductible != null) {    //满减
          console.log('ele',ele.Deductible)
          return  ele.Deductible <= value
        } else if (ele.Deductible == null ){  //代金券
          return ele.ReduceMoney <= value
        }
      })
      const usefull = [...disCoupon,...filCounpon]

      this.setData({
        showCoupon:true,
        Amount:value,
        showBoard:false,
        couponList:usefull
      })
      const type = this.data.couponType;
      const ReduceMoney = this.data.ReduceMoney;
      const discountAmount = this.data.discountAmount;
      this.calDiscountMoney(type,ReduceMoney,discountAmount)

    },
    bindInptAmount () {
      const couponList = this.data.couponList2
      for (const iterator of couponList) {
        iterator.sel = false
      }

      this.setData({
        isNotUseCoupon:true,
        showBoard:true,
        showCoupon:false,
        couponList,
      })
    },
    hideKeyBoard () {
      this.setData({
        showBoard:false
      })
    },
    bindbtnevent (e) {
      this.setData({
        showPop:false
      })
      if (e.detail) {
        // const Pwd = md5.hexMD5(e.detail);
        const Pwd = e.detail;
        const Amount = this.data.Amount
        const ReduceMoney = this.data.ReduceMoney;
        const isNotUseCoupon = this.data.isNotUseCoupon

        const VCode = this.data.VCode
        const CouponRuleNo = this.data.CouponRuleNo
        const CouponID = this.data.CouponID
        const CouponName = this.data.CouponName
      
        const ShopID = this.data.ShopID
        const postData = {
          MallId:getApp().globalData.mallId,
          ShopID,
          ShopName:this.data.shopInfo.ShopName,
          Amount,
          Pwd
        }
        if (!isNotUseCoupon) {   //使用优惠券
          postData.VCode = VCode
          postData.CouponRuleNo = CouponRuleNo
          postData.CouponID = CouponID
          postData.CouponName = CouponName,
          postData.DiscountAmount = ReduceMoney
          postData.PayAmount = Amount - ReduceMoney
        } else {
          postData.PayAmount = Amount
        }
        wx.showLoading({
          title: '支付中',
          mask:true
        })
        common.invokeAPI(`${getApp().globalData.domain}api/custom/deposit/Order`,postData,{
          successCallback:(res) => {
            console.log('支付',res)
            wx.hideLoading()
            const id = res.d;
            const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/deposit/payOrder?id=${id}`
            common.goRoutePage(url)
          },
          errorCallback:(err) => {
            console.log('支付err',err)
            wx.hideLoading()
            if (err.e) {
              common.showToast(err.e)
            } else {
              common.showToast('支付时间超时，请稍后再试')
            }
          }
        })
      }
    },
    bindAmount (e) {
      const value = e.detail.value.trim();
      const couponList = this.data.couponList
      this.setData({
        Amount:value
      })
        if (!value) {
          for (const iterator of couponList) {
            iterator.sel = false
          }
          this.setData({
            isNotUseCoupon:true,
            couponList:this.data.couponList
          })
        } 
      
    },
    notUseCoupon () {
      const Amount = this.data.Amount;
      if (!Amount) {
        return;
      }
      const isNotUseCoupon = this.data.isNotUseCoupon;
      const couponList = this.data.couponList;

      if (isNotUseCoupon) {
        return;
      }
     
      for (const iterator of couponList) {
        iterator.sel = false
      }
      this.setData({
        isNotUseCoupon:true,
        couponList:this.data.couponList,
        PayAmount:Amount,
        ReduceMoney:''
      })
    },
    selCoupon (e) {
      console.log(e)
      const Amount = this.data.Amount;
      if (!Amount) {
        return;
      }
      const isSel = e.currentTarget.dataset.sel;
      const couponList = this.data.couponList;
      const index = e.currentTarget.dataset.index;
      let ReduceMoney = e.currentTarget.dataset.money;
      const type = e.currentTarget.dataset.type;
      const discountAmount = e.currentTarget.dataset.discountamount;
      const VCode = e.currentTarget.dataset.vcode;
      const CouponRuleNo = e.currentTarget.dataset.ruleno;
      const CouponID = e.currentTarget.dataset.couponid;
      const CouponName = e.currentTarget.dataset.couponname;

      console.log('discountAmount',discountAmount)
      console.log('type',type)


      for (const iterator of couponList) {
        iterator.sel = false
      }
      couponList[index].sel = !isSel
      if (!isSel) {
        this.setData({
          isNotUseCoupon:false
        })
      } else {
        this.setData({
          isNotUseCoupon:true
        })
      }
      this.setData({
        couponList:this.data.couponList,
        VCode,
        CouponRuleNo,
        CouponID,
        CouponName,
        couponType:type,
        discountAmount
      })
      this.calDiscountMoney(type,ReduceMoney,discountAmount)
     
    },
    calDiscountMoney (type,ReduceMoney,discountAmount) {
      if (type == 1) {
        this.setData({
          ReduceMoney
        })
      } else if (type == 2) {
        ReduceMoney = this.data.Amount * discountAmount / 10
        this.setData({
          ReduceMoney
          
        })
      }
    },
    confirmPay () {
      const Amount = this.data.Amount;
      const ReduceMoney = this.data.ReduceMoney;
      const isNotUseCoupon = this.data.isNotUseCoupon;

      let PayAmount = 0
      if (!Amount) {
        return;
      }
      if (!isNotUseCoupon) {   //使用优惠券
        PayAmount = Amount - ReduceMoney
      } else {
        PayAmount = Amount
      }
      this.setData({
        PayAmount
      })
      const balanceAmount = this.data.balanceAmount;
      if (PayAmount > balanceAmount) {
        this.setData({
          showModal:true
        })
        return;
      }
      this.setData({
        showPop:true
      })
    },
    _getCounpon () {
      const SHopId = this.data.ShopID
      const postData ={
        MallID:getApp().globalData.mallId,
        SHopId
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/deposit/GetMyCoupons`,postData,{
        successCallback:(res) => {
          console.log('券',res)
          const couponList = res.d;
          if (couponList && couponList.length > 0) {
            for (const iterator of couponList) {
              iterator.sel = false
            }
          }
          this.setData({
            couponList,
            couponList2:couponList
          })

        }
      })
    },
    _getShopInfo () {
      const ShopID = this.data.ShopID
      const postData ={
        MallId:getApp().globalData.mallId,
        ShopID
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/deposit/getshop`,postData,{
        successCallback:(res) => {
          console.log('商户信息',res)
          this.setData({
            shopInfo:res.d
          })
        }
      })

    },
    _getuserAmount () {
      const pastData ={
        MallId:getApp().globalData.mallId,
        CardNo:this.data.cardNo
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/deposit/GetDepositAomunt`,pastData,{
        successCallback:(res) => {
          console.log('用户余额',res)
          this.setData({
            balanceAmount:res.d
          })
        }
      })
    },
    _getUserInfo () {
      const pastData ={
        MallId:getApp().globalData.mallId
      }
      common.invokeAPI(`${getApp().globalData.domain}api/user/user/GetUserAndMallCard`,pastData,{
        successCallback:(res) => {
          console.log('res',res)
          if (res.d) {
            this.setData({
              nickName:res.d.NickName,
              mobile:res.d.Mobile,
              cardNo:res.d.CardNo,
              avator:common.getAvatar(res.d.Avatar)
            })
            this._getuserAmount()
          }
        }
      })
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      console.log('options11',options)
      const ShopID = options.ShopID;
      this.setData({
        ShopID
      })
      this._getUserInfo()
      this._getShopInfo()
      this._getCounpon()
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
      
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {

    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {

    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {

    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {

    },
  })
)
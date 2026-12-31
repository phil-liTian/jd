const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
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
      Amount:'',//输入金额
      showBoard:false,
      showCoupon:false,
      balanceAmount:'',
      BonusExchange:'',
      bonusAmount:'',
      canChangePoint:0, //最多兑换积分
      BonusExchangeDes:'',
      changeTxt:''
    },

    closeModal () {
      this.setData({
        showModal:false
      })
    },
    inputChange (e) {
      const value = e.detail;
      const BonusExchange = this.data.BonusExchange;
      const bonusAmount = this.data.bonusAmount
       
      const needMoney = (value * BonusExchange / bonusAmount).toFixed(2)
      this.setData({
        Amount:value,
        needMoney
      })
    },
    inputClick (e) {
      const value = e.detail;
      const BonusExchange = this.data.BonusExchange;
      const bonusAmount = this.data.bonusAmount
      const needMoney = (value * BonusExchange / bonusAmount).toFixed(2)
      console.log('needMoney',needMoney)
      this.setData({
        Amount:value,
        needMoney,
        showBoard:false,
      })
    },
    bindInptAmount () {
      this.setData({
        showBoard:true,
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
        const Pwd = e.detail;
        const Bonus = this.data.Amount
        const postData = {
          MallId:getApp().globalData.mallId,
          Bonus,
          Pwd
        }
        console.log('Bonus',Bonus)
        wx.showLoading({
          title: '支付中',
          mask:true
        })
        common.invokeAPI(`${getApp().globalData.domain}api/custom/Deposit/ExchangeBonus`,postData,{
          successCallback:(res) => {
            wx.hideLoading()
            console.log('支付',res)
            const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/exchange/changeSuccess?Bonus=${Bonus}`
            common.goRoutePage(url)
          },
          errorCallback:(err) => {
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
      this.setData({
        Amount:value
      })
    },

    calDiscountMoney (type,ReduceMoney,discountAmount) {
     
    },
    confirmPay () {
      const Amount = this.data.Amount;
      const needMoney = this.data.needMoney
      const balanceAmount = this.data.balanceAmount
      if (!Amount) {
        return;
      }
      const changeTxt = this.data.changeTxt;
      if (changeTxt) {
        common.showToast(changeTxt)
        return;
      }
      if (needMoney > balanceAmount) {
        common.showToast('余额不足');
        return;
      }
      this.setData({
        showPop:true
      })
    },
    _getBalanceConfig () {
      const postData = {
        MallID:getApp().globalData.mallId
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/deposit/GetDepositExchangeConfig`,postData,{
        successCallback:(res) => {
          if (res.d) {
         
          }
        }
      })
    },
    _getuserAmount () {
      const postData ={
        MallId:getApp().globalData.mallId,
        CardNo:this.data.cardNo
      }
      const postData1 ={
        MallId:getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/deposit/GetDepositAomunt`,postData,{
        successCallback:async (res) => {
          console.log('用户余额',res)
          const data = await  common.invokeAPI(`${getApp().globalData.domain}api/custom/deposit/GetDepositExchangeConfig`,postData1)
          if (data.d.Amount) {
            const BonusExchange = data.d.Amount
            const bonusAmount = data.d.Bonus
            const BonusExchangeDes = data.d.BonusExchangeDes;
            const StartTime = new Date(data.d.StartTime).getTime();
            const EndTime =  new Date(data.d.EndTime).getTime();
            const currentTime = new Date().getTime()
            if (currentTime > EndTime  ) {
              this.setData({
                  changeTxt:'兑换活动已结束'
              })
            }
            if (currentTime < StartTime  ) {
              this.setData({
                  changeTxt:'兑换活动未开始'
              })
            }
            const canChangePoint = Math.floor(res.d * bonusAmount / BonusExchange)
            this.setData({
              canChangePoint,
              BonusExchange,
              bonusAmount,
              BonusExchangeDes
            })
          }
          this.setData({
            balanceAmount:res.d
          })
        }
      })
    },
    _getUserInfo () {
      wx.showLoading({
        title: '加载中',
        mask:true
      })
      const pastData ={
        MallId:getApp().globalData.mallId
      }
      common.invokeAPI(`${getApp().globalData.domain}api/user/user/GetUserAndMallCard`,pastData,{
        successCallback:(res) => {
          if (res.d) {
            wx.hideLoading()
            this.setData({
              nickName:res.d.NickName,
              mobile:res.d.Mobile,
              cardNo:res.d.CardNo,
              avator:common.getAvatar(res.d.Avatar)
            })
            this._getuserAmount()
          }
        },
        errorCallback:(err) => {
          wx.hideLoading()
          common.showToast(err.e)
        }
      })
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
     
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
      this.data.Amount =''
      this.data.canChangePoint = ''
      this._getUserInfo()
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
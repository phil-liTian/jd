const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const app = getApp()
Page(
  master.build({

    /**
     * 页面的初始数据
     */
    data: {
      backgroundValue:'rgb(2,24,29)',
      orderDetail:{},
      nickName:"",
      mobile:'',
      cardNo:'',
      Amount:'',
      DiscountAmount:''
    },
    goOrder () {
      const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/deposit/orderList`
      common.goRoutePage(url)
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
            })
          }
        }
      })
    },
   
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      console.log('options',options)
      this._getUserInfo()
      const id = options.id;
      this._getOrderDetail(id)
    },
    _getOrderDetail (id) {
      const postData = {
        MallId:getApp().globalData.mallId,
        ID:id
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/deposit/GetOrder`,postData,{
        successCallback:(res) => {
          console.log('订单详情',res)
          this.setData({
            orderDetail:res.d,
            Amount:res.d.Amount.toFixed(2),
            DiscountAmount:res.d.DiscountAmount.toFixed(2)
          })
        }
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
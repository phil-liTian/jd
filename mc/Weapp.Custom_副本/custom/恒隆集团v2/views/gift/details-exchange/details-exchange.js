const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const obj = require('../../../extra/utils.js')
var $mid = getApp().globalData.mallId
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight:  getApp().globalData.statusBarHeight + 44,
      obj: {},
      isShow: false,
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.data.code = options?.code
      this.getDetail()
    },
    // 展示出弹窗
    showPop (e) {
      let isShow = false
      if(e.currentTarget.dataset.status == 1){
        isShow = true
      }
      this.setData({
        isShow: isShow,
      })
    },
    // 获取礼品详情数据
    getDetail () {
      let postData = {
        MallId: getApp().globalData.mallId,
        RedempCode: this.data.code,
      }
      
      wx.showLoading({
        title: '取消中',
      })
      common.invokeAPI(`${getApp().globalData.domain}api/custom/hl/GetRedemptionRecord`, postData, {
        successCallback: res => {
          wx.hideLoading()
          if(res.m==1& !common.isNullOrEmpty(res.d)){
            let result = res.d.RedemptionRecord
            result.unitPrice = obj.toThousands(result.DeductedPoints / result.Quantity)
            if(result.Status=='100000001'){
              result.statusText = '已领取'
              result.statusico = 'tico1'
            }else if(result.Status=='100000005'){
              result.statusText = '待领取'
              result.statusico = 'tico2'
            }else if(result.Status=='100000002'){
              result.statusText = '已取消'
              result.statusico = 'tico3'
            }else if(result.Status=='100000003'){
              result.statusText = '已过期'
              result.statusico = 'tico4'
            }else if(result.Status=='100000006'){
              result.statusText = '已使用'
              result.statusico = 'tico5'
            }
            result.RewardThumbnailUrl = !common.isNullOrEmpty(result.RewardThumbnailUrl)?result.RewardThumbnailUrl:'https://i1.mallcoo.cn/sp_mall/73j8134e-4e1f-4ef1-9560-cafd79e6fcf7.png'
            this.setData({
              obj:result,
            })
          }
        },
      })
    },
    
    // 取消兑换
    catchExchange () {
      this.setData({
        isShow: false,
      })
      let that = this
      let postData = {
        MallId: getApp().globalData.mallId,
        RedempCode: this.data.obj.RedempCode,
      }
      wx.showLoading({
        title: '取消中',
      })
      common.invokeAPI(`${getApp().globalData.domain}api/custom/hl/GetVoidRedemption`, postData, {
        successCallback (res)   {
          wx.hideLoading()
          if(res.d){
            wx.showToast({
              title: res.d.ReturnMessage,
              icon: 'none',
              duration: 1000,
            })
            getApp().globalData.catchObj = JSON.stringify(res.d)
            let urlCatch = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/HL/PointRewardOrderCancel`
            common.goRoutePage(urlCatch)
          }
        },
        errorCallback (err) {
          wx.hideLoading()
          wx.showToast({
            title: err.e,
            icon: 'none',
            duration: 1000,
          })
        },
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},
    
  })
)

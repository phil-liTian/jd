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
      url: `${getApp().globalData.domain}a/successexchange/${getApp().globalData.mallId}`, 
      unitPoints: 0,
      allPonints: 0,
      unitPointsShow: 0,
      allPonintsShow: 0,
      num: 1,
      name: '',
      img: '',
      id: '',
      exchangeUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/hl/pointshop?t=1`,
      RedempClause: '',
      showShopIdea:true,
    },
    getList () {
      let that = this
      let postData = {
        MallId: getApp().globalData.mallId,
        PageIndex: that.data.PageIndex,
        PageSize: 10,
        RewardUse: 100000002,
        MinPoint:-1,
        MaxPoint:-1,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/hl/GetRewardList`, postData, {
        successCallback (res)   {
          if(res.d){
            // 整理数据
            var data = that.handleData(res.d.RewardList)
            that.setData({
              rewardList: data.concat(that.data.rewardList),
              maxIndex: Math.floor(res.d.RecordCount),
            })
          }
        },
      })
    },
    // 计算所需积分
    getNum () {
      let unitPoints = this.data.unitPoints,
      num = this.data.num
      this.setData({
        allPonints: unitPoints * num,
        allPonintsShow: obj.toThousands(unitPoints * num),
      })
    },
    changeNum (e) {
      let status = e.currentTarget.dataset.status
      if(status == 'add'){
        this.data.num++
      }else{
        this.data.num > 1 ? this.data.num-- : 1 
      }
      this.setData({
        num: this.data.num,
      }, function () {
        this.getNum()        
      })
      // wx.showToast({
      //   title: '兑换失败',
      //   icon: 'none',
      //   duration: 1000
      // })
    },
    // 立即兑换
    exchange () {
      let that = this
      let postData = {
        MallID: getApp().globalData.mallId,
        RewardCode: `${this.data.id}`,
        RewardQuantity: Number(this.data.num),
      }
      wx.showLoading({
        title: '兑换中',
        mask: true,
      })
      common.invokeAPI(`${getApp().globalData.domain}api/custom/hl/GetRewardRedemption`, postData, {
        successCallback (res)   {
          wx.hideToast()
          if(res.d){
            that.next()
          }
        },
        errorCallback (err) {
          wx.hideToast()
          wx.showToast({
            title: err.e,
            icon: 'none',
            duration: 2000,
          })
        },
      })
    },
    // 兑换成功
    next () {
      let imgUrl = encodeURIComponent(this.data.img)
      let url = 
      `${getApp().globalData.domain  
      }a/custom/${getApp().globalData.mallId}/HL/PointRewardSuccess?name=${  
      this.data.name  
      }&points=${  
      this.data.allPonints  
      }&img=${imgUrl  
      }&id=${this.data.id 
      }&num=${this.data.num  
      }&RedempClause=${this.data.RedempClause}`
      common.goRoutePage(url)
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      let that = this
      console.log(options)
      this.setData({
        unitPoints: options.points,
        unitPointsShow: obj.toThousands(options.points),
        name: decodeURIComponent(options.name),
        img: decodeURIComponent(options.img),
        id: options.id,
        RedempClause: options.RedempClause,
      }, function () {
        that.getNum()
      })
      if(
        getApp().globalData.mallId == 10127 ||
        getApp().globalData.mallId == 10126 ||
        getApp().globalData.mallId == 10208 ||
        getApp().globalData.mallId == 10209 ||
        getApp().globalData.mallId == 10086 ||
        getApp().globalData.mallId == 10132 ||
        getApp().globalData.mallId == 10243 ||
        getApp().globalData.mallId == 10205 ||
        getApp().globalData.mallId == 10207 ||
        getApp().globalData.mallId == 10211 ||
        getApp().globalData.mallId == 11053 ||
        getApp().globalData.mallId == 10131 ||
        getApp().globalData.mallId == 11092 ||
        getApp().globalData.mallId == 10206 ||
        getApp().globalData.mallId == 10210 ||
        getApp().globalData.mallId == 10202 ||
        getApp().globalData.mallId == 10204||
        getApp().globalData.mallId == 11407 ||
        getApp().globalData.mallId == 11408)
        {
        this.setData({
          showShopIdea:false,
        })
      }
      // this.getList()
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

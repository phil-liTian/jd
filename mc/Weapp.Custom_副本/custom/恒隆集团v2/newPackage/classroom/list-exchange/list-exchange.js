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
      url: getApp().globalData.domain + 'a/detailsexchange/'+ getApp().globalData.mallId,
      PageIndex:1,
      allArr: [],
      unArr: [],
      currentStatus: 1,
      displayList: false,
      exchangeUrl: getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + '/hl/pointshop?t=1',
      isLoad: true,
    },
    getDate() {
      let date = new Date()
      date.setTime(date.getTime() + 24*60*60*1000)
      return `${date.getFullYear()}-${date.getMonth() + 1}-${date.getDate()}`
    },
    getList() {
      let that = this
      let date = this.getDate()
      let postData = {
        BeginDate: '',
        EndDate: date,
        OrderField: 'BookEndDate',
        OrderType: 'DESC',
        MallId: getApp().globalData.mallId,
        PageIndex: that.data.PageIndex,
        PageSize: 100,
        UID: common.getCookie('_uid')
      }
      wx.showLoading({
        title: '加载中',
      })      
      common.invokeAPI(getApp().globalData.domain + 'api/custom/hl/GetRedemptionHistory', postData, {
        successCallback(res)   {
          wx.hideLoading()
          let data = res.d
          let arr = that.data.allArr
          let unArr = that.data.unArr
          if(data && data.RedemptionList.length == 0 && data.UnClaimedRedemptionList.length == 0){
            that.data.isLoad = false
            return
          }else{
            if(data){
              arr = arr.concat(that.handleData(data.RedemptionList))
              unArr = unArr.concat(that.handleData(data.UnClaimedRedemptionList))
            }
            that.setData({
              allArr: arr,
              displayList: true,
              unArr: unArr
            })
          }
        },
        errorCallback(res) {
          that.setData({
            displayList: true
          })
          wx.hideLoading()
        }
      })
    },
    handleData(data) {
      data.map(item => {
        if(item){
          switch (item.Status) {
            case 100000001: 
              item.statusText = '已领取';
              break;
            case 100000002: 
              item.statusText = '已取消';
              break;
            case 100000003: 
              item.statusText = '已过期';
              break;
            case 100000005: 
              item.statusText = '待领取';
              break;
            case 100000006: 
              item.statusText = '已使用';
              break;
          } 
          item.DeductedPointsShow = obj.toThousands(item.DeductedPoints)
        }
      })
      return data
    },
    imgLoad(e) {
      let status = e.currentTarget.dataset.status 
      let index = e.currentTarget.dataset.index
      let str = ''
      let that = this
      if(status == 0){
        str = 'allArr[' + index + '].RewardThumbnailUrl'
      }else{
        str = 'unArr['+ index + '].RewardThumbnailUrl'
      }
      this.setData({
        [str]: 'http://i1.mallcoo.cn/sp_mall//66g42f56-02b7-4546-81cf-8b9aeb3d1102.png'
      }, function(){
        console.log(getApp().globalData.defaultImgUrl)
      })
    },
    changeStatus(e) {
      let status = e.currentTarget.dataset.status
      if(status == 2 && this.data.unArr.length == 0) {
        wx.showToast({
          title: '未查询到相关数据',
          icon: 'none',
          duration: 1000
        })
      }
      this.setData({
        currentStatus: status
      })
    },
    gotoDetails(e) {
      let status = e.currentTarget.dataset.status
      let index = e.currentTarget.dataset.index
      let url = ''
      var str = ''
      if(status == 1){
        var arr = this.data.allArr
      }else{
        arr = this.data.unArr
      }
      str = JSON.stringify(arr[index])
      getApp().globalData.rewardDetails = str
      url = getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + '/HL/PointRewardDetail'
      common.goRoutePage(url)
    },
    onReachBottom() {
      this.data.PageIndex++
      this.getList()
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.getList()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      // this.getList()
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},
    
  })
)

const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
var $mid = getApp().globalData.mallId
const obj = require('../../../extra/utils.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight:  getApp().globalData.statusBarHeight + 44,
      obj: {
        AvailablePoints: '0'
      },
      exchangeUrl: getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + '/hl/pointshop?t=1',
      toberecordUrl: getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + '/hl/PointWaitReview',
      recordUrl: getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + '/hl/PointRecord',
    },
    getList() {
      let that = this
      let data = {
        MallID: getApp().globalData.mallId,
        UID: common.getCookie('_uid')
      }
      
      common.invokeAPI(getApp().globalData.domain + 'api/custom/hl/GetPointAccountInfo', data, {
        successCallback(res)   {
          if(res.d){
            var data = that.handleData(JSON.parse(res.d))
           that.setData({
             obj: data
           })
          }
        },
        errorCallback(err) {
          common.showToast("系统繁忙中，请五分钟后再试");
          that.setData({
            ['obj.AvailablePoints'] : "-"
          })
        }
      })
    },
    handleData(data) {
      data.AvailablePoints = obj.toThousands(data.AvailablePoints)
      if(data.AvailablePointsSummary){
        data.AvailablePointsSummary.map(item => {
          item.AvailablePoints = obj.toThousands(item.AvailablePoints)
        })
      }
      return data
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

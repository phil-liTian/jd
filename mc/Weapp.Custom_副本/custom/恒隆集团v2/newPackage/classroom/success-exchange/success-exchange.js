const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
var $mid = getApp().globalData.mallId
const toThousands = require('../../../extra/utils.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight:  getApp().globalData.statusBarHeight + 44,
      url: getApp().globalData.domain + 'a/custom/'+ getApp().globalData.mallId + '/HL/PointRewardOrderList',
      couponUrl:getApp().globalData.domain + 'a/coupon/'+ getApp().globalData.mallId,
      obj: {},
    },
    getList() {
      let that = this
      let postData = {
        MallId: getApp().globalData.mallId,
        PageIndex: that.data.PageIndex,
        PageSize: 10,
        RewardUse: 100000002,
        MinPoint:-1,
        MaxPoint:-1
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/hl/GetRewardList', postData, {
        successCallback(res)   {
          if(res.d){
            //整理数据
            var data = that.handleData(res.d.RewardList)
            that.setData({
              rewardList: data.concat(that.data.rewardList),
              maxIndex: Math.floor(res.d.RecordCount)
            })
          }
        }
      })
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      var obj = {
        name: unescape(options.name),
        img: decodeURIComponent(options.img),
        id: options.id,
        points: toThousands.toThousands(options.points),
        num: options.num,
        RedempClause: unescape(options.RedempClause)
      }
      this.setData({
        obj: obj
      })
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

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
      url: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/HL/PointRewardOrderList`,
      couponUrl:`${getApp().globalData.domain}a/coupon/${getApp().globalData.mallId}`,
      orderUrl:`${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/HL/PointRewardOrderList?status=2`,
      giftUrl:`${getApp().globalData.domain}a/gift/${getApp().globalData.mallId}/list`,
      obj: {},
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
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      var safeDecode = function (val) {
        if (val === undefined || val === null || val === '') return ''
        try {
          return decodeURIComponent(val)
        } catch (e) {
          return val
        }
      }
      var obj = {
        name: safeDecode(options.name),
        img: safeDecode(options.img),
        id: options.id || '',
        points: options.points ? toThousands.toThousands(options.points) : '',
        num: options.num || '',
        RedempClause: safeDecode(options.RedempClause),
        RewardType: options.RewardType || '',
        rewardmc: 0,
      }
      // 100000010 Mallcoo券  100000014 Mallcoo抽奖
      // 猫酷券和猫酷抽奖 展示“查看券包” 其余礼品展示“查看订单”
      if(options.RewardType=='100000010' || options.RewardType=='100000014'){
        obj.rewardmc = 1
      }
      this.setData({
        obj: obj,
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

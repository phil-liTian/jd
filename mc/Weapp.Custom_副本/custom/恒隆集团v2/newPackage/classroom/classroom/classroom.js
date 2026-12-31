const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
var siteCommon = require('../../../utils/config/site.js')
var $mid = getApp().globalData.mallId
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      points: '', //分数
      hlType: 0,
      rewardList: [],
      PageIndex: 1,
      maxIndex: 2,
      url: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/HL/PointRewardOrderList`,
    },
    getList () {
      if (!common.isLogin()) {
        return
      }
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
        successCallback (res) {
          if (res.d) {
            //整理数据
            var data = that.handleData(res.d.RewardList)
            that.setData({
              rewardList: data.concat(that.data.rewardList),
              maxIndex: Math.floor(res.d.RecordCount / 10),
            })
          }
        },
      })
    },
    //整理数据
    handleData (data) {
      var that = this
      data.map(item => {
        item.RequestPointsAmount = that.toThousands(item.RequestPointsAmount)
        item.RewardImages.map(res => {
          if (res.ImageApplyto == 100000001 && res.ImageType == 100000000) {
            item.imgObj = res
          }
        })
        // a\\/custom\\/\\d*\\/HL\\/PointGoodsDetail
        item.url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/HL/PointGoodsDetail?id=${item.RewardCode}`
      })
      return data
    },
    toThousands (num) {
      return (num || 0).toString().replace(/(\d)(?=(?:\d{3})+$)/g, '$1,')
    },
    //获取积分
    getTotal () {
      //获取手机号码
      let mobile = common.getCookie('_mobile')

      if (common.isNullOrEmpty(mobile)) {
        let url = this.data.pageUrl
        common.goAuthPage(url)
        return false
      }
      let that = this
      let data = {
        MallId: getApp().globalData.mallId,
        CheckMemberKey: mobile,
      }

      common.invokeAPI(`${getApp().globalData.domain}api/custom/HL/GetMemberProfile`, data, {
        successCallback (res) {
          if (res.d) {
            let mallid = getApp().globalData.mallId
            if ((
              mallid == 10126 ||
              mallid == 10127 ||
              mallid == 10232 ||
              mallid == 10008 ||
              mallid == 10208 ||
              mallid == 10209 ||
              mallid == 10086 ||
              mallid == 10132 ||
              mallid == 10243 ||
              mallid == 10205 ||
              mallid == 10207 ||
              mallid == 10211 ||
              mallid == 11053 ||
              mallid == 10131 ||
              mallid == 10087 ||
              mallid == 11092 ||
              mallid == 10206 ||
              mallid == 10210 ||
              mallid == 10202 ||
              mallid == 10204 ||
              mallid == 11407 ||
              mallid == 11408 ||
              mallid == 13159 
            )) {
              if (res.d.MemberProfile && res.d.MemberProfile.TierCode == '000000000') {//准会员
                common.goRoutePage(`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(that.pageUrl)}`, 'reLaunch')
                return
              }
              if (res.d && res.d.MemberProfile && (!res.d.mallcard || res.d.mallcard.ID == 0)) {//第三方有会员信息，MallCoo没有会员信息
                common.goRoutePage(`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/changecard?redirectUrl=${encodeURIComponent(that.pageUrl)}`, 'reLaunch')
                return
              }
            }
            that.setData({
              points: that.toThousands(res.d.MemberProfile.AvailablePoints),
            })
          }
        },
        errorCallback (err) {
          if(err.m != 10050001){
            common.showToast('系统繁忙中，请五分钟后再试')
            that.setData({
              points : '-',
            })
          }
        },
      })
    },
    onReachBottom () {
      console.log('到底')
      if (this.data.maxIndex > 0) {
        this.data.PageIndex++
        this.getList()
      }
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) { },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {
      var type = 0
      if (
        getApp().globalData.mallId == 11053 ||
        getApp().globalData.mallId == 11092 ||
        getApp().globalData.mallId == 10211 ||
        getApp().globalData.mallId == 10210 ||
        getApp().globalData.mallId == 10131 ||
        getApp().globalData.mallId == 10132 ||
        getApp().globalData.mallId == 10243 ||
        getApp().globalData.mallId == 10202 ||
        getApp().globalData.mallId == 10207 ||
        getApp().globalData.mallId == 10206 ||
        getApp().globalData.mallId == 10086 ||
        getApp().globalData.mallId == 10087 ||
        getApp().globalData.mallId == 13159 ||
        getApp().globalData.mallId == 10204 ||
        getApp().globalData.mallId == 10205 ||
        getApp().globalData.mallId == 10127 ||
        getApp().globalData.mallId == 10126 ||
        getApp().globalData.mallId == 10208 ||
        getApp().globalData.mallId == 10209 ||
        getApp().globalData.mallId == 11407 ||
        getApp().globalData.mallId == 11408
      ) {
        type = 2 //皇城恒隆，天津恒隆，上海恒隆
      }
      this.setData({
        hlType: type,
      })

      this.getList()
      this.getTotal()
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () { },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () { },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () { },
  })
)

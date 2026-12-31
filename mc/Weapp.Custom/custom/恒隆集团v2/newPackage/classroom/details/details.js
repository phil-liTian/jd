const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
var siteCommon = require('../../../utils/config/site.js')
const obj = require('../../../extra/utils.js')
var $mid = getApp().globalData.mallId
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      data: {},
      points: '',
      url: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/HL/PointRewardOrderConfim`,
    },
    getList () {
      let that = this
      let postData = {
        MallId: getApp().globalData.mallId,
        RewardCode: that.data.RewardCode,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/hl/GetRewardItem`, postData, {
        successCallback (res) {
          if (res.d) {
            var RewardItem = that.handleData(res.d.RewardItem)
            RewardItem.pointsShow = obj.toThousands(RewardItem.RequestPointsAmount)
            that.setData({
              data: RewardItem,
            })
          }
        },
      })
    },
    handleData (data) {
      var imgObj = {}
      if (!data.RewardImages || data.RewardImages.length == 0) {
        data.imgObj = {
          ImageUrl: '',
        }
      } else {
        data.RewardImages.map(item => {
          if (item && item.ImageApplyto == 100000001 && item.ImageType == 100000001) {
            data.imgObj = item
            data._type = true
          }
        })
        if (!data._type) {
          data.imgObj = {
            ImageUrl: '',
          }
        }
      }
      return data
    },
    //获取积分
    getTotal () {
      //获取手机号码
      let mobile = common.getCookie('_mobile')
      let that = this
      if (common.isNullOrEmpty(mobile)) {
        let url = this.data.pageUrl
        common.goAuthPage(url)
        return false
      }

      let data = {
        MallId: getApp().globalData.mallId,
        CheckMemberKey: mobile,
      }

      common.invokeAPI(`${getApp().globalData.domain}api/custom/HL/GetMemberProfile`, data, {
        successCallback (res) {
          if (res.d) {
            let mallid = getApp().globalData.mallId
            if (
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
              mallid == 13159 ||
              mallid == 11408) {
              if (res.d.MemberProfile && res.d.MemberProfile.TierCode == '000000000') {
                common.goRoutePage(`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(that.pageUrl)}`, 'reLaunch')
                return
              }
              if (res.d && res.d.MemberProfile && (!res.d.mallcard || res.d.mallcard.ID == 0)) {//第三方有会员信息，MallCoo没有会员信息
                common.goRoutePage(`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/changecard?redirectUrl=${encodeURIComponent(that.pageUrl)}`, 'reLaunch')
                return
              }
            }
            that.setData({
              points: obj.toThousands(res.d.MemberProfile.AvailablePoints),
            })
          }
        },
      })
    },
    //跳转链接
    gotoPage (e) {
      if (e.currentTarget.dataset.url) {
        common.goRoutePage(e.currentTarget.dataset.url)
      }
    },
    exchange () {
      let imgUrl = encodeURIComponent(this.data.data.imgObj.ImageUrl)
      let url = 
      `${getApp().globalData.domain  
      }a/custom/${getApp().globalData.mallId}/HL/PointRewardOrderConfim?name=${  
        escape(this.data.data.RewardName)  
      }&points=${  
        this.data.data.RequestPointsAmount  
      }&img=${imgUrl  
      }&id=${this.data.RewardCode  
      }&RedempClause=${escape(this.data.data.RedempClause)}`
      common.goRoutePage(url)
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.data.RewardCode = options.id
      this.getList()
      this.getTotal()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () { },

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

// views/general/activity/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      userInfo: {
        Avatar: 'sp_mall/76/91/o1/91-4197-499f-8ca1-2c2db55eec87.png',
        CardDegreedeBonus: 0,
        IsBindCard: false,
        IsCardAutoUpgrade: false,
        IsChangeMallCard: false,
        IsHasPwd: true,
        IsNeedChooseCard: false,
        IsNotFillFieldForReCreateMallCard: false,
        IsOpenCard: false,
        IsThirdCRM: false,
        IsUnbindMallCard: false,
        Mobile: '',
        NickName: '',
        SyncErrCode: 0,
        SyncState: 0,
        TotalBonus: 0,
        TotalConsume: 0,
        UpdateBonus: 0,
      },
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      this.getUserInfo()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {},

    getUserInfo() {
      if (!common.isLogin()) {
        return
      }
      let postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(this.domain + 'api/user/user/GetUserAndMallCard', postData, {
        successCallback: res => {
          if (res.d) {
            var userInfo = res.d
            if (common.isNullOrEmpty(userInfo.Avatar)) {
              userInfo.Avatar = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
            } else if (userInfo.Avatar.indexOf('http') < 0) {
              userInfo.Avatar = common.formatImgUrl(userInfo.Avatar)
            }
            this.setData({
              userInfo,
            })
          }
        },
        errorCallback(res) {},
      })
    },

    gotoLogin() {
      if (common.isLogin()) {
        common.goRoutePage(`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/obc`)
      } else {
        common.goAuthPage(this.pageUrl)
      }
    },

    gotoMiniApp() {
      wx.navigateToMiniProgram({
        appId: 'wx8876bdc7311e2d4a',
        path: `pageOther/moreGift/moreGift?activityCode=${getApp().globalData.mallId}`,
        success: result => {
          wx.showToast({
            title: '打开成功',
            icon: 'success',
            mask: true,
          })
        },
        fail: error => {},
      })
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom() {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage() {},
  })
)

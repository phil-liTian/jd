
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');

const app = getApp();

Page(master.build({
  data: {
    isdisabled: true,//按钮
    isshowpop: false, //绑定成功弹框
    lasttime: 3,
    giftcardurl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/giftcardIndex`,
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    if (!common.isLogin()) {
      let pageUrl = this.pageUrl
      common.goAuthPage(pageUrl, '', '', "redirectTo")
      return
    } else {
      this.gettext()
    }

  },

  // 监听输入
  handleinput (e) {
    let text = e.detail.value
    let type = e.currentTarget.dataset.type
    if (type == 1) {
      this.setData({
        input1: text.substr(0, 19),
        active1: text.length == 19 ? true : false,
      })
    } else {
      this.setData({
        input2: text,
        active2: text.length == 6 ? true : false,
      })
    }
    if (this.data.active1 && this.data.active2) {
      this.setData({
        isdisabled: false,
      })
    } else {
      this.setData({
        isdisabled: true,
      })
    }
  },

  // 绑卡
  bindCard () {
    if (this.data.isdisabled) return
    let postData = {
      MallID: getApp().globalData.mallId,
      cardNo: this.data.input1,
      cardPwd: this.data.input2,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/NewBindCard`, postData, {
      successCallback: res => {
        this.setData({
          isshowpop: true,
        })
        if (res.d.bizCode == 1) {
          //绑卡成功
          this.setData({
            isSuccess: true,
          })
          this.timeInterval()
        } else {
          //绑卡失败
          this.setData({
            isSuccess: false,
            failext: res.d.msg,
          })
        }
      },
    })
  },

  // 富文本
  gettext () {
    let postData = {
      MallID: getApp().globalData.mallId,
      type: 4,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/ShoppingCardConfig`, postData, {
      successCallback: res => {
        if (res.d.bizCode == 1) {
          let result = res.d.data
          this.setData({
            richtext: result,
          })
        }
      },
    })
  },

  //关闭弹框
  closepal () {
    this.setData({
      isshowpop: false,
    })
  },

  // 处理倒计时
  timeInterval () {
    let lasttime = this.data.lasttime
    var interval = setInterval(() => {
      if (lasttime > 1) {
        lasttime--
        this.setData({
          lasttime,
          interval,
        })
        console.log('lasttime', lasttime)
      } else {
        // 倒计时结束关闭弹框
        clearInterval(interval)
        this.closepal()
        wx.navigateBack({
          delta: 1,
        })
      }
    }, 1000)
  },

  // 查询我的购物卡信息
  GetMyStoredCard () {
    let postData = {
      MallID: getApp().globalData.mallId,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/GetMyStoredCard`, postData, {
      successCallback: res => {
        if (res.d.bizCode == 1) {
          let result = res.d.data
          if (!common.isNullOrEmpty(result)) {
            result.avatar = common.formatImgUrl(result.avatar, 62, 62, 1, 100, '_raw')
            if (!common.isNullOrEmpty(result.rechargeAdImageList)) {
              result.rechargeitem = common.formatImgUrl(result.rechargeAdImageList[0].image, 670, 140, 1, 100, '_raw')
              result.rechargeUrl = result.rechargeAdImageList[0].url
            }
            if (!common.isNullOrEmpty(result.openCardTopImage)) {
              result.openCardTopImage.image = common.formatImgUrl(result.openCardTopImage.image, 610, 320, 1, 100, '_raw')
            }
            if (!common.isNullOrEmpty(result.openCardImageList)) {
              result.openCardImageList.map(item => {
                item.image = common.formatImgUrl(item.image, 336, 144, 1, 100, '_raw')
              })
            }
            if (!result.activate) {
              common.showToast('请开通储值卡')
              setTimeout(() => {
                common.goRoutePage(this.data.giftcardurl, "reLaunch");
              }, 300)
            }

            this.setData({
              cuserdata: result,
            })
          }
        }
      },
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
    this.GetMyStoredCard()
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

  /**
  * 用户点击右上角分享
  */
  onShareAppMessage: function () {
    let shareUrl = this.shareUrl;
    return {
      path: shareUrl
    }
  },
  onShareTimeline: function () {
    return {
      title: '实体卡绑定',
    }
  },

}))


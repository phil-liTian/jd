// views/activity/list/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')


Page(master.build({

  /**
     * 页面的初始数据
     */
  data: {
    id: '',
    jifen: getApp().globalData.jifen,
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    picList: [],
    currentSwiper: 0,
    isShowPics: false,
    userInfo: {},
    imgUrl: '',
    giftInfo: {},
  },
  //  banner切换
  swiperChange: function (e) {
    this.setData({
      currentSwiper: e.detail.current,
    })
  },
  // 查询会员信息
  getMemberByCardNo: function () {
    let _this = this
    let postData = {
      MallID: getApp().globalData.mallId,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/customv3/BJGM/GetMemberByCardNo2`, postData, {
      successCallback: function (res) {
        _this.setData({
          userInfo: res.d.data,
        })
      },
      errorCallback: function (res) { },
    })
  },
  // 获取图片地址前缀
  getImgUrl: function () {
    let _this = this
    let postData = {
      MallID: getApp().globalData.mallId,
      ConfigKey: 'BJGM_Img_Url',
    }
    common.invokeAPI(`${getApp().globalData.domain}api/custom/MallExtentionConfig/GetMallExtentionConfig`, postData, {
      successCallback: function (res) {
        _this.setData({
          imgUrl: res.d.ConfigValue,
        })
        _this.getTicketDetail()
      },
      errorCallback: function (res) { },
    })
  },
  // 获取礼品详情
  getTicketDetail: function () {
    let _this = this
    let postData = {
      MallID: getApp().globalData.mallId,
      AtivityId: this.data.id,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/customv3/BJGM/NEW_GetTicketDdetail`, postData, {
      successCallback: function (res) {
        let giftInfo
        let picList = []
        if (res.d.bizCode == 1) {
          giftInfo = res.d.data
          giftInfo.BannerUrl.forEach(element => {
            picList.push({
              src: _this.data.imgUrl + element,
            })
          })
          if (giftInfo.DetailDesc) {
            giftInfo.DetailDesc = common.htmlDeCode(giftInfo.DetailDesc)
            giftInfo.DetailDesc = giftInfo.DetailDesc.replace(/src="/g, `src="${_this.data.imgUrl}`)
          }
        } else {
          common.showToast(res.d.msg)
        }

        _this.setData({
          giftInfo,
          picList,
        })
      },
      errorCallback: function (res) { },
    })
  },
  colleTap: function () {
    let giftInfo = this.data.giftInfo
    let _this = this
    let postData = {
      MallID: getApp().globalData.mallId,
      AtivityId: this.data.id,
      Type: giftInfo.IsCollection == 1 ? 0 : 1,
    }
    wx.showLoading({
      title: '处理中',
      mask: true,
    })
    common.invokeAPI(`${getApp().globalData.domain}api/customv3/BJGM/NEW_GiftCollection`, postData, {
      successCallback: function (res) {
        wx.hideLoading()
        if (res.d.bizCode == 1 && res.d.data) {
          giftInfo.IsCollection = giftInfo.IsCollection == 1 ? 0 : 1
          _this.setData({
            giftInfo,
          })
        }
      },
      errorCallback: function (res) {
        wx.hideLoading()
      },
    })
  },
  /**
     * 处理头图轮播图的加载
     */
  handloadImage (e) {
    const { height, width } = e.detail
    const { index } = e.currentTarget.dataset
    this.setData({
      [`picList[${index}].width`]: 750,
      [`picList[${index}].height`]: height * (750 / width),
      isShowPics: true,
    })
  },
  gotoExchange () {
    if (!this.data.userInfo || !this.data.giftInfo) {
      return
    }
    if (this.data.userInfo.Bonus < this.data.giftInfo.Bonus) {
      // common.showToast('积分不足')
      return
    }
    if (this.data.giftInfo.QOH <= 0) {
      common.showToast('库存不足')
      return
    }
    common.goRoutePage(`${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/bjgm/gift/confirm?id=${this.data.id}`)
  },
  /**
     * 生命周期函数--监听页面加载
     */
  onLoad: function (options) {
    this.setData({
      id: options.id ? options.id : '',
      signid: options.id,
    })
  
    this.getImgUrl()
    this.getMemberByCardNo()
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
  onShareAppMessage: function () {
    common.saAddEventArg({
      eventarg: 'a94b31',
    })
    let shareUrl = this.shareUrl
    return {
      path: shareUrl,
    }
  },

}))
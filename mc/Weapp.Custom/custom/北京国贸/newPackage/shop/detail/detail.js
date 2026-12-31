const common = require('../../../utils/common.js');
const master = require("../../../utils/app/master.js");
const api = require('../../../utils/config/api.js');


Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    shopid: '',
    shopDetail: {},
    picList: [],
    isShowPics: false,
    isShowPhoneModal: false,
    currentSwiper: 0,
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      shopid: options.id ? decodeURIComponent(options.id) : ''
    })
    this.getData()
  },
  //  banner切换
  swiperChange: function (e) {
    this.setData({
      currentSwiper: e.detail.current,
    })
  },
  /**
     * 处理头图轮播图的加载
     */
  handloadImage(e) {
    const { height, width } = e.detail
    const { index } = e.currentTarget.dataset
    this.setData({
      [`picList[${index}].width`]: 750,
      [`picList[${index}].height`]: height * (750 / width),
      isShowPics: true
    })
  },

  /**
 * 加载商户数据
 */
  getData: function () {
    wx.showLoading({
      mask: true,
      title: '加载中...',
    })
    var that = this
    var postData = {
      MallID: getApp().globalData.mallId,
      StoreInfoId: this.data.shopid,
      pageIndex: 1,
      pageSize: 10,
    }

    common.invokeAPI(getApp().globalData.domain + 'api/customv3/BJGM/ShopList', postData, {
      successCallback: function (res) {
        wx.hideLoading()
        if (res.d.bizCode == 1) {
          let result = res.d.data
          let picList = []
          let carousel = result[0].Carousel
          if (carousel.length) {
            picList = carousel.map(m => ({ src: m.CarouselImg }))
          }
          that.setData({
            shopDetail: result[0],
            picList
          })
        } else {
          wx.showToast({
            title: res.d.msg,
            icon: 'none',
            duration: 2000
          })
        }
      },
      errorCallback: function (res) {
        wx.hideLoading()
        wx.showToast({
          icon: 'none',
          image: 'https://i1.mallcoo.cn/sp_mall/6dgdyf6c-fc18-4ec2-a2af-4dfdfc463cac.png',
          title: '加载超时',
        })
      },
    })
  },

  toNavigation: function () {
    let poi = {
      type: "poi",
      data: {
        latitude: this.data.shopDetail.Latitude,
        longitude: this.data.shopDetail.Longitude,
        name: this.data.shopDetail.StoreName,
        floorName: this.data.shopDetail.FloorName,
      }
    }
    wx.navigateToMiniProgram({
      appId: 'wxfc7ee1bf5725da30',
      path: 'pages/index/index?sencen=outJump&poi=' + encodeURIComponent(JSON.stringify(poi)),
      envVersion: 'release',
      success(res) {
        console.log(res)
      }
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
   * 用户点击右上角分享
   */
  onShareAppMessage: function () {
    let shareUrl = this.shareUrl;
    return {
      path: shareUrl, //"/views/
    }
  },
  // 打开电话弹窗
  openPhoneModal: function () {
    this.setData({
      isShowPhoneModal: true
    })
  },

  // 关闭电话弹窗
  closePhoneModal: function () {
    this.setData({
      isShowPhoneModal: false
    })
  }
}))
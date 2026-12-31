const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
Component({
  properties: {
    fitShopObj: {
      type: Object,
      observer: function(val) {
        if (val?.ProductSource3TP == 5) {
          this.setData({
            productID: val.ID,
          })
        }
      },
    },
  },
  /**
   * 组件的初始数据
   */
  data: {
    shopData: [],
    locationData: {},
    isShow: false,
    productID: '',
    showMoreConten: {},
    showMore: false,
  },
  ready() {
    const that = this
    wx.getLocation({
      type: 'wgs84',
      complete: function(res) {
        that.getLocationfitshop({ latitude: res?.latitude || 0, longitude: res?.longitude || 0 })
      },
    })
  },
  methods: {
    openLoacationMap(e) {
      let ind = e.currentTarget.dataset.index
      let item = this.data.shopData.SuitShops[ind]
      wx.openLocation({
        latitude: item.Lat,
        longitude: item.Lng,
        scale: 18,
        name: item.Name,
        address: item.Address,
      })
    },
    getLocationfitshop(lo) {
      this.setData({
        locationData: lo,
      })
      this.getData()
    },
    getData() {
      let data = {
        productId: this.data.productID,
        Lng: this.data.locationData.longitude,
        Lat: this.data.locationData.latitude,
      }
      common.invokeAPI(`${api.ApiRootUrl_Shopping}product/xkcun/getsuitshops`, data, {
        successCallback: res => {
          if (res?.d?.SuitShops) {
            let result = res.d.SuitShops
            result.forEach((item, index) => {
              item.ShopPhoto = common.formatImgUrl(item.ShopPhoto, 96, 96, 0, 80, 'jpg')
              item.DistanceStr = `${parseFloat(item.Distance).toFixed(2)}KM`
            })
            this.setData({
              shopData: res.d,
              isShow: true,
              showMoreConten: {
                tit: `适用店铺(${res.d.Count})`,
                subtit: '',
                cancleBtn: '取消', //为空时候不显示
                confirmBtn: '确认',
                isShowBottomBtn: false, //显示底部按钮
                isShowClose: true, //是否展示X 关闭
                backgroundcolor: '#f4f4f4',
              },
            })
          }
        },
      })
    },
    callPhone(e) {
      wx.makePhoneCall({
        phoneNumber: e.currentTarget.dataset.phone,
      })
    },
    closeMore() {
      this.setData({
        showMore: false,
      })
    },
    handleShowMore() {
      this.setData({
        showMore: true,
      })
    },
  },
})

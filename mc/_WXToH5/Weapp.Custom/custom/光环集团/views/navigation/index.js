const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
import yjUtils from '../../utils/lib/yjUtils.min.js'

Page(master.build({
  data: {
    url: "",
    beaconData: '',
    setTimeInterval: '',
    uuid: '',
    hasBeacon: true,
  },
  onLoad(option) {
    let uuid = common.getCookie('ghjt_user_uuid')
    if (!uuid) {
      uuid = yjUtils.uuid()
      common.setCookie('ghjt_user_uuid', uuid)
    }
    this.setData({
      uuid
    })
    if (option) {
      this.setData({
        hasBeacon: option.ibeacon != 'false'
      })
      let params = "";
      Object.keys(option).forEach((keys, index) => {
        if (keys != 'pageUrl' && keys != 'mallId' && keys != 'pageType' && keys != 'shopId') {
          params += params == "" ? `?${keys}=${decodeURIComponent(option[keys])}` : `&${keys}=${decodeURIComponent(option[keys])}`;
        }
      });
      //let url = getApp().globalData.mallId == 12910 ? 'https://yami2.yunjinginc.com/wechatpro/chongqing/#/index' : `https://bt-location.hklring.com/maph5/${decodeURIComponent(option.m)}/#/index`
      let url =`https://bt-location.hklring.com/maph5/${decodeURIComponent(option.m)}/#/index`
      if (option.pageType && option.pageType == 'park') {
        //let findCarUrl = getApp().globalData.mallId == 12910 ? 'https://yami2.yunjinginc.com/wechatpro/findCar/#/index' : `https://bt-location.hklring.com/findCar/${decodeURIComponent(option.m)}/#/index`
        let findCarUrl = `https://bt-location.hklring.com/findCar/${decodeURIComponent(option.m)}/#/index`
        this.setData({
          url: `${findCarUrl}?key=${uuid}`,
        });
        this.startBeacon()
        return
      }
      if (option.pageType && option.pageType == 'shop') {
        let shopId = option.shopId
        if (shopId) {
          url = `${url}${params}&key=${uuid}`
          this.getShopPOID(shopId, url)
          return
        }
      }
      this.setData({
        url: `${url}${params}&key=${uuid}`,
      });
    }
    this.startBeacon()
  },
  getShopPOID(shopId, url) {
    let postData = {
      MallID: getApp().globalData.mallId,
      ShopId: shopId,
    }
    let that = this
    common.invokeAPI(getApp().globalData.domain + 'api/customv3/GH/GetShopPOID', postData, {
      successCallback: function (res) {
        if (res.d.bizCode == 1) {
          let poi = res.d.data.poi
          //url += getApp().globalData.mallId == 12910 ? `&ids=${poi}` : `&endIds=${poi}`
           url +=`&endIds=${poi}`
          that.startBeacon()
          that.setData({
            url
          })
        }
        if (res.d.bizCode != 1) {
          common.showToast(res.d.msg)
          clearInterval(that.data.setTimeInterval);
        }
      },
      errorCallback: function (res) {
        common.showToast(res.e)
        clearInterval(that.data.setTimeInterval);
      },
    })
  },
  startBeacon() {
    if (!this.data.hasBeacon) { return }
    let that = this
    wx.startBeaconDiscovery({
      uuids: ['FDA50693-A4E2-4FB1-AFCF-C6EB07647825', 'AB8190D5-D11E-4941-ACC4-42F30510B408', 'B52C87C4-DF3E-4192-9C40-1A701128CD86'],
      success(res) {
        that.beaconUpdate()
      },
      fail(res) {
        console.log(res)
      }
    })
  },
  timeInterval() {
    let that = this
    var setTimeInterval = setInterval(function () {
      that.locationBeaconHold()
    }, 2000);
    this.setData({
      setTimeInterval
    })
  },
  onShow: function () {
    this.timeInterval()
  },
  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {
    clearInterval(this.data.setTimeInterval);
  },
  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {
    clearInterval(this.data.setTimeInterval);
    wx.stopBeaconDiscovery({
      success: function () { }
    })
    wx.offBeaconUpdate()
  },
  beaconUpdate() {
    wx.onBeaconUpdate(res => {
      let list = res.beacons.map(m => {
        return {
          uuid: m.uuid,
          major: m.major,
          minor: m.minor,
          rssi: m.rssi
        }
      })
      const finalBeaconData = yjUtils.dealSearchBeacon(list)
      this.setData({
        beaconData: finalBeaconData
      })
    })
  },
  locationBeaconHold: function () {
    if (this.data.beaconData && this.data.uuid && this.data.hasBeacon) {
      let postData = {
        MallID: getApp().globalData.mallId,
        Key: this.data.uuid,
        Data: JSON.stringify(this.data.beaconData)
      }
      let that = this
      common.invokeAPI(getApp().globalData.domain + 'api/customv3/GH/LocationBeaconHold', postData, {
        successCallback: function (res) {
          if (res.d.bizCode != 1) {
            common.showToast(res.d.msg)
            clearInterval(that.data.setTimeInterval);
          }
        },
        errorCallback: function (res) {
          common.showToast(res.e)
          clearInterval(that.data.setTimeInterval);
        },
      })
    }
  },
}));

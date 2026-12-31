const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
import yjUtils from '../../utils/lib/yjUtils.min.js'

Page(master.build({
  data: {
    url: '',
    beaconData: {},
    setTimeInterval: '',
    locationListener: '',
    uuid: '',
    hasBeacon: true,
    hasGps: true,
  },
  onLoad (option) {
    wx.setNavigationBarColor({
      frontColor: '#ffffff',
      backgroundColor: '#000000',
    })
    let uuid = common.getCookie('xajr_user_uuid')
    if (!uuid) {
      uuid = yjUtils.uuid()
      common.setCookie('xajr_user_uuid', uuid)
    }
    this.setData({
      uuid,
    })
    if (option) {
      this.setData({
        hasBeacon: option.ibeacon != 'false',
        hasGps: option.gps != 'false',
      })
      let params = ''
      Object.keys(option).forEach((keys, index) => {
        if (keys != 'pageUrl' && keys != 'mallId' && keys != 'pageType' && keys != 'shopId') {
          params += params == '' ? `?${keys}=${decodeURIComponent(option[keys])}` : `&${keys}=${decodeURIComponent(option[keys])}`
        }
      })
      let url = `https://bt-location.hklring.com/maph5/${decodeURIComponent(option.m)}/#/index`
      let findCarUrl = `https://bt-location.hklring.com/findCar/${decodeURIComponent(option.m)}/#/index`
      if (option.pageType && option.pageType == 'park') {
        this.setData({
          url: `${findCarUrl}?key=${uuid}`,
        })
        this.startBeacon()
        this.startLocation()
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
      })
    }
    this.startBeacon()
    this.startLocation()
  },
  getShopPOID (shopId, url) {
    let postData = {
      MallID: getApp().globalData.mallId,
      ShopId: shopId,
    }
    let that = this
    common.invokeAPI(`${getApp().globalData.domain}api/customv3/GH/GetShopPOID`, postData, {
      successCallback: function (res) {
        if (res.d.bizCode == 1) {
          let poi = res.d.data.poi
          url += `&endIds=${poi}`
          that.startBeacon()
          that.startLocation()
          that.setData({
            url,
          })
        }
        if (res.d.bizCode != 1) {
          common.showToast(res.d.msg)
          clearInterval(that.data.setTimeInterval)
        }
      },
      errorCallback: function (res) {
        common.showToast(res.e)
        clearInterval(that.data.setTimeInterval)
      },
    })
  },
  startBeacon () {
    if (!this.data.hasBeacon) { return }
    let that = this
    wx.startBeaconDiscovery({
      uuids: ['FDA50693-A4E2-4FB1-AFCF-C6EB07647825', 'AB8190D5-D11E-4941-ACC4-42F30510B408', 'B52C87C4-DF3E-4192-9C40-1A701128CD86'],
      success (res) {
        that.beaconUpdate()
      },
      fail (res) {
        console.log(res)
      },
    })
  },
  startLocation () {
    if (!this.data.hasGps) { return }
    let that = this
    wx.startLocationUpdate({
      type: 'gcj02',
      success: (info) => {
        that.locationChange()
      },
      fail (e) {
      },
    })
  },
  locationChange () {
    let that = this
    let locationListener = function (res) {
      let beaconData = that.data.beaconData
      beaconData.gpsObj = {
        latitude: res.latitude,
        longitude: res.longitude,
        accuracy: res.accuracy,
      }
      that.setData({
        beaconData,
      })
    }
    wx.onLocationChange(locationListener)
    this.setData({
      locationListener,
    })
  },
  timeInterval () {
    let that = this
    var setTimeInterval = setInterval(function () {
      that.locationBeaconHold()
    }, 1000)
    this.setData({
      setTimeInterval,
    })
  },
  onShow: function () {
    this.timeInterval()
  },
  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {
    clearInterval(this.data.setTimeInterval)
  },
  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {
    clearInterval(this.data.setTimeInterval)
    wx.offLocationChange(this.data.locationListener)
    wx.stopBeaconDiscovery({
      success: function () { },
    })
    wx.offBeaconUpdate()
  },
  beaconUpdate () {
    wx.onBeaconUpdate(res => {
      let list = res.beacons.map(m => {
        return {
          uuid: m.uuid,
          major: m.major,
          minor: m.minor,
          rssi: m.rssi,
        }
      })
      let beaconData = this.data.beaconData
      const finalBeaconData = yjUtils.dealSearchBeacon(list)
      beaconData.umajor = finalBeaconData.umajor
      beaconData.beaconsInfo = finalBeaconData.beaconsInfo
      this.setData({
        beaconData,
      })
    })
  },
  locationBeaconHold: function () {
    if (this.data.beaconData && this.data.uuid && this.data.hasBeacon) {
      let postData = {
        MallID: getApp().globalData.mallId,
        Key: this.data.uuid,
        Data: JSON.stringify(this.data.beaconData),
      }
      let that = this
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/GH/LocationBeaconHold`, postData, {
        successCallback: function (res) {
          if (res.d.bizCode != 1) {
            common.showToast(res.d.msg)
            clearInterval(that.data.setTimeInterval)
          }
        },
        errorCallback: function (res) {
          common.showToast(res.e)
          clearInterval(that.data.setTimeInterval)
        },
      })
    }
  },
}))

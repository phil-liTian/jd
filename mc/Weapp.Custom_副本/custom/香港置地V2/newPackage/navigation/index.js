// 导航地图（迁移自 custom/香港置地/views/navigation，分包调整为 newPackage）
// yjUtils 仅本页使用，随页面放在同目录，随 newPackage 分包一起复制
const master = require('../../utils/app/master')
const common = require('../../utils/common')
import yjUtils from './yjUtils.min.js'

Page(
  master.build({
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
      // 页面卸载标记：异步回调（接口/蓝牙/定位 success）返回时据此放弃重新拉起资源
      this._unloaded = false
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
          hasBeacon: option.ibeacon !== 'false',
          hasGps: option.gps !== 'false',
        })
        let params = ''
        Object.keys(option).forEach(keys => {
          if (
            keys !== 'pageUrl' &&
            keys !== 'mallId' &&
            keys !== 'pageType' &&
            keys !== 'shopId'
          ) {
            params +=
              params === ''
                ? `?${keys}=${decodeURIComponent(option[keys])}`
                : `&${keys}=${decodeURIComponent(option[keys])}`
          }
        })
        let url = `https://bt-location.hklring.com/maph5/${decodeURIComponent(
          option.m
        )}/#/index`
        let findCarUrl = `https://bt-location.hklring.com/findCar/${decodeURIComponent(
          option.m
        )}/#/index`
        if (option.pageType && option.pageType === 'park') {
          this.setData({
            url: `${findCarUrl}?key=${uuid}`,
          })
          this.startBeacon()
          this.startLocation()
          return
        }
        if (option.pageType && option.pageType === 'shop') {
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
      common.invokeAPI(
        `${getApp().globalData.domain}api/customv3/GH/GetShopPOID`,
        postData,
        {
          successCallback: res => {
            if (this._unloaded) return
            if (res.d.bizCode === 1) {
              let poi = res.d.data.poi
              url += `&endIds=${poi}`
              this.startBeacon()
              this.startLocation()
              this.setData({
                url,
              })
            }
            if (res.d.bizCode !== 1) {
              common.showToast(res.d.msg)
              clearInterval(this.data.setTimeInterval)
            }
          },
          errorCallback: res => {
            if (this._unloaded) return
            common.showToast(res.e)
            clearInterval(this.data.setTimeInterval)
          },
        }
      )
    },
    startBeacon () {
      if (!this.data.hasBeacon) {
        return
      }
      wx.startBeaconDiscovery({
        uuids: [
          'FDA50693-A4E2-4FB1-AFCF-C6EB07647825',
          'AB8190D5-D11E-4941-ACC4-42F30510B408',
          'B52C87C4-DF3E-4192-9C40-1A701128CD86',
        ],
        success: () => {
          if (this._unloaded) return
          this.beaconUpdate()
        },
        fail: res => {
          console.log(res)
        },
      })
    },
    startLocation () {
      if (!this.data.hasGps) {
        return
      }
      wx.startLocationUpdate({
        type: 'gcj02',
        success: () => {
          if (this._unloaded) return
          this.locationChange()
        },
      })
    },
    locationChange () {
      const locationListener = res => {
        if (this._unloaded) return
        let beaconData = this.data.beaconData
        beaconData.gpsObj = {
          latitude: res.latitude,
          longitude: res.longitude,
          accuracy: res.accuracy,
        }
        this.setData({
          beaconData,
        })
      }
      wx.onLocationChange(locationListener)
      this.setData({
        locationListener,
      })
    },
    timeInterval () {
      const setTimeInterval = setInterval(() => {
        this.locationBeaconHold()
      }, 1000)
      this.setData({
        setTimeInterval,
      })
    },
    onShow () {
      this.timeInterval()
    },
    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide () {
      clearInterval(this.data.setTimeInterval)
    },
    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload () {
      this._unloaded = true
      clearInterval(this.data.setTimeInterval)
      wx.offLocationChange(this.data.locationListener)
      wx.stopLocationUpdate()
      wx.stopBeaconDiscovery()
      wx.offBeaconUpdate()
    },
    beaconUpdate () {
      wx.onBeaconUpdate(res => {
        if (this._unloaded) return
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
    locationBeaconHold () {
      if (this.data.beaconData && this.data.uuid && this.data.hasBeacon) {
        let postData = {
          MallID: getApp().globalData.mallId,
          Key: this.data.uuid,
          Data: JSON.stringify(this.data.beaconData),
        }
        common.invokeAPI(
          `${getApp().globalData.domain}api/customv3/GH/LocationBeaconHold`,
          postData,
          {
            successCallback: res => {
              if (res.d.bizCode !== 1) {
                common.showToast(res.d.msg)
                clearInterval(this.data.setTimeInterval)
              }
            },
            errorCallback: res => {
              common.showToast(res.e)
              clearInterval(this.data.setTimeInterval)
            },
          }
        )
      }
    },
  })
)
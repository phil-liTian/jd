import commonBehavior from '../commonBehavior'
import { getTotalPoint, stepSync} from '../../apis/customv3'
import {getUserAndMallCard} from '../../apis/user/index'
import common from  '../../../utils/common'
import  {throttle} from '../../extraUtils/extraUtils'
import { getGreenInfoConfig } from '../../apis/config'
Component({
  behaviors: [commonBehavior],
  properties: {
    isLogin: {
      type: Boolean,
    },
  },
  observers: {
    isLogin (value) {
      if(value) {
        this.getTotalPoint()
        this.getUserAndMallCard()
      }

    },
  },
  lifetimes: {
    attached () {
      this.getConfig()
    },
  },
  data: {
    isOpen: true,
    isRefused: false,
    url: 'https://mio.cqringpark.com#/pages/index/index?hdMbrId=',
  },
  methods: {
    getConfig () {
      getGreenInfoConfig().then(cfg => {
        if(cfg.url) {
          this.setData({ url: cfg.url })
        }
      }).catch(err => console.warn('[userCenterGreenInfo] url 读取失败,使用默认地址', err))
    },
    getUserAndMallCard (){
      if(!this.data.getUserPromise) {
        this.data.getUserPromise = getUserAndMallCard()
      }
      return this.data.getUserPromise
    },
    getAuth: throttle (async function ()  {
      wx.showLoading({
        mask: true,
      })
      if(this.data.isRefused) {
        this.confirmAuth(this.data.refusedType)
        return
      }
      const res = await this.getUserAndMallCard()
      try {
        const {encryptedData, iv, code} = await this.getWeRunData()
        const {longitude,latitude} = await this.getLocationPromise()
        const {appId} = getApp().globalData
        stepSync({
          Code: code,
          IV: iv,
          AppId: appId,
          EncryptedData: encryptedData,
          Latitude: latitude,
          Longitude: longitude,
        }).then(() => {
          common.goRoutePage( `${this.data.url + res.d.CardNo}&noShare=1`)
        })
      }catch (error) {
        common.goRoutePage(this.data.url + res.d.CardNo)
        this.data.refusedType = error?.errMsg === 'getLocation:fail auth deny' ? 'location' : 'werun'
        this.data.isRefused = true
      }
    }, 3000),
    /* 主动授权 */
    confirmAuth (type = 'werun') {
      wx.showModal({
        title: '提示',
        content: type === 'werun' ? '您未开启微信运动的权限，请点击确定去开启权限.' : '您未开启地理位置的权限，请点击确定去开启权限.',
        success: res => {
          this.data.isRefused = false
          if(res.confirm) {
            wx.openSetting({
              success: () => {
                wx.authorize({
                  scope: type === 'werun' ? 'scope.werun' : 'scope.userLocation',
                  success: ()=> {
                    this.getAuth()
                  },
                  fail: () => {
                    common.goRoutePage( decodeURIComponent(this.data.url + res.d.CardNo))
                    common.showToast('已拒绝授权，再次点击重新发起授权')
                  },
                })
              },
              fail: (res) => {
                common.showToast('已拒绝授权，再次点击重新发起授权')
                console.log('fail',res)
              },
            })
          }else {
            common.showToast('拒绝授权，再次点击重新发起授权')
          }

        },
      })
    },
    getWeRunData () {
      return new Promise((resolve,reject) => {
        wx.login({
          success: e => {
            const { code } = e
            wx.getWeRunData({
              success:  data => {
                const { encryptedData, iv } = data
                resolve({encryptedData, iv, code})
              },
              fail: (error) => {
                reject(error)
              },
            })
          },
          fail (error) {
            reject(error)
          },
        })

      })
    },
    getLocationPromise () {
      return new Promise((resolve, reject) => {
        wx.getLocation({
          type: 'wgs84',
          success (res) {
            resolve(res)
          },
          fail (error) {
            reject(error)
          },
        })
      })
    },
    getTotalPoint () {
      getTotalPoint().then(res => {
        if(res.d.bizCode !== 1){
          this.setData({
            isOpen: false,
          })
          return
        }
        this.setData({
          totalPoint: res.d.data || 0,
        })
      }).catch(() => {
        this.setData({
          isOpen: false,
        })
      })
    },
  },
})

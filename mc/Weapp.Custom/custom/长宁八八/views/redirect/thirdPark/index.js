const master = require('../../../utils/app/master.js')
import common from '../../../utils/common'
import { enCrypto } from '../utils/util'
import { customGetUserAndMallCard } from '../../../extra/apis/user/index'
import { getMallExtentionConfig } from '../../../extra/apis/common'

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      isFirstIn: true,
      showConfirm: true,
      homeUrl: getApp().globalData.homePageUrl,
    },
    autologinCallback () {},
    validateLogin () {
      const isLogin = common.isLogin()
      if (!isLogin) {
        this.jumpToThirdPark()
        return
      }
      this.getUserPhotoNumber()
    },

    async jumpToThirdPark () {

      // const isLogin = common.isLogin()
      // const { domain, mallId } = getApp().globalData
      // if (!isLogin) {
      //   common.goAuthPage(`${domain}a/custom/${mallId}/redirect/thirdPark`)
      //   return
      // }

      const [photoNumber, appId] = await Promise.all([this.getUserPhotoNumber(), this.getAppId()])
      const {
        miniProgram: { envVersion },
      } = wx.getAccountInfoSync()
      wx.navigateToMiniProgram({
        appId: appId,
        envVersion: envVersion === 'develop' ? 'trial' : envVersion,
        path: `pages/index/index?channel=jinting&mobile=${!photoNumber?'' : encodeURIComponent(enCrypto(photoNumber))}&plateNo=`,
        success: () => {
          // this.backHandler()
        },
        fail: () => {
          // this.backHandler()
        },
      })
    },
    backHandler () {
      if (getCurrentPages().length === 1) {
        // 说明当前是第一页
        common.goRoutePage(this.data.homeUrl, 'reLaunch')
      } else {
        wx.navigateBack({
          delta: 1,
        })
      }
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad () {},
    async getUserPhotoNumber () {
      if(!common.isLogin()) {
        return 0
      }
      const { photoNumber, getUserAndMallCardPromise } = this.data
      if (photoNumber) {
        return photoNumber
      }
      if (!getUserAndMallCardPromise) {
        this.data.getUserAndMallCardPromise = customGetUserAndMallCard
      }
      const res = await this.data.getUserAndMallCardPromise()
      if (!res.d.CardNo) {
        const { domain, mallId } = getApp().globalData
        const obcUrl = `${domain}a/user/${mallId}/obc?successBackUrl=`
        const url = `${domain}a/custom/${mallId}/redirect/thirdPark`
        common.goRoutePage(`${obcUrl}${encodeURIComponent(url)}`)
      }
      return res.d.Mobile
    },
    async getAppId () {
      const { appId, getAppIdPromiseObj } = this.data
      if (appId) {
        return appId
      }
      if (!getAppIdPromiseObj) {
        this.data.getAppIdPromiseObj = this.getAppIdPromise
      }
      return await this.data.getAppIdPromiseObj()
    },
    confirmHandler () {
      this.jumpToThirdPark()
    },
    cancelHandler () {
      this.setData({
        showConfirm: false,
      })

      this.backHandler()
    },
    getAppIdPromise () {
      return new Promise(async resolve => {
        const res = await getMallExtentionConfig({
          ConfigKey: 'CN88_Park_MiniProgram',
        })
        resolve(res.d.ConfigValue)
      })
    },
    onShow () {
      if (this.data.isFirstIn) {
        this.data.isFirstIn = false
        return
      }
      this.backHandler()
      // this.setData({
      //   showConfirm: true,
      // })
    },
  })
)

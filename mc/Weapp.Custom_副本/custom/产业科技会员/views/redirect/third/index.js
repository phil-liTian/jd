const master = require('../../../utils/app/master.js')
import common from '../../../utils/common'
import { enCrypto } from '../utils/util'
import { userInfo, getUserAndMallCardNew } from '../../../extra/apis/user/index'
import { getMallExtentionConfig } from '../../../extra/apis/common'

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      configKey:'Gas_Station_MiniProgram',
      isFirstIn:true,
      isShow:false,
      inCount:0,
    },
    async checkUserMember () {
      try {
        const res = await getUserAndMallCardNew()
        console.log('会员检查结果:', res)
        return res && res.d && res.d.CardNo
      } catch (error) {
        console.log('检查会员失败:', error)
        return false
      }
    },

    async jumpToThirdPark () {
      console.log('this.pageUrl',this.pageUrl)
      // 先判断有没有会员，调用新增的方法
      const hasMember = await this.checkUserMember()
      if (!hasMember) {
        console.log('用户没有会员，跳转到开卡页面')
        const { domain, mallId } = getApp().globalData
        const obcUrl = `${domain}a/user/${mallId}/obc?successBackUrl=`
        common.goRoutePage(`${obcUrl}${encodeURIComponent(this.pageUrl)}`)
        return
      }

      const [userData, appConfig] = await Promise.all([this.getUserData(), this.getAppId()])
      const {
        miniProgram: { envVersion },
      } = wx.getAccountInfoSync()
      
      // 解析返回的JSON数据
      let appId, path
      try {
        const config = JSON.parse(appConfig)
        appId = config.AppId
        path = config.Path
        
        // 替换路径中的所有变量
        if (path && userData) {
          // 替换所有 ${字段名} 格式的变量
          path = path.replace(/\$\{(\w+)\}/g, (match, fieldName) => {
            if (userData[fieldName]) {
              // 手机号使用特殊加密逻辑，其他字段直接URL编码
              if (fieldName.toLowerCase() === 'mobile' || fieldName.toLowerCase() === 'phone') {
                return encodeURIComponent(enCrypto(userData[fieldName]))
              }
              return encodeURIComponent(userData[fieldName])
            }
            return '' // 如果字段不存在，返回空字符串
          })
        }
      } catch (e) {
        // 如果解析失败，使用原来的默认值
        appId = appConfig
        const photoNumber = userData ? userData.Mobile : ''
        path = `pages/index/index?channel=jinting&mobile=${!photoNumber ? '' : encodeURIComponent(enCrypto(photoNumber))}&plateNo=`
      }
      
      console.log('跳转参数:', { appId, envVersion: envVersion === 'develop' ? 'trial' : envVersion, path })
      wx.navigateToMiniProgram({
        appId: appId,
        envVersion: envVersion === 'develop' ? 'trial' : envVersion,
        path: path,
        success: () => {
          console.log('success32222222222222222222222222')
          this.backHandler()
        },
        fail: () => {
          console.log('fail32222222222222222222222222')
          // this.setData({
          //   isShow:true,
          // })
          this.backHandler()
        },
      })
    },
    backHandler () {
      if (getCurrentPages().length === 1) {
        // 说明当前是第一页
        common.goRoutePage(getApp().globalData.homePageUrl, 'reLaunch')
      } else {
        wx.navigateBack({
          delta: 1,
        })
      }
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad (options) {
      if (options && options.configKey) {
        this.data.configKey = options.configKey
      }
    },
    async getUserData () {
      if(!common.isLogin()) {
        return null
      }
      const { userData, getUserAndMallCardPromise } = this.data
      if (userData) {
        return userData
      }
      if (!getUserAndMallCardPromise) {
        this.data.getUserAndMallCardPromise = userInfo
      }
      const res = await this.data.getUserAndMallCardPromise()
      this.data.userData = res.d
      return res.d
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
        const configKey = this.data.configKey || 'CN88_Park_MiniProgram'
        const res = await getMallExtentionConfig({
          ConfigKey: configKey,
        })
        resolve(res.d.ConfigValue)
      })
    },
    onShow () {
      if (this.data.isFirstIn) {
        this.jumpToThirdPark()
        this.setData({
          isFirstIn:false,
        })
      }
    },
  })
)
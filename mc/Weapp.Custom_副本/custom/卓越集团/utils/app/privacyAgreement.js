/**
 * 隐私协议版本管理
 * 前置验证商场是否冻结
 * @author zhuhongda
 * @datetime 2023-8-3
 */
let flag = false
let needPrivacy = true
let userDeclined = false

// 微信运行期授权回调和防重复拉起状态
let privacyResolveFn = null
let showingPrivacy = false

const privacyConfig = {
  callback: null,
  whiteList: ['pages/privacy/privacy', 'views/identity/agreement/agreement'],
  isExecuting (page) {
    return privacyConfig.whiteList.includes(page?.route)
  },
  emitCallback () {
    privacyConfig.callback && privacyConfig.callback()
  },
  execute (page, options, cb) {
    privacyConfig.callback = cb
    if (flag) {
      if (!privacyConfig.isExecuting(page)) {
        privacyConfig.emitCallback()
      }
    } else {
      flag = true
      if (userDeclined) {
        privacyConfig.emitCallback()
        return
      }
      if (page?.route) {
        privacyConfig.checkPrivacyData(page)
      }
    }
  },
  execute_switch (page, useOriginRoute = false, pageUrl = '') {
    privacyConfig.checkPrivacyData(page, useOriginRoute, pageUrl)
  },
  execute_switch_async (page, useOriginRoute = false, pageUrl = '') {
    flag = true
    return new Promise(resolve => {
      privacyConfig.checkPrivacyData(page, useOriginRoute, pageUrl, resolve)
    })
  },
  checkPrivacyAuth (url) {
    const common = require('../common.js')
    return new Promise(async resolve => {
      //解决route中拦截问题：如果点击链接来之白名单页面则直接访问，不做拦截
      let currentPage = getCurrentPages().length ? getCurrentPages()[getCurrentPages().length - 1] : ''
      if (privacyConfig.isExecuting(currentPage)) {
        return resolve()
      }
      if (userDeclined) {
        return resolve()
      }
      const { needAuthorization } = await privacyConfig.getCurrentPrivacySetting()
      if (getApp().globalData._privacyBrowseOnly) {
        // 仅浏览模式下不弹窗，直接放行（包括跳过微信needAuthorization）
        resolve()
      } else if ((!common.getCookie('_privacy_agreement') && needPrivacy) || needAuthorization) {
        await privacyConfig.execute_switch_async(null, false, url)
        resolve()
      } else {
        resolve()
      }
    })
  },
  async checkPrivacyData (page, useOriginRoute = false, pageUrl = '', resolve) {
    const common = require('../common.js')
    const siteCommon = require('../config/site.js')

    // 如果用户选择了仅浏览，跳过所有隐私协议弹窗（使用globalData，下次进入小程序会重新弹窗）
    if (getApp().globalData._privacyBrowseOnly) {
      privacyConfig.emitCallback()
      resolve && resolve()
      return
    }

    // 获取微信原生隐私协议
    const { needAuthorization } = await privacyConfig.getCurrentPrivacySetting()
    if (needAuthorization) {
      privacyConfig.gotoPrivacyPage(page, useOriginRoute, pageUrl)
      return
    }

    const Data_privacy = JSON.parse(common.getCookie('_privacy_agreement') || '[]')
    const cur_uid = common.getUid() || 0
    const cur_lightUid = common.getCookie(siteCommon.Cookie_LightUID) || ''
    const cur_mid = getApp().globalData.mallId
    const { Type: cur_type, ID: cur_id } = await privacyConfig.getPrivacyData()
    if (!cur_id) {
      needPrivacy = false
      privacyConfig.emitCallback()
      resolve && resolve()
      return
    }

    const newData = {
      cur_id,
      cur_uid,
      cur_lightUid,
      cur_mid,
      cur_type,
    }

    let o_privacy = null
    if (cur_type === 1) {
      o_privacy = Data_privacy.find(item => {
        return item.mid === cur_mid
      })
    }
    if (cur_type === 2) {
      o_privacy = Data_privacy.find(item => {
        return item.type === 2
      })
    }
    if (!o_privacy || +cur_id > +o_privacy?.id) {
      privacyConfig.gotoPrivacyPage(page, useOriginRoute, pageUrl)
      return
    }

    privacyConfig.emitCallback()
    resolve && resolve()
    if (!cur_lightUid) return
    if (cur_uid !== o_privacy.uid) {
      privacyConfig.updatePrivacyAuth(newData)
      o_privacy.id = newData.cur_id
      o_privacy.uid = newData.cur_uid
      common.setCookie('_privacy_agreement', JSON.stringify(Data_privacy))
    }
  },
  updatePrivacyAuth (newData) {
    const common = require('../common.js')
    const api = require('../config/api.js')
    const { cur_id, cur_uid, cur_lightUid, cur_mid, cur_type } = newData
    common.invokeAPI(
      `${api.ApiRootUrl_User}Agreement/PrivacyAgreementAuth`,
      {
        UserAgreementID: cur_id,
        UserID: cur_uid,
        LightUserID: cur_lightUid,
        MallID: cur_mid,
        Type: cur_type,
        DataSource: 11,
      },
      {
        successCallback: () => { },
        errorCallback: () => { },
      }
    )
  },
  getPrivacyData () {
    const common = require('../common.js')
    const api = require('../config/api.js')
    return new Promise(resolve => {
      common.invokeAPI(
        `${api.ApiRootUrl_User}Agreement/GetNewPrivacyAgreement`,
        {
          MallID: getApp().globalData.mallId,
        },
        {
          successCallback: res => {
            if (res.m === 1 && res.d) {
              resolve(res.d)
            } else {
              resolve('')
            }
          },
          errorCallback: res => {
            resolve('')
          },
        }
      )
    })
  },
  objToQueryString (obj, separator, needEcode = true) {
    if (!obj) {
      return null
    }
    var queStr = []
    try {
      separator = separator || '&'
      for (var i in obj) {
        if (!obj.hasOwnProperty(i) || obj[i] == null) {
          continue
        }
        if (needEcode) {
          queStr.push(`${i}=${encodeURIComponent(obj[i])}`)
        } else {
          queStr.push(`${i}=${obj[i]}`)
        }
      }

      return queStr.join('&')
    } catch (e) {
      return null
    }
  },
  gotoPrivacyPage (page, useOriginRoute = false, pageUrl = '') {
    let url = ''
    let nextPageUrl = pageUrl || page?.pageUrl || ''
    if (nextPageUrl) {
      url = nextPageUrl
    } else if (useOriginRoute) {
      if (Object.keys(page.options)?.length) {
        url = `/${page.route}?${privacyConfig.objToQueryString(page.options, '&', false)}`
      } else {
        url = `/${page.route}`
      }
    }
    wx.reLaunch({
      url: `/pages/privacy/privacy?fromUrl=${encodeURIComponent(url || '')}&useOriginRoute=${useOriginRoute}`,
    })
  },
  checkPrivacyAuthorized () {
    return privacyConfig.getCurrentPrivacySetting().then(({ needAuthorization }) => !needAuthorization)
  },
  getCurrentPrivacySetting () {
    return new Promise(resolve => {
      if (wx.getPrivacySetting) {
        wx.getPrivacySetting({
          success: res => {
            if (res.needAuthorization) {
              resolve({ needAuthorization: true })
            } else {
              resolve({ needAuthorization: false })
            }
          },
          fail: () => {
            resolve({ needAuthorization: false })
          },
        })
      } else {
        resolve({ needAuthorization: false })
      }
    })
  },
  setUserDeclined (value) {
    userDeclined = value
  },
  // 以下运行期接口及单回调状态与 Mall 2.82.0 一致
  setPrivacyResolve (resolve) {
    privacyResolveFn = resolve
  },
  showPrivacyModal () {
    if (showingPrivacy) return
    const pages = getCurrentPages()
    const cur = pages[pages.length - 1]
    if (cur && privacyConfig.isExecuting(cur)) {
      privacyConfig.resolvePrivacyAuth('disagree')
      return
    }
    showingPrivacy = true
    wx.navigateTo({
      url: '/pages/privacy/privacy?mode=onNeed',
      fail: () => {
        showingPrivacy = false
        privacyConfig.resolvePrivacyAuth('disagree')
      },
    })
  },
  resolvePrivacyAuth (event) {
    const resolveFn = privacyResolveFn
    privacyResolveFn = null
    showingPrivacy = false
    if (typeof resolveFn === 'function') {
      try {
        resolveFn({ event })
      } catch (e) {}
    }
  },
  handlePrivacyNeed (resolve) {
    privacyConfig.setPrivacyResolve(resolve)
    privacyConfig.showPrivacyModal()
  },
}

module.exports = privacyConfig

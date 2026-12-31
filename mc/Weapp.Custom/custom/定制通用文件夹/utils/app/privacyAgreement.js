/**
 * 隐私协议版本管理
 * 前置验证商场是否冻结
 * @author zhuhongda
 * @datetime 2023-8-3
 */
let flag = false
let needPrivacy = true
let userDeclined = false

// ===== onNeedPrivacyAuthorization 运行期接口级拦截（新增，不影响下方首屏/路由强拦截原逻辑）=====
let privacyResolveFn = null // 微信 onNeedPrivacyAuthorization 回调传入的 resolve
let showingPrivacy = false // 防重复拉起隐私授权页

const privacyConfig = {
  callback: null,
  whiteList: ['pages/privacy/privacy', 'views/identity/agreement/agreement'],
  isExecuting(page) {
    return privacyConfig.whiteList.includes(page?.route)
  },
  emitCallback() {
    privacyConfig.callback && privacyConfig.callback()
  },
  execute(page, options, cb) {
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
  execute_switch(page, useOriginRoute = false, pageUrl = '') {
    privacyConfig.checkPrivacyData(page, useOriginRoute, pageUrl)
  },
  execute_switch_async(page, useOriginRoute = false, pageUrl = '') {
    flag = true
    return new Promise(resolve => {
      privacyConfig.checkPrivacyData(page, useOriginRoute, pageUrl, resolve)
    })
  },
  checkPrivacyAuth(url) {
    const common = require('../common.js')
    return new Promise(async resolve => {
      // 解决route中拦截问题：如果点击链接来之白名单页面则直接访问，不做拦截
      let currentPage = getCurrentPages().length ? getCurrentPages()[getCurrentPages().length - 1] : ''
      if (privacyConfig.isExecuting(currentPage)) {
        return resolve()
      }
      // 用户已拒绝隐私协议（首屏强拦截入口下点不同意或仅浏览后离开），同会话不再反复拦截
      if (userDeclined) {
        return resolve()
      }
      // 判断是否需要进行隐私协议授权
      const { needAuthorization } = await privacyConfig.getCurrentPrivacySetting()
      if ((!common.getCookie('_privacy_agreement') && needPrivacy) || needAuthorization) {
        await privacyConfig.execute_switch_async(null, false, url)
      }
      resolve()
    })
  },
  async checkPrivacyData(page, useOriginRoute = false, pageUrl = '', resolve) {
    const common = require('../common.js')
    const siteCommon = require('../config/site.js')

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
  updatePrivacyAuth(newData) {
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
        successCallback: () => {},
        errorCallback: () => {},
      }
    )
  },
  getPrivacyData() {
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
  objToQueryString(obj, separator, needEcode = true) {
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
          queStr.push(i + '=' + encodeURIComponent(obj[i]))
        } else {
          queStr.push(i + '=' + obj[i])
        }
      }

      return queStr.join('&')
    } catch (e) {
      return null
    }
  },
  gotoPrivacyPage(page, useOriginRoute = false, pageUrl = '') {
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
  /**
   * 检测微信隐私协议是否已授权（全局级，非接口级）
   * 微信 wx.getPrivacySetting 返回的 needAuthorization 不区分具体接口，
   * 只要 needAuthorization=false，所有已声明在 requiredPrivateInfos 中的接口均可调用。
   * @returns {Promise<boolean>} true=已授权可调用隐私接口，false=未授权需拉起隐私协议
   */
  checkPrivacyAuthorized() {
    return new Promise(resolve => {
      privacyConfig.getCurrentPrivacySetting().then(({ needAuthorization }) => {
        resolve(!needAuthorization)
      })
    })
  },
  getCurrentPrivacySetting() {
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
  setUserDeclined(value) {
    userDeclined = value
  },
  // ===== 以下为 onNeedPrivacyAuthorization 运行期接口级拦截的新增方法 =====
  // 缓存微信回调传入的 resolve（app.js onLaunch 中注册时写入）
  setPrivacyResolve(resolve) {
    privacyResolveFn = resolve
  },
  // 拉起隐私授权页（复用现有 pages/privacy/privacy，以 mode=onNeed 区分运行期入口）
  // 不 reLaunch，用 navigateTo 保留原页栈，同意后 navigateBack 回原页继续被拦截的操作
  showPrivacyModal() {
    if (showingPrivacy) return
    const pages = getCurrentPages()
    const cur = pages[pages.length - 1]
    // 当前已在隐私页/协议页时不再叠加拉起
    if (cur && privacyConfig.isExecuting(cur)) {
      privacyConfig.resolvePrivacyAuth('disagree') // 避免接口挂起
      return
    }
    showingPrivacy = true
    wx.navigateTo({
      url: '/pages/privacy/privacy?mode=onNeed',
      fail: () => {
        // 拉起失败兜底 resolve，否则被拦截的接口会一直挂起
        showingPrivacy = false
        privacyConfig.resolvePrivacyAuth('disagree')
      },
    })
  },
  // 用户在隐私页操作后回调微信：event: 'agree' 放行本次接口；'disagree' 本次接口 fail
  // 可重复调用（首次生效后置空），隐私页 onUnload 兜底调用安全
  resolvePrivacyAuth(event) {
    const resolveFn = privacyResolveFn
    privacyResolveFn = null
    showingPrivacy = false
    if (typeof resolveFn === 'function') {
      try {
        resolveFn({ event })
      } catch (e) {}
    }
  },
  // ===== onNeedPrivacyAuthorization 入口：app.js 中注册调用 =====
  // 微信运行期敏感接口被拦截时回调，统一走隐私协议跳转流程
  handlePrivacyNeed(resolve, eventInfo) { // eslint-disable-line
    privacyConfig.setPrivacyResolve(resolve)
    privacyConfig.showPrivacyModal()
  },
}

module.exports = privacyConfig

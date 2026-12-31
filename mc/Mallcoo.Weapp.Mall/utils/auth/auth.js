/**
 * 小程序页面身份控制相关js
 * @author fanli
 * @date 2019年1月2日
 * 默认不需要登录，只有强制需要登录的时候，在onload方法中执行强制跳转登录页面
 * 需要保存onload相关参数
 */
const iMaster = require('../IMaster.js')
const common = require('../common.js')
var isSearch = false
var siteCommon = require('../../utils/config/site.js')
var auth = iMaster.create()
const agreement = require('../app/userAgreement.js')
var util = require('../../utils/util/util.js')
const tdSdk = require('../util/tdSdk.js')

auth.prototype = {
  initialize: function(page) {
    const callback = function() {
      if (page.autologinCallback) {
        page.autologinCallback.call(page)
      }
    }
    //先判断是否已经登录&&是否在小程序已经查询过登录信息了
    //判断小程序token是否存在，如果已存在自动登录，如果不存在则用MNPopenid去获取user
    if (common.getAuthToken()) {
      callback.call(page)
    } else if (!isSearch) {
      login({
        page,
        public: false,
        complete: function(res) {
          callback.call(page, res)
          isSearch = true
        },
      })
    } else {
      callback.call(page)
    }
  },
}

/**
 * 获取MNPopenid，根据MNPopenid获取user【同步方法】, 目前主要车场在用
 */
var AcceptMNPTokenSync = function(page, options = {}) {
  return new Promise(async (resolve, reject) => {
    login({
      page,
      public: options?.public !== undefined ? options.public : true,
      successCallback: function(res) {
        resolve(res)
      },
      errorCallback: function(res) {
        if (res?.m == 328 || res?.m == 334) {
          resolve(res)
        } else {
          reject(res)
        }
      },
    })
  })
}

function triggerRiskVerify(page, onSuccess, onFail) {
  const riskPopComp = page?.selectComponent('#mcRiskPopGlobal')
  if (!riskPopComp) {
    onFail()
    return
  }
  riskPopComp.init({
    mobileScene: 4,
    versionScene: 'login',
    bizType: 'MEMBER',
    success: e => {
      const { type, data } = e
      if (type !== 'success') {
        onFail()
        return
      }
      const { version, detail } = data
      let riskParams = {}
      if (version === 1) {
        riskParams = {
          riskVerifyDto: {
            scene: 4,
            graphicType: 2,
            graphicVcode: detail.graphicVcode,
            keyword: detail.graphicVcodeKeyword,
          },
          ip: detail.ip,
        }
      } else if (version === 2) {
        riskParams = {
          riskVerifyDto: {
            verifySlideTokenCRequest: {
              verifyToken: detail.verifySlideTokenCRequest.VerifyToken,
              sessionId: detail.verifySlideTokenCRequest.SessionId,
              appId: detail.verifySlideTokenCRequest.AppId,
              sceneId: detail.verifySlideTokenCRequest.SceneId,
              ip: detail.verifySlideTokenCRequest.IP,
              clientType: detail.verifySlideTokenCRequest.ClientType,
              userAgent: detail.verifySlideTokenCRequest.UserAgent,
            },
          },
          ip: detail.ip,
        }
      }
      onSuccess(riskParams)
    },
  })
}

// 自动登录
async function login(opt, riskVerifyData) {
  const tdRes = await tdSdk.getTdTerminalInfo(opt?.page)
  const ip = await common.getIP()
  const tdVerifyHeaderParams = tdRes && Object.keys(tdRes).length ? { header: { 'TD-Requested-BlackBox': tdRes.black_box } } : {}

  common.getcode(function(code) {
    if (code?.errMsg) {
      typeof opt?.errorCallback === 'function' && opt.errorCallback({})
      typeof opt?.complete === 'function' && opt.complete({})
      return
    }
    common.invokeAPI(
      `${getApp().globalData.domain}api/passport/wx/mp/login_Risk`,
      {
        mallId: getApp().globalData.mallId,
        mpAppId: getApp().globalData.appId,
        mpAuthCode: code,
        ip,
        ...(riskVerifyData || {}),
      },
      {
        ...tdVerifyHeaderParams,
        successCallback: function(res) {
          if (res?.m == 1) {
            common.setUserCookie(res)
            agreement.execute(opt.page)
            typeof opt?.successCallback === 'function' && opt.successCallback(res)
            typeof opt?.complete === 'function' && opt.complete(res)
          }
        },
        errorCallback: function(res) {
          if (res?.m == 328 || res?.m == 334) {
            util.setCookie(siteCommon.Cookie_MiniProgramOpenIDName, res.d.mpOpenId)
            util.setCookie(siteCommon.Cookie_LightUID, res.d.lightUid)
            typeof opt?.errorCallback === 'function' && opt.errorCallback(res)
            typeof opt?.complete === 'function' && opt.complete(res)
          } else if (res?.m === 353 || res?.m === 354) {
            // 风控：图形验证
            triggerRiskVerify(
              opt?.page,
              riskParams => login(opt, riskParams),
              () => {
                typeof opt?.errorCallback === 'function' && opt.errorCallback(res)
                typeof opt?.complete === 'function' && opt.complete(res)
              }
            )
          } else if (res?.m === 355 && !opt?.public) {
            // 风控：不自动登录，跳转登录页
            if (opt?.page?.pageUrl) {
              common.goAuthPage(opt.page.pageUrl)
            } else {
              common.goAuthPage()
            }
          } else {
            typeof opt?.errorCallback === 'function' && opt.errorCallback(res)
            typeof opt?.complete === 'function' && opt.complete(res)
          }
        },
      }
    )
  })
}

module.exports = {
  auth: auth,
  AcceptMNPTokenSync,
}

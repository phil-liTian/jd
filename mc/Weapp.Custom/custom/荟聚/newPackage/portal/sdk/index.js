'use strict'
var __awaiter = (this && this.__awaiter) || function (thisArg, _arguments, P, generator) {
  function adopt (value) {
    return value instanceof P ? value : new P(function (resolve) {
      resolve(value)
    })
  }

  return new (P || (P = Promise))(function (resolve, reject) {
    function fulfilled (value) {
      try {
        step(generator.next(value))
      } catch (e) {
        reject(e)
      }
    }

    function rejected (value) {
      try {
        step(generator['throw'](value))
      } catch (e) {
        reject(e)
      }
    }

    function step (result) {
      result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected)
    }

    step((generator = generator.apply(thisArg, _arguments || [])).next())
  })
}
Object.defineProperty(exports, '__esModule', {value: true})
const RSA = require('./jsencrypt.min')
// const publicKey = require('./key')
// const licence = require('./licence')
let licence = {}
let publicKey = ''
var AUTH_TYPE;
(function (AUTH_TYPE) {
  AUTH_TYPE['DPSK'] = 'D-PSK'
  AUTH_TYPE['PSK'] = 'PSK'
  AUTH_TYPE['X1_208'] = '802.1X'
  AUTH_TYPE['OPEN'] = 'OPEN'
  AUTH_TYPE['OPEN_WISPR'] = 'OPEN-WISPR'
  AUTH_TYPE['OPEN_API'] = 'OPEN-API'
})(AUTH_TYPE || (AUTH_TYPE = {}))
var AUTH_DEVICE_MODEL;
(function (AUTH_DEVICE_MODEL) {
  AUTH_DEVICE_MODEL['GW'] = 'exagw'
  AUTH_DEVICE_MODEL['RUCKUS_ZD'] = 'rzd'
  AUTH_DEVICE_MODEL['ARUBA_IAP'] = 'af'
  AUTH_DEVICE_MODEL['ARUBA_AC'] = 'at'
  AUTH_DEVICE_MODEL['MP'] = 'biu'
  AUTH_DEVICE_MODEL['MIKROTIK'] = 'ro'
  AUTH_DEVICE_MODEL['CISCO_MERAKI'] = 'cm'
  AUTH_DEVICE_MODEL['HUAWEI'] = 'hw'
})(AUTH_DEVICE_MODEL || (AUTH_DEVICE_MODEL = {}))
var ID_TYPE;
(function (ID_TYPE) {
  ID_TYPE['VID'] = 'VID'
  ID_TYPE['MOBILE'] = 'MOBILE'
})(ID_TYPE || (ID_TYPE = {}))
const KEY_CLIENT_TICKET = Symbol('CLIENT_TICKET')
const FN_PARTNER_CHECK = Symbol('FN_PARTNER_CHECK')
const INTERNET_CHECK = Symbol('INTERNET_CHECK')
const GW_STATE = Symbol('GW_STATE')
const USERINFO = Symbol('USERINFO')
const CONNECT_WIFI = Symbol('CONNECT_WIFI')
const PROFILE = Symbol('NET CONFIG')

class SecureNetwork {
  constructor ({ticket}) {
    if (!ticket || !ticket.key || ticket.key.length !== 32) {
      throw error({message: '非法ticket'})
    }
    if (!ticket.user) {
      throw error({message: '没有用户信息，请检查业务服务器返回数据'})
    }
    const {key, expires, clientId, appId, profile, localServer} = ticket
    this[KEY_CLIENT_TICKET] = {key, expires, clientId, appId, localServer}
    this[PROFILE] = profile
  }

  auth (option = {userRole: 0}) {
    return __awaiter(this, void 0, void 0, function* () {
      const {key, clientId, localServer} = this.ticket
      const url = localServer ? `https://${localServer}/wxx/api/auth/?clientId=${clientId}` : `https://ship.exands.com/mp/client/v1/auth?clientId=${clientId}`
      const rsa = new RSA.JSEncrypt()
      rsa.setPublicKey(publicKey)
      const code = randomString()
      const encryptedData = rsa.encrypt(JSON.stringify({time: genTimestamp(), key, option, code}))
      try {
        const accepted = yield new Promise((accept, fail) => {
          wx.request({
            url, method: 'POST', data: {encryptedData, code}, success: (res) => {
              accept(res.data)
            }, fail,
          })
        })
        if (accepted.account && accepted.wlan) {
          console.log('[SUCCESS]', accepted)
          this[PROFILE] = accepted
          return accepted
        }
        throw{message: accepted.message || '认证失败或请求已超时', code: 50007}
      } catch (e) {
        console.log('服务器端日志已上报')
        wx.request({url: 'https://ship.exands.com/log', method: 'POST', data: {clientId, url, e}})
        if (e && e.errMsg && e.errMsg.indexOf('net::ERR_ADDRESS_UNREACHABLE') >= 0) {
          throw error({code: 50013})
        }
        if (e && (e.errno === 5 || e.errMsg === 'request:fail timeout')) {
          throw error({code: 50014})
        }
        if (e && e.errMsg && e.errMsg.indexOf('ERR_NAME_NOT_RESOLVED') >= 0) {
          throw error({code: 50014})
        }
        throw error(e && e.message ? e : {message: e, code: 50000})
      }
    })
  }

  get profile () {
    return this[PROFILE]
  }

  [INTERNET_CHECK] () {
    return __awaiter(this, void 0, void 0, function* () {
      return new Promise((resolve) => {
        wx.request({
          url: 'https://hu.exands.com', success (res) {
            let resText = JSON.stringify(res)
            resolve(resText.indexOf('exands Secure Wifi') >= 0)
          }, fail (res) {
            resolve(false)
          },
        })
      })
    })
  }

  [FN_PARTNER_CHECK] () {
    return __awaiter(this, void 0, void 0, function* () {
      return true
    })
  }

  get ticket () {
    return this[KEY_CLIENT_TICKET]
  }
}

function error ({message, code}) {
  if (!code) {
    code = 50000
  }
  if (message && typeof message === 'object') {
    message = JSON.stringify(message)
  }
  const content = {code, message: message ? message : errorCode[code]}
  if (message)
    console.log('[exands API]', message)
  return content
}

function randomString (e) {
  e = e || 32
  const t = 'ABCDEFGHJKMNPQRSTWXYZabcdefhijkmnprstwxyz2345678'
  const a = t.length
  let n = ''
  for (let i = 0; i < e; i++) {
    n += t.charAt(Math.floor(Math.random() * a))
  }
  return n
}

const errorCode = {
  50000: '系统错误请在看打印控制台查看错误详情',
  50001: '手机号格式错误',
  50002: '没有openId传入或格式不正确',
  50003: '授权失败，请检查授权文件',
  50004: 'wx.getAccountInfo 无法获取appId',
  50005: '没有TOKEN传入',
  50006: '授权失败，信息不匹配',
  50007: '同行设备放行失败',
  50008: '不支持此证件类型',
  50009: '网络认证类型错误，请联系管理员',
  50010: '网络已连接，但无法上网，请检查网络拓扑',
  50011: '授权上网失败，请联系管理员检查服务器配置，查看radius服务日志',
  50012: '已授权上网，但似乎没有流量，请检查网络环境',
  50013: '请打开微信客户端本地网络访问权限',
  50014: '请先使用该终端连接 .Livat WiFi，并完成认证后再进行扫码。',
}

function genTicket ({clientId, encryptedData}) {
  return __awaiter(this, void 0, void 0, function* () {
    return yield new Promise((accept, reject) => {
      wx.request({
        url: 'https://ship.exands.com/mp/client/ticket',
        method: 'PUT',
        dataType: 'json',
        data: {clientId, encryptedData},
        success: (res) => {
          accept(res.data)
        },
        fail: reject,
      })
    })
  })
}

function saveClient ({clientId, encryptedData}) {
  return __awaiter(this, void 0, void 0, function* () {
    return yield new Promise((accept, reject) => {
      wx.request({
        url: 'https://ship.exands.com/mp/client/saveAuth',
        method: 'PUT',
        dataType: 'json',
        data: {clientId, encryptedData},
        success: (res) => {
          accept(res.data)
        },
        fail: reject,
      })
    })
  })
}

function genTimestamp () {
  return Math.floor(Date.now() / 1000)
}

function getInstance (options, key, li){
  publicKey = key
  licence = li
  return __awaiter(this, void 0, void 0, function* () {
    const {userId, token, openId, serviceCode: siteCode} = options
    let idType = options.idType
    if (!idType || idType === ID_TYPE.MOBILE) {
      idType = ID_TYPE.MOBILE
      const regex = new RegExp('^1[3-9]\\d{9}$')
      if (!(regex.test(`${userId}`))) {
        throw error({code: 50001})
      }
    } else if (idType === ID_TYPE.VID) {
      throw error({code: 50008})
    } else {
      throw error({code: 50008})
    }
    if (!token || !token.trim()) {
      throw error({code: 50005})
    }
    if (!openId || !openId.trim() || openId.length < 20) {
      throw error({code: 50002})
    }
    if (!publicKey || !licence || !licence.clientId || !licence.licence) {
      throw error({message: '授权文件不完整', code: 50003})
    }
    let appId = null
    const accountInfo = wx.getAccountInfoSync()
    if (accountInfo)
      appId = accountInfo.miniProgram.appId
    if (!accountInfo || !appId) {
      throw error({code: 50004})
    }
    const {model, system} = wx.getSystemInfoSync()
    const data = {
      sdkType: 1,
      openId,
      userId,
      appId,
      siteCode,
      idType,
      model,
      system,
      token,
      time: genTimestamp(),
      licence: licence.licence,
    }
    const rsa = new RSA.JSEncrypt()
    rsa.setPublicKey(publicKey)
    const encryptedData = rsa.encrypt(JSON.stringify(data))
    let ticket
    try {
      const response = yield genTicket({clientId: licence.clientId, encryptedData})
      ticket = response
      if (!ticket) {
        throw'ticket请求失败，请检查网络状态'
      }
    } catch (e) {
      throw error({message: e, code: 50000})
    }
    if (!ticket.key) {
      let {message} = ticket
      if (message)
        message = message.message ? message.message : message
      throw error({code: 50003, message})
    }
    if (!ticket.appId || ticket.appId != appId) {
      throw error({message: '授权appId不匹配', code: 50006})
    }
    if (!ticket.clientId || ticket.clientId != licence.clientId) {
      throw error({message: '授权clientId不匹配', code: 50006})
    }
    return new SecureNetwork({ticket, key:publicKey, li: licence})
  })
}

exports.default = getInstance

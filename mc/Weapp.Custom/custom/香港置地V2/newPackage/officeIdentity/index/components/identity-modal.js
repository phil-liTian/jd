import common from '../../../../utils/common'
import api from '../../../../utils/config/api'

// 复用基座已有只读会员和协议接口，认证对象始终由后端登录上下文决定
function readMemberData (path) {
  if (!common.isLogin()) {
    const error = new Error('请先登录会员账号')
    error.code = 'LOGIN_REQUIRED'
    return Promise.reject(error)
  }
  return new Promise((resolve, reject) => {
    const timer = setTimeout(() => reject(new Error('请求超时，请稍后重试')), 30000)
    const fail = error => {
      clearTimeout(timer)
      reject(error)
    }
    common.invokeAPI(`${api.ApiRootUrl_User}${path}`, { MallID: getApp().globalData.mallId }, {
      noShowLoading: true,
      tokenInvalid: () => {
        const error = new Error('请先登录会员账号')
        error.code = 'LOGIN_REQUIRED'
        fail(error)
      },
      successCallback: res => {
        if (!res || res.m !== 1 || !res.d || typeof res.d !== 'object' || Array.isArray(res.d)) {
          return fail(new Error((res && res.e) || '信息获取失败，请重试'))
        }
        clearTimeout(timer)
        resolve(res.d)
      },
      errorCallback: res => fail(new Error((res && res.e) || '网络异常，请重试')),
    }).catch(fail)
  })
}

export async function getIdentityModalProfile () {
  const [member, user] = await Promise.all([
    readMemberData('user/GetUserAndMallcardSetting'),
    readMemberData('user/GetUser'),
  ])
  // 姓名使用会员资料 NickName；手机号使用 GetUser 返回的完整号码，不展示脱敏星号
  return {
    mobile: typeof user.Mobile === 'string' ? user.Mobile.trim() : '',
    name: typeof member.NickName === 'string' ? member.NickName.trim() : '',
  }
}

/**
 * 会员资料缓存（按登录会话隔离）：
 * - 页面加载时预取，弹框打开时直接命中，不再显示"加载中…"
 * - 同一会话内复用同一个请求，避免预取与弹框打开时重复请求
 * - 请求失败则丢弃缓存，下次打开弹框按需重新请求
 */
export function createIdentityProfileCache () {
  let entry = null
  return {
    // 命中且已完成时返回资料，否则返回 null
    get (session) {
      return entry && entry.session === session && entry.profile ? entry.profile : null
    },
    // 返回该会话的资料请求 Promise
    load (session) {
      if (entry && entry.session === session) return entry.promise
      const current = { session, profile: null, promise: null }
      current.promise = getIdentityModalProfile()
        .then(profile => {
          current.profile = profile
          return profile
        })
        .catch(error => {
          if (entry === current) entry = null
          throw error
        })
      entry = current
      return current.promise
    },
  }
}


import storage from './storage'
import siteCommon from '../config/site'

const tokenUtil = {
  isLogin() {
    return !!tokenUtil.getAuthToken()
  },
  getUid() {
    return storage.getCookie(siteCommon.Cookie_UidName)
  },
  getAuthToken() {
    return storage.getCookie(siteCommon.Cookie_TokenName)
  },
}

const { getAuthToken, isLogin, getUid } = tokenUtil

export default {
  getAuthToken,
  isLogin,
  getUid,
}

// ==========================Cookie============================
function getCookie_h5(key) {
  const value = document.cookie.match(new RegExp('(^| )' + key + '=([^;]*)(;|$)'))?.[2]
  return value ? decodeURIComponent(value) : null
}

/**
 * exp @number 默认30
 */
function setCookie_h5(key, value, exp) {
  if (exp === 0) exp = 30 // H5环境默认30天
  // 有值
  if (exp) {
    exp = new Date().getTime() + exp * 3600 * 24 * 1000
  }
  // 无效值
  if (isNaN(exp)) {
    exp = 0
  }

  let exp_new = ''
  if (exp) {
    exp_new = new Date()
    exp_new.setTime(exp)
  }
  document.cookie = `${key}=${encodeURIComponent(value)};path=/;domain=${window.location.hostname};${exp_new ? 'expires=' + exp_new.toGMTString() + ';' : ''}`
}

function removeCookie_h5(key) {
  const exp_new = new Date()
  exp_new.setTime(exp_new.getTime() - 1)
  const cval = getCookie(key)
  if (cval != null) {
    document.cookie = `${key}=${cval};path=/;domain=${window.location.hostname};expires=${exp_new.toGMTString()};`
  }
}

// ==========================Storage============================
export function getStorage(key) {
  try {
    const value = uni.getStorageSync(key)
    if (value) {
      const obj = value.split('|')
      const t = Number(obj[1])
      if (!isNaN(t) && t !== 0 && Date.now() > t) {
        removeCookie(key)
        return null
      } else {
        return obj[0] && decodeURI(obj[0])
      }
    } else {
      return null
    }
  } catch (e) {
    // error
  }
}

export function setStorage(key, value, exp = 0) {
  // 有值
  if (exp) {
    exp = new Date().getTime() + exp * 3600 * 24 * 1000
  }

  // 无效值
  if (isNaN(exp)) {
    exp = 0
  }

  try {
    uni.setStorageSync(key, `${encodeURI(value)}|${exp}`)
  } catch (e) {
    // error
  }
}

export function removeStorage(key) {
  try {
    uni.removeStorageSync(key)
  } catch (e) {
    // error
  }
}

export function getCookie(key) {
  return getCookie_h5(key)
}

/**
 * exp @number 默认0 为长期
 */
export function setCookie(key, value, exp = 0) {
  setCookie_h5(key, value, exp)
}

export function removeCookie(key) {
  removeCookie_h5(key)
}


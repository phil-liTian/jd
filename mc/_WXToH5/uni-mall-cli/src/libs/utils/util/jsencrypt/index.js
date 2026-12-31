// 隐私字段加密和解密
import CryptoJS from 'crypto-js'

const k = 'FaMC0a9d8XHDbaV9'
const k2 = '00000000000000000000000000000000'

/**
 * 使用AES加密数据
 * @param {*} data - 要加密的JSON对象
 * @returns {string} - 加密后的Base64字符串
 */
function encrypt(data) {
  const strData = typeof data !== 'string' ? JSON.stringify(data) : data
  const encrypted = CryptoJS.AES.encrypt(strData, CryptoJS.enc.Utf8.parse(k), {
    iv: CryptoJS.enc.Hex.parse(k2),
    padding: CryptoJS.pad.Pkcs7,
    mode: CryptoJS.mode.CBC,
  })
  const encryptedBase64 = encrypted.toString()
  return encryptedBase64
}

/**
 * 使用AES解密数据
 * @param {string} data - 要加密的Base64字符串
 * @returns {string} - 解密后的字符串
 */
function decrypt(data) {
  try {
    const decrypted = CryptoJS.AES.decrypt(data, CryptoJS.enc.Utf8.parse(k), {
      iv: CryptoJS.enc.Hex.parse(k2),
      padding: CryptoJS.pad.Pkcs7,
      mode: CryptoJS.mode.CBC,
    })
    const result = decrypted.toString(CryptoJS.enc.Utf8)
    return result || ''
  } catch (error) {
    console.error('解密失败:', error)
    return ''
  }
}

export default {
  encrypt,
  decrypt,
}

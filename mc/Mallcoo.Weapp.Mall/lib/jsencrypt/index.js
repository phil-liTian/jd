// 字段加密和解密
import secretConfig from './secretConfig'

let cryptoJS = null

/**
 * 异步获取CryptoJS库实例
 * @returns {Promise} 返回CryptoJS库的Promise对象
 */
const getCryptoJS = () => {
  return new Promise(resolve => {
    ;(async () => {
      if (!cryptoJS) {
        cryptoJS = await require.async('../../package/libs/crypto-js/index.js')
      }
      resolve(cryptoJS)
    })()
  })
}

/**
 * 使用AES加密数据
 * @param {*} data - 要加密的JSON对象
 * @returns {string} - 加密后的Base64字符串
 */
function encrypt(data) {
  return new Promise(async resolve => {
    const CryptoJS = await getCryptoJS()
    const strData = typeof data !== 'string' ? JSON.stringify(data) : data
    const encrypted = CryptoJS.AES.encrypt(strData, CryptoJS.enc.Utf8.parse(secretConfig.API_DATA_AES_KEY), {
      iv: CryptoJS.enc.Hex.parse(secretConfig.API_DATA_AES_IV),
      padding: CryptoJS.pad.Pkcs7,
      mode: CryptoJS.mode.CBC,
    })
    const encryptedBase64 = encrypted.toString()
    resolve(encryptedBase64)
  })
}

/**
 * 使用AES解密数据
 * @param {string} data - 要加密的Base64字符串
 * @returns {string} - 解密后的字符串
 */
function decrypt(data) {
  return new Promise(async resolve => {
    const CryptoJS = await getCryptoJS()
    try {
      const decrypted = CryptoJS.AES.decrypt(data, CryptoJS.enc.Utf8.parse(secretConfig.API_DATA_AES_KEY), {
        iv: CryptoJS.enc.Hex.parse(secretConfig.API_DATA_AES_IV),
        padding: CryptoJS.pad.Pkcs7,
        mode: CryptoJS.mode.CBC,
      })
      const result = decrypted.toString(CryptoJS.enc.Utf8)
      resolve(result || '')
    } catch (error) {
      console.error('解密失败:', error)
      resolve('')
    }
  })
}

/**
 * 使用AES加密数据
 * @param {*} data - 要加密的JSON对象
 * @returns {string} - 加密后的Base64字符串
 */
function encryptJson(data) {
  return new Promise(async resolve => {
    const CryptoJS = await getCryptoJS()
    const str = JSON.stringify(data)
    const encrypted = CryptoJS.AES.encrypt(str, CryptoJS.enc.Utf8.parse(secretConfig.PARK_API_DATA_AES_KEY), {
      iv: CryptoJS.enc.Hex.parse(secretConfig.PARK_API_DATA_AES_IV),
      padding: CryptoJS.pad.Pkcs7,
      mode: CryptoJS.mode.CBC,
    })
    const encryptedBase64 = encrypted.toString()
    resolve(encryptedBase64)
  })
}

/**
 * 生成唯一Nonce（与前端generateUniqueNonce方法保持一致）
 * 保证在AppId+MallID下的唯一性，避免重复影响业务流程
 * @param {string} appId - 应用标识
 * @param {number} mallId - 商场ID
 * @returns {string} 32位唯一随机数
 */
function generateUniqueNonce(appId, mallId) {
  return new Promise(async resolve => {
    const CryptoJS = await getCryptoJS()
    // 时间戳 + 随机数 + AppId + MallId 确保唯一性
    const timestamp = Date.now()
    const randomPart = Math.random()
      .toString(36)
      .substring(2, 15)
    const appPart = appId.length >= 3 ? appId.substring(0, 3) : appId.padEnd(3, '0')
    const mallPart = mallId
      .toString()
      .padStart(6, '0')
      .substring(0, 6)

    // 组合并生成32位Nonce
    const combined = `${timestamp}_${randomPart}_${appPart}_${mallPart}`
    const hash = CryptoJS.SHA256(combined).toString()

    resolve(hash.substring(0, 32))
  })
}

/**
 * 获取请求头参数
 * @returns {Object} 请求头参数对象
 */
function signHeaders() {
  return new Promise(async resolve => {
    const CryptoJS = await getCryptoJS()

    // 1. 获取配置信息
    const { mallId, secretConfig } = getApp().globalData
    if (
      !secretConfig ||
      typeof secretConfig !== 'object' ||
      secretConfig?.appId === '' ||
      secretConfig?.secretKeyPri === '' ||
      secretConfig?.secretKeyPub === ''
    ) {
      return resolve({})
    }
    const { appId, secretKeyPri, secretKeyPub } = secretConfig

    // 2. 生成基础参数
    const timestamp = Math.floor(Date.now() / 1000) // 时间戳（秒）
    const nonce = await generateUniqueNonce(appId, mallId)

    // 3. 构建待签名字符串
    const signString = `appId=${appId}&t=${timestamp}&n=${nonce}`

    // 4. 使用HMAC-SHA256生成签名
    const signature = CryptoJS.HmacSHA256(signString, secretKeyPri).toString()

    resolve({
      'mc-sec-ap': appId, // APPID（APPID）
      'mc-sec-t': timestamp.toString(), // 请求时间戳（Timestamp）
      'mc-sec-n': nonce, // 唯一随机数（Nonce）
      'mc-sec-sg': signature, // 接口签名（Signature）
      'mc-sec-v': secretKeyPub, // 公钥标识（SecretKey_Pub）
    })
  })
}

export default {
  encrypt,
  decrypt,
  encryptJson,
  signHeaders,
}

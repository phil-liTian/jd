import CryptoJS from 'crypto-js'

// ============ 公共方法 ============

/**
 * 生成加密密钥 k1
 * @returns {string} 密钥字符串
 */
function generateKey1() {
  const arr = [56, 67, 111, 53, 67, 115, 71, 53, 121, 114, 72, 48, 86, 84, 55, 77]
  return arr.reduce((acc, code, index) => {
    const realCode = index % 2 === 0 ? code : code ^ 0
    return acc + String.fromCharCode(realCode)
  }, '')
}

/**
 * 生成初始化向量 IV k2
 * @returns {string} IV字符串
 */
function generateKey2() {
  let k2 = ''
  for (let i = 0; i < 32; i++) {
    k2 += String.fromCharCode(48 + (i % 1))
  }
  return k2
}

/**
 * 获取加密所需的密钥和IV
 * @returns {{ k1: string, k2: string }}
 */
function getCryptoKeys() {
  return {
    k1: generateKey1(),
    k2: generateKey2(),
  }
}

// ============ 加密解密函数 ============

/**
 * 加密JSON数据
 * @param {Object} data - 要加密的数据对象
 * @returns {string} Base64编码的加密字符串
 */
function encryptJson(data) {
  const { k1, k2 } = getCryptoKeys()

  const jsonData = JSON.stringify(data)
  const encrypted = CryptoJS.AES.encrypt(jsonData, CryptoJS.enc.Utf8.parse(k1), {
    iv: CryptoJS.enc.Hex.parse(k2),
    padding: CryptoJS.pad.Pkcs7,
    mode: CryptoJS.mode.CBC,
  })

  return encrypted.toString()
}

/**
 * 解密JSON数据
 * @param {string} encryptedBase64 - Base64编码的加密字符串
 * @returns {Object} 解密后的数据对象
 */
function decryptJson(encryptedBase64) {
  const { k1, k2 } = getCryptoKeys()

  const decrypted = CryptoJS.AES.decrypt(encryptedBase64, CryptoJS.enc.Utf8.parse(k1), {
    iv: CryptoJS.enc.Hex.parse(k2),
    padding: CryptoJS.pad.Pkcs7,
    mode: CryptoJS.mode.CBC,
  })

  const decryptedText = decrypted.toString(CryptoJS.enc.Utf8)
  return JSON.parse(decryptedText)
}

// 反调试逻辑
// #ifdef H5
;(function () {
  // 除开发环境外，自动关闭调试器
  const isOpenDebugger = process.env.OPEN_DEBUGGER !== 'false'
  if (isOpenDebugger) {
    const debugRegex = new RegExp('function *\\( *\\)')
    const debugTest = new RegExp('\\+\\+ *(?:[a-zA-Z_$][0-9a-zA-Z_$]*)', 'i')
    const debugString = debugTest.toString() + 'toString'

    if (!debugRegex.test(debugString + 'toString') || !debugTest.test(debugString + 'info')) {
      ;(function () {}).constructor('debugger')()
    } else {
      ;(function () {}).constructor('debugger')()
    }
  }

  // 正式环境，去除console.log
  const isProduction = process.env.NODE_ENV === 'production'
  if (isProduction) {
    console.log = () => {}
  }
})()
// #endif

export { encryptJson, decryptJson }

import encryptor from './index.js'

const apiList = [
  {
    url: 'api/user/user/OpenOrBindCard',
    requestKey: ['Mobile', 'mcSetting'],
    responseKey: [],
  },
  {
    url: 'api/user/WeixinMember/OpenOrBindCardV2',
    requestKey: ['userInfo'],
    responseKey: [],
  },
  {
    url: 'api/user/WeixinMember/OpenOrBindCardV2_Encrypt_Risk',
    requestKey: ['userInfo'],
    responseKey: [],
    noSuffix: true,
  },
  {
    url: 'api/user/WeixinMember/Login',
    requestKey: [],
    responseKey: ['Mobile', 'OpenCardFieldListStr'],
    decryptCallback: ({ value, responseData, key }) => {
      return new Promise(async resolve => {
        let targetVal = null
        if (key === 'Mobile') {
          targetVal = await encryptor.decrypt(value)
        } else if (key === 'OpenCardFieldListStr') {
          // OpenCardFieldListStr为新增脱敏字段，处理完之后赋值给OpenCardFieldList，兼容之前的代码逻辑
          const d = (await encryptor.decrypt(value)) || '{}'
          targetVal = JSON.parse(d)
          NestedProperty.set(responseData, 'OpenCardFieldList', targetVal)
        }
        resolve(targetVal)
      })
    },
  },
  {
    url: 'api/user/WeixinMember/LoginV2',
    requestKey: [],
    responseKey: ['Mobile', 'OpenCardFieldListStr'],
    decryptCallback: ({ value, responseData, key }) => {
      return new Promise(async resolve => {
        let targetVal = null
        if (key === 'Mobile') {
          targetVal = await encryptor.decrypt(value)
        } else if (key === 'OpenCardFieldListStr') {
          // OpenCardFieldListStr为新增脱敏字段，处理完之后赋值给OpenCardFieldList，兼容之前的代码逻辑
          const d = (await encryptor.decrypt(value)) || '{}'
          targetVal = JSON.parse(d)
          NestedProperty.set(responseData, 'OpenCardFieldList', targetVal)
        }
        resolve(targetVal)
      })
    },
  },
  {
    url: 'api/user/WeixinMember/LoginV2_Encrypt_Risk',
    requestKey: [],
    responseKey: ['Mobile', 'OpenCardFieldListStr'],
    noSuffix: true,
    decryptCallback: ({ value, responseData, key }) => {
      return new Promise(async resolve => {
        let targetVal = null
        if (key === 'Mobile') {
          targetVal = await encryptor.decrypt(value)
        } else if (key === 'OpenCardFieldListStr') {
          // OpenCardFieldListStr为新增脱敏字段，处理完之后赋值给OpenCardFieldList，兼容之前的代码逻辑
          const d = (await encryptor.decrypt(value)) || '{}'
          targetVal = JSON.parse(d)
          NestedProperty.set(responseData, 'OpenCardFieldList', targetVal)
        }
        resolve(targetVal)
      })
    },
  },
  {
    url: 'api/user/WeixinMember/LoginV2_Encrypt_Slide',
    requestKey: [],
    responseKey: ['Mobile', 'OpenCardFieldListStr'],
    noSuffix: true,
    decryptCallback: ({ value, responseData, key }) => {
      return new Promise(async resolve => {
        let targetVal = null
        if (key === 'Mobile') {
          targetVal = await encryptor.decrypt(value)
        } else if (key === 'OpenCardFieldListStr') {
          // OpenCardFieldListStr为新增脱敏字段，处理完之后赋值给OpenCardFieldList，兼容之前的代码逻辑
          const d = (await encryptor.decrypt(value)) || '{}'
          targetVal = JSON.parse(d)
          NestedProperty.set(responseData, 'OpenCardFieldList', targetVal)
        }
        resolve(targetVal)
      })
    },
  },
  {
    url: 'api/user/WeixinMember/LoginV2_Encrypt_Slide_Risk',
    requestKey: [],
    responseKey: ['Mobile', 'OpenCardFieldListStr'],
    noSuffix: true,
    decryptCallback: ({ value, responseData, key }) => {
      return new Promise(async resolve => {
        let targetVal = null
        if (key === 'Mobile') {
          targetVal = await encryptor.decrypt(value)
        } else if (key === 'OpenCardFieldListStr') {
          // OpenCardFieldListStr为新增脱敏字段，处理完之后赋值给OpenCardFieldList，兼容之前的代码逻辑
          const d = (await encryptor.decrypt(value)) || '{}'
          targetVal = JSON.parse(d)
          NestedProperty.set(responseData, 'OpenCardFieldList', targetVal)
        }
        resolve(targetVal)
      })
    },
  },
  {
    url: 'api/user/user/CheckMallCard',
    requestKey: ['Mobile', 'mcSetting'],
    responseKey: [],
  },
  {
    url: 'api/user/user/PostUser',
    requestKey: ['Mobile', 'mcSetting'],
    responseKey: [],
  },
  {
    url: 'api/user/mallcardsetting/GetForMemberCard',
    requestKey: [],
    responseKey: ['RequiredFieldsList'],
    decryptCallback: ({ value }) => {
      return new Promise(async resolve => {
        if (value?.length) {
          for (let i = 0; i < value.length; i++) {
            const item = value[i]
            if ([0, 1, 2, 3, 4, 5, 6, 9, 27, 48].includes(item.OpenMallCardField)) {
              item.Value = await encryptor.decrypt(item.Value)
            }
          }
        }
        resolve(value)
      })
    },
  },
  {
    url: 'api/user/user/GetUserAndMallcardSetting',
    requestKey: ['Mobile'],
    responseKey: ['Mobile'],
  },
  {
    url: 'api/user/user/GetUser',
    requestKey: ['Mobile'],
    responseKey: ['Mobile'],
  },
  {
    url: 'api/user/MallCard/Get',
    requestKey: [],
    responseKey: ['Mobile', 'UserName'],
  },
  {
    url: 'api/user/user/GetMallCard',
    requestKey: [],
    responseKey: ['Mobile', 'UserName'],
  },
  {
    url: 'api/user/user/GetMallCardInfo',
    requestKey: [],
    responseKey: ['Mobile', 'UserName'],
  },
  {
    url: 'api/user/user/GetMallCardForMember',
    requestKey: [],
    responseKey: ['Mobile', 'UserName'],
  },
  {
    url: 'api/user/MallCard/GetThirdList',
    requestKey: ['Mobile'],
    responseKey: [],
  },
  {
    url: 'api/passport/wx/mp/loginByEncrypt',
    requestKey: [],
    responseKey: ['mobile'],
  },
  {
    url: 'api/passport/wx/mp/loginByEncrypt_Encrypt_Risk',
    requestKey: [],
    responseKey: ['mobile'],
    noSuffix: true,
  },
  {
    url: 'api/passport/wx/mp/loginByEncrypt_Encrypt_Slide',
    requestKey: [],
    responseKey: ['mobile'],
    noSuffix: true,
  },
  {
    url: 'api/passport/wx/mp/loginByEncrypt_Encrypt_Slide_Risk',
    requestKey: [],
    responseKey: ['mobile'],
    noSuffix: true,
  },
  {
    url: 'api/passport/wx/mp/loginByMobile',
    requestKey: ['mobile'],
    responseKey: ['mobile'],
  },
  {
    url: 'api/passport/wx/mp/loginByMobile_Encrypt_Risk',
    requestKey: ['mobile'],
    responseKey: ['mobile'],
    noSuffix: true,
  },
  {
    url: 'api/user/User/GetCode',
    requestKey: ['Mobile'],
    responseKey: [],
  },
  {
    url: 'api/user/User/GetCode_Encrypt_Slide',
    requestKey: ['Mobile'],
    responseKey: [],
    noSuffix: true,
  },
  {
    url: 'api/user/user/CheckChangeMobileForSendCode',
    requestKey: ['Mobile'],
    responseKey: [],
  },
  {
    url: 'api/user/user/GetCodeForChangeMobile',
    requestKey: ['Mobile'],
    responseKey: [],
  },
  {
    url: 'api/user/user/GetCodeForChangeMobile_Encrypt_Slide',
    requestKey: ['Mobile'],
    responseKey: [],
    noSuffix: true,
  },
  {
    url: 'api/user/user/CheckChangeMobileForCheckCode',
    requestKey: ['Mobile'],
    responseKey: [],
  },
  {
    url: 'api/user/user/CheckChangeMobileForSendCode_Encrypt_Slide',
    requestKey: ['Mobile'],
    responseKey: [],
    noSuffix: true,
  },
  {
    url: 'api/user/user/CheckCodeForChangeMobile',
    requestKey: ['Mobile'],
    responseKey: [],
  },
  {
    url: 'api/user/user/UpdateUserPwd',
    requestKey: ['Mobile'],
    responseKey: [],
  },
  {
    url: 'a/liteapp/api/identitys/LoginForThirdV2',
    requestKey: ['Mobile'],
    responseKey: ['Mobile'],
  },
  {
    url: 'a/liteapp/api/identitys/LoginV3',
    requestKey: ['Mobile'],
    responseKey: ['Mobile'],
  },
  {
    url: 'a/liteapp/api/identitys/CheckAndBindMobile',
    requestKey: ['Mobile'],
    responseKey: ['Mobile'],
  },
  {
    url: 'a/liteapp/api/identitys/MergeWX',
    requestKey: ['Mobile'],
    responseKey: ['Mobile'],
  },
  {
    url: 'api/user/user/CheckAndBindMobileV2',
    requestKey: ['Mobile'],
    responseKey: ['Mobile'],
  },
  {
    url: 'api/user/user/BindMobileV2',
    requestKey: [],
    responseKey: ['Mobile'],
  },
  {
    url: 'api/user/user/RegisterShippingAddress',
    requestKey: ['Mobile'],
    responseKey: [],
  },
  {
    url: 'api/user/user/RegisterShippingAddress',
    requestKey: ['Mobile'],
    responseKey: [],
  },
  {
    url: 'api/invoicecenter/InvoiceOrder/OpenInvoice',
    requestKey: ['Purchaser.Phone'],
    responseKey: [],
  },
  {
    url: 'api/invoicecenter/InvoiceOrder/SendInvoiceEmail',
    requestKey: ['Mobile'],
    responseKey: [],
  },
  {
    url: 'api/park/ParkFee/GetParkFeeInit',
    requestKey: ['PlateNo'],
    responseKey: ['PlateNo'],
  },
  {
    url: 'api/shopping/UserInfo/UpdateAddress',
    requestKey: ['Mobile', 'mobile'],
    responseKey: [],
  },
  {
    url: 'api/shopping/UserInfo/AddAddress',
    requestKey: ['Mobile', 'mobile'],
    responseKey: [],
  },
  {
    url: 'a/liteapp/api/identitys/ChangeAccount',
    requestKey: ['CurMobile', 'Mobile'],
    responseKey: ['Mobile'],
  },
  {
    url: 'api/gift/giftmanager/GetDefaultShippingAddress',
    requestKey: [],
    responseKey: ['Mobile'],
  },
  {
    url: 'api/gift/giftmanager/DoExchange',
    requestKey: ['exp.Mobile'],
    responseKey: [],
  },
  {
    url: 'api/gift/giftmanager/GiftOrderDetail',
    requestKey: [],
    responseKey: ['ShippingMobile'],
  },
  {
    url: 'api/cinema/CinemaOrder/Pay',
    requestKey: ['TelPhone'],
    responseKey: [],
  },
  {
    url: 'api/cinema/CinemaOrder/OrderPay',
    requestKey: ['TelPhone'],
    responseKey: [],
  },
  {
    url: 'api/user/user/GetShippingAddressList',
    requestKey: [],
    responseKey: ['Mobile'],
  },
  {
    url: 'api/user/user/GetShippingAddress',
    requestKey: [],
    responseKey: ['Mobile'],
  },
]

// 处理嵌套属性
const NestedProperty = {
  /**
   * 设置嵌套属性值
   * @param {Object} obj - 目标对象
   * @param {string} path - 属性路径，如 'a'、'a.b'、'a.b.c' 等
   * @param {*} value - 要设置的值
   * @param {Object} [options] - 可选配置
   * @param {boolean} [options.overwrite=true] - 是否覆盖非对象中间属性
   * @returns {Object} 修改后的对象
   */
  set(obj, path, value, options = {}) {
    if (!path || typeof path !== 'string') return obj

    const { overwrite = true } = options
    const keys = path.split('.')
    let current = obj

    // 遍历到倒数第二个键，确保创建中间对象
    for (let i = 0; i < keys.length - 1; i++) {
      const key = keys[i]

      // 如果当前键不存在
      if (!current.hasOwnProperty(key)) {
        current[key] = {}
      }
      // 如果存在但不是对象且允许覆盖
      else if (typeof current[key] !== 'object' || current[key] === null) {
        if (overwrite) {
          current[key] = {}
        } else {
          // 如果不允许覆盖，直接返回原对象
          return obj
        }
      }

      current = current[key]
    }

    // 设置最终的值
    const lastKey = keys[keys.length - 1]
    current[lastKey] = value

    return obj
  },

  /**
   * 获取嵌套属性值
   * @param {Object} obj - 目标对象
   * @param {string} path - 属性路径
   * @returns {*} 属性值或默认值
   */
  get(obj, path) {
    // if (!obj || typeof obj !== 'object' || !path || typeof path !== 'string') {
    //   return defaultValue
    // }

    const keys = path.split('.')
    let current = obj

    for (const key of keys) {
      if (!current?.hasOwnProperty?.(key)) {
        return ''
      }
      current = current[key]

      if ([undefined, null, ''].includes(current) && keys.indexOf(key) < keys.length - 1) {
        return ''
      }
    }

    return [undefined, null, ''].includes(current) ? '' : current
  },
}

const setFieldData = (data, key, targetItem) => {
  return new Promise(async resolve => {
    let value = NestedProperty.get(data, key)
    if (value) {
      let targetVal = null
      if (typeof targetItem.decryptCallback === 'function') {
        targetVal = await targetItem.decryptCallback({ value, responseData: data, key })
        NestedProperty.set(data, key, targetVal)
      } else {
        targetVal = await encryptor.decrypt(value)
        NestedProperty.set(data, key, targetVal)
      }
    }
    resolve()
  })
}

// 对部分请求字段进行加密（除非特殊场景，否则目前不对requestData整体进行加密）
/**
 * 加密请求数据中的指定字段
 * @param {string} url - 请求的URL地址
 * @param {object} requestData - 请求数据对象
 */
function encryptRequestData(url, requestData) {
  return new Promise(async resolve => {
    if (url && requestData) {
      const findItem = apiList.find(item => `${getApp().globalData.domain}${item.url}`.toLowerCase() === url.toLowerCase().split('?')[0])
      if (findItem) {
        for (let i = 0; i < findItem.requestKey.length; i++) {
          const key = findItem.requestKey[i]
          let value = NestedProperty.get(requestData, key)
          if (value) {
            const targetVal = await encryptor.encrypt(value)
            NestedProperty.set(requestData, key, targetVal)
          }
        }
        const queryUrl = url.split('?')[0]
        const searchUrl = url.split('?')[1]
        if (findItem.noSuffix) {
          // 如果为实际请求的url，请求时不需要加_Encrypt后缀
          return resolve({ url: `${queryUrl}${searchUrl ? '?' + searchUrl : ''}`, data: requestData })
        } else {
          return resolve({ url: `${queryUrl}_Encrypt${searchUrl ? '?' + searchUrl : ''}`, data: requestData })
        }
      }
    }
    return resolve({ url, data: requestData })
  })
}

// 对部分接口返回字段进行解密
/**
 * 解密响应数据中的指定字段
 * @param {string} url - 请求的URL地址
 * @param {object} responseData - 需要解密的响应数据对象
 * @returns {void} - 直接修改原始responseData对象
 */
function decryptReponseData(url, responseData) {
  return new Promise(async resolve => {
    if (url && responseData) {
      const findItem = apiList.find(item => `${getApp().globalData.domain}${item.url}`.toLowerCase() === url.toLowerCase().split('?')[0])
      if (findItem) {
        for (let i = 0; i < findItem.responseKey.length; i++) {
          const key = findItem.responseKey[i]
          // 如果返回数组，处理数组里面的每一项
          if (Array.isArray(responseData)) {
            for (let j = 0; j < responseData.length; j++) {
              await setFieldData(responseData[j], key, findItem)
            }
          } else {
            await setFieldData(responseData, key, findItem)
          }
        }
      }
    }
    resolve()
  })
}

/**
 * 身份证号脱敏处理
 * @param {string} idCard - 身份证号码
 * @returns {string} 脱敏后的身份证号
 */
function desensitizeIdCard(idCard) {
  if (!idCard || typeof idCard !== 'string') return ''

  // 保留前3位和后4位，中间用*填充
  if (idCard.length >= 7) {
    const prefix = idCard.substring(0, 3)
    const suffix = idCard.substring(idCard.length - 4)
    return `${prefix}${'*'.repeat(idCard.length - 7)}${suffix}`
  }

  // 如果长度不足，返回部分脱敏
  return idCard.length > 3 ? `${idCard.substring(0, 3)}${'*'.repeat(idCard.length - 3)}` : idCard
}

/**
 * 手机号脱敏处理
 * @param {string} phone - 手机号码
 * @returns {string} 脱敏后的手机号
 */
function desensitizePhone(phone) {
  if (!phone || typeof phone !== 'string') return ''

  // 保留前3位和后4位，中间用*填充
  if (phone.length >= 7) {
    const prefix = phone.substring(0, 3)
    const suffix = phone.substring(phone.length - 4)
    return `${prefix}${'*'.repeat(phone.length - 7)}${suffix}`
  }

  // 如果长度不足，返回部分脱敏
  return phone.length > 3 ? `${phone.substring(0, 3)}${'*'.repeat(phone.length - 3)}` : phone
}

/**
 * 姓名脱敏处理
 * @param {string} name - 姓名
 * @returns {string} 脱敏后的姓名
 */
function desensitizeName(name) {
  if (!name || typeof name !== 'string') return ''

  // 单字名直接返回
  if (name.length === 1) return name

  // 保留姓氏，名字用*替代
  const surname = name.substring(0, 1)
  const stars = '*'.repeat(name.length - 1)
  return `${surname}${stars}`
}

export default {
  encryptRequestData,
  decryptReponseData,
  desensitizeIdCard,
  desensitizePhone,
  desensitizeName,
}

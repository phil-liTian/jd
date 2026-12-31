/**
 * scope 系统权限统一守卫
 * 与隐私协议层拦截（onNeedPrivacyAuthorization）分层互补：
 *  - 隐私协议层：管"协议确认"，由微信在 requiredPrivateInfos 接口调用时自动回调；
 *  - scope 权限层：管"曾拒绝后找回"，历史拒绝（authSetting === false）时弹窗引导 openSetting。
 * 注意：
 *  1. openSetting 必须由用户点击行为触发，showModal 确认回调属于手势链路可直接调用；
 *  2. authSetting 为 undefined 表示从未询问，直接执行 action 让系统自动弹首询窗；
 *  3. chooseImage/chooseMedia 首次不弹授权窗，拒绝发生在系统选择器内，不走前置预检，
 *     应在 fail 回调把 err.errMsg 传给 ensureScope 的 errMsg 参数，由其判定并引导找回；
 *  4. 订阅消息/手机号（requestSubscribeMessage/getPhoneNumber）为按钮触发型授权，不走此通道；
 *  5. 剪贴板 uni.getClipboardData 不占 scope，失败只能静默降级。
 * @author zhuhongda
 */

// 覆盖微信官方 scope 全集；未使用的场景预置配置，接入即用
const SCOPE_MAP = {
  // —— 定位类 ——
  location: { scope: 'scope.userLocation', name: '定位权限', tips: '需要开启定位权限才能获取您附近的门店信息' },
  // —— 媒体类 ——
  album: { scope: 'scope.writePhotosAlbum', name: '相册权限', tips: '需要开启相册权限才能保存图片' },
}

/**
 * scope 授权状态内存缓存
 * uni.getSetting 是限频接口（微信侧日调用次数 ≤ PV × 2），
 * 对已授权（true）的 scope 缓存结果，跳过 getSetting 直接执行 action。
 * - undefined（从未询问）/ false（历史拒绝）不缓存：需系统弹首询窗或引导 openSetting
 * - openSetting 成功后更新缓存为 true
 * - 缓存失效兜底：用户在系统设置中关闭权限后，API 调用会 fail，
 *   ensureScope({ force: true }) 在 fail 回调中跳过缓存重新走 getSetting 校验
 */
const scopeCache = {}

/**
 * 查询微信隐私协议是否已授权（平台级，非接口级）。
 * 等价小程序端 privacyAgreement.checkPrivacyAuthorized()：
 * wx.getPrivacySetting 返回的 needAuthorization 不区分具体接口，
 * 只要 needAuthorization=false，所有已声明在 requiredPrivateInfos 中的接口均可调用。
 * @returns {Promise<boolean>} true=已授权可调用隐私接口，false=未授权需拉起隐私协议
 */
function checkPrivacyAuthorized() {
  return new Promise((resolve) => {
    // #ifdef MP-WEIXIN
    if (typeof wx !== 'undefined' && typeof wx.getPrivacySetting === 'function') {
      wx.getPrivacySetting({
        success: (res) => resolve(!res.needAuthorization),
        fail: () => resolve(true),
      })
      return
    }
    // #endif
    // 非微信环境（H5/支付宝/云闪付/App）无隐私协议层，视为已授权
    resolve(true)
  })
}

/**
 * scope 权限通过后，检查微信隐私协议是否已授权（仅 checkOnly 模式生效）。
 *
 * 两层串联：隐私协议层是"执行门槛"，scope 权限层是"数据权限"，缺一不可。
 * - checkOnly 模式不调用隐私接口，微信不会自动触发 onNeedPrivacyAuthorization，
 *   需要手动预检来决定走 action 还是 deny；
 * - 非 checkOnly 模式直接执行 action 调用平台接口，隐私协议由微信全局
 *   onNeedPrivacyAuthorization 自动拦截兜底，无需此处手动处理。
 *
 * @param {Object} options requireScope 的 options
 */
function checkPrivacyBeforeAction(options) {
  // 非 checkOnly 模式：直接执行 action，隐私协议由微信全局 onNeedPrivacyAuthorization 兜底
  if (!options.checkOnly) {
    if (options.action) options.action()
    return
  }
  // checkOnly 模式：手动预检隐私协议，未通过走 deny（不打扰用户）
  checkPrivacyAuthorized().then((authorized) => {
    if (authorized) {
      if (options.action) options.action()
    } else if (options.deny) {
      options.deny('privacyNotAuthorized')
    } else {
      uni.showToast({ title: '未同意隐私协议', icon: 'none' })
    }
  })
}

/**
 * 权限守卫：预检 scope，被拒则弹窗引导去设置页开启，开启后自动续跑
 * @param {Object} options
 * @param {string}   options.scene     场景 key（SCOPE_MAP 之一，如 'location'）
 * @param {Function} [options.action]  权限就绪后的执行回调（已授权/从未询问/开启成功时调用）
 * @param {Function} [options.deny]    最终未开启权限的回调（可选，默认 toast 提示）
 * @param {string}   [options.title]   覆盖默认弹窗标题（可选，用于场景化文案）
 * @param {string}   [options.content] 覆盖默认弹窗正文（可选，用于场景化文案）
 * @param {string}   [options.confirmText] 覆盖默认按钮文案（默认 '去开启'）
 * @param {boolean}  [options.checkOnly] true 时纯查询不触发任何弹窗/首询，
 *                  undefined（从未询问）和 false（历史拒绝）都走 deny，只有 true（已授权）走 action。
 *                  适用于"仅已授权才执行、不主动打扰用户"的业务分支（如 changeMall 自动定位）
 * @param {boolean}  [options.force] true 时跳过缓存强制查 uni.getSetting，
 *                  适用于 API fail 后重新校验权限（用户可能在系统设置中关闭了权限）
 *
 * 用法：
 *   requireScope({ scene: 'location', checkOnly: true, action: autoLocate, deny: chooseMall })
 */
function requireScope(options = {}) {
  const conf = SCOPE_MAP[options.scene] || {}
  const finish = (granted, reason) => {
    if (granted) {
      options.action && options.action()
      return
    }
    options.deny ? options.deny(reason) : uni.showToast({ title: '未开启' + conf.name, icon: 'none' })
  }

  if (!conf.scope) {
    finish(false, 'invalidScene')
    return
  }

  // 已授权的 scope 命中缓存，跳过 uni.getSetting 限频接口直接执行
  // force 选项：API fail 后强制重新校验，跳过缓存
  if (!options.force && scopeCache[conf.scope] === true) {
    // scope 已授权，仍需检查微信隐私协议是否已通过（两层串联：scope 管"数据权限"，隐私协议管"执行门槛"）
    checkPrivacyBeforeAction(options)
    return
  }

  uni.getSetting({
    success(res) {
      const val = (res.authSetting || {})[conf.scope]
      // checkOnly 模式：只有已授权（true）走 action，其余都走 deny
      if (options.checkOnly && val !== true) {
        finish(false, val === undefined ? 'firstAsk' : 'denied')
        return
      }
      if (val === true) {
        scopeCache[conf.scope] = true
        // scope 已授权，检查隐私协议是否通过
        checkPrivacyBeforeAction(options)
        return
      }
      // val === undefined：直接执行 action，系统自动弹首询窗
      if (val === undefined) {
        // 从未询问 scope，系统会自动弹首询窗；scope 首询通过后再由微信侧回调 onNeedPrivacyAuthorization 处理隐私协议
        finish(true, 'firstAsk')
        return
      }
      // 历史拒绝（false）：弹窗引导去设置页开启
      uni.showModal({
        title: options.title || conf.name + '未开启',
        content: options.content || conf.tips,
        confirmText: options.confirmText || '去开启',
        success(modal) {
          if (!modal.confirm) {
            finish(false, 'cancel')
            return
          }
          uni.openSetting({
            success(setting) {
              if ((setting.authSetting || {})[conf.scope] === true) {
                scopeCache[conf.scope] = true
                // openSetting 成功后仍需检查隐私协议
                checkPrivacyBeforeAction(options)
              } else {
                finish(false, 'notGranted')
              }
            },
            fail() {
              finish(false, 'openSettingFail')
            },
          })
        },
      })
    },
    fail() {
      finish(false, 'getSettingFail')
    },
  })
}

// API fail 时 auth deny 的 errMsg 特征
const CHOOSE_AUTH_DENY_RE = /auth deny|authorize deny/i

/**
 * ensureScope — requireScope 的 Promise 化封装，供 fail 回调兜底使用。
 *
 * 典型用法（API fail 后自动重校权限）：
 *   uni.saveImageToPhotosAlbum({ fail(err) {
 *     ensureScope('album', { force: true, errMsg: err.errMsg }).then(granted => granted && doSave())
 *   }})
 *
 * @param {string} scene              场景 key（同 requireScope）
 * @param {Object} [options]          透传给 requireScope 的额外选项（force / title / content / confirmText）
 * @param {string} [options.errMsg]   API fail 回调的 errMsg，用于判断是否为 auth deny：
 *                                    只有 auth deny 才需要重校权限；其他错误直接 resolve(false)
 * @param {boolean} [options.force]   透传 force（API fail 后强制重校，跳过缓存）
 * @returns {Promise<boolean>} resolve(true) 表示权限就绪可重试，resolve(false) 表示无需重试
 */
function ensureScope(scene, options = {}) {
  // errMsg 过滤：非 auth deny 的 fail（如网络/格式错误）直接 resolve(false)，不触发权限重校
  if (options.errMsg && !CHOOSE_AUTH_DENY_RE.test(options.errMsg)) {
    return Promise.resolve(false)
  }
  return new Promise((resolve) => {
    requireScope({
      scene,
      force: options.force,
      title: options.title,
      content: options.content,
      confirmText: options.confirmText,
      action: () => resolve(true),
      deny: () => resolve(false),
    })
  })
}

export { SCOPE_MAP, requireScope, ensureScope }

export default {
  SCOPE_MAP,
  requireScope,
  ensureScope,
}

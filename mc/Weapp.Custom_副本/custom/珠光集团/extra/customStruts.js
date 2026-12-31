// struts.js 的 strutsConfig 没有 preShow 字段，mergeData 无法合并，
// 所以直接调用 master.preShow() / master.preLoad() 在加载时注册，恢复 mallId。
//
// 问题：preShow 在 onShow 中执行，但 onLoad 先于 onShow，
// 导致 onLoad 用 B 商场的 mallId 发起请求后才恢复为 A。
// 修复：同时注册 preLoad 钩子，在 onLoad 阶段就提前恢复 mallId。
try {
  var master = require('../utils/app/master.js')
  var common = require('../utils/common.js')

  /**
   * 恢复 mallId 的通用逻辑，preLoad 和 preShow 共用
   * @returns {boolean} 是否执行了恢复操作
   */
  function tryRestoreMall (page, hookName) {
    var app = getApp()
    var switchFrom = app.globalData._switchMallFrom
    console.log('%c ===>', 'font-size:20px;color:#5c5c;', `[customStruts] ${hookName} 触发`, 'switchFrom:', switchFrom, 'stackLen:', getCurrentPages().length)
    if (!switchFrom) return false

    var currentStackLen = getCurrentPages().length
    console.log('%c ===>', 'font-size:20px;color:#5c5c;', `[customStruts] ${hookName} 检查恢复`, 'currentStack:', currentStackLen, 'switchFrom:', switchFrom)

    // 当前页面栈深度 <= 跳转 B 前的深度，说明已返回 A 或更早
    if (currentStackLen <= switchFrom.stackLen) {
      console.log('%c ===>', 'font-size:20px;color:#5c5c;', `[customStruts] ${hookName} 恢复 mallId`, switchFrom.mallId)
      app.setMallId(switchFrom.mallId)
      common.setCookie('selectMallId', switchFrom.mallId)
      app.globalData._switchMallFrom = null
      // 重新验证 A 商场的 openid 状态
      common.switchMall(undefined, undefined, false)
      return true
    }
    return false
  }

  // 在 onLoad 前恢复 mallId，确保 onLoad 中用正确的 mallId 发起请求
  master.preLoad(function restoreMallOnLoad (page) {
    tryRestoreMall(page, 'preLoad')
  })

  // 保留 preShow 钩子作为兜底，覆盖页面栈未销毁仅触发 onShow 的场景
  master.preShow(function restoreMallOnReturn (page) {
    tryRestoreMall(page, 'preShow')
  })
} catch (e) {
  console.log('%c ===>', 'font-size:20px;color:#5c5c;', '[customStruts] preShow 注册失败', e)
}

var customStruts = {}

module.exports = {
  config: customStruts,
}

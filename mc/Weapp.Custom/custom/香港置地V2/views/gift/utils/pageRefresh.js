const common = require('../../../utils/common.js')

let revision = 0

// 页面实例保留自己的快照，普通返回不重置列表、筛选或表单。
function shouldRefresh (page) {
  const key = JSON.stringify([getApp().globalData.mallId, common.getAuthToken(), common.getUid(), revision])
  if (page._giftRefreshKey === key) return false
  page._giftRefreshKey = key
  return true
}

// 兑换、支付、退款等操作完成后，使仍在页面栈中的相关页面失效。
function markChanged () {
  revision++
}

// 参考活动记录页：返回时校准离开期间的倒计时，不重新拉取整页。
function resumeCountdown (page, orders) {
  const elapsed = page._giftHiddenAt ? Math.floor((Date.now() - page._giftHiddenAt) / 1000) : 0
  page._giftHiddenAt = 0
  let expired = false
  orders.forEach(order => {
    if (Number(order.Status) !== 2 || Number(order.PayStatus) !== 1) return
    order.CountdownSeconds = Math.max(0, Number(order.CountdownSeconds) - elapsed)
    if (order.CountdownSeconds <= 0) expired = true
  })
  return expired
}

module.exports = { shouldRefresh, markChanged, resumeCountdown }

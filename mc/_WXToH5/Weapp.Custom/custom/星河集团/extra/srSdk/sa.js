let sa = {
  isSetUser: false,
}

const loop = function loop () {}

// 页面浏览埋点
sa.execute = loop

// 全局埋点
sa.executeGlobalEvent = function (commonData) {
  if (!sa.isSetUser && commonData?.user?.wxMiniOpenId) {
    const app = getApp()
    sa.isSetUser = true
    app?.sr?.setUser({
      union_id: commonData?.visit.uuid,
    })
  }
}
// /动作事件埋点
sa.executeEvent = loop
module.exports = sa

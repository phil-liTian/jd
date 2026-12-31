// 防止启动后的全局分享检测覆盖详情页的分享权限
module.exports = function () {
  const app = getApp()
  if (app.detailSharePermissionGuardInstalled || typeof app.checkGlobalSharePermission !== 'function') {
    return
  }
  const checkGlobalSharePermission = app.checkGlobalSharePermission
  app.checkGlobalSharePermission = function () {
    const pages = getCurrentPages()
    const page = pages[pages.length - 1]
    const permissionFields = {
      'views/activity/detail_c/detail': 'isSupportAppletShare',
      'views/promotion/detail_c/detail': 'isSupportAppletShare',
      'views/gift/detail_c/detail': 'isShare',
    }
    const permissionField = page && permissionFields[page.route]
    if (permissionField && typeof page.updateSharePermission === 'function') {
      page.updateSharePermission(page.data[permissionField])
      return
    }
    return checkGlobalSharePermission.apply(this, arguments)
  }
  app.detailSharePermissionGuardInstalled = true
}

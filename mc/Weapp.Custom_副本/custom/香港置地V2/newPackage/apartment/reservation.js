import common from '../../utils/common'

// 预约看房第三方小程序配置
const reservationMiniProgram = {
  appId: 'wx37e85965cc6f9d5c',
  path: 'pagesSubLookHourse/PagesSubAppointmentTime/index',
}

export function openApartmentReservation () {
  const { appId, path } = reservationMiniProgram
  if (!appId || !path) {
    common.showToast('预约看房服务配置中')
    return false
  }
  // 项目路由封装会将 openEmbeddedMiniProgram 的 cancel 当成失败并进入中转页，
  // 预约入口在此统一封装原生跳转，取消时留在当前页。
  wx.navigateToMiniProgram({
    appId,
    path,
    envVersion: 'release',
    fail: error => {
      if (!/cancel/i.test((error && error.errMsg) || '')) common.showToast('预约看房服务暂时无法打开')
    },
  })
  return true
}

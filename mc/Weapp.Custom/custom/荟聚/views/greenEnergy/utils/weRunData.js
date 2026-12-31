import { getWeChatStepInfo as getData} from '../apis/index'

export async function getWeRunData (needConfirmAuth = true, params) {
  try {
    wx.showLoading({
      mask: true,
    })
    const { code } = await wx.login()
    const data = await wx.getWeRunData()
    const { encryptedData, iv } = data
    const { appId } = getApp().globalData
    const res = await getData({
      appId,
      encryptedData,
      iv,
      code,
      ...params,
    })
    if (res.bizCode !== 1) {
      wx.hideLoading()
      return
    }
    this.setData({
      weRunAuth: true,
      weRunData: res.data?.stepNumber,
    })
    return res.data
  } catch (e) {
    console.warn(e)
    /* 主动授权 */
    if (needConfirmAuth) {
      confirmAuth.call(this, '提示', '您未开启微信运动的权限，请点击确定去开启权限.', 'scope.werun')
    }
    wx.hideLoading()
  }
}

/* 主动授权 */
export function confirmAuth (title, content,scope) {
  wx.showModal({
    title: title,
    content,
    success: res => {
      if (!res.confirm) {
        return
      }
      wx.openSetting({
        success: () => {
          wx.authorize({
            scope,
            success (e) {
              console.log(e)
            },
          })
        },
      })
    },
  })
}

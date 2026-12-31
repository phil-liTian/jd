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

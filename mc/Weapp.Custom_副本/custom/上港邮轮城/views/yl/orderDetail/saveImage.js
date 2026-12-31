export function checkSaveImage () {
  return new Promise(resolve => {
    wx.getSetting({
      success (res) {
        // 没有权限，发起授权
        if (!res.authSetting['scope.writePhotosAlbum']) {
          wx.authorize({
            scope: 'scope.writePhotosAlbum',
            success () {
              // 用户允许授权，保存图片到相册
              resolve()
            },
            fail () {
              wx.showModal({
                title: '提示',
                content: '您未开启保存图片到相册的权限，请点击确定去开启权限.',
                success: res => {
                  res.confirm && // 用户点击拒绝授权，跳转到设置页，引导用户授权
                  wx.openSetting({
                    success () {
                      wx.authorize({
                        scope: 'scope.writePhotosAlbum',
                        success () {
                          resolve()
                        },
                      })
                    },
                  })
                },
              })
            },
          })
        } else {
          // 用户已授权，保存到相册
          resolve()
        }
      },
    })
  })
  // 判断用户是否授权"保存到相册"
}

export function saveImage (posterImgUrl) {
  return new Promise(resolve => {
    wx.getImageInfo({
      src: posterImgUrl,
      fail (err) {
        console.log(err)
      },
      success (res) {
        wx.saveImageToPhotosAlbum({
          filePath: res.path,
          success: function () {
            resolve()
          },
        })
      },
    })
  })
}

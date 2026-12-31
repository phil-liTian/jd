export  function preloadImage (url) {
  return new Promise((resolve) => {
    wx.downloadFile ({
      url: url,
      success: (res) => {
        if (res.statusCode === 200) {
          resolve(res.tempFilePath)
        } else {
          resolve(url)
        }
      },
      fail: () => {
        resolve(url)
      },
    })
  })
}

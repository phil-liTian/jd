export default (config) => new Promise((resolve, reject) => {
  wx.request({
    ...config,
    success: res => resolve(res.data),
    fail: err => reject(err)
  })
})
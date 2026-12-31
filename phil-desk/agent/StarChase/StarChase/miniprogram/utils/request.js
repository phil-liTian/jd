// 请求封装
const app = getApp()

const BASE_URL = 'https://starchase.xyz'

// 统一请求方法
const request = (options) => {
  return new Promise((resolve, reject) => {
    const token = wx.getStorageSync('token')
    
    wx.request({
      url: BASE_URL + options.url,
      method: options.method || 'GET',
      data: options.data || {},
      header: {
        'Content-Type': 'application/json',
        'Authorization': token ? `Bearer ${token}` : '',
        ...options.header
      },
      success: (res) => {
        if (res.data.code === 200) {
          resolve(res.data)
        } else if (res.data.code === 401) {
          // token 过期，尝试刷新
          refreshToken().then(() => {
            // 重新请求
            request(options).then(resolve).catch(reject)
          }).catch(() => {
            wx.removeStorageSync('token')
            wx.removeStorageSync('refreshToken')
            wx.showToast({ title: '请重新登录', icon: 'none' })
            reject(res.data)
          })
        } else {
          wx.showToast({ title: res.data.message || '请求失败', icon: 'none' })
          reject(res.data)
        }
      },
      fail: (err) => {
        wx.showToast({ title: '网络请求失败', icon: 'none' })
        reject(err)
      }
    })
  })
}

// 刷新Token
const refreshToken = () => {
  const refreshTokenStr = wx.getStorageSync('refreshToken')
  if (!refreshTokenStr) {
    return Promise.reject(new Error('no refresh token'))
  }
  
  return request({
    url: '/a/api/auth/refresh-token',
    method: 'POST',
    data: { refreshToken: refreshTokenStr }
  }).then(res => {
    wx.setStorageSync('token', res.data.token)
    wx.setStorageSync('refreshToken', res.data.refreshToken)
    return res
  })
}

module.exports = {
  request,
  refreshToken
}
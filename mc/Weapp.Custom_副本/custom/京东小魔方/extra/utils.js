/*
 * @Descripttion:
 * @Author: yangbinbin
 * @Date: 2023-10-18 16:44:26
 * @LastEditors: yangbinbin
 * @LastEditTime: 2024-01-09 10:47:16
 */
let plugin = requirePlugin('jdLoginPlugin')
import ParamsSign from './jdSign.js' //引入京东登录加固sdk
let toLogin = () => {
  // ...
  //设置加固对象
  plugin.setParamsSign && plugin.setParamsSign(ParamsSign)
  let page = getCurrentPages()
  // 一定要进行 encode 处理，否则可能会跳转返回业务页面失败。
  let returnPage = encodeURIComponent(`/pages/index/index?url=${encodeURIComponent(page[page.length - 1].pageUrl)}`)
  wx.redirectTo({ url: `/pages/login/index/index?returnPage=${returnPage}&pageType=reLaunch` }) //登录成功跳回页面为demo 如果是其他类型的微信界面，请添加pageType
}
let isLogin = () => {
  return !!plugin.getPtKey()
}
let $http = ({ method = 'GET', data = {} }) => {
  return new Promise((resolve, reject) => {
    wx.request({
      url: 'https://api.m.jd.com/api',
      data,
      header: {
        Cookie: `pt_key=${plugin.getPtKey()};pt_pin=${plugin.getPtPin()}`,
      },
      method: method,
      success: ({ data, statusCode, header }) => {
        if (data.code == 1 || !data.code) {
          resolve(data)
          return
        } else if (data.code == '-600') {
          toLogin()
          reject(false)
        } else {
          reject(data)
        }
        console.log(data, statusCode, header)
        wx.showToast({
          title: data.message,
          icon: 'none',
        })
      },
      fail: error => {},
    })
  })
}
const utils = {
  $http,
  toLogin,
  isLogin,
}

export default utils

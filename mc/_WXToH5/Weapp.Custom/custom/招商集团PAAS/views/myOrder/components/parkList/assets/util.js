const formatTime = date => {
  const year = date.getFullYear()
  const month = date.getMonth() + 1
  const day = date.getDate()
  const hour = date.getHours()
  const minute = date.getMinutes()
  const second = date.getSeconds()

  return `${[year, month, day].map(formatNumber).join('-')} ${[hour, minute, second].map(formatNumber).join(':')}`
}

const formatNumber = n => {
  n = n.toString()
  return n[1] ? n : `0${n}`
}

//公共netUtil中用于api接口调用的invoke
const invokeAPI_Util = (url, data = {}, option = {}) => {
  var netUtil = require('../../../../../utils/util/netUtil.js')
  return netUtil.invokeAPI(url, data, option)
}

//封装wx.request promise
const invokeAPI = (url, data, option) => {
  option = option || {}
  data = data || {}
  var _option = {
    dataType: option.dataType || 'json',
    method: option.method || 'POST',
    contentType: option.contentType || 'text/plain', //"application/json",//
    timeout: option.timeout || 15000, //超时时间，默认15秒
    async: (typeof (option.async) !== 'undefined' ? option.async : true), //默认设置下，所有请求均为异步请求。如果需要发送同步请求，请将此选项设置为 false
    successCallback: option.successCallback,
    errorCallback: option.errorCallback,
    showLoadingFun: option.showLoadingFun,
    hideLoadingFun: option.hideLoadingFun,
    retryCount: option.retryCount || 0,
    isShowLoading: option.isShowLoading || false,
  }
  data.Header = {
    Token: getAuthToken(),
  }
  return new Promise(function (resolve, reject) {
    if (_option.isShowLoading) {
      wx.showLoading({
        title: '数据加载中',
      })
    }
    wx.request({
      url: url,
      header: {
        'Accept': 'application/json; charset=utf-8',
      },
      method: _option.method,
      data: data,
      dataType: _option.dataType,
      responseType: 'text',
      success (res) {
        wx.hideLoading()
        wx.stopPullDownRefresh() //停止当前页面下拉刷新
        console.log('res.data.m', res)
        if(res != null && res.data != null && (res.data.m == 320 || res.data.m == 311)){
          //清空登录信息
          wx.clearStorage()
          //跳转登录
          const common = require('../../../../../utils/common.js')
          common.goAuthPage()
          return false
        } else {
          //_option.successCallback(res);
          resolve(res)
        }
      },
      fail (res) {
        //_option.errorCallback(res);
        if (_option.retryCount && _option.retryCount > 0) {
          console.log('开始重试:')
          option.retryCount--
          invokeAPI(url, data, option)
          return
        }
        if (res.errMsg.indexOf('request:fail') > -1 || res.errMsg.indexOf('request:timeout') > -1) {
          wx.showToast({
            icon: 'none',
            title: '网络故障，请重试',
          })
          console.log(res, '网络故障，请重试')
        }
       
        reject(res)
      },
      complete: function () {
        if (_option.isShowLoading) {
          wx.hideLoading()
        }
      },
    })
  })
}

const priceToYuan = (price) => {
  return parseFloat(price / 100.0).toFixed(2)
}


const apiPrefix = (url) => {
  const app = getApp()
  return `${app.globalData.domain}api/park${url}`
}

module.exports = {
  invokeAPI_Util: invokeAPI_Util,
  invokeAPI: invokeAPI,
  priceToYuan: priceToYuan,
  apiPrefix:apiPrefix,
}
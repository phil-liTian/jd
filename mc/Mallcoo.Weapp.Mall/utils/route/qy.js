// 匹配企微客服链接
const checkCustomServiceUrl = function (url) {
  const common = require("../common.js");
  const api = require("../config/api.js");
  const urlRule = "/v\\/view\\/wecom\\/customService"; // 企微客服url

  function concatUrlParams(url, paramsStr) {
    return url + (paramsStr ? (url.indexOf('?') > -1 ? '&' : '?') + paramsStr : '')
  }

  if (url && url.match(urlRule)) {
    const queryObj = common.queryStringToObj(url.split('?')[1])
    const { id, ...otherParams } = queryObj
    common.invokeAPI(`${api.ApiRoutUrl_Enterprisewx}corpKf/getMiniProgramInfo`, {
      kfId: id
    }, {
      method: 'GET',
      successCallback: (res) => {
        if (res?.d?.bizCode && res.d.bizCode === 1) {
          let { corpId, kfUrl } = res.d.data
          if (kfUrl) {
            // 拼接用户uid
            if (common.getUid()) {
              kfUrl = concatUrlParams(kfUrl, `uid=${common.getUid()}`)
            }
            // 拼接业务自带参数
            if (otherParams && Object.keys(otherParams).length) {
              kfUrl = concatUrlParams(kfUrl, common.objToQueryString(otherParams))
            }
            wx.openCustomerServiceChat({
              extInfo: {
                url: kfUrl,
              },
              corpId,
              success: (res) => { },
              fail: (res) => {
                wx.showModal({
                  title: '错误提示',
                  content: JSON.stringify(res, null, 2)
                })
              }
            })
          } else {
            common.showToast('获取到的客服地址为空')
          }
        }
      },
      errorCallback: function (res) { }
    });
    return true
  } else {
    return false
  }
}


module.exports = {
  checkCustomServiceUrl,
}
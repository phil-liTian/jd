//开票状态class

var filterClass = function (statusCode) {
  var openStatusClass

  if (statusCode == 1) {
    //待填写开票信息
    openStatusClass = 'fc_default'
  } else if (statusCode == 3) {
    //开票成功
    openStatusClass = 's-suc-cor'
  } else if (statusCode == 2) {
    //开票中
    openStatusClass = 's-check-cor'
  } else if (statusCode == -3) {
    openStatusClass = 's-fail-cor' //开票失败
  } else {
    openStatusClass = ''
  }

  return openStatusClass
} //开票结果文案

var filterStatusText = function (statusCode, statusText) {
  if (statusCode == 3) {
    statusText = '已开票'
  }

  return statusText
}

module.exports = {
  filterClass: filterClass,
  filterStatusText: filterStatusText,
}

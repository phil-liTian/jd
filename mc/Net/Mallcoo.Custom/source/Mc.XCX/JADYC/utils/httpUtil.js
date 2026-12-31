
var handler = {
  // 参数
  params: {},
  // 成功回调
  success: function (res) {
  },
  // 失败回调
  fail: function () {
  },
}

function invoke(url, handler, method) {
  wx.showLoading({
    icon: "loading",
    mask: true
  })
  wx.request({
    url: url,
    data: handler.params,
    method: method,
    success: function (res) {
      wx.hideLoading(); 
      handler.success(res.data)
    },
    fail: function (err) {
      wx.hideLoading();
      handler.fail(err)
    },
    complete: function () {
      
    }
  })
}

// 通用post请求
function POST(url, handler) {
  invoke(url, handler, "POST")
}

// 通用GET请求
function GET(url, handler) {
  invoke(url, handler, "GET")
}


module.exports = {
  POST: POST,
  GET: GET
};
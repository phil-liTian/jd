import * as mcv from 'mcv'
// let mcv = {
//   trackEvent() {},
//   trackView() {},
//   init() {}
// }
//获取url中的参数
import wx from 'weixin-js-sdk'

var $SiteDomain_Res = 'https://res.mallcoo.net/'
var $DynamicImagePath = process.env.VUE_APP_IMG
console.log(process.env.VUE_APP_IMG)

var formatImgUrl = function (
  value,
  width,
  height,
  type,
  quality,
  folder,
  shape
) {
  if (value && value.indexOf('http') > -1) {
    return value
  }

  type = type || 0
  quality = quality || 80
  shape = shape || 1
  if (value == undefined || value == '' || value == 'null') {
    switch (shape) {
      case 1:
        return $SiteDomain_Res + 'img/noimage1.png'
      case 2:
        return $SiteDomain_Res + 'img/noimage2.png'
      case 3:
        return $SiteDomain_Res + 'img/noimage3.png'
      case 4:
        return $SiteDomain_Res + 'img/..png'
    }
  }

  //转成https
  if (value.startsWith('//')) {
    value = 'https:' + value
    return value
  }

  //如果原来就是图片链接
  if (value.startsWith('https')) {
    return value
  }

  if (value.startsWith('http')) {
    return 'https' + value.substring(4)
  }

  var _imgUrl = ''
  var arr = value.toString().split('/')
  var folders = arr[arr.length - 1].split('.')
  var _folder = folders[folders.length - 1]

  if (folder === 'png') {
    _folder = 'png'
  } else if (!folder && _folder === 'png') {
    _folder = 'jpg'
  }
  folders.pop()
  arr[arr.length - 1] = folders.join('')

  for (var i = arr.length - 1; i >= 0; i--) {
    if (i >= arr.length - 4) {
      _imgUrl = arr[i] + _imgUrl
    } else {
      _imgUrl = arr[i] + '/' + _imgUrl
    }
  }
  // _imgUrl =
  //   $DynamicImagePath +
  //   _imgUrl +
  //   '_' +
  //   width +
  //   'x' +
  //   height +
  //   '_' +
  //   type +
  //   '_0_' +
  //   quality +
  //   '.' +
  //   _folder
  _imgUrl =
    $DynamicImagePath +
    _imgUrl +
    '_' +
    width +
    'x' +
    height +
    '_' +
    type +
    '_0_100.' +
    _folder

  return _imgUrl
}

export { formatImgUrl, mcv }

export default formatImgUrl
let miniStatus = 1
const getEnv = () => {
  return new Promise((resolve) => {
    try {
      wx.miniProgram.getEnv((res) => {
        if (res.miniprogram) {
          //    alert("在小程序里");
          // status = 1
          miniStatus = 1
          resolve(1)
        } else {
          //    alert("不在小程序里");
          // status = 2
          miniStatus = 2
          resolve(2)
        }
      })
    } catch (e) {
      miniStatus = 2
      resolve(2)
    }
  })
}
let awaitfn = async function () {
  await getEnv()
}

export function isMiniProgram () {
  var ua = navigator.userAgent.toLowerCase()

  if (ua.match(/MicroMessenger/i) == 'micromessenger') {
    //ios的ua中无miniProgram，但都有MicroMessenger（表示是微信浏览器）
    var status = 1

    // wx.miniProgram.getEnv((res) => {
    //   if (res.miniprogram) {
    //     //    alert("在小程序里");
    //     status = 1
    //   } else {
    //     //    alert("不在小程序里");
    //     status = 2
    //   }
    // })

    // await getEnv()
    awaitfn()
    status = miniStatus
    return status
  } else {
    // window.location.href = "https://www.mallcoo.cn/"

    return 3
  }
}

export function getQueryVariable (variable) {
  var query = window.location.search.substring(1)
  var vars = query.split('&')
  for (var i = 0; i < vars.length; i++) {
    var pair = vars[i].split('=')
    if (pair[0] == variable) {
      return pair[1]
    }
  }
  return false
}

export function funcUrlDel (loca, name) {
  let baseUrl = ''
  if (loca.indexOf('&') > -1) {
    baseUrl = loca.split('?')[0] + '?'
  } else {
    baseUrl = loca.split('?')[0]
  }
  let query = loca.split('?')[1]
  if (query && query.indexOf(name) > -1) {
    var obj = {}
    var arr = query.split('&')
    for (var i = 0; i < arr.length; i++) {
      arr[i] = arr[i].split('=')
      obj[arr[i][0]] = arr[i][1]
    }
    delete obj[name]
    if (baseUrl.indexOf('?') < 0) {
      baseUrl += '?'
    }
    var url =
      baseUrl +
      JSON.stringify(obj)
        .replace(/[\"\{\}]/g, '')
        .replace(/\:/g, '=')
        .replace(/\,/g, '&')
    return url
  } else {
    return loca
  }
}

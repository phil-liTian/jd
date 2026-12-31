
/**
 * 格式化图片Url
 * @param value 图片地址
 * @param width 宽度
 * @param height 高度
 * @param type 默认3 =>  0:等比缩放；1：裁剪；2：补白；3：以宽度为准进行等比缩放；4：以高度为准进行等比缩放
 * @param quality 图片质量（1--100）
 * @param folder 格式(jpg、png),如果格式为“_raw”则取原格式（jpg/png）
 */
export function formatImgUrl(imgPath,value, width, height, type = 0, quality = 100, folder = "png") {
  const $DynamicImagePath = imgPath;

  type = type || 0;
  quality = quality || 90;
  width = width || 100;
  height = height || 100;

  var _imgUrl = "";
  var arr = value && value.toString().split("/") || ['.'];
  var folders = arr[arr.length - 1].split(".");
  var _folder = folders[folders.length - 1];

  if (folder === "png") {
    _folder = "png";
  } else if (!folder && _folder === "png") {
    _folder = "jpg";
  }
  folders.pop();
  arr[arr.length - 1] = folders.join("");

  for (var i = arr.length - 1; i >= 0; i--) {
    if (i >= arr.length - 4) {
      _imgUrl = arr[i] + _imgUrl;
    } else {
      _imgUrl = arr[i] + "/" + _imgUrl;
    }
  }

  _imgUrl = `${$DynamicImagePath}/${_imgUrl}_${width}x${height}_${type}_0_${quality}.${_folder}`;
  //   _imgUrl = $DynamicImagePath + _imgUrl + '_' + width + 'x' + height + '_' + type + '_0_' + quality + '.' + _folder
  return _imgUrl;
}

export function _getDome() {
  var domain = document.domain;
  if (domain.indexOf("mp") != 0) {
    var len = domain.length;
    var start = domain.indexOf(".");
    domain = domain.substr(start, len);
  }
  if (domain.indexOf(".") != 0) {
    domain = "." + domain;
  }
  return domain;
}

export function _getCookieVal(name) {
  var val = document.cookie.replace(
    /(?:(?:^|.*;\s*)_Leisure\s*\=\s*([^;]*).*$)|^.*$/,
    "$1"
  );
  return val;
}

export function _setCookie(name, val) {
  document.cookie = name + "= " + val + ";path=/;domain=" + _getDome();
}
export function timeFn(d1) {
  //di作为一个变量传进来
  if (d1 == null) {
    return;
  }
  var dateBegin = new Date(d1.replace(/-/g, "/")); //将-转化为/，使用new Date
  var dateEnd = new Date(); //获取当前时间
  var dateDiff = dateEnd.getTime() - dateBegin.getTime(); //时间差的毫秒数
  var leave1 = dateDiff % (24 * 3600 * 1000); //计算天数后剩余的毫秒数
  var leave2 = leave1 % (3600 * 1000); //计算小时数后剩余的毫秒数
  //计算相差秒数
  //console.log("计算相差秒数" + parseInt(leave2 / 1000));
  return parseInt(leave2 / 1000);
}

export function clearCookie(callback) {
  localStorage.clear();
  sessionStorage.clear();
  var keys = document.cookie.match(/[^ =;]+(?=\=)/g);
  var domain = _getDome();
  if (keys) {
    for (var i = keys.length; i--;) {
      document.cookie =
        keys[i] +
        "=;path=/;domain=" +
        domain +
        ";expires=" +
        new Date(0).toUTCString();
    }
    if (typeof callback == 'function') {
      callback();
    }
  }
}


export function isNotExternal(menuidentify = '', url) {
  return url && url.indexOf(menuidentify) > -1
}

export const TargetOption = { 1: '_self', 2: '_blank' }

export const linkHandle = (url) => {
  if (!url) {
    return ''
  }
  if (url.startsWith('//')) {
    url = `${location.protocol}${url}`
  }
  if (!/^https?:\/\//.test(url)) {
    url = `${location.protocol}//${url}`
  }

  return url
}
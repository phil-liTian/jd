/**
 * 工具函数模块
 */

import { DOMAIN_I1 } from './config.js';

// 图片路径格式化函数
export function formatImgUrl(
  imgPath,
  value,
  width,
  height,
  type,
  quality = 100,
  folder = "png"
) {
  const $DynamicImagePath = imgPath || DOMAIN_I1;
  console.log('width', width);
  
  type = type || 0;
  quality = quality || 90;
  width = width || 100;
  height = height || 100;

  let _imgUrl = "";
  const arr = (value && value.toString().split("/")) || ["."];
  const folders = arr[arr.length - 1].split(".");
  let _folder = folders[folders.length - 1];

  if (folder === "png") {
    _folder = "png";
  } else if (!folder && _folder === "png") {
    _folder = "jpg";
  }
  folders.pop();
  arr[arr.length - 1] = folders.join("");

  for (let i = arr.length - 1; i >= 0; i--) {
    if (i >= arr.length - 4) {
      _imgUrl = arr[i] + _imgUrl;
    } else {
      _imgUrl = arr[i] + "/" + _imgUrl;
    }
  }
  _imgUrl = `${$DynamicImagePath}/${_imgUrl}_${width}x${height}_${type}_0_${quality}.${_folder}`;
  
  return _imgUrl;
}

// 全局状态标志
export let firstRenderFlag = true;
export let initSubItemsFlag = true;

// 重置全局状态
export function resetGlobalFlags() {
  firstRenderFlag = true;
  initSubItemsFlag = true;
}

// 图标URL常量
export const openIconUrl =
  `${DOMAIN_I1}/sp_mall/8d5ct740-6196-4f86-9956-466c0f27eb3f.png`;
export const closeIconUrl =
  `${DOMAIN_I1}/sp_mall/8758td98-8197-4b91-902c-471b8a3fc524.png`;

// 箭头图标
export const arrowIconUrl = `${DOMAIN_I1}/sp_mall/8f58t725-b674-462f-bb12-e2c6b21ab792.png`;

// 默认头像
export const defaultAvatar = `${DOMAIN_I1}/sp_mall/8657sc4a-4bf3-471a-bfca-ab4a23f41d4c.png`;

// ==================== 自动登出（闲置超时）相关工具 ====================

// 获取 cookie 作用域（用于跨子域共享/清除 cookie）
function _getDome() {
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

// 读取指定 cookie 的值
export function _getCookieVal(name) {
  return document.cookie.replace(
    new RegExp("(?:(?:^|.*;\\s*)" + name + "\\s*\\=\\s*([^;]*).*$)|^.*$"),
    "$1"
  );
}

// 写入 cookie（跨子域）
export function _setCookie(name, val) {
  document.cookie = name + "= " + val + ";path=/;domain=" + _getDome();
}

// 计算距离 d1 时刻的闲置秒数（沿用原实现：取当前小时内的余数秒）
export function timeFn(d1) {
  if (d1 == null) {
    return;
  }
  var dateBegin = new Date(d1.replace(/-/g, "/")); // 将 - 转为 /，兼容 new Date
  var dateEnd = new Date();
  var dateDiff = dateEnd.getTime() - dateBegin.getTime(); // 毫秒差
  var leave1 = dateDiff % (24 * 3600 * 1000); // 去掉整天后剩余毫秒
  var leave2 = leave1 % (3600 * 1000); // 去掉整小时后剩余毫秒
  return parseInt(leave2 / 1000);
}

// 清除所有 cookie 后执行回调
export function clearCookie(callback) {
  var keys = document.cookie.match(/[^ =;]+(?=\=)/g);
  var domain = _getDome();
  if (keys) {
    for (var i = keys.length; i--; ) {
      document.cookie =
        keys[i] +
        "=;path=/;domain=" +
        domain +
        ";expires=" +
        new Date(0).toUTCString();
    }
  }
  if (typeof callback == "function") {
    callback();
  }
}
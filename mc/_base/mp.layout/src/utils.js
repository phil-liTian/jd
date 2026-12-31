/**
 * 工具函数模块
 */

import { IMAGE_BASE_URL } from "./config.js";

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
  const $DynamicImagePath = imgPath || IMAGE_BASE_URL;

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
export const openIconUrl = `${IMAGE_BASE_URL}/sp_mall/8d5ct740-6196-4f86-9956-466c0f27eb3f.png`;
export const closeIconUrl = `${IMAGE_BASE_URL}/sp_mall/8758td98-8197-4b91-902c-471b8a3fc524.png`;

// 箭头图标
export const arrowIconUrl = `${IMAGE_BASE_URL}/sp_mall/8f58t725-b674-462f-bb12-e2c6b21ab792.png`;

// 默认头像
export const defaultAvatar = `${IMAGE_BASE_URL}/sp_mall/8657sc4a-4bf3-471a-bfca-ab4a23f41d4c.png`;

export function getUrlParam(key = 'mallid') {
  const params = new URLSearchParams(window.location.search);
  for (const [k, value] of params) {
    if (k.toLowerCase() === key.toLowerCase()) {
      return value;
    }
  }
  return "";
}
import { request } from "@/utils/request";

// 生成页面地址
export function generatePageUrl(data){
  return request({
    url: "/liteapp2/commonCode/GenerateNewCommonCode",
    data
  });
}

// 获取商场下可用的小程序集合(微信和支付宝)
export function getMiniListByMall(data){
  return request({
    url: "/liteapp2/miniApp/getLiteAppList",
    data
  });
}

// 获取微信小程序太阳码
export function getWxMiniCode(data){
  return request({
    url: "/liteapp2/miniApp/getWxaShortCode",
    data
  });
}

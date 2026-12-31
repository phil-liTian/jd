import { request } from "@/utils/request";

//获取券码导出页面配置信息
export function getRulePutInfo(data){
  return request({
    url: "/ruleputin/getInfo",
    data
  });
}

//券码导出 新增相关配置信息
export function addCodePutInInfo(data){
  return request({
    url: "/codeputin/addInfo",
    data
  });
}

//券码导出 修改库存
export function updateCodePutInStore(data){
  return request({
    url: "/codeputin/updateStore",
    data
  });
}

//券码导出 导出 纯券码/可扫码券码
export function exportCode(data){
  return request({
    url: "/codeputin/exportCode",
    data
  });
}



//领取码 新增一条配置信息
export function addGetCodeGetInfo(data){
  return request({
    url: "/getcodeget/addInfo",
    data
  });
}

//领取码 修改一条配置信息
export function updateGetCodeGetInfo(data){
  return request({
    url: "/getcodeget/updateInfo",
    data
  });
}

//领取码 获取一条指定的配置信息
export function getGetCodeGetById(data){
  return request({
    url: "/getcodeget/getInfo/ById",
    data
  });
}
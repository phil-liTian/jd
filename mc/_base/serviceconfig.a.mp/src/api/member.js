import { request_new } from "@/utils/request";

// 查询项目的微信会员卡配置
export function getCardconfigByMallId(data){
  return request_new({
    method: 'get',
    url: "/member/wx/member/cardconfig/getByMallId",
    params: data
  });
}

// 查询集团的微信会员卡配置
export function getCardconfigByGroupId(data){
  return request_new({
    method: 'get',
    url: "/member/wx/member/cardconfig/getByGroupId",
    params: data
  });
}

// 查询项目的微信小程序
export function getWxMiniByMallId(data){
  return request_new({
    method: 'get',
    url: "/member/wx/member/cardconfig/getWxMini",
    params: data
  });
}

// 查询集团的微信小程序列表
export function getWxMiniListByGroupId(data){
  return request_new({
    method: 'get',
    url: "/member/wx/member/cardconfig/getWxMiniList",
    params: data
  });
}

// 新增或更新会员卡配置
export function saveCardconfig(data){
  return request_new({
    url: "/member/wx/member/cardconfig/save",
    data
  });
}

// 项目层更新微信会员卡功能开关
export function mallUpdateCardconfigOpen(data){
  return request_new({
    url: "/member/wx/member/cardconfig/updateConfigOpen",
    data
  });
}

// 暂存会员卡配置
export function stagingCardconfig(data){
  return request_new({
    url: "/member/wx/member/cardconfig/backup",
    data
  });
}

// 查询集团的会员池列表(包含项目列表)
export function getMemberPoolExList(data){
  return request_new({
    method: 'get',
    url: "/member/wx/member/cardconfig/getMemberPoolExList",
    params: data
  });
}

// 查询集团的微信服务号列表
export function getAppIdList(data){
  return request_new({
    method: 'get',
    url: "/member/wx/member/cardconfig/getAppIdList",
    params: data
  });
}

// 上传图片到微信
export function uploadImage2Wx(data){
  return request_new({
    url: "/member/wx/member/cardconfig/uploadImage2Wx",
    data
  });
}

// 查询项目的微信会员卡业务配置
export function getMallMerberCardConfig(data){
  return request_new({
    method: 'get',
    url: "/member/wx/member/busconfig/getByMallId",
    params: data
  });
}

// 新增或更新会员卡业务配置
export function setMallMerberCardConfig(data){
  return request_new({
    url: "/member/wx/member/busconfig/save",
    data
  });
}

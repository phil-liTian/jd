import { request } from "@/utils/request";

export function getList(data) {
  return request({
    url: "/operateInfo/info/getList",
    method:"post",
    data
  });
}

export function getDetail(data) {
  return request({
    url: "/operateInfo/info/getDetail",
    method:"post",
    data
  });
}

export function editOperateInfo(data) {
  return request({
    url: "/operateInfo/info/editOperateInfo",
    method:"post",
    data
  });
}

//同步流失
export function syncLoss(data) {
  return request({
    url: "/operateInfo/syncLoss",
    method:"post",
    data
  });
}

//更新流失情况
export function updateLossStatus(data) {
  return request({
    url: "/operateInfo/info/updateLossStatus",
    method:"post",
    data
  });
}

//项目启用/冻结
export function updateMallStatus(data) {
  return request({
    url: "/operateInfo/info/updateMallStatus",
    method:"post",
    data
  });
}

//项目上线
export function updateMallOnline(data) {
  return request({
    url: "/operateInfo/info/updateMallOnline",
    method:"post",
    data
  });
}

//项目终验
export function updateMallLastCheck(data) {
  return request({
    url: "/operateInfo/info/updateMallLastCheck",
    method:"post",
    data
  });
}

// 附件管理
export function attachManage(data) {
  return request({
    url: "/operateInfo/info/attachManage",
    method:"post",
    data
  });
}

// 查询已上传附件
export function getAttachmentList(data) {
  return request({
    url: "/operateInfo/info/getAttachmentList",
    method:"post",
    data
  });
}
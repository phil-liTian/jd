import { request } from "@/utils/request";

// 查询审核记录列表
export function getAuditPageList(data) {
  return request({
    url: "/audit/getAuditPageList",
    method:"post",
    data
  });
}


// 新增审核记录
export function addAuditHistory(data) {
    return request({
      url: "/audit/addAuditHistory",
      method:"post",
      data
    });
}
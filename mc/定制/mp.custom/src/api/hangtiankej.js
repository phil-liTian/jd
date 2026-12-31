import { request } from "@/utils/request";
const baseUrlv3 = process.env.VUE_APP_CustomV3;
/**
 * 酒店认证审核列表
 */
export function hotelCertAuditList(params) {
  return request({
    url: baseUrlv3 + "/HTKJ/getHotelCertAuditList",
    method: "post",
    data: params
  });
}

/**
 * 审核酒店认证
 */
export function hotelCertAudit(data) {
  return request({
    url: baseUrlv3 + "/HTKJ/hotelCertAudit",
    data: data
  });
}

/**
 * 酒店认证导出
 */
export function hotelCertExport(params) {
  return request({
    url: baseUrlv3 + "/HTKJ/Certification/Hotel/Export",
    data: params,
    responseType: "blob"
  });
}

/**
 * 业主认证记录列表
 */
export function certificationRecordList(params) {
  return request({
    url: baseUrlv3 + "/HTKJ/Certification/Record/List",
    data: params
  });
}

/**
 * 业主认证记录导出
 */
export function certificationRecordExport(params) {
  return request({
    url: baseUrlv3 + "/HTKJ/Certification/Record/Export",
    data: params,
    responseType: "blob"
  });
}

/**
 * 写字楼认证列表
 */
export function getOfficeCertList(params) {
  return request({
    url: baseUrlv3 + "/HTKJ/getOfficeCertList",
    method: "post",
    data: params
  });
}

/**
 * 删除认证（支持酒店和写字楼认证）
 * @param {Object} params - 删除参数
 * @param {Number} params.mallID - 商场ID
 * @param {Number} params.userId - 用户ID
 * @param {Number} params.type - 认证类型：1-写字楼，2-酒店
 */
export function deleteCertification(params) {
  return request({
    url: baseUrlv3 + "/HTKJ/deleteCertification",
    method: "post",
    data: params
  });
}

/**
 * 导出酒店认证审核列表
 */
export function exportHotelCertList(params) {
  return request({
    url: baseUrlv3 + "/HTKJ/exportHotelCertList",
    method: "post",
    data: params
  });
}

/**
 * 导出写字楼认证列表
 */
export function exportOfficeCertList(params) {
  return request({
    url: baseUrlv3 + "/HTKJ/exportOfficeCertList",
    method: "post",
    data: params
  });
}

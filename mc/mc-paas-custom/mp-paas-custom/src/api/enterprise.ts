import request from '@/utils/request'
import config from '@/utils/config'

const BASE = '/api/paas-custom/enterprise'

// 企业档案
export function enterpriseList(data: any) {
  return request({ url: `${BASE}/list`, data })
}

export function enterpriseDetail(data: any) {
  return request({ url: `${BASE}/detail`, data })
}

export function enterpriseSave(data: any) {
  return request({ url: `${BASE}/save`, data })
}

export function enterpriseDisablePreview(data: any) {
  return request({ url: `${BASE}/disablePreview`, data })
}

export function enterpriseDisable(data: any) {
  return request({ url: `${BASE}/disable`, data })
}

export function enterpriseEnable(data: any) {
  return request({ url: `${BASE}/enable`, data })
}

// 企业黑名单编辑（0:非黑名单 1:黑名单）
export function enterpriseEditBlack(data: any) {
  return request({ url: `${BASE}/black/edit`, data })
}

// 企业列表导出（浏览器直下载）
export function enterpriseExportUrl(params: any): string {
  return `${config.local}${BASE}/export?${toQueryString(params)}`
}

// 集团下项目下拉
export function enterpriseMallOptions(data: any) {
  return request({ url: `${BASE}/mallOptions`, data, extraData: { showLoading: false } })
}

// 企业员工关系
export function enterpriseEmployeeList(data: any) {
  return request({ url: `${BASE}/employee/list`, data })
}

export function enterpriseEmployeeAdd(data: any) {
  return request({ url: `${BASE}/employee/add`, data })
}

export function enterpriseEmployeeEdit(data: any) {
  return request({ url: `${BASE}/employee/edit`, data })
}

export function enterpriseEmployeeMarkResigned(data: any) {
  return request({ url: `${BASE}/employee/markResigned`, data })
}

// 企业员工关系导出（浏览器直下载）
export function enterpriseEmployeeExportUrl(params: any): string {
  return `${config.local}${BASE}/employee/export?${toQueryString(params)}`
}

// 企业等级变更记录
export function enterpriseLevelLogList(data: any) {
  return request({ url: `${BASE}/levelLog/list`, data })
}

// 企业等级变更记录导出（浏览器直下载）
export function enterpriseLevelLogExportUrl(params: any): string {
  return `${config.local}${BASE}/levelLog/export?${toQueryString(params)}`
}

// 企业批量导入（提交文件URL，异步处理）
export function enterpriseBatchImport(data: any) {
  return request({ url: `${BASE}/import`, data })
}

// 企业批量导入记录列表
export function enterpriseBatchImportRecordList(data: any) {
  return request({ url: `${BASE}/importRecord/list`, data })
}

// 企业批量导入记录取消
export function enterpriseBatchImportRecordCancel(data: any) {
  return request({ url: `${BASE}/importRecord/cancel`, data })
}

// 企业批量导入记录导出（浏览器直下载）
export function enterpriseBatchImportRecordExportUrl(params: any): string {
  return `${config.local}${BASE}/importRecord/export?${toQueryString(params)}`
}

// 企业批量导入模版下载（静态文件）
export function enterpriseBatchImportTemplateUrl(): string {
  return `${import.meta.env.BASE_URL}/${encodeURIComponent('企业批量导入模版.xlsx')}`
}

// 企业员工关系批量导入（提交文件URL，异步处理）
export function enterpriseEmployeeBatchImport(data: any) {
  return request({ url: `${BASE}/employee/import`, data })
}

// 企业员工关系批量导入模版下载（静态文件）
export function enterpriseEmployeeBatchImportTemplateUrl(): string {
  return `${import.meta.env.BASE_URL}/${encodeURIComponent('企业员工批量导入模版.xlsx')}`
}

// 过滤空值并拼成 query 串
function toQueryString(params: any): string {
  if (!params || typeof params !== 'object') return ''
  return Object.entries(params)
    .filter(([, v]) => v !== '' && v !== null && v !== undefined)
    .map(([k, v]) => `${k}=${encodeURIComponent(String(v))}`)
    .join('&')
}


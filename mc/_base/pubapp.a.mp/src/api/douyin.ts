// 获取所有项目
import request from '@/utils/request'
import config from '@/utils/config'
export function getMallListAPI(data: any): Promise<unknown> {
  return request({
    url: `${config.mpBase}/api/pms/service/getMallBriList`,
    data,
    withCredentials: true,
  })
}
//获取配置文件列表

export function dyGetCongfigFileListAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/pubapp/extConfigApi/getList`, //${import.meta.env.VITE_liteApp}
    data,
  })
}
//新增配置文件

export function dyGetConfigFileAddAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/pubapp/extConfigApi/add`,
    data,
  })
}
//获取配置文件详情

export function dyGetConfigFileDetailAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/pubapp/extConfigApi/getDetailById`,
    data,
  })
}
//删除配置文件
export function dyGetConfigFileDeleteAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/pubapp/extConfigApi/delete`,
    data,
  })
}
//编辑配置文件
export function dyGetConfigFileEditAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/pubapp/extConfigApi/edit`,
    data,
  })
}
/**
 * 获取授权小程序列表
 */
export function dyGetMiniAppAuthAllListAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/pubapp/liteApp/getMiniAppAuthList`,
    data,
  })
}
/**
 * 获取小程序配置文件列表
 */
export function getConfigFileListAPI(data: any): Promise<unknown> {
  return request({
    url: `${config.liteApp}api/ConfigApi/GetConfigList`,
    data,
  })
}

/**
 * 获取模板小程序列表(草稿)
 */
export function dyGetDraftListAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/pubapp/template/getDraftList`,
    data,
  })
}
/**
 * 添加模板
 */
export function dyAddDraftAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/pubapp/template/addDraft`,
    data,
  })
}
/**
 * 获取模板列表
 */
export function dyGetOpTemplateListAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/pubapp/template/getOpTemplateList`,
    data,
  })
}
/**
 * 删除获取模板
 */
export function dyDelteOpTemplateAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/pubapp/template/delelteOpTemplate`,
    data,
  })
}
/**
 * 新增模板
 */
export function dyAddTemplateAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/pubapp/template/add`,
    data,
  })
}
/**
 * 模板列表
 */
export function dyGetTemplateListAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/pubapp/template/getList`,
    data,
  })
}

/**
 * 获取模板详情
 */
export function dyTemplateDetailsByIDAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/pubapp/template/getDetailById`,
    data,
  })
}
/**
 * 编辑模板
 */
export function dyEditTemplateAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/pubapp/template/edit`,
    data,
  })
}
/**
 * 新增小程序
 */
export function dyAddLiteAppAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/pubapp/liteApp/add`,
    data,
  })
}
/**
 * 获取小程序列表
 */
export function dygetLiteAppListAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/pubapp/liteApp/getList`,
    data,
  })
}
/**
 * 删除小程序
 */
export function dyDeleteLiteAppAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/pubapp/liteApp/delete`,
    data,
  })
}
/**
 * 根据id获取某个小程序
 */
export function dyGetLiteAppDetailByIdAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/pubapp/liteApp/getDetailById`,
    data,
  })
}
/**
 * 保存编辑根据id获取某个小程序
 */
export function dyGetLiteAppEditAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/pubapp/liteApp/edit`,
    data,
  })
}
/**
 * 提交代码
 */
export function dyUploadCodeAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/pubapp/liteApp/uploadCode`,
    data,
  })
}
/**
 * 提交审核
 */
export function dySubmitAuditAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/pubapp/liteApp/submitAudit`,
    data,
  })
}
/**
 * 撤回审核
 */
export function dyRevokeAuditAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/pubapp/liteApp/revokeAudit`,
    data,
  })
}
/**
 * 发布代码
 */
export function dyReleasePackageAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/pubapp/liteApp/releasePackage`,
    data,
  })
}
/**
 * 版本回滚
 */
export function dyrevokePackageAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/pubapp/liteApp/revokePackage`,
    data,
  })
}
/**
 * 获取小程序基本信息
 */
export function dyGetMiniAppInfoAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/pubapp/liteApp/getMiniAppInfo`,
    data,
  })
}
/**
 * 获取体验码
 */
export function dyGetExperienceQRCodeAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/pubapp/liteApp/experienceQRCode`,
    data,
  })
}

/**
 * 获取操作历史
 */
export function dyGetOperationLogsAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/pubapp/operationlogs/getList`,
    data,
  })
}

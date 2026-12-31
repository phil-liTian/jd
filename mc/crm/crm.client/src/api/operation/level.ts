import request from '@/utils/request'
const api = '/api/clyops'

// 层级配置管理相关接口
/**
 * 可选层级体系树
 */
export const tierSettingTree = (data: any) => {
  return request({
    url: api + '/loyaltyProgram/tierSettingTree',
    method: 'post',
    data
  })
}

/**
 * 获取层级体系设置详情
 */
export const tierSettingDetail = (data: any) => {
  return request({
    url: api + '/loyaltyProgram/tierSettingDetail',
    method: 'post',
    data
  })
}

/**
 * 保存层级配置（保存草稿，保存发布）
 */
export const saveTierLevelConfig = (data: any) => {
  return request({
    url: api + '/tierLevelConfig/saveConfig',
    method: 'post',
    data
  })
}

/**
 * 重置配置
 */
export const resetTierLevelConfig = (data: any) => {
  return request({
    url: api + '/tierLevelConfig/resetConfig',
    method: 'post',
    data
  })
}

/**
 * 查询层级列表（仅查询正式数据）
 */
export const queryTierLevelList = (data: any) => {
  return request({
    url: api + '/tierLevelConfig/queryTierLevelList',
    method: 'post',
    data
  })
}

/**
 * 查询历史版本列表（曾经发布过）
 */
export const queryHistoryTierLevelList = (data: any) => {
  return request({
    url: api + '/tierLevelConfig/queryHistoryList',
    method: 'post',
    data
  })
}

/**
 * 查询层级配置详情
 */
export const queryTierLevelDetail = (data: any) => {
  return request({
    url: api + '/tierLevelConfig/queryDetail',
    method: 'post',
    data
  })
}

/**
 * 层级规则管理
 */
/**
 * 查询升级规则配置列表
 */

export const postTierUpgradeConfigList = (data: any) => {
  return request({
    url: api + '/tierUpgradeConfig/page',
    method: 'post',
    data
  })
}

// 创建
export const postTierUpgradeConfigCreate = (data: any) => {
  return request({
    url: api + '/tierUpgradeConfig/create',
    method: 'post',
    data
  })
}
// 更新
export const postTierUpgradeConfigSave = (data: any) => {
  return request({
    url: api + '/tierUpgradeConfig/save',
    method: 'post',
    data
  })
}

/**
 * 删除升级规则配置（归档）
 */
export const postTierUpgradeConfigDelete = (data: any) => {
  return request({
    url: api + '/tierUpgradeConfig/delete',
    method: 'post',
    data
  })
}

// 查询详情
export const postTierUpgradeConfigGetById = (data: any) => {
  return request({
    url: api + '/tierUpgradeConfig/getById',
    method: 'post',
    data
  })
}
// 获取编辑详情
export const postTierUpgradeConfigEdit = (data: any) => {
  return request({
    url: api + '/tierUpgradeConfig/edit',
    method: 'post',
    data
  })
}

// 发布配置
export const postTierUpgradeConfigPublish = (data: any) => {
  return request({
    url: api + '/tierUpgradeConfig/publish',
    method: 'post',
    data
  })
}
// 保存并发布配置
export const postTierUpgradeConfigSavePublish = (data: any) => {
  return request({
    url: api + '/tierUpgradeConfig/savePublish',
    method: 'post',
    data
  })
}
// 重置配置
export const postTierUpgradeConfigResetConfig = (data: any) => {
  return request({
    url: api + '/tierUpgradeConfig/resetConfig',
    method: 'post',
    data
  })
}

/**
 * 启用/禁用配置
 */
export const postTierUpgradeConfigEnable = (data: any) => {
  return request({
    url: api + '/tierUpgradeConfig/enable',
    method: 'post',
    data
  })
}

// 获取层级体系下拉列表
export const postTierSettingList = (data: any) => {
  return request({
    url: api + '/mp/flow/trigger/API_tier_setting_list',
    method: 'post',
    data
  })
}

// 获取等级下拉选项
export const postTierLevelList = (data: any) => {
  return request({
    url: api + '/mp/flow/trigger/API_tier_level_list',
    method: 'post',
    data
  })
}

// 分页查询层级账户列表
export const postTierAccountPage = (data: any) => {
  return request({
    url: api + '/mp/flow/trigger/API_tier_account_page',
    method: 'post',
    data
  })
}

// 冻结账户
export const postTierAccountFreeze = (data: any) => {
  return request({
    url: api + '/mp/flow/trigger/API_tier_account_freeze',
    method: 'post',
    data
  })
}

// 解冻账户
export const postTierAccountUnfreeze = (data: any) => {
  return request({
    url: api + '/mp/flow/trigger/API_tier_account_unfreeze',
    method: 'post',
    data
  })
}

// 手动调整等级
export const postTierAccountGradeChange = (data: any) => {
  return request({
    url: api + '/mp/flow/trigger/API_tier_account_grade_change',
    method: 'post',
    data
  })
}

// 分页查询层级变更记录
export const postTierAccountTlcHistoryPage = (data: any) => {
  return request({
    url: api + '/mp/flow/trigger/API_tier_account_tlc_history_page',
    method: 'post',
    data,
    returnOrg: true
  })
}

/**
 * 层级体系配置查询（含业务动作启用/禁用状态）
 *
 */
export const postTierSettingConfigQuery = (data: any) => {
  return request({
    url: api + '/mp/flow/trigger/API_tier_setting_config_query',
    method: 'post',
    data
  })
}

// 分页查询保级/降级进度列表
export const postTierRetentionProgressPage = (data: any) => {
  return request({
    url: api + '/tierRetentionProgress/page',
    method: 'post',
    data,
    returnOrg: true
  })
}

// 导出保级/降级进度列表（接口仅收 POST，查询条件走 body，追加 ?output=excel 后响应为 Excel 文件流）
export const postTierRetentionProgressExport = (data: any) => {
  return request({
    url: api + '/tierRetentionProgress/page?output=excel',
    method: 'post',
    data,
    responseType: 'blob',
    returnOrg: true,
    showLoading: false
  })
}

// 查看正式规则
export const postTierBasicRuleConfigGetByTierSetting = (data: any) => {
  return request({
    url: api + '/tierBasicRuleConfig/getByTierSetting',
    method: 'post',
    data
  })
}

// 进入编辑模式
export const postTierBasicRuleEdit = (data: any) => {
  return request({
    url: api + '/tierBasicRuleConfig/edit',
    method: 'post',
    data
  })
}

// 保存草稿
export const postTierBasicRuleConfigSave = (data: any) => {
  return request({
    url: api + '/tierBasicRuleConfig/save',
    method: 'post',
    data
  })
}

// 发布规则
export const postTierBasicRuleConfigPublish = (data: any) => {
  return request({
    url: api + '/tierBasicRuleConfig/publish',
    method: 'post',
    data
  })
}
// 保存并发布
export const postTierBasicRuleConfigSavePublish = (data: any) => {
  return request({
    url: api + '/tierBasicRuleConfig/savePublish',
    method: 'post',
    data
  })
}

// 放弃修改（丢弃草稿）
export const postTierBasicRuleConfigResetConfig = (data: any) => {
  return request({
    url: api + '/tierBasicRuleConfig/resetConfig',
    method: 'post',
    data
  })
}

// 查看修改历史
export const postTierBasicRuleHistory = (data: any) => {
  return request({
    url: api + '/tierBasicRule/history',
    method: 'post',
    data
  })
}

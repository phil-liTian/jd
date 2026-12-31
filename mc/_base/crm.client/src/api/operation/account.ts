import request from '@/utils/request'
const api = '/api/clyops'

/******** 值账户管理相关接口 ********/
/**
 * 获取计划主体特征
 */
export const postClyMateSubjectProperty = (data: any) => {
  return request({
    url: api + '/ClyMate/getProgramSubjectProperty',
    method: 'post',
    data
  })
}

//获取主体特征比较符
export const postClyMateSubjectPropertyComparison = (data: any) => {
  return request({
    url: api + '/ClyMate/getSubjectPropertyComparison',
    method: 'post',
    data
  })
}

/**
 * 查询该指标接口的出入参定义
 */
export const postClyMateGetMetricsParam = (data: any) => {
  return request({
    url: api + '/ClyMate/getMetricsParam',
    method: 'post',
    data
  })
}

//可选数值账户树
export const postLoyaltyProgramValueAccountTree = (data: any) => {
  return request({
    url: api + '/loyaltyProgram/valueAccountTree',
    method: 'post',
    data
  })
}
//获取数值账户配置详情
export const postLoyaltyProgramValueAccountSettingDetail = (data: any) => {
  return request({
    url: api + '/loyaltyProgram/valueAccountSettingDetail',
    method: 'post',
    data
  })
}
//获取计划的业务池信息
export const postLoyaltyProgramProgramPool = (data: any) => {
  return request({
    url: api + '/loyaltyProgram/programScope',
    method: 'post',
    data
  })
}

//查询账户下动作规则配置列表
export const postValueActionRuleConfigList = (data: any) => {
  return request({
    url: api + '/valueActionRuleConfig/list',
    method: 'post',
    data
  })
}

//保存或更新配置
export const postValueActionRuleConfigSaveOrUpdate = (data: any) => {
  return request({
    url: api + '/valueActionRuleConfig/saveOrUpdate',
    method: 'post',
    data
  })
}

/******** 过期时间默认规则配置接口 ********/
// 列表
export const postValueExpireConfigPage = (data: any) => {
  return request({
    url: api + '/valueExpireConfig/page',
    method: 'post',
    data
  })
}
// 创建
export const postValueExpireConfigCreate = (data: any) => {
  return request({
    url: api + '/valueExpireConfig/create',
    method: 'post',
    data
  })
}
// 保存
export const postValueExpireConfigSave = (data: any) => {
  return request({
    url: api + '/valueExpireConfig/save',
    method: 'post',
    data
  })
}
// 删除
export const postValueExpireConfigDelete = (data: any) => {
  return request({
    url: api + '/valueExpireConfig/delete',
    method: 'post',
    data
  })
}
// 查询详情
export const postValueExpireConfigGetById = (data: any) => {
  return request({
    url: api + '/valueExpireConfig/getById',
    method: 'post',
    data
  })
}
// 获取编辑详情
export const postValueExpireConfigEdit = (data: any) => {
  return request({
    url: api + '/valueExpireConfig/edit',
    method: 'post',
    data
  })
}
// 发布配置
export const postValueExpireConfigPublish = (data: any) => {
  return request({
    url: api + '/valueExpireConfig/publish',
    method: 'post',
    data
  })
}
// 保存并发布配置
export const postValueExpireConfigSavePublish = (data: any) => {
  return request({
    url: api + '/valueExpireConfig/savePublish',
    method: 'post',
    data
  })
}
// 重置配置
export const postValueExpireConfigResetConfig = (data: any) => {
  return request({
    url: api + '/valueExpireConfig/resetConfig',
    method: 'post',
    data
  })
}

/**
 * 启用/禁用配置
 */
export const postValueExpireConfigEnable = (data: any) => {
  return request({
    url: api + '/valueExpireConfig/enable',
    method: 'post',
    data
  })
}

/******** 延期默认规则配置管理接口 ********/
// 列表
export const postValuePostponeConfigPage = (data: any) => {
  return request({
    url: api + '/valuePostponeConfig/page',
    method: 'post',
    data
  })
}

// 保存配置
export const postValuePostponeConfigSave = (data: any) => {
  return request({
    url: api + '/valuePostponeConfig/save',
    method: 'post',
    data
  })
}

// 保存并发布配置
export const postValuePostponeConfigsavePublish = (data: any) => {
  return request({
    url: api + '/valuePostponeConfig/savePublish',
    method: 'post',
    data
  })
}

// 重置配置
export const postValuePostponeConfigResetConfig = (data: any) => {
  return request({
    url: api + '/valuePostponeConfig/resetConfig',
    method: 'post',
    data
  })
}

// 发布配置
export const postValuePostponeConfigPublish = (data: any) => {
  return request({
    url: api + '/valuePostponeConfig/publish',
    method: 'post',
    data
  })
}

// 根据ID查询详情
export const postValuePostponeConfigGetById = (data: any) => {
  return request({
    url: api + '/valuePostponeConfig/getById',
    method: 'post',
    data
  })
}

// 启用配置
export const postValuePostponeConfigEnable = (data: any) => {
  return request({
    url: api + '/valuePostponeConfig/enable',
    method: 'post',
    data
  })
}

// 编辑配置
export const postValuePostponeConfigEdit = (data: any) => {
  return request({
    url: api + '/valuePostponeConfig/edit',
    method: 'post',
    data
  })
}

// 删除配置
export const postValuePostponeConfigDelete = (data: any) => {
  return request({
    url: api + '/valuePostponeConfig/delete',
    method: 'post',
    data
  })
}

// 创建配置
export const postValuePostponeConfigCreate = (data: any) => {
  return request({
    url: api + '/valuePostponeConfig/create',
    method: 'post',
    data
  })
}

/******** 值账户发放规则配置接口 ********/
// 列表
export const postValueGrantConfigPage = (data: any) => {
  return request({
    url: api + '/valueGrantConfig/page',
    method: 'post',
    data
  })
}
// 创建
export const postValueGrantConfigCreate = (data: any) => {
  return request({
    url: api + '/valueGrantConfig/create',
    method: 'post',
    data
  })
}
// 更新
export const postValueGrantConfigSave = (data: any) => {
  return request({
    url: api + '/valueGrantConfig/save',
    method: 'post',
    data
  })
}
// 删除
export const postValueGrantConfigDelete = (data: any) => {
  return request({
    url: api + '/valueGrantConfig/delete',
    method: 'post',
    data
  })
}
// 查询详情
export const postValueGrantConfigGetById = (data: any) => {
  return request({
    url: api + '/valueGrantConfig/getById',
    method: 'post',
    data
  })
}
// 获取编辑详情
export const postValueGrantConfigEdit = (data: any) => {
  return request({
    url: api + '/valueGrantConfig/edit',
    method: 'post',
    data
  })
}
// 发布配置
export const postValueGrantConfigPublish = (data: any) => {
  return request({
    url: api + '/valueGrantConfig/publish',
    method: 'post',
    data
  })
}
// 保存并发布配置
export const postValueGrantConfigSavePublish = (data: any) => {
  return request({
    url: api + '/valueGrantConfig/savePublish',
    method: 'post',
    data
  })
}
// 重置配置
export const postValueGrantConfigResetConfig = (data: any) => {
  return request({
    url: api + '/valueGrantConfig/resetConfig',
    method: 'post',
    data
  })
}

/**
 * 启用/禁用配置
 */
export const postValueGrantConfigEnable = (data: any) => {
  return request({
    url: api + '/valueGrantConfig/enable',
    method: 'post',
    data
  })
}

// 通过progId与账户ID获取时机信息
export const postGetTriggerInfoByAccount = (data: any) => {
  return request({
    url: api + '/loyaltyTrigger/getTriggerInfoByAccount',
    method: 'post',
    data
  })
}

// 获取值账户下拉列表
export const postValueAccountSettingList = (data: any) => {
  return request({
    url: api + '/mp/flow/trigger/API_va_setting_list',
    method: 'post',
    data
  })
}

// 分页查询值账户列表
export const postValueAccountPage = (data: any) => {
  return request({
    url: api + '/mp/flow/trigger/API_va_account_page',
    method: 'post',
    data,
    returnOrg: true
  })
}

// 冻结账户
export const postValueAccountFreeze = (data: any) => {
  return request({
    url: api + '/mp/flow/trigger/API_va_account_freeze',
    method: 'post',
    data
  })
}

// 解冻账户
export const postValueAccountUnfreeze = (data: any) => {
  return request({
    url: api + '/mp/flow/trigger/API_va_account_unfreeze',
    method: 'post',
    data
  })
}

// 手动调整积分
export const postValueAccountManualAdjust = (data: any) => {
  return request({
    url: api + '/mp/flow/trigger/API_va_account_manual_adjust',
    method: 'post',
    data
  })
}

// 匹配账户信息
export const postValueAccountMatch = (data: any) => {
  return request({
    url: api + '/mp/flow/trigger/API_va_account_match',
    method: 'post',
    data
  })
}


// 分页查询账户变更明细
export const postValueAccountTnHistoryPage = (data: any) => {
  return request({
    url: api + '/mp/flow/trigger/API_va_account_txn_history_page',
    method: 'post',
    data,
    returnOrg: true
  })
}

// 更正账户
export const postValueAccountRecalculateUpdate = (data: any) => {
  return request({
    url: api + '/mp/flow/trigger/API_va_recalculate_update',
    method: 'post',
    data
  })
}

// 积分溯源
// 响应冻结/解冻类记录会额外返回（其他动作以下字段全为 null）：
// frozenComposition（本笔冻结涉及的发放批次构成明细）
// frozenTotal / frozenUnfrozenTotal / frozenRemainTotal / frozenOffsetTotal（冻结总额/已解冻/仍冻结/关联批次被借扣，粗口径汇总）
export const postValueBonusTracing = (data: any) => {
  return request({
    url: api + '/mp/flow/trigger/API_value_bonus_tracing',
    method: 'post',
    data
  })
}

/**
 * 数值账户配置查询（含业务动作启用/禁用状态）
 *
 */
export const postVaSettingConfigQuery = (data: any) => {
  return request({
    url: api + '/mp/flow/trigger/API_va_setting_config_query',
    method: 'post',
    data
  })
}

/**
 * 查询业务适用范围项目列表
 *
 */
export const postBusinessScopeProjectList = (data: any) => {
  return request({
    url: api + '/mp/flow/trigger/API_business_scope_project_list',
    method: 'post',
    data
  })
}

import request from '@/utils/request'
const api = '/api/clyconfig'
const apiclyops = '/api/clyops'

// 客户方案相关接口
/**
 * 获取客户方案列表
 */
export const getCustProgramList = (data: any) => {
  return request({
    url: api + '/custProgram/list',
    method: 'post',
    data
  })
}

/**
 * 获取客户方案详情
 */
export const getCustProgramDetail = (data: any) => {
  return request({
    url: api + `/custProgram/detail`,
    method: 'post',
    data
  })
}

/**
 * 获取客户数据模型
 */
export const getCustDataModel = (data: any) => {
  return request({
    url: api + `/custProgram/models`,
    method: 'post',
    data
  })
}

/**
 * 获取系统多租户信息
 */
export const getTenantInfo = (data: any) => {
  return request({
    url: api + `/tenantInfo/get`,
    method: 'post',
    data
  })
}

/**
 * 创建客户方案
 */
export const createCusProgram = (data: any) => {
  return request({
    url: api + '/custProgram/create',
    method: 'post',
    data
  })
}

/**
 * 编辑客户方案
 */
export const editCustProgram = (data: any) => {
  return request({
    url: api + '/custProgram/edit',
    method: 'post',
    data
  })
}

/**
 * 发布客户方案
 */
export const publishCustProgram = (data: any) => {
  return request({
    url: api + '/custProgram/publish',
    method: 'post',
    data
  })
}

/**
 * 启用/禁用客户方案
 */
export const updateCustProgram = (data: any) => {
  return request({
    url: api + '/custProgram/update/status',
    method: 'post',
    data
  })
}

/**
 * 编辑客户方案动作信息
 */
export const updateCustActions = (data: any) => {
  return request({
    url: api + '/custProgram/upd/actions',
    method: 'post',
    data
  })
}

/**
 * 下拉选择客户方案
 */
export const getSelectDataCustActions = (data: any) => {
  return request({
    url: api + '/custProgram/getSelectData',
    method: 'post',
    data
  })
}

// 客户明细相关接口
/**
 * 获取客户明细分页列表
 */
export const getCustomerPage = (data: any) => {
  return request({
    url: apiclyops + '/mp/flow/trigger/API_customer_list_page',
    method: 'post',
    data,
    returnOrg: true
  })
}

/**
 * 新增客户
 */
export const createCustomer = (data: any) => {
  return request({
    url: apiclyops + '/mp/flow/trigger/API_customer_add',
    method: 'post',
    data
  })
}

/**
 * 客户360详情查询
 */
export const getCustomerDetail360 = (data: any) => {
  return request({
    url: apiclyops + '/mp/flow/trigger/API_customer_detail360',
    method: 'post',
    data
  })
}

/**
 * 下拉选择客户列表
 */
export const getSelectDataCustomerList = (data: any) => {
  return request({
    url: apiclyops + '/mp/flow/trigger/API_cust_program_list',
    method: 'post',
    data
  })
}

/**
 * 客户资料变更
 */
export const updateCustomerProfile = (data: any) => {
  return request({
    url: apiclyops + '/mp/flow/trigger/API_customer_profile_change_ops',
    method: 'post',
    data
  })
}

/**
 * 变更手机号
 */
export const changeCustomerPhone = (data: any) => {
  return request({
    url: apiclyops + '/mp/flow/trigger/API_customer_changephone',
    method: 'post',
    data
  })
}

/**
 * 客户冻结
 */
export const freezeCustomer = (data: any) => {
  return request({
    url: apiclyops + '/mp/flow/trigger/API_customer_freeze',
    method: 'post',
    data
  })
}

/**
 * 客户解冻
 */
export const unfreezeCustomer = (data: any) => {
  return request({
    url: apiclyops + '/mp/flow/trigger/API_customer_unfreeze',
    method: 'post',
    data
  })
}

/**
 * 客户注销
 */
export const deleteCustomer = (data: any) => {
  return request({
    url: apiclyops + '/mp/flow/trigger/API_customer_delete_ops',
    method: 'post',
    data
  })
}

/**
 * 冻结解冻记录查询
 */
export const getFreezeCustomerRecord = (data: any) => {
  return request({
    url: apiclyops + '/mp/flow/trigger/API_customer_freeze_query',
    method: 'post',
    data
  })
}

/**
 * 手机号变更记录查询
 */
export const getPhoneChangeCustomerRecord = (data: any) => {
  return request({
    url: apiclyops + '/mp/flow/trigger/API_customer_phone_change_query',
    method: 'post',
    data
  })
}

/**
 * 外部系统ID绑定关系列表
 */
export const getExternalBindingList = (data: any) => {
  return request({
    url: apiclyops + '/mp/flow/trigger/API_customer_external_binding_list',
    method: 'post',
    data
  })
}

/**
 * 客户资料更新记录查询
 */
export const getProfileUpdateCustomerRecord = (data: any) => {
  return request({
    url: apiclyops + '/mp/flow/trigger/API_customer_profile_update_query',
    method: 'post',
    data
  })
}

/**
 * 客户资料更新变更详情
 */
export const getProfileUpdateDetail = (data: any) => {
  return request({
    url: apiclyops + '/mp/flow/trigger/API_customer_profile_update_detail',
    method: 'post',
    data
  })
}

/**
 * 查询数值账户体系树
 */
export const getValueAccountSettingTree = (data: any) => {
  return request({
    url: apiclyops + '/mp/flow/trigger/API_value_account_setting_tree',
    method: 'post',
    data
  })
}

/**
 * 值账户实例列表
 */
export const getValueAccountList = (data: any) => {
  return request({
    url: apiclyops + '/mp/flow/trigger/API_value_account_list',
    method: 'post',
    data
  })
}

/**
 * 值账户变更记录查询
 */
export const getValueTransactionQuery = (data: any) => {
  return request({
    url: apiclyops + '/mp/flow/trigger/API_value_transaction_query',
    method: 'post',
    data
  })
}

/**
 * 层级账户实例列表
 */
export const getTierAccountList = (data: any) => {
  return request({
    url: apiclyops + '/mp/flow/trigger/API_tier_account_list',
    method: 'post',
    data
  })
}

/**
 * 层级体系树
 */
export const getTierSettingTree = (data: any) => {
  return request({
    url: apiclyops + '/mp/flow/trigger/API_tier_setting_tree',
    method: 'post',
    data
  })
}

/**
 * 层级变更记录查询
 */
export const getTierChangeQuery = (data: any) => {
  return request({
    url: apiclyops + '/mp/flow/trigger/API_tier_change_query',
    method: 'post',
    data
  })
}

/**
 * 查询客户方案项目列表
 */
export const getProjectList = (data: any) => {
  return request({
    url: apiclyops + '/mp/flow/trigger/API_cust_project_list',
    method: 'post',
    data
  })
}

/**
 * 数值账户三层树
 */
export const getValueAccountTree = (data: any) => {
  return request({
    url: apiclyops + '/mp/flow/trigger/API_value_account_tree',
    method: 'post',
    data
  })
}

/**
 * 层级账户三层树
 */
export const getTierAccountTree = (data: any) => {
  return request({
    url: apiclyops + '/mp/flow/trigger/API_tier_account_tree',
    method: 'post',
    data
  })
}

/**
 * 客户方案配置查询（含业务动作启用/禁用状态）
 * 
 */
export const getCustProgramConfigQuery = (data: { custProgId: number | string }) => {
  return request({
    url: apiclyops + '/mp/flow/trigger/API_cust_program_config_query',
    method: 'post',
    data
  })
}

/**
 * 查询部署形态（base=基准版，standard=常规环境）
 */
export const getEnvConfig = () => {
  return request({
    url: api + '/envConfig/info',
    method: 'post',
    data: {}
  })
}
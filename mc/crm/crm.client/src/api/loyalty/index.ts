import request from '@/utils/request'
const api = '/api/clyconfig'

/******** 忠诚度计划管理相关接口 ********/
/**
 * 编辑忠诚度计划
 */
export const updateLoyaltyProgram = (data: any) => {
  return request({
    url: api + '/loyaltyProgram/update',
    method: 'post',
    data
  })
}

/**
 * 启用/禁用忠诚度计划
 */
export const toggleStatusLoyaltyProgram = (data: any) => {
  return request({
    url: api + '/loyaltyProgram/toggleStatus',
    method: 'post',
    data
  })
}

/**
 * 发布忠诚度计划
 */
export const publishLoyaltyProgram = (data: any) => {
  return request({
    url: api + '/loyaltyProgram/publish',
    method: 'post',
    data
  })
}

/**
 * 查询忠诚度计划列表
 */
export const getLoyaltyProgramList = (data: any) => {
  return request({
    url: api + '/loyaltyProgram/list',
    method: 'post',
    data
  })
}

/**
 * 获取忠诚度计划草稿详情
 */
export const getLoyaltyProgramdraftDetail = (data: any) => {
  return request({
    url: api + '/loyaltyProgram/draftDetail',
    method: 'post',
    data
  })
}

/**
 * 获取忠诚度计划详情
 */
export const getLoyaltyProgramDetail = (data: any) => {
  return request({
    url: api + '/loyaltyProgram/detail',
    method: 'post',
    data
  })
}

/**
 * 新建忠诚度计划
 */
export const LoyaltyProgramCreate = (data: any) => {
  return request({
    url: api + '/loyaltyProgram/create',
    method: 'post',
    data
  })
}

/**
 * 获取模型
 */
export const getModelList = (data: any) => {
  return request({
    url: api + '/model/getList',
    method: 'post',
    data
  })
}

/******** 忠诚度数值账户配置管理相关接口 ********/ 
/**
 * 编辑忠诚度数值账户配置
 */
export const updateVASetting = (data: any) => {
  return request({
    url: api + '/valueAccountSetting/update',
    method: 'post',
    data
  })
}

/**
 * 启用/禁用忠诚度数值账户配置
 */
export const toggleStatusVASetting = (data: any) => {
  return request({
    url: api + '/valueAccountSetting/toggleStatus',
    method: 'post',
    data
  })
}

/**
 * 启用/禁用数值账户业务动作
 */
export const toggleActiconSetting = (data: any) => {
  return request({
    url: api + '/valueAccountSetting/toggleActionStatus',
    method: 'post',
    data
  })
}

/**
 * 查询数值账户列表
 */
export const getVAlist = (data: any) => {
  return request({
    url: api + '/valueAccountSetting/list',
    method: 'post',
    data
  })
}

/**
 * 获取数值账户配置详情
 */
export const getVADetail = (data: any) => {
  return request({
    url: api + '/valueAccountSetting/detail',
    method: 'post',
    data
  })
}

/**
 * 新建忠诚度数值账户配置
 */
export const createVASetting = (data: any) => {
  return request({
    url: api + '/valueAccountSetting/create',
    method: 'post',
    data
  })
}

/**
 * 查询账户交易业务动作列表
 */
export const transactionVASetting = (data: any) => {
  return request({
    url: api + '/valueAccountSetting/listTransactionAction',
    method: 'post',
    data
  })
}

/**
 * 查询账户交易业务动作列表
 */
export const drafttransactionVASetting = (data: any) => {
  return request({
    url: api + '/valueAccountSetting/draftListTransactionAction',
    method: 'post',
    data
  })
}

/**
 * 查询数值账户生命周期业务动作列表
 */
export const cycleActionVASetting = (data: any) => {
  return request({
    url: api + '/valueAccountSetting/listLifecycleAction',
    method: 'post',
    data
  })
}

/**
 * 查询数值账户生命周期业务动作列表
 */
export const draftcleActionVASetting = (data: any) => {
  return request({
    url: api + '/valueAccountSetting/draftListLifecycleAction',
    method: 'post',
    data
  })
}

/**
 * 查询数值账户草稿列表
 */
export const draftListVASetting = (data: any) => {
  return request({
    url: api + '/valueAccountSetting/draftList',
    method: 'post',
    data
  })
}

/**
 * 获取数值账户配置草稿详情
 */
export const draftDetailVASetting = (data: any) => {
  return request({
    url: api + '/valueAccountSetting/draftDetail',
    method: 'post',
    data
  })
}

/******** 忠诚度层级体系设置管理相关接口 ********/
/**
 * 更新层级体系设置
 */
export const updateTierSetting = (data: any) => {
  return request({
    url: api + '/tierSetting/update',
    method: 'post',
    data
  })
}

/**
 * 启用/禁用层级体系设置
 */
export const toggleStatusTierSetting = (data: any) => {
  return request({
    url: api + '/tierSetting/toggleStatus',
    method: 'post',
    data
  })
}

/**
 * 新建层级体系设置
 */
export const createTierSetting = (data: any) => {
  return request({
    url: api + '/tierSetting/create',
    method: 'post',
    data
  })
}

/**
 * 查询层级体系生命周期业务动作草稿列表
 */
export const draftcycleActionTierSetting = (data: any) => {
  return request({
    url: api + '/tierSetting/draftListLifecycleAction',
    method: 'post',
    data
  })
}

/**
 * 查询层级体系生命周期业务动作列表
 */
export const cycleActionTierSetting = (data: any) => {
  return request({
    url: api + '/tierSetting/listLifecycleAction',
    method: 'post',
    data
  })
}

/**
 * 查询层级变动业务动作列表
 */
export const changeActionTierSetting = (data: any) => {
  return request({
    url: api + '/tierSetting/listChangeAction',
    method: 'post',
    data
  })
}

/**
 * 启用/禁用层级体系业务动作
 */
export const toggleActionStatusclick = (data: any) => {
  return request({
    url: api + '/tierSetting/toggleActionStatus',
    method: 'post',
    data
  })
}

/**
 * 查询层级变动业务动作草稿列表
 */
export const draftchangeActionTierSetting = (data: any) => {
  return request({
    url: api + '/tierSetting/draftListChangeAction',
    method: 'post',
    data
  })
}

/**
 * 查询层级体系列表
 */
export const listTierSetting = (data: any) => {
  return request({
    url: api + '/tierSetting/list',
    method: 'post',
    data
  })
}

/**
 * 查询层级体系草稿列表
 */
export const draftListTierSetting = (data: any) => {
  return request({
    url: api + '/tierSetting/draftList',
    method: 'post',
    data
  })
}

/**
 * 获取层级体系设置草稿详情
 */
export const draftDetailTierSetting = (data: any) => {
  return request({
    url: api + '/tierSetting/draftDetail',
    method: 'post',
    data
  })
}

/**
 * 获取层级体系设置详情
 */
export const detailTierSetting = (data: any) => {
  return request({
    url: api + '/tierSetting/detail',
    method: 'post',
    data
  })
}

/******** 忠诚度权益体系相关接口 ********/ 

/**
 * 创建权益方案配置
 */
export const createBenefit = (data: any) => {
  return request({
    url: api + '/benefitConfig/create',
    method: 'post',
    data
  })
}

/**
 * 查询权益方案配置草稿列表
 */
export const draftListBenefit = (data: any) => {
  return request({
    url: api + '/benefitConfig/draftList',
    method: 'post',
    data
  })
}

/**
 * 查询权益方案配置列表
 */
export const listBenefit = (data: any) => {
  return request({
    url: api + '/benefitConfig/list',
    method: 'post',
    data
  })
}

/**
 * 更新权益方案配置
 */
export const updateBenefit = (data: any) => {
  return request({
    url: api + '/benefitConfig/update',
    method: 'post',
    data
  })
}

/**
 * 启用/禁用权益方案配置
 */
export const toggleStatusBenefit = (data: any) => {
  return request({
    url: api + '/benefitConfig/toggleStatus',
    method: 'post',
    data
  })
}

/**
 * 更新权益方案授权主体
 */
export const updateSubjectBenefit = (data: any) => {
  return request({
    url: api + '/benefitConfig/subject/update',
    method: 'post',
    data
  })
}

/**
 * 查询权益方案授权主体列表
 */
export const listSubjectBenefit = (data: any) => {
  return request({
    url: api + '/benefitConfig/subject/list',
    method: 'post',
    data
  })
}

/**
 * 查询权益方案授权主体草稿列表
 */
export const draftListSubjectBenefit = (data: any) => {
  return request({
    url: api + '/benefitConfig/subject/draftList',
    method: 'post',
    data
  })
}

/**
 * 创建权益方案授权主体
 */
export const createSubjectBenefit = (data: any) => {
  return request({
    url: api + '/benefitConfig/subject/create',
    method: 'post',
    data
  })
}

/**
 * 更新权益方案分层方式
 */
export const updateLayerBenefit = (data: any) => {
  return request({
    url: api + '/benefitConfig/layer/update',
    method: 'post',
    data
  })
}

/**
 * 查询权益方案分层方式列表
 */
export const listLayerBenefit = (data: any) => {
  return request({
    url: api + '/benefitConfig/layer/list',
    method: 'post',
    data
  })
}

/**
 * 查询权益方案分层方式草稿列表
 */
export const draftListLayerBenefit = (data: any) => {
  return request({
    url: api + '/benefitConfig/layer/draftList',
    method: 'post',
    data
  })
}

/**
 * 创建权益方案分层方式
 */
export const createLayerBenefit = (data: any) => {
  return request({
    url: api + '/benefitConfig/layer/create',
    method: 'post',
    data
  })
}

/**
 * 查询可选授权主体
 */
export const listRelationsSubjectBenefit = (data: any) => {
  return request({
    url: api + '/benefitConfig/subject/listRelations',
    method: 'post',
    data
  })
}

/**
 * 查询可选分层属性
 */
export const listRelationsLayerBenefit = (data: any) => {
  return request({
    url: api + '/benefitConfig/layer/listAttributes',
    method: 'post',
    data
  })
}

/**
 * 删除权益方案分层方式
 */
export const deleteLayerBenefit = (data: any) => {
  return request({
    url: api + '/benefitConfig/layer/delete',
    method: 'post',
    data
  })
}
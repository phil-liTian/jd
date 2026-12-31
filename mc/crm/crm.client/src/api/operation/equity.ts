import request from '@/utils/request'
const api = '/api/clyops'

// 权益配置相关接口
/******** 权益配置规则管理相关接口 ********/
/**
 * 可选权益体系树
 */
export const getBenefitConfigTree = (data: any) => {
  return request({
    url: api + '/loyaltyProgram/benefitConfigTree',
    method: 'post',
    data
  })
}

/**
 * 查询权益方案分层方式列表
 */
export const getBenefitLayerList = (data: any) => {
  return request({
    url: api + '/benefitConfig/layer/list',
    method: 'post',
    data
  })
}

/**
 * 获取字段枚举值
 */
export const getFieldEnum = (data: any) => {
  return request({
    url: api + '/ClyMate/getFieldEnum',
    method: 'post',
    data
  })
}

/**
 * 查询权益方案授权主体列表
 */
export const getBenefitSubjectList = (data: any) => {
  return request({
    url: api + '/benefitConfig/subject/list',
    method: 'post',
    data
  })
}

/**
 * 启用/冻结配置
 */
export const enableBenefitConfig = (data: any) => {
  return request({
    url: api + '/benefitOpsConfig/enable',
    method: 'post',
    data
  })
}

/**
 * 创建配置
 */
export const createBenefitConfig = (data: any) => {
  return request({
    url: api + '/benefitOpsConfig/create',
    method: 'post',
    data
  })
}

/**
 * 删除配置
 */
export const deleteBenefitConfig = (data: any) => {
  return request({
    url: api + '/benefitOpsConfig/delete',
    method: 'post',
    data
  })
}

/**
 * 根据ID查询详情
 */
export const getBenefitConfigById = (data: any) => {
  return request({
    url: api + '/benefitOpsConfig/getById',
    method: 'post',
    data
  })
}

/**
 * 编辑配置
 */
export const editBenefitConfig = (data: any) => {
  return request({
    url: api + '/benefitOpsConfig/edit',
    method: 'post',
    data
  })
}

/**
 * 分页查询
 */
export const pageBenefitConfig = (data: any) => {
  return request({
    url: api + '/benefitOpsConfig/page',
    method: 'post',
    data
  })
}

/**
 * 发布配置
 */
export const publishBenefitConfig = (data: any) => {
  return request({
    url: api + '/benefitOpsConfig/publish',
    method: 'post',
    data
  })
}

/**
 * 重置配置
 */
export const resetBenefitConfig = (data: any) => {
  return request({
    url: api + '/benefitOpsConfig/resetConfig',
    method: 'post',
    data
  })
}

/**
 * 保存并发布配置
 */
export const savePublishBenefitConfig = (data: any) => {
  return request({
    url: api + '/benefitOpsConfig/savePublish',
    method: 'post',
    data
  })
}

/**
 * 保存配置
 */
export const saveBenefitConfig = (data: any) => {
  return request({
    url: api + '/benefitOpsConfig/save',
    method: 'post',
    data
  })
}

/******** 权益额度规则配置管理相关接口 ********/
/**
 * 查询
 */
export const queryBenefitQuotaConfig = (data: any) => {
  return request({
    url: api + '/benefitQuotaConfig/query',
    method: 'post',
    data
  })
}

/**
 * 启用/冻结配置
 */
export const enableBenefitQuotaConfig = (data: any) => {
  return request({
    url: api + '/benefitQuotaConfig/enable',
    method: 'post',
    data
  })
}

/**
 * 创建配置
 */
export const createBenefitQuotaConfig = (data: any) => {
  return request({
    url: api + '/benefitQuotaConfig/create',
    method: 'post',
    data
  })
}

/**
 * 删除配置
 */
export const deleteBenefitQuotaConfig = (data: any) => {
  return request({
    url: api + '/benefitQuotaConfig/delete',
    method: 'post',
    data
  })
}

/**
 * 编辑配置
 */
export const editBenefitQuotaConfig = (data: any) => {
  return request({
    url: api + '/benefitQuotaConfig/edit',
    method: 'post',
    data
  })
}

/**
 * 分页查询
 */
export const pageBenefitQuotaConfig = (data: any) => {
  return request({
    url: api + '/benefitQuotaConfig/page',
    method: 'post',
    data
  })
}

/**
 * 保存配置
 */
export const saveBenefitQuotaConfig = (data: any) => {
  return request({
    url: api + '/benefitQuotaConfig/save',
    method: 'post',
    data
  })
}

/**
 * 保存并发布配置
 */
export const savePublishBenefitQuotaConfig = (data: any) => {
  return request({
    url: api + '/benefitQuotaConfig/savePublish',
    method: 'post',
    data
  })
}

/**
 * 重置配置
 */
export const resetBenefitQuotaConfig = (data: any) => {
  return request({
    url: api + '/benefitQuotaConfig/resetConfig',
    method: 'post',
    data
  })
}

/**
 * 发布配置
 */
export const publishBenefitQuotaConfig = (data: any) => {
  return request({
    url: api + '/benefitQuotaConfig/publish',
    method: 'post',
    data
  })
}

/**
 * 根据ID查询详情
 */
export const getBenefitQuotaConfigById = (data: any) => {
  return request({
    url: api + '/benefitQuotaConfig/getById',
    method: 'post',
    data
  })
}

/******** 权益发放规则配置管理相关接口 ********/

/**
 * 获取时机信息
 */
export const TriggerInfoByAccount = (data: any) => {
  return request({
    url: api + '/loyaltyTrigger/getTriggerInfoByAccount',
    method: 'post',
    data
  })
}

/**
 * 创建配置
 */
export const createBenefitGrantConfig = (data: any) => {
  return request({
    url: api + '/benefitGrantConfig/create',
    method: 'post',
    data
  })
}

/**
 * 删除配置
 */
export const deleteBenefitGrantConfig = (data: any) => {
  return request({
    url: api + '/benefitGrantConfig/delete',
    method: 'post',
    data
  })
}

/**
 * 根据ID查询详情
 */
export const getBenefitGrantConfigById = (data: any) => {
  return request({
    url: api + '/benefitGrantConfig/getById',
    method: 'post',
    data
  })
}

/**
 * 编辑配置
 */
export const editBenefitGrantConfig = (data: any) => {
  return request({
    url: api + '/benefitGrantConfig/edit',
    method: 'post',
    data
  })
}

/**
 * 分页查询
 */
export const pageBenefitGrantConfig = (data: any) => {
  return request({
    url: api + '/benefitGrantConfig/page',
    method: 'post',
    data
  })
}

/**
 * 发布配置
 */
export const publishBenefitGrantConfig = (data: any) => {
  return request({
    url: api + '/benefitGrantConfig/publish',
    method: 'post',
    data
  })
}

/**
 * 重置配置
 */
export const resetBenefitGrantConfig = (data: any) => {
  return request({
    url: api + '/benefitGrantConfig/resetConfig',
    method: 'post',
    data
  })
}

/**
 * 保存并发布配置
 */
export const savePublishBenefitGrantConfig = (data: any) => {
  return request({
    url: api + '/benefitGrantConfig/savePublish',
    method: 'post',
    data
  })
}

/**
 * 保存配置
 */
export const saveBenefitGrantConfig = (data: any) => {
  return request({
    url: api + '/benefitGrantConfig/save',
    method: 'post',
    data
  })
}

/******** 权益使用规则配置管理相关接口 ********/
/**
 * 保存配置
 */
export const saveBenefitDiscountConfig = (data: any) => {
  return request({
    url: api + '/benefitDiscountConfig/save',
    method: 'post',
    data
  })
}

/**
 * 保存并发布配置
 */
export const savePublishBenefitDiscountConfig = (data: any) => {
  return request({
    url: api + '/benefitDiscountConfig/savePublish',
    method: 'post',
    data
  })
}

/**
 * 重置配置
 */
export const resetBenefitDiscountConfig = (data: any) => {
  return request({
    url: api + '/benefitDiscountConfig/resetConfig',
    method: 'post',
    data
  })
}

/**
 * 分页查询
 */
export const pageBenefitDiscountConfig = (data: any) => {
  return request({
    url: api + '/benefitDiscountConfig/page',
    method: 'post',
    data
  })
}

/**
 * 根据ID查询详情
 */
export const getBenefitDiscountConfigById = (data: any) => {
  return request({
    url: api + '/benefitDiscountConfig/getById',
    method: 'post',
    data
  })
}

/**
 * 编辑配置
 */
export const editBenefitDiscountConfig = (data: any) => {
  return request({
    url: api + '/benefitDiscountConfig/edit',
    method: 'post',
    data
  })
}

/**
 * 删除配置
 */
export const deleteBenefitDiscountConfig = (data: any) => {
  return request({
    url: api + '/benefitDiscountConfig/delete',
    method: 'post',
    data
  })
}

/**
 * 创建配置
 */
export const createBenefitDiscountConfig = (data: any) => {
  return request({
    url: api + '/benefitDiscountConfig/create',
    method: 'post',
    data
  })
}

/**
 * 启用/冻结配置
 */
export const enableBenefitDiscountConfig = (data: any) => {
  return request({
    url: api + '/benefitDiscountConfig/enable',
    method: 'post',
    data
  })
}


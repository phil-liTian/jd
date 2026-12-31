import request from '@/utils/request'
const api = '/api/clyconfig'

/******** 忠诚度计划特征与时机相关接口 ********/
/**
 * 查询主体特征列表
 */
export const getSubjectList = (data: any) => {
  return request({
    url: api + '/subjectProperty/list',
    method: 'post',
    data
  })
}

/**
 * 查询主体特征草稿列表
 */
export const getSubjectDraftList = (data: any) => {
  return request({
    url: api + '/subjectProperty/draftList',
    method: 'post',
    data
  })
}

/**
 * 启用/禁用主体特征
 */
export const toggleSubject= (data: any) => {
  return request({
    url: api + '/subjectProperty/toggleStatus',
    method: 'post',
    data
  })
}

/**
 * 添加主体特征
 */
export const createSubject = (data: any) => {
  return request({
    url: api + '/subjectProperty/create',
    method: 'post',
    data
  })
}

/**
 * 启用/禁用时机
 */
export const toggleBizSetting = (data: any) => {
  return request({
    url: api + '/bizTriggerSetting/toggleStatus',
    method: 'post',
    data
  })
}

/**
 * 新建时机
 */
export const createBizSetting = (data: any) => {
  return request({
    url: api + '/bizTriggerSetting/create',
    method: 'post',
    data
  })
}

/**
 * 获取有效的时机列表
 */
export const getbusinessTrigger = (data: any) => {
  return request({
    url: api + '/businessTrigger/getActiveTriggers',
    method: 'post',
    data
  })
}

/**
 * 查询时机设置列表
 */
export const getbusinesslist = (data: any) => {
  return request({
    url: api + '/bizTriggerSetting/list',
    method: 'post',
    data
  })
}

/**
 * 查询时机设置草稿列表
 */
export const getbusinessdraftList = (data: any) => {
  return request({
    url: api + '/bizTriggerSetting/draftList',
    method: 'post',
    data
  })
}

/**
 * 更新时机设置
 */
export const updateBizSetting = (data: any) => {
  return request({
    url: api + '/bizTriggerSetting/update',
    method: 'post',
    data
  })
}

/**
 * 获取业务规则
 */
export const getBusinessScenesList = (data: any) => {
  return request({
    url: api + '/businessScene/getBusinessScenes',
    method: 'post',
    data
  })
}

/**
 * 查询时机特征关联列表
 */
export const getBizTPropertyList = (data: any) => {
  return request({
    url: api + '/bizTriggerProperty/list',
    method: 'post',
    data
  })
}

/**
 * 查询时机特征关联草稿列表
 */
export const getBizTPropertyDraftList = (data: any) => {
  return request({
    url: api + '/bizTriggerProperty/draftList',
    method: 'post',
    data
  })
}

/**
 * 更新时机特征关联
 */
export const updateBizTProperty = (data: any) => {
  return request({
    url: api + '/bizTriggerProperty/update',
    method: 'post',
    data
  })
}

/**
 * 启用/禁用时机特征关联
 */
export const toggleBizTProperty = (data: any) => {
  return request({
    url: api + '/bizTriggerProperty/toggleStatus',
    method: 'post',
    data
  })
}

/**
 * 查询指标参数映射草稿列表
 */
export const getBizTMetricsMappingDraftList = (data: any) => {
  return request({
    url: api + '/bizTriggerMetricsMapping/draftList',
    method: 'post',
    data
  })
}

/**
 * 查询指标参数映射列表
 */
export const getBizTMetricsMappingList = (data: any) => {
  return request({
    url: api + '/bizTriggerMetricsMapping/list',
    method: 'post',
    data
  })
}

/**
 * 获取时机指标映射数据
 */
export const getBizTMetricsParams = (data: any) => {
  return request({
    url: api + '/bizTriggerMetricsMapping/getMetricsParams',
    method: 'post',
    data
  })
}

/**
 * 更新时机指标参数映射
 */
export const updateBizTMetricsMapping = (data: any) => {
  return request({
    url: api + '/bizTriggerMetricsMapping/update',
    method: 'post',
    data
  })
}

/**
 * 更新主体特征
 */
export const updateSubject = (data: any) => {
  return request({
    url: api + '/subjectProperty/update',
    method: 'post',
    data
  })
}

/**
 * 获取可用范围树(查看时用)
 */
export const getLoyaltyScopeTree = (data: any) => {
  return request({
    url: api + '/loyaltyProgram/scopeTree',
    method: 'post',
    data
  })
}

/**
 * 获取可用范围树(编辑配置时用)
 */
export const getDraftScopeTree = (data: any) => {
  return request({
    url: api + '/loyaltyProgram/draftScopeTree',
    method: 'post',
    data
  })
}

/**
 * 获取计划的设置业务主体对应的关联模型数据
 */
export const getProgramModels = (data: any) => {
  return request({
    url: api + '/model/queryProgramModels',
    method: 'post',
    data
  })
}

/**
 * 获取计划的设置业务主体对应的关联模型指标数据
 */
export const getProgramMetrics = (data: any) => {
  return request({
    url: api + '/model/queryProgramMetrics',
    method: 'post',
    data
  })
}

/**
 * 获取模型的元数据信息
 */
export const getModelMetadata = (data: any) => {
  return request({
    url: api + '/model/queryModelMetadata',
    method: 'post',
    data
  })
}

/**
 * 根据字段类型获取比较符列表
 */
export const getcomparisonList = (data: any) => {
  return request({
    url: api + '/field/comparison/list',
    method: 'post',
    data
  })
}

/**
 * 获取模型的字段以及模型的关系表
 */
export const getModelFields = (data: any) => {
  return request({
    url: api + '/model/queryModelFields',
    method: 'post',
    data
  })
}

/**
 * 根据模型ID和字段ID查询指标参数列表
 * TODO: 本地联调临时地址，联调完成后需改回
 */
export const getMetricsParams = (data: any) => {
  return request({
    url: api + '/model/queryMetricsParams',
    method: 'post',
    data
  })
}
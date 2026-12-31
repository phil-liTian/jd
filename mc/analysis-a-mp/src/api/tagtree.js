import request from '@/utils/request'

//标签列表--左侧五级分类树
export function getLabelCategory(params) {
  return request({
    url: '/label/labelCategory/badges',
    method: 'get',
    params,
  })
}
//标签列表--预设标签列表（当前分类下的全量标签）
export function getDefaultTags(params) {
  return request({
    url: '/label/defaultTags',
    method: 'get',
    params,
  })
}
// 标签列表--自定义标签列表 （分页）
export function postFeature(data) {
  return request({
    url: '/label/customTags',
    method: 'post',
    data,
  })
}
//标签列表--第三方标签
export function getThirdPartyTags(params) {
  return request({
    url: '/label/thirdPartyTags',
    method: 'get',
    params,
  })
}
//预设标签规则--左侧五级分类树
export function getDefaultCategoryBadge(params) {
  return request({
    url: '/label/defaultCategory/badge',
    method: 'get',
    params,
  })
}
//预设标签规则--预设标签列表
export function getV3DefaultCategoryBadge(params) {
  return request({
    url: '/label/v3/defaultLabels',
    method: 'get',
    params,
  })
}
//标签分类级联选择器
export function getCategoryCascading(params) {
  return request({
    url: '/label/category/cascading',
    method: 'get',
    params,
  })
}
//验证标签项目访问权限
export function getValidateProjectAccess(params) {
  return request({
    url: '/label/validate/projectAccess',
    method: 'get',
    params,
  })
}
//验证标签事件访问权限
export function getValidateEventAccess(params) {
  return request({
    url: '/label/validate/eventAccess',
    method: 'get',
    params,
  })
}
//图表搭建---标签分组
export function getGroupCascading(params) {
  return request({
    url: '/label/group/cascading',
    method: 'get',
    params,
  })
}
//图表搭建---标签分组
export function getValueCascading(params) {
  return request({
    url: '/label/value/cascading',
    method: 'get',
    params,
  })
}
//更新同级分类位置
export function getLabelCategoryRectifyOrder(data) {
  return request({
    url: '/label/labelCategory/rectifyOrder',
    method: 'post',
    data,
  })
}
//标签是否被使用，使用中的标签不能删除
export function getIsActive(params) {
  return request({
    url: '/label/isActive',
    method: 'get',
    params,
  })
}
//集团标签 项目选项
export function getProjectDropdown(params) {
  return request({
    url: '/label/project/dropdown',
    method: 'get',
    params,
  })
}
//集团标签元数据 前端需基于所选项目二次过滤加工
export function getGroupLabelMetadata() {
  return request({
    url: '/label/groupLabel/metadata',
    method: 'get',
  })
}
// 集团标签（元数据定义 - 事件明细）
export function getGroupLabelEventMetadata(eventID) {
  return request({
    url: `/label/groupLabel/metadata/event/${eventID}`,
    method: 'get',
  })
}
// 集团标签（元数据定义 - 实体明细）
export function getGroupLabelEntityMetadata(entityCode) {
  return request({
    url: `/label/groupLabel/metadata/entity/${entityCode}`,
    method: 'get',
  })
}

//创建自定义标签二级分类
export function postLabelCategory(data) {
  return request({
    url: '/label/category',
    method: 'post',
    data,
  })
}

// 个人详情 资产信息
export function postDashboardSearch(data) {
  return request({
    url: '/dashboard/search',
    method: 'post',
    data,
  })
}

// 标签创建
export function postLabelmodel(data) {
  return request({
    url: '/labelmodel',
    method: 'post',
    data,
  })
}

// 标签更新
export function putLabelmodel(data) {
  return request({
    url: '/labelmodel',
    method: 'put',
    data,
  })
}

// 用户人数分布
export function postLabelDetalDistribution(data) {
  return request({
    url: '/label/detail/distribution',
    method: 'post',
    data,
  })
}

// 历史标签下钻人数分布
export function postLabelMirrorDistribution(data) {
  return request({
    url: '/label/mirror/distribution',
    method: 'post',
    data,
  })
}

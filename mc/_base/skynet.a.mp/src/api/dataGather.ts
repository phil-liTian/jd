import request from '@/utils/request'

// 业务表管理
// 获取业务表列表
export function getDatasetInstances() {
  return request({
    url: '/dataset/instances',
    method: 'get',
  })
}
// 获取业务表
export function getDatasetTable(params: any) {
  return request({
    url: '/dataset/table',
    method: 'get',
    params
  })
}
// 新增业务表
export function postDatasetTable(data: any) {
  return request({
    url: '/dataset/table',
    method: 'post',
    data
  })
}
// 更新业务表
export function putDatasetTable(data: any) {
  return request({
    url: '/dataset/table',
    method: 'put',
    data
  })
}

// 业务表唯一性校验
export function postTableValidate(data: any) {
  return request({
    url: '/dataset/table/validate',
    method: 'post',
    data
  })
}
// 业务表中文名唯一性校验
export function postTableNameValidate(data: any) {
  return request({
    url: '/dataset/table/name/validate',
    method: 'post',
    data
  })
}
// ODS表唯一性校验
export function postOdstableValidate(data: any) {
  return request({
    url: '/dataset/odstable/validate',
    method: 'post',
    data
  })
}

// 获取表字段信息
export function getDatasetTableFields(params: any) {
  return request({
    url: '/dataset/table/fields',
    method: 'get',
    params
  })
}

// 获取ods原始表字段信息
export function getDatasetTableDescriber(params: any) {
  return request({
    url: '/dataset/table/describer',
    method: 'get',
    params
  })
}

// 新增或更新业务字段信息
export function postDatasetTableField(data: any) {
  return request({
    url: '/dataset/table/field',
    method: 'post',
    data
  })
}

export function deleteDatasetTableField(tableFieldId: any) {
  return request({
    url: `/dataset/table/field?tableFieldId=${tableFieldId}`,
    method: 'delete',
  })
}

export function batchpostDatasetTableField(data: any) {
  return request({
    url: '/dataset/table/field/batch',
    method: 'post',
    data
  })
}
// 数字枚举
export function postTableFieldEnum(data: any) {
  return request({
    url: '/dataset/table/field/enum',
    method: 'post',
    data
  })
}

// 自定义数据集
// 获取数据集列表
export function getViews() {
  return request({
    url: '/dataset/views',
    method: 'get',
  })
}

// 获取数据集
export function getDatasetView(params: any) {
  return request({
    url: '/dataset/view',
    method: 'get',
    params
  })
}
// 新增数据集
export function postDatasetView(data: any) {
  return request({
    url: '/dataset/view',
    method: 'post',
    data
  })
}

// 更新数据集
export function putDatasetView(data: any) {
  return request({
    url: '/dataset/view',
    method: 'put',
    data
  })
}
// 删除数据集
export function deleteDatasetView(params: any) {
  return request({
    url: '/dataset/view',
    method: 'delete',
    params
  })
}
// 数据集中文描述唯一性校验
export function postViewNameValidate(data: any) {
  return request({
    url: '/dataset/view/name/validate',
    method: 'post',
    data
  })
}

// 数据集始表字段
export function getDatasetViewTableFields(params: any) {
  return request({
    url: '/dataset/view/table/fields',
    method: 'get',
    params
  })
}
// 自定义数据集字段
export function getDatasetViewFields(params: any) {
  return request({
    url: '/dataset/view/fields',
    method: 'get',
    params
  })
}

export function getDatasetViewDbFields(params: any) {
  return request({
    url: '/dataset/view/dbfields',
    method: 'get',
    params
  })
}

// 设置数据集表join关系
export function getViewTableJoinrelation(params: any) {
  return request({
    url: '/dataset/view/table/joinrelation',
    method: 'get',
    params
  })
}
// 设置数据集表join关系
export function putViewTableJoinrelation(data: any) {
  return request({
    url: '/dataset/view/table/joinrelation',
    method: 'put',
    data
  })
}

// 设置数据集表join关系
export function putViewField(data: any) {
  return request({
    url: '/dataset/view/field',
    method: 'put',
    data
  })
}

export function deleteDatasetViewField(fieldId: any) {
  return request({
    url: '/dataset/view/field?fieldId=' + fieldId,
    method: 'delete',
  })
}

export function displayDatasetViewField(fieldId: any) {
  return request({
    url: '/dataset/view/field/display?fieldId=' + fieldId,
    method: 'put',
  })
}

// 获取数据集 statement
export function getViewStatementByViewId(params: any) {
  return request({
    url: '/dataset/view/statement',
    method: 'get',
    params
  })
}

export function getViewStatement(data: any) {
  return request({
    url: '/dataset/view/statement',
    method: 'post',
    data
  })
}

export function postViewPreview(data: any) {
  return request({
    url: '/dataset/view/preview',
    method: 'post',
    data
  })
}


// 获取数据集 statement
export function getViewPreview(id: any) {
  return request({
    url: '/dataset/view/preview?viewId=' + id,
    method: 'get',
  })
}

// 列表获取属性元数据
export function getAttributeMetadata(params: any) {
  return request({
    url: '/dataset/attribute/metadata/' + params.viewId,
    method: 'get',
  })
}
// 编辑获取属性元数据
export function postAttributeMetadata(data: any) {
  return request({
    url: '/dataset/attribute/metadata',
    method: 'post',
    data
  })
}

// 获取操作符
export function getOperator() {
  return request({
    url: '/dataset/filter/condition/operator',
    method: 'get',
  })
}

// 数据集预览结果 列表
export function postListViewPreview(id: any, data: any) {
  return request({
    url: '/dataset/view/preview/' + id,
    method: 'post',
    data
  })
}
// 数据集预览结果 编辑
export function postTableViewPreview(data: any) {
  return request({
    url: '/dataset/view/preview',
    method: 'post',
    data
  })
}

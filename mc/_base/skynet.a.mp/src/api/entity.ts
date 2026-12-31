import request from '@/utils/request'

// 事件分类管理-获取列表数据
export function getEveCatList() {
  return request({
    url: '/eventcategory/list',
    method: 'get',
  })
}



// 事件分类管理-新增数据
export function insertEveCat(data: any) {
  return request({
    url: '/eventcategory',
    method: 'post',
    data,
  })
}

// 事件分类管理-修改列表数据
export function updateEveCat(data: any) {
  return request({
    url: '/eventcategory',
    method: 'put',
    data,
  })
}

// 事件分类管理-删除列表数据
export function delEveCat(params: object) {
  return request({
    url: '/eventcategory/' + params,
    method: 'delete',
  })
}


// 实体管理-获取列表数据
export function getEntityList() {
  return request({
    url: '/entity/list',
    method: 'get',
  })
}

// 实体管理-新增数据
export function insertEntity(params: any) {
  return request({
    url: '/entity',
    method: 'post',
    data: params,
  })
}

// 实体管理-修改列表数据
export function updateEntity(params: any) {
  return request({
    url: '/entity',
    method: 'put',
    data: params,
  })
}

// 实体管理-删除列表数据
export function delEntity(params: object) {
  return request({
    url: '/entity/' + params,
    method: 'delete',
  })
}


// 实体属性管理-根据实体搜索
export function selectEtifidByEntity(params: any) {
  return request({
    url: '/entityfield/search?entity=' + params,
    method: 'get',
  })
}

// 实体属性管理-新增数据
export function insertEtifid(params: any) {
  return request({
    url: '/entityfield',
    method: 'post',
    data: params,
  })
}

// 实体属性管理-修改列表数据
export function updateEtifid(params: any) {
  return request({
    url: '/entityfield',
    method: 'put',
    data: params,
  })
}

// 实体属性管理-删除列表数据
export function delEntifid(params: object) {
  return request({
    url: '/entityfield/' + params,
    method: 'delete',
  })
}

// 事件分区管理
// 列表查询
export function getBaseeventdtList(data: any) {
  return request({
    url: '/baseevent/dt/list',
    method: 'post',
    data,
  })
}
// 新增分区
export function postBaseeventdt(data: any) {
  return request({
    url: '/baseevent/dt',
    method: 'post',
    data
  })
}

// 更新分区
export function putBaseeventdt(data: any) {
  return request({
    url: '/baseevent/dt',
    method: 'put',
    data
  })
}

// 删除分区
export function delBaseeventdt(id: number) {
  return request({
    url: '/baseevent/dt/' + id,
    method: 'delete',
  })
}

// 查询实体列表 （isActor=true）
export function getActors() {
  return request({
    url: '/entity/actors',
    method: 'get'
  })
}

export function insertEntityCategory(data: any) {
  return request({
    url: '/entity/category',
    method: 'post',
    data
  })
}

export function updateEntityCategory(data: any) {
  return request({
    url: '/entity/category',
    method: 'put',
    data
  })
}

export function deleteEntityCategory(data: any) {
  return request({
    url: '/entity/category',
    method: 'delete',
    data
  })
}

export function getEntityCategories() {
  return request({
    url: '/entity/categories',
    method: 'get'
  })
}

export function getEntityCategoriesByEntity(entity: any) {
  return request({
    url: `/entity/${entity}/categories`,
    method: 'get'
  })
}
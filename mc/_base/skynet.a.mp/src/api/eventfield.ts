import request from '@/utils/request'
export function getEnums(keyword?: string) {
  return request({
    url: '/enum/list?keyword=' + keyword || '',
    method: 'get',
  })
}

export function addEnum(data: object) {
  return request({
    url: '/enum',
    method: 'post',
    data: data,
    loading: true,
  })
}

export function updateEnum(data: object) {
  return request({
    url: '/enum',
    method: 'put',
    data: data,
    loading: true,
  })
}

export function validateEnum(data: object) {
  return request({
    url: '/enum/validate',
    method: 'post',
    data: data,
  })
}

export function deleteEnum(id: number) {
  return request({
    url: '/enum',
    method: 'delete',
    data: { id: id },
    loading: true,
  })
}

export function getEnumValues(enumId: number) {
  return request({
    url: '/enum/values?enumId=' + enumId,
    method: 'get',
    loading: true,
  })
}

export function validateEnumValue(data: object) {
  return request({
    url: '/enum/validate/value',
    method: 'post',
    data: data,
  })
}

export function batchDeleteValue(data: object) {
  return request({
    url: '/enum/batchDeleteValue',
    method: 'delete',
    data: data,
    loading: true,
  })
}

export function batchUpdateValue(data: object) {
  return request({
    url: '/enum/batchUpdateValue',
    method: 'put',
    data: data,
    loading: true,
  })
}

export function batchInsertValue(data: object) {
  return request({
    url: '/enum/batchInsertValue',
    method: 'post',
    data: data,
    loading: true,
  })
}

export function getEventList(keyword = '') {
  return request({
    url: '/condevent/list?keyword=' + keyword,
    method: 'get',
    loading: true,
  })
}

export function getCondEventAssociatedEvents(condEvent: any) {
  return request({
    url: '/condevent/associatedEvents?condEvent=' + condEvent,
    method: 'get',
  })
}

export function getCondEvent(condEvent: any) {
  return request({
    url: '/condevent/detail?condEvent=' + condEvent,
    method: 'get',
  })
}

export function getEventCategories() {
  return request({
    url: '/condevent/eventCategories',
    method: 'get',
  })
}

export function getEventFieldRelations(condEvent: number) {
  return request({
    url: '/condevent/fieldRelations?condEvent=' + condEvent,
    method: 'get',
  })
}

export function getEventFieldRelation(condbizfield: number) {
  return request({
    url: '/condevent/fieldRelation?condbizfield=' + condbizfield,
    method: 'get',
  })
}

export function addCondEvent(data: object) {
  return request({
    url: '/condevent',
    method: 'post',
    data: data,
    loading: true,
  })
}

export function updateCondEvent(data: object) {
  return request({
    url: '/condevent',
    method: 'put',
    data: data,
    loading: true,
  })
}

export function deleteCondEvent(id: number) {
  return request({
    url: '/condevent',
    method: 'delete',
    data: { id: id },
    loading: true,
  })
}

export function getBaseEvents(condEvent: any) {
  return request({
    url: '/baseevent/list?condEvent=' + condEvent,
    method: 'get',
    loading: true,
  })
}

export function insertDbEvent(data: object) {
  return request({
    url: '/baseevent',
    method: 'post',
    data: data,
    loading: true,
  })
}

export function updateDbEvent(data: object) {
  return request({
    url: '/baseevent',
    method: 'put',
    data: data,
    loading: true,
  })
}

export function getDbEvent(baseEvent: any) {
  return request({
    url: '/baseevent/detail?baseEvent=' + baseEvent,
    method: 'get',
  })
}

export function getApiEventSimplelist() {
  return request({
    url: '/apievent/simplelist',
    method: 'get',
  })
}

export function insertApiEvent(data: object) {
  return request({
    url: '/apievent',
    method: 'post',
    data: data,
    loading: true,
  })
}

export function updateApiEvent(data: object) {
  return request({
    url: '/apievent',
    method: 'put',
    data: data,
    loading: true,
  })
}

export function getApiEvent(apiEvent: any) {
  return request({
    url: '/apievent/detail?apiEvent=' + apiEvent,
    method: 'get',
  })
}

// 组合事件通用事件字段列表
export function getEventbizfield(condEvent: any) {
  return request({
    url: '/condevent/eventbizfields?condEvent=' + condEvent,
    method: 'get',
  })
}

// 批量新增组合事件属性
export function postCondbizfield(data: any) {
  return request({
    url: '/condevent/condbizfield',
    method: 'post',
    data,
  })
}

export function updateCondbizfield(data: any) {
  return request({
    url: '/condevent/condbizfield',
    method: 'put',
    data,
  })
}

export function getCondbizfield(id: any) {
  return request({
    url: `/condevent/condbizfield?condbizfield=` + id,
    method: 'get',
  })
}

export function getEventdbfields(baseEvent: any, condEvent: any) {
  return request({
    url: '/baseevent/eventdbfields?baseEvent=' + baseEvent + '&condEvent=' + condEvent,
    method: 'get',
  })
}

export function getApibizfields(apiEvent: any, baseEvent: any) {
  return request({
    url: '/apievent/apibizfields?apiEvent=' + apiEvent + '&baseEvent=' + baseEvent,
    method: 'get',
  })
}

export function insertApidbfield(data: any) {
  return request({
    url: '/apievent/apidbfield',
    method: 'post',
    data: data,
  })
}

export function setEnumSelect(data: any) {
  return request({
    url: '/condevent/bizdbfield/enum',
    method: 'put',
    data: data,
  })
}

export function deleleteCondbizfield(id: any) {
  return request({
    url: `/condevent/condbizfield`,
    method: 'delete',
    data: { id: id },
  })
}

export function getProjects() {
  return request({
    url: `/project/list`,
    method: 'get',
  })
}

export function getProjectgroups() {
  return request({
    url: `/project/projectgroups`,
    method: 'get',
  })
}

export function getCondEventItems() {
  return request({
    url: '/condevent/selectItems',
    method: 'get',
  })
}

export function validateUpdateEventdbfield(data: any) {
  return request({
    url: '/baseevent/eventdbfield/validate',
    method: 'post',
    data,
  })
}

export function updateEventdbfield(data: any) {
  return request({
    url: '/baseevent/eventdbfield',
    method: 'put',
    data,
  })
}

export function deleteEventdbfield(id: any) {
  return request({
    url: '/baseevent/eventdbfield',
    method: 'delete',
    data: { id: id },
  })
}

export function insertBizdbfieldWithExpression(data: any) {
  return request({
    url: '/baseevent/bizdbfield/expression',
    method: 'post',
    data,
  })
}

export function updateBizdbfieldExpression(data: any) {
  return request({
    url: '/baseevent/bizdbfield/expression',
    method: 'put',
    data,
  })
}

export function getBizdbfieldExpression(bizdbfield: any) {
  return request({
    url: '/baseevent/bizdbfield/expression?bizdbfield=' + bizdbfield,
    method: 'get',
  })
}

export function delBizdbfield(data: any) {
  return request({
    url: '/baseevent/bizdbfield',
    method: 'delete',
    data: data,
  })
}

export function getEventapifields(apiEvent: any) {
  return request({
    url: '/apievent/eventapifields?apiEvent=' + apiEvent,
    method: 'get',
  })
}

export function batchAddApibizfield(data: any) {
  return request({
    url: '/apievent/apibizfield/batch',
    method: 'post',
    data: data,
  })
}

export function updateApibizfield(data: any) {
  return request({
    url: '/apievent/apibizfield',
    method: 'put',
    data: data,
  })
}

export function deleteApibizfield(id: any) {
  return request({
    url: '/apievent/apibizfield',
    method: 'delete',
    data: { id: id },
  })
}

export function insertBizdbfield(data: any) {
  return request({
    url: '/baseevent/bizdbfield',
    method: 'post',
    data: data,
  })
}

export function deleteApievent(apiEvent: any) {
  return request({
    url: '/apievent',
    method: 'delete',
    data: { id: apiEvent },
  })
}

export function deleteApidbfield(apidbfield: any) {
  return request({
    url: '/apievent/apidbfield',
    method: 'delete',
    data: { id: apidbfield },
  })
}

export function deleteCondbaseevent(baseEvent: any, condEvent: any) {
  return request({
    url: '/baseevent/condbaseevent',
    method: 'delete',
    data: { condEvent: condEvent, baseEvent: baseEvent },
  })
}

export function insertCondbaseevent(data: any) {
  return request({
    url: '/baseevent/condbaseevent',
    method: 'post',
    data: data,
  })
}

// 用户信息
export function getHomeInfo() {
  return request({
    url: '/home/info',
    method: 'get',
  })
}

export function getMenus() {
  return request({
    url: '/home/menus',
    method: 'get',
  })
}

// 批量新增组合事件属性
export function batchAddCondbizfield(data: any) {
  return request({
    url: '/condevent/condbizfield/batch',
    method: 'post',
    data,
  })
}

// 新增BI显示字段
export function postEventbizfield(data: any) {
  return request({
    url: '/condevent/eventbizfield',
    method: 'post',
    data,
  })
}
// 更新BI显示字段
export function putEventbizfield(data: any) {
  return request({
    url: '/condevent/eventbizfield',
    method: 'put',
    data,
  })
}

// 新增API显示字段
export function postEventapifield(data: any) {
  return request({
    url: '/apievent/eventapifield',
    method: 'post',
    data,
  })
}
// 更新API显示字段
export function putEventapifield(data: any) {
  return request({
    url: '/apievent/eventapifield',
    method: 'put',
    data,
  })
}

//更新condbaseevent condition
export function condbaseeventConditionSet(data: any) {
  return request({
    url: '/condevent/condbaseevent/condition',
    method: 'put',
    data,
  })
}

export function getCondbaseeventCondition(condEvent: any, baseEvent: any) {
  return request({
    url: `/condevent/condbaseevent/condition?condEvent=${condEvent}&baseEvent=${baseEvent}`,
    method: 'get',
  })
}

//api事件字段必填设置
export function apieventfieldRequiredSetting(data: any) {
  return request({
    url: '/apievent/field/required',
    method: 'put',
    data,
  })
}

//自定义数据集自定义表达式 新增或更新
export function upsertexpression(data: any) {
  return request({
    url: '/dataset/view/expression',
    method: 'put',
    data: data,
  })
}

//自定义数据集自定义表达式 枚举
export function updateexpressiondict(fieldId: any, dict: string) {
  return request({
    url: `/dataset/view/expression/dict?fieldId=${fieldId}&dict=${dict}`,
    method: 'put',
  })
}

//自定义数据集自定义表达式 枚举
export function getDatasetExpressions(viewId: any) {
  return request({
    url: `/dataset/view/expressions?viewId=${viewId}`,
    method: 'get',
  })
}

// 明细事件列表
export function getCondEventDetails(condEvent: any) {
  return request({
    url: `/condevent/detailEvents?condEvent=${condEvent}`,
    method: 'get',
  })
}

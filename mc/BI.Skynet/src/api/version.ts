import request from '@/utils/request'

export function getList() {
  return request({
    url: '/version/publishapply/list',
    method: 'get',
  })
}

export function create(data: any) {
  return request({
    url: '/version/publishapply',
    method: 'post',
    data,
  })
}

export function update(data: any) {
  return request({
    url: '/version/publishapply',
    method: 'put',
    data,
  })
}

export function getLastUpdatedCondEventsupdate() {
  return request({
    url: '/version/lastupdated/condevent',
    method: 'get',
  })
}

export function getLastUpdatedEnums() {
  return request({
    url: '/version/lastupdated/enum',
    method: 'get',
  })
}

export function getLastUpdatedApibizfields() {
  return request({
    url: '/version/lastupdated/apibizfield',
    method: 'get',
  })
}

export function getLastUpdatedEventdbfields() {
  return request({
    url: '/version/lastupdated/eventdbfield',
    method: 'get',
  })
}

export function getLastUpdatedEntities() {
  return request({
    url: '/version/lastupdated/entity',
    method: 'get',
  })
}

export function getLastUpdatedEventcategories() {
  return request({
    url: '/version/lastupdated/eventcategory',
    method: 'get',
  })
}

export function getLastUpdatedEventbizfields() {
  return request({
    url: '/version/lastupdated/eventbizfield',
    method: 'get',
  })
}

export function getLastUpdatedEventapifields() {
  return request({
    url: '/version/lastupdated/eventapifield',
    method: 'get',
  })
}

export function getLastUpdatedCustomdatasettables() {
  return request({
    url: '/version/lastupdated/customdatasettable',
    method: 'get',
  })
}

export function getLastUpdatedCustomdatasetviews() {
  return request({
    url: '/version/lastupdated/customdatasetview',
    method: 'get',
  })
}

export function getLastUpdatedBaseEventDts() {
  return request({
    url: '/version/lastupdated/baseeventdt',
    method: 'get',
  })
}

export function getLastUpdatedEventMeasures() {
  return request({
    url: '/version/lastupdated/eventMeasure',
    method: 'get',
  })
}

export function getLastUpdatedEntityCategories() {
  return request({
    url: '/version/lastupdated/entitycategory',
    method: 'get',
  })
}

export function getLastUpdatedEntityCommonMeasures() {
  return request({
    url: '/version/lastupdated/entityCommonMeasure',
    method: 'get',
  })
}

export function getLastUpdatedEventCommonMeasures() {
  return request({
    url: '/version/lastupdated/eventCommonMeasure',
    method: 'get',
  })
}

export function getLastUpdatedEventCustomMeasures() {
  return request({
    url: '/version/lastupdated/eventCustomMeasure',
    method: 'get',
  })
}

export function getLastUpdatedEventFixedMeasures() {
  return request({
    url: '/version/lastupdated/eventFixedMeasure',
    method: 'get',
  })
}

export function getLastVersion() {
  return request({
    url: '/version',
    method: 'get',
  })
}

export function publish(data: any) {
  return request({
    url: '/version/publish',
    method: 'post',
    data,
  })
}

export function invalidate(data: any) {
  return request({
    url: '/version/invalidate',
    method: 'post',
    data,
  })
}

export function deleteVersion(data: any) {
  return request({
    url: `/version`,
    method: 'delete',
    data,
  })
}

export function rollback(data: any) {
  return request({
    url: `/version/rollback`,
    method: 'post',
    data,
  })
}

export function switchData(data: any) {
  return request({
    url: `/version/switchData`,
    method: 'post',
    data,
  })
}

export function refreshCache(versionMode: any, isCommonVersion: any) {
  return request({
    url: '/version/refreshCache?versionMode=' + versionMode + '&isCommonVersion=' + isCommonVersion,
    method: 'get',
  })
}

export function getPersistentUpdateLog(version: any) {
  return request({
    url: '/version/updatedLog?version=' + version,
    method: 'get',
  })
}

export function getBadges() {
  return request({
    url: '/version/lastupdated/badge',
    method: 'get',
  })
}

export function getVersionLogs(data: any) {
  return request({
    url: '/version/versionLog/list',
    method: 'post',
    data,
  })
}

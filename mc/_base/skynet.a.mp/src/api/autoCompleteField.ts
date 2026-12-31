import request from '@/utils/request'
export function getEventCategories() {
  return request({
    url: `/autoCompleteField/eventCategories`,
    method: 'get',
  })
}
export function getEntityCategories() {
  return request({
    url: `/autoCompleteField/entityCategories`,
    method: 'get',
  })
}
export function getCondEventFields(condEvent: any) {
  return request({
    url: `/autoCompleteField/condEventFields?condEvent=${condEvent}`,
    method: 'get',
  })
}
export function getEntityFields(entity: any) {
  return request({
    url: `/autoCompleteField/entityFields?entity=${entity}`,
    method: 'get',
  })
}
export function getConfigs(category: any) {
  return request({
    url: `/autoCompleteField/configs?category=${category}`,
    method: 'get',
  })
}
export function configure(data: any) {
  return request({
    url: `/autoCompleteField/configure`,
    method: 'post',
    data,
  })
}
export function syncData(data: any) {
  return request({
    url: `/autoCompleteField/sync`,
    method: 'post',
    data,
  })
}

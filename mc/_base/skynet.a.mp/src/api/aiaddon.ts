import request from '@/utils/request'
export function getFieldAiAddons(fieldId: number, category: string) {
  return request({
    url: `/aiaddon/${category}/field?fieldId=${fieldId}`,
    method: 'get',
  })
}
export function saveAiAddons(data: any) {
  return request({
    url: `/aiaddon/field`,
    method: 'post',
    data,
  })
}

export function getFieldRelatedEnumvalues(fieldId: number, category: string) {
  return request({
    url: `/aiaddon/${category}/field/enumvalues?fieldId=${fieldId}`,
    method: 'get',
  })
}

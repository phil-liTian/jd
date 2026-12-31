import request from '@/utils/request'

export function getStandardTemplateUseListAPI(data: any) {
  return request({
    url: '/api/shopping/StandardTemplateUse/GetList',
    method: 'post',
    data,
  })
}

export function getStandardTemplateUseAPI(id: number) {
  return request({
    url: `/api/shopping/StandardTemplateUse/Get/${id}`,
    method: 'get',
  })
}

export function addUpdateStandardTemplateUseAPI(data: any) {
  return request({
    url: '/api/shopping/StandardTemplateUse/StandardTemplateUseAddUpdate',
    method: 'post',
    data,
  })
}

export function deleteStandardTemplateUseAPI(id: number) {
  return request({
    url: `/api/shopping/StandardTemplateUse/StandardTemplateUseDelete?id=${id}`,
    method: 'post',
  })
}

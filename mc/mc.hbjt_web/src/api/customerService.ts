import request from '@/utils/request'

export function getLostArticleRegistrationRecord (data: any): Promise<unknown> {
  return request({
    url: '/hbci/lostProperty/getLostArticleRegistrationRecord',
    method: 'post',
    data,
  })
}

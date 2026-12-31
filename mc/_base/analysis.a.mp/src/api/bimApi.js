import request from '@/utils/bimRequest'
/** 
获取项目列表
**/
export function getProjectList(data) {
  return request({
    url: '/Project/list',
    method: 'post',
    data,
  })
}

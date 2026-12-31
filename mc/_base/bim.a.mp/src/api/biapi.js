import request from '@/utils/request2'
//事件元数据
// export function getBeMetadata(data) {
//   return request({
//     url: '/behavior/metadata',
//     method: 'get',
//     data: data,
//   })
// }
export function getBeMetadata(data) {
  return request({
    url: '/template/behavior/metadata',
    method: 'get',
    data: data,
  })
}
//属性元数据
export function getAttrMetadata(data) {
  return request({
    url: '/attribute/metadata',
    method: 'get',
    data: data,
  })
}
//分布元数据
export function getScatterMetadata(data) {
  return request({
    url: '/template/scatter/metadata',
    method: 'get',
    data: data,
  })
}

//元数据研究对象
export function getActor(data) {
  return request({
    url: '/metadata/actor',
    method: 'get',
    data: data,
  })
}

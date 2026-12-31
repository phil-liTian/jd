import request from '@/service';

/**
 * 分页条件查询数据
 * @param data
 */
export function getList(data: any) {
  return request({
    url: '/memberCenter/getMemberList',
    method: 'post',
    data,
  });
}

/**
 * 下拉框内容
 * @param data
 */
export function getSelectInfo(data: any) {
  return request({
    url: '/memberCenter/getSelectInfo',
    method: 'get',
    params: data,
  });
}

/**
 * 根据id获取详情信息
 * @param query
 */
export function getMyLoveCarList(query:any) {
  return request({
    url: '/memberCenter/getMyLoveCarList',
    method: 'get',
    params: query,
  });
}

/**
 * 在字典表中查多种类型分组返回
 * @param data
 */
export function getManySelectInfo(data:any) {
  return request({
    url: '/memberCenter/getManySelectInfo',
    method: 'post',
    data,
  });
}

export function getMemberLevelConfig(data: any) {
  return request({
    url: '/memberCenter/getMemberLevelConfig',
    method: 'get',
    params: data,
  });
}
export function updateDict(data:any) {
  return request({
    url: '/memberCenter/updateDict',
    method: 'post',
    data,
  });
}

import request from '@/service';

export function getList(data: any) {
  return request({
    url: '/opinionFeedback/select',
    method: 'post',
    data,
  });
}

export function addOne(data: any) {
  return request({
    url: '/opinionFeedback/add',
    method: 'post',
    data,
  });
}

export function getServiceSelect() {
  return request({
    url: 'opinionFeedback/serviceSelect',
    method: 'get',
  });
}

export function getSelectInfo(data: any) {
  return request({
    url: 'memberCenter/getSelectInfo',
    method: 'get',
    params: { dictType: data },
  });
}

export function handleOne(data: any) {
  return request({
    url: '/opinionFeedback/processing',
    method: 'post',
    data,
  });
}
// 理赔申请
export function applyClaims(data: any) {
  return request({
    url: '/applyClaims/select',
    method: 'post',
    data,
  });
}

export function processing(data: any) {
  return request({
    url: '/applyClaims/processing',
    method: 'post',
    data,
  });
}

// 客户失物
export function selectLostFound(data: any) {
  return request({
    url: '/lostFoundManager/selectLostFound',
    method: 'post',
    data,
  });
}

export function lostFoundProcessing(data: any) {
  return request({
    url: '/lostFoundManager/lostFoundProcessing',
    method: 'post',
    data,
  });
}

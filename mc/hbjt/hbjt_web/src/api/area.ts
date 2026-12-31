import request from '@/service';

export function areaSearch(query:any) {
  return request({
    url: '/area/search',
    method: 'get',
    params: query,
  });
}

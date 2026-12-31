import request from '@/service';

export function listLog(query: any) {
  return request({
    url: '/log/list',
    method: 'get',
    params: query,
  });
}

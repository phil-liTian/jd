import request from '@/service';

export function getList(data: any) {
  return request({
    url: '/crowdManage/selectPage',
    method: 'post',
    data,
  });
}

export function addOrUpdate(data: any) {
  return request({
    url: '/crowdManage/addOrUpdate',
    method: 'post',
    data,
  });
}

export function deleteCrowd(data: any) {
  return request({
    url: 'crowdManage/delete',
    method: 'get',
    params: { id: data },
  });
}

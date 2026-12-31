import request from '@/service';

// 修改密码
export function changePassword(data:any) {
  return request({
    url: '/admin/changePassword',
    method: 'post',
    data,
  });
}

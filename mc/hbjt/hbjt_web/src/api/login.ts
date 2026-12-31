import request from '@/service';

export function loginByUsername(username: string, password: string) {
  const data = {
    username,
    password,

  };
  return request({
    url: '/auth/login',
    method: 'post',
    data,
  });
}

export function logout() {
  return request({
    url: '/auth/logout',
    method: 'post',
  });
}

export function getUserInfo(token: string) {
  return request({
    url: '/auth/info',
    method: 'get',
    params: { token },
  });
}

export function getInfoType(token: string) {
  return request({
    url: '/auth/infoType',
    method: 'get',
    params: { token },
  });
}

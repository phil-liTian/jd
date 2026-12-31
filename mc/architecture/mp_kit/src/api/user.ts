import request from './request'

export function loginApi(data: LoginForm): Promise<LoginResult> {
  return request.post('/user/login', data)
}

export function getUserInfoApi(): Promise<UserInfo> {
  return request.get('/user/info')
}

export function logoutApi(): Promise<void> {
  return request.post('/user/logout')
}

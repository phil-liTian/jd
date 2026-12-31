import instance from './instance'
export const getMall = data => instance('api/home/Mall/Get', data, false ,{ mallIdKey: 'ID'})
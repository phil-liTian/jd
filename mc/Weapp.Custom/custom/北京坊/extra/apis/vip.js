import instance from './instance'
export const getMemberPlus = data=> instance('a/vip/API/MemberPlus/Get', data, false, {
  apiName: 'getMemberPlus',
  isSavePromise: true,
})  
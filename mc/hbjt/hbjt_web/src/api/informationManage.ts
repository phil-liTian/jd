import request from '@/service';

export function getList(data: any) {
  return request({
    url: '/informationManage/selectPage',
    method: 'post',
    data,
  });
}

export function getChannelList() {
  return request({
    url: '/informationManage/selectChannelList',
    method: 'get',
  });
}

export function upOrDownShelf(data: any, type: any) {
  return request({
    url: '/informationManage/upOrDownShelf',
    method: 'post',
    data,
    params: { type },
  });
}

export function getCityList() {
  return request({
    url: '/informationManage/selectCityList',
    method: 'get',
  });
}

export function getCrowdList() {
  return request({
    url: '/informationManage/selectCrowdList',
    method: 'get',
  });
}

export function addOrUpdate(data: any) {
  return request({
    url: '/informationManage/addOrUpdate',
    method: 'post',
    data,
  });
}

export function getFormData(id: any) {
  return request({
    url: '/informationManage/getOneInformation',
    method: 'get',
    params: { id },
  });
}

export function lostFoundselect(data: any) {
  return request({
    url: '/lostFoundManager/select',
    method: 'post',
    data,
  });
}

export function lostFoundAdd(data: any) {
  return request({
    url: '/lostFoundManager/add',
    method: 'post',
    data,
  });
}

export function editList(data: any) {
  return request({
    url: '/lostFoundManager/processing',
    method: 'post',
    data,
  });
}

export function getTrafficPutList(data: any) { // 交投专区列表
  return request({
    url: '/informationManage/jiaotouZonePage',
    method: 'post',
    data,
  });
}

export function getActivityList(data: any) { // 活动专区列表
  return request({
    url: '/informationManage/activityZonePage',
    method: 'post',
    data,
  });
}
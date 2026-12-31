/*
 * @Author: phil
 * @Date: 2025-12-08 15:31:41
 */
import { defHttp } from '../index';

export const requestGetPermission = data => {
  return defHttp.post({
    url: '/api/pmsn/frame/user/get/permission',
    data,
  });
};

const requestGetUserInfo = () => {
  return defHttp.post({
    url: '/api/pmsn/account/get/curr',
  });
};

const requestGetMenu = data => {
  return defHttp.post({
    url: '/api/pmsn/frame/get/menu2',
    data,
  });
};

const requestGetBasic = data => {
  return defHttp.post({
    url: '/api/pmsn/frame/get/basic',
    data,
  });
};

export default {
  name: 'AuthReq',
  requestGetPermission,
  requestGetUserInfo,
  requestGetMenu,
  requestGetBasic,
};

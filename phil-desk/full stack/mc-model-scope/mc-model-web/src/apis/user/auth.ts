/*
 * @Author: phil
 * @Date: 2026-08-12 14:36:52
 */
import { defHttp } from '../index';

export interface IPermissionParams {
  mallId?: number;
  siteId?: number | string;
  [key: string]: any;
}

export interface IMenuParams {
  appId?: string | number;
  siteId?: number | string;
  groupId?: number;
  subGroupId?: number;
  mallId?: number;
  shopId?: number;
  [key: string]: any;
}

export interface IBasicParams {
  MallID?: number;
  [key: string]: any;
}

export const requestGetPermission = (data: IPermissionParams) => {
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

const requestGetMenu = (data: IMenuParams) => {
  return defHttp.post({
    url: '/api/pmsn/frame/get/menu2',
    data,
  });
};

const requestGetBasic = (data: IBasicParams) => {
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
/*
 * @Author: phil
 * @Date: 2025-12-03 15:23:38
 */
import { createAxios } from '@/http';

export const defHttp = createAxios({ requestOptions: { apiUrl: '' } });

interface IMenu2Params {
  appId: string | number;
  groupId?: number;
  mallId?: string | number;
  siteId?: number;
  shopId?: number;
  subgroupId?: number;
}

const requestGetMenu2 = (data: IMenu2Params) => {
  return defHttp.post({
    url: '/api/pmsn/frame/get/menu2',
    params: data,
  });
};

const requestGetUserInfo = () => {
  return defHttp.post({
    url: '/api/pmsn/account/get/curr',
  });
};

export default {
  name: 'mpRequest',
  requestGetMenu2,
  requestGetUserInfo,
};

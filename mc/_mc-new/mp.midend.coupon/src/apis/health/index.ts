/*
 * @Author: phil
 * @Date: 2025-11-13 14:55:32
 */
import { defHttp } from '@/apis/index';

const requestGetTest = () => {
  return defHttp.get({
    url: '/api/get',
  });
};

export default {
  name: 'healthReq',
  requestGetTest,
};

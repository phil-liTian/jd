/*
 * @Author: phil
 * @Date: 2025-11-13 14:55:32
 */
import { get } from '@/apis/request';

const requestGetTest = () => get('/api/get');

export default {
  name: 'healthReq',
  requestGetTest,
};

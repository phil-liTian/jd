/*
 * @Author: phil
 * @Date: 2025-07-01 20:42:06
 */
import type { AxiosRequestConfig } from 'axios';
import { request } from './request';

export const getMenuList = (config: AxiosRequestConfig = {}) => request('get', '/user/menu', {}, config);

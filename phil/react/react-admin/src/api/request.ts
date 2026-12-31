/*
 * @Author: phil
 * @Date: 2025-07-01 20:35:19
 */

import axios, { type AxiosRequestConfig, type Method } from 'axios';

const axiosInstance = axios.create({
  timeout: 6000,
});

axiosInstance.interceptors.response.use(
  config => {
    if (config.status === 200) {
      return config.data.result;
    }
    return config.data;
  },
  error => {
    console.log('error', error);
  },
);

export const request = <T = any>(
  method: Lowercase<Method>,
  url: string,
  data: any,
  config?: AxiosRequestConfig,
): any => {
  if (method === 'post') {
    return axiosInstance.post<T>(url, data, {
      ...config,
    });
  } else {
    return axiosInstance.get(url, {
      params: data,
      ...config,
    });
  }
};

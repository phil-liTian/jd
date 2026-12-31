/*
 * @Author: phil
 * @Date: 2026-08-20
 * @Description: Http 演示用 api 封装
 */
import { defHttp } from '@/http';

export interface DemoUser {
  id: number;
  name: string;
  email: string;
}

export interface DemoCreateResult {
  id: number;
  name: string;
  createdAt: string;
  [key: string]: any;
}

export interface DemoUploadResult {
  filename: string;
  size: number;
  url: string;
}

export const httpDemoApi = {
  getUser: (id: number) =>
    defHttp.get<DemoUser>({
      url: '/api/demo/http/get',
      params: { id },
    }),

  createUser: (data: { name: string; email: string }) =>
    defHttp.post<DemoCreateResult>({
      url: '/api/demo/http/post',
      data,
    }),

  triggerServerError: () =>
    defHttp.get({ url: '/api/demo/http/server-error' }),

  triggerBizError: () =>
    defHttp.get({ url: '/api/demo/http/biz-error' }),

  fetchSlow: (signal?: AbortSignal) =>
    defHttp.get(
      { url: '/api/demo/http/slow', signal },
      { ignoreCancelToken: true }
    ),

  upload: (file: File) =>
    defHttp.uploadFile<DemoUploadResult>(
      { url: '/api/demo/http/upload' },
      { file, filename: file.name, name: 'file' }
    ),
};

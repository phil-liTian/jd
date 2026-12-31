/*
 * @Author: phil
 * @Date: 2026-08-20
 * @Description: Http 演示用 mock 接口
 */
import type { MockMethod } from 'vite-plugin-mock';

const mocks: MockMethod[] = [
  // GET 普通请求
  {
    url: '/api/demo/http/get',
    method: 'get',
    timeout: 300,
    response: (req: any) => {
      const { id } = req.query || {};
      return {
        m: 1,
        d: {
          id: Number(id ?? 1),
          name: `用户${id ?? 1}`,
          email: `user${id ?? 1}@example.com`,
          bizCode: 1,
        },
        e: '',
      };
    },
  },
  // POST 请求
  {
    url: '/api/demo/http/post',
    method: 'post',
    timeout: 400,
    response: (req: any) => {
      const body = req.body || {};
      return {
        m: 1,
        d: {
          ...body,
          id: Math.floor(Math.random() * 1000),
          createdAt: new Date().toISOString(),
          bizCode: 1,
        },
        e: '',
      };
    },
  },
  // 服务器错误 m=5000
  {
    url: '/api/demo/http/server-error',
    method: 'get',
    timeout: 300,
    response: () => ({
      m: 5000,
      d: { bizCode: 1 },
      e: '服务器内部错误（演示）',
    }),
  },
  // 业务错误 bizCode != 1
  {
    url: '/api/demo/http/biz-error',
    method: 'get',
    timeout: 300,
    response: () => ({
      m: 1,
      d: { bizCode: 0, msg: '业务校验失败：名称重复（演示）' },
      e: '',
    }),
  },
  // 慢接口，用于演示取消请求
  {
    url: '/api/demo/http/slow',
    method: 'get',
    timeout: 3000,
    response: () => ({
      m: 1,
      d: { value: '慢接口返回（3s 后）', bizCode: 1 },
      e: '',
    }),
  },
  // 文件上传
  {
    url: '/api/demo/http/upload',
    method: 'post',
    timeout: 500,
    response: (req: any) => {
      const files = req.files || {};
      const file = files.file || files[Object.keys(files)[0]];
      return {
        m: 1,
        d: {
          filename: file?.name || 'unknown',
          size: file?.size || 0,
          url: `https://demo.example.com/files/${encodeURIComponent(file?.name || 'file')}`,
          bizCode: 1,
        },
        e: '',
      };
    },
  },
];

export default mocks;

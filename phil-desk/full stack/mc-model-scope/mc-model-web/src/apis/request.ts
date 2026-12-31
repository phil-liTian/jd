/*
 * 统一 HTTP 请求封装
 *
 * 职责：
 * 1. 包装远程模块 remoteApp/JDHttp 的 defHttp，对业务层屏蔽底层实现
 * 2. 统一解包后端 BizResult<T> = { bizCode, msg, data } 结构，直接返回 data
 * 3. 统一错误码处理（bizCode !== 1 视为业务失败，抛错并提示）
 *
 * 业务模块应使用本文件导出的 post/get，禁止直接 import defHttp。
 * 参考：docs/architecture/frontend-architecture.md §6.3
 */
import { defHttp } from '@/apis/index';
import { ElMessage } from 'element-plus';

/** 后端统一响应结构 BizResult<T> */
export interface BizResult<T = unknown> {
  bizCode: number;
  msg?: string;
  data?: T;
}

/** 判断响应是否为 BizResult 包装（含 bizCode 字段） */
const isBizResult = <T>(res: unknown): res is BizResult<T> =>
  !!res && typeof res === 'object' && 'bizCode' in (res as object);

/**
 * 解包 BizResult：
 * - bizCode === 1（成功）：返回 data
 * - bizCode !== 1（业务失败）：抛错并 ElMessage 提示
 * - 非 BizResult 结构：原样返回（兼容直接返回裸数据的接口）
 */
const unwrap = <T>(res: unknown): T => {
  if (!isBizResult<T>(res)) return res as T;
  if (res.bizCode !== 1) {
    const message = res.msg || `请求失败（bizCode: ${res.bizCode}）`;
    ElMessage.error(message);
    throw new Error(message);
  }
  return res.data as T;
};

/** POST 请求，自动解包 BizResult */
export const post = <T = unknown>(url: string, data?: object): Promise<T> =>
  defHttp.post({ url, data }).then(unwrap) as Promise<T>;

/** GET 请求，自动解包 BizResult */
export const get = <T = unknown>(url: string, params?: object): Promise<T> =>
  defHttp.get({ url, params }).then(unwrap) as Promise<T>;

/**
 * 文件上传 POST 请求（multipart/form-data），自动解包 BizResult
 *
 * defHttp（远程模块封装）会干扰 FormData 序列化或覆盖 Content-Type，
 * 导致后端无法解析 multipart part。这里直接用原生 fetch 发送，
 * 浏览器自动设置 Content-Type: multipart/form-data; boundary=...
 *
 * @param url 接口地址
 * @param formData 表单数据
 */
export const postForm = <T = unknown>(url: string, formData: FormData): Promise<T> =>
  fetch(url, {
    method: 'POST',
    body: formData,
    // 不要手动设置 Content-Type，让浏览器自动生成 boundary
    credentials: 'include',
  })
    .then((res) => res.json())
    // 文件导入绕过 defHttp，手动取出外层 d 后交给统一的 bizCode 解析逻辑
    .then((res) => unwrap<T>((res as { d: unknown }).d)) as Promise<T>;

export { defHttp };

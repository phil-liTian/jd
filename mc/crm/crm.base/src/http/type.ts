/*
 * @Author: phil
 * @Date: 2025-10-22 18:00:33
 */
export interface RequestOptions {
  // 是否返回原生响应头
  isReturnNativeResponse?: boolean;

  // 是否直接返回res.data的数据
  isTransformResponse?: boolean;

  // 是否拼接前缀
  joinPrefix?: boolean;

  // 请求拼接路径
  urlPrefix?: string;

  // 接口地址
  apiUrl?: string;

  // 是否在参数后面拼接时间
  joinTime?: boolean;

  // post请求的时候添加参数到url
  joinParamsToUrl?: boolean;

  // 是否格式化请求的时间格式
  formatDate?: boolean;

  // 默认格式
  dateTimeFormat?: string;

  // 是否携带token
  withToken?: boolean;

  // 是否取消重复请求
  ignoreCancelToken?: boolean;

  // 请求重试机制
  retryRequest?: RetryRequest;
}

export interface RetryRequest {
  isOpenRetry: boolean;
  count: number;
  waitTime: number;
}

export interface Result<T = any> {
  code: number;
  type: 'success' | 'error' | 'warning';
  message: string;
  result: T;
  d: T;
  e: string;
  m: number;
}

// / multipart/form-data: upload file
export interface UploadFileParams {
  // Other parameters
  data?: Recordable;
  // File parameter interface field name
  name?: string;
  // file name
  file: File | Blob;
  // file name
  filename?: string;
  [key: string]: any;
}

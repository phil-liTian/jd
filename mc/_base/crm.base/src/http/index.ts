/*
 * @Author: phil
 * @Date: 2025-10-22 17:46:14
 */
import { clone, isString } from 'lodash-es';
import { JDAxios } from './Axios';
import type { AxiosTransform, CreateAxiosOptions } from './axiosTransform';
import { deepMerge, getToken } from './utils';
import { ContentTypeEnum, RequestEnum, ResultEnum } from './enum';
import { formatRequestDate, joinTimestamp, setObjToUrlParams } from './helper';
import type { AxiosResponse, AxiosInstance } from 'axios';
import { AxiosRetry } from './AxiosRetry';
import { ElMessage, ElMessageBox } from 'element-plus';

/**
 * @description: 数据处理，方便区分多种处理方式
 */
const transform: AxiosTransform = {
  // 处理请求之前的config
  beforeRequestHook(config, options) {
    const { joinPrefix, urlPrefix, apiUrl, joinTime = true, joinParamsToUrl, formatDate } = options;

    if (joinPrefix) {
      config.url = `${urlPrefix}${config.url}`;
    }

    if (apiUrl && isString(apiUrl)) {
      config.url = `${apiUrl}${config.url}`;
    }
    const params = config.params || {};
    const data = config.data || false;
    formatDate && data && !isString(data) && formatRequestDate(data, options);
    if (config.method?.toUpperCase() === RequestEnum.GET) {
      if (!isString(params)) {
        config.params = Object.assign(params, joinTimestamp(joinTime, false));
      } else {
        // 兼容restful风格
        config.url += `${joinTimestamp(joinTime, true)}` + '&' + params;
        config.params = undefined;
      }
    } else {
      if (!isString(params)) {
        // params是对象
        formatDate && formatRequestDate(params, options);
        if (Reflect.has(config, 'data') && config.data && Reflect.ownKeys(config.data).length > 0) {
          config.data = data;
          config.params = params;
        } else {
          // 非GET请求如果没有提供data，则将params视为data
          config.data = params;
          config.params = undefined;
        }

        if (joinParamsToUrl) {
          config.url = setObjToUrlParams(config.url as string, Object.assign({}, config.params, config.data));
        }
      } else {
        // 兼容restful风格
        config.url = config.url + '?' + params;
        config.params = undefined;
      }
    }
    return config;
  },

  /**
   * @description: 处理响应数据。如果数据不是预期格式，可直接抛出错误
   */
  transformResponseHook(res, options) {
    
    const { isReturnNativeResponse, isTransformResponse } = options;
    // 是否返回原生响应头 比如：需要获取响应头时使用该属性
    if (isReturnNativeResponse) {
      return res;
    }

    // 不进行任何处理，直接返回
    // 用于页面代码可能需要直接获取code，data，message这些信息时开启
    if (!isTransformResponse) {
      return res.data;
    }

    const { data } = res;
    if (!data) {
      throw new Error('请求出错');
    }
    const { m, d, e } = data;
    if ([1001, 1002].includes(m)) {
      location.href = `${import.meta.env.VITE_APP_HOME_URL}/a/passport/login?callbackUrl=${encodeURIComponent(location.href)}`
      return Promise.reject(d)
    }
    
    const hasSuccess = data && Reflect.has(data, 'm') && m === ResultEnum.SUCCESS && (d?.bizCode === undefined || d?.bizCode === 1);
    console.log('hasSuccess', hasSuccess);
    
    if (hasSuccess) {
      return d;
    } else if (m === 5000) {
      ElMessageBox.alert(e || '服务器错误');
      return Promise.reject(new Error(e || '服务器错误'));
    } else if (d && d.bizCode !== 1) {
      ElMessage.error(d.msg);
      return Promise.reject('请求出错');
    } else {
      ElMessage.error(e);
      // throw new Error('请求出错');
      return Promise.reject('请求出错');
    }

    // TODO: 处理各种错误码

    return d;
  },

  requestInterceptors(config, options) {
    const token = getToken();
    const { withToken } = options.requestOptions || {};
    if (token && withToken) {
      config.headers.Authorization = options.authenticationScheme ? `${options.authenticationScheme} ${token}` : token;
    }

    return config;
  },

  /**
   * @description: 响应拦截器处理
   */
  responseInterceptors: (res: AxiosResponse<any>) => {
    return res;
  },

  /**
   * @description: 响应错误处理
   */
  responseInterceptorsCatch(axiosInstance: AxiosInstance, error: any) {
    const { config } = error || {};
    // TODO: 多各种错误码进行处理
    // checkStatus

    // 添加自动重试机制 保险起见 只针对GET请求
    const retryRequest = new AxiosRetry();
    const { isOpenRetry } = config.requestOptions.retryRequest;
    config.method.toUpperCase() === RequestEnum.GET &&
      isOpenRetry &&
      error?.response?.status !== 401 &&
      // @ts-ignore
      retryRequest.retry(axiosInstance, error);

    return Promise.reject(error);
  },
};

export function createAxios(opt?: Partial<CreateAxiosOptions>) {
  return new JDAxios(
    deepMerge(
      {
        timeout: 10 * 1000,
        authenticationScheme: '',
        transform: clone(transform),
        header: { 'Content-Type': ContentTypeEnum.JSON },
        requestOptions: {
          // 是否返回原生响应头 比如：需要获取响应头时使用该属性
          isReturnNativeResponse: false,
          // 需要对返回数据进行处理
          isTransformResponse: true,
          // 默认将prefix 添加到url
          joinPrefix: true,
          // 接口地址
          urlPrefix: '',
          apiUrl: '',
          joinTime: true,
          joinParamsToUrl: false,
          // 提交时间格式化
          formatDate: true,
          // 时间格式
          dateTimeFormat: '',
          // 忽略重复请求, 默认是true 可重复请求
          ignoreCancelToken: true,
          // 错误重试机制
          retryRequest: {
            count: 5,
            isOpenRetry: true,
            waitTime: 100,
          },
        },
      },
      opt || {}
    )
  );
}

const defHttp = createAxios();
export { defHttp };
export * from './type';
export * from './enum';
export { JDAxios } from './Axios';

// demo api url
// export const demoHttp = createAxios({
//   requestOptions: {
//     apiUrl: 'xxx',
//     urlPrefix: 'xxx',
//   },
// });

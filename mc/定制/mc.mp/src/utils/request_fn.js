import axios from "axios";
import { Message } from "element-ui";
import store from "@/store";
import router from "@/router";
import config from "@/utils/config";

// create an axios instance
// 开发环境使用相对前缀 /mpapi 走 webpack devServer 代理（见 vue.config.js ^/mpapi 规则），
// 生产环境使用绝对地址 config.mpApi，直连后端。
const service = axios.create({
  baseURL: process.env.VUE_APP_MPAPI || config.mpApi,
  withCredentials: true,
  timeout: 50000,
  headers: { "Content-Type": "application/json" }
});

service.interceptors.request.use(
  config => {
    // do something before request is sent

    if (store.getters.token) {
      // let each request carry token
    }
    return config;
  },
  error => {
    // do something with request error
    return Promise.reject(error);
  }
);

// response interceptor
service.interceptors.response.use(
  /**
   * If you want to get http information such as headers or status
   * Please return  response => response
   */

  /**
   * Determine the request status by custom code
   * Here is just an example
   * You can also judge the status by HTTP Status Code
   */
  response => {
    const res = response.data;
    const code = res.m;
    const msg = res.e;
    const $route = router.app.$route;

    if (code == 1) {
      return res;
    }

    //1009：用户无功能权限（跳转无权限页面）
    if ([1009].includes(code)) {
      MpGoHandle.init(res);
    } else if (!response.config.silent) {
      // 静默请求不弹错误提示（用于同步等非阻塞调用）
      Message({
        message: msg,
        type: "error",
        duration: 3 * 1000,
        onClose: () => {}
      });
    }

    return res;
  },
  error => {
    // 静默请求不弹错误提示
    const isSilent = error && error.config && error.config.silent;
    if (!isSilent) {
      Message({
        message: error,
        type: "error",
        duration: 5 * 1000
      });
    }
    return Promise.reject("");
  }
);

function request(opts) {
  const opts_mixin = { method: "post", ...opts };
  if (store.getters.mallInfo.MallID && opts_mixin.method == "post") {
    opts_mixin.data.MallID = store.getters.mallInfo.MallID;
  }
  service.defaults.headers["mallId"] = store.getters.mallId | 0;

  return new Promise(function(resolve, reject) {
    return service(opts_mixin)
      .then(data => {
        resolve(data);
      })
      .catch(e => reject(e));
  });
}

export default request;

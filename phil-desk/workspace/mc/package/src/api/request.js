import axios from "axios";
import { Message } from "element-ui";
import store from "../store/index";

// create an axios instance
const service = axios.create({
  baseURL: '', // url = base url + request url
  withCredentials: true, // send cookies when cross-domain requests
  timeout: 50000, // request timeout
  headers: { "Content-Type": "application/json" }
});

// request interceptor
service.interceptors.request.use(
  config => {
    // do something before request is sent

    // if (store.getters.token) {
    //   // let each request carry token
    // }
    config.baseURL = store.state.app.propOptions.menuApi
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
    if (res.m === 1 || res.success) {
      return res;
    }
    debugger

    //1001：用户失效 （跳转登录）
    //1002：用户token错误或已过期 （跳转登录）
    //1003：登录密码过期 （跳转登录）

    if ([1001, 1002, 1003].includes(code)) {
      store.dispatch("user/resetToken").then(() => {
        location.href = `${store.state.app.propOptions.passwordUrl}/login?callbackUrl=${encodeURIComponent(
          location.href
        )}`;
      });
    } else {
      // MpGoHandle.init(res);
    }

    return res;
  },
  error => {
    Message({
      message: error.Message,
      type: "error",
      duration: 5 * 1000
    });
    return Promise.reject(error);
  }
);

function request (opts) {
  const opts_mixin = { method: "post", ...opts };
  return new Promise(function (resolve, reject) {
    return service(opts_mixin)
      .then(data => {
        resolve(data);
      })
      .catch(e => reject(e));
  });
}

export default request;

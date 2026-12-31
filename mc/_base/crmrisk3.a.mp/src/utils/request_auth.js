import axios from "axios";
import { Message } from "element-ui";
import store from "@/store";
import config from "@/utils/config";


// create an axios instance
const service = axios.create({
  baseURL: process.env.NODE_ENV == "development" ? process.env.VUE_APP_BASE_API : window.MallcooApi.pmsnapi,
  //baseURL: window.MallcooApi.api, // url = base url + request url
  withCredentials: true, // send cookies when cross-domain requests
  timeout: 50000, // request timeout
  headers: { "Content-Type": "application/json" },
});

// request interceptor
service.interceptors.request.use(
  (config) => {
    // do something before request is sent

    if (store.getters.token) {
      // let each request carry token
    }

    //风控中心本地2.0获取菜单的接口
    if (config.url == '/getMenu') {
      config.baseURL = process.env.NODE_ENV == "development" ? process.env.VUE_APP_BASE_API : window.MallcooApi.riskapi
    }

    return config;
  },
  (error) => {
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
  (response) => {
    const res = response.data,
      code = res.Code || res.m,
      msg = res.Message || res.e;

    if (code == 1) {
      return res;
    }

    // if the custom code is not 20000, it is judged as an error.
    Message({
      message: msg || "Error",
      type: "error",
      duration: 3 * 1000,
      onClose: () => {
        if (code === 1001 || code === 1002 || code === 1003) {
          store.dispatch("user/resetToken").then(() => {
            const href = window.MallcooApi.loginUrl
            location.href = href ? href : `${config.login
              }/login?callbackUrl=${encodeURIComponent(location.href)}`;
          });
        }
      },
    });

    return res;

  },
  (error) => {
    Message({
      message: error.Message,
      type: "error",
      duration: 5 * 1000,
    });
    return Promise.reject(error);
  }
);

function request(opts) {
  const opts_mixin = { method: "post", ...opts };
  return new Promise(function (resolve, reject) {
    return service(opts_mixin)
      .then((data) => {
        resolve(data);
      })
      .catch((e) => reject(e));
  });
}

export default request;

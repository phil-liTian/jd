import axios from "axios";
import { Message } from "element-ui";
import store from "@/store";
import router from "@/router";

// create an axios instance
const service = axios.create({
  // baseURL: process.env.VUE_APP_BASE_CUSTOMAPI, // url = base url + request url
  withCredentials: true, // send cookies when cross-domain requests
  timeout: 50000, // request timeout
  headers: { "Content-Type": "application/json" }
});

// request interceptor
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

    msg &&
      Message({
        message: msg,
        type: "error",
        duration: 3 * 1000,
        onClose: () => {
          if (code == -1) {
            // 未购买此服务
            router.replace({
              path: "/noauth/index",
              query: { mallID: $route.query.mallID, pid: res.serialNo }
            });
          } else if (code == 1009) {
            // 没有权限
            router.replace({
              path: "/noauth/index",
              query: { mallID: $route.query.mallID, pid: res.serialNo }
            });
          } else if (code == 320 || code == 1002 || code == 1001) {
            store.dispatch("user/resetToken").then(() => {
              location.href = `${process.env.VUE_APP_LOGIN}/login?callbackUrl=${encodeURIComponent(
                location.href
              )}`;
            });
          }
        }
      });

    return res;
  },
  error => {
    Message({
      message: error,
      type: "error",
      duration: 5 * 1000
    });
    return Promise.reject("");
  }
);

function request(opts) {
  const opts_mixin = { method: "post", ...opts };
  if (store.getters.mallInfo.MallID && opts_mixin.method == "post" && !opts_mixin.data.MallID) {
    opts_mixin.data.MallID = store.getters.mallInfo.MallID;
  }
  if (store.getters.mallInfo.MallID && opts_mixin.method == "get") {
    if (opts_mixin.params) {
      opts_mixin.params.MallID = store.getters.mallInfo.MallID;
    }
  }
  if (opts_mixin.beforeReq) {
    opts_mixin.beforeReq(opts_mixin);
  }
  return new Promise(function(resolve, reject) {
    return service(opts_mixin)
      .then(data => {
        resolve(data);
      })
      .catch(e => reject(e));
  });
}

export default request;

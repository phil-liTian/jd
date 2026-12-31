import axios from "axios";
import { Message } from "element-ui";
import store from "@/store";
import storage from "@/utils/storage";
const customlist = window.MallcooApi.customlist || {};

let isHasGo = false;

// create an axios instance
const service = axios.create({
  baseURL:
    process.env.NODE_ENV === "development"
      ? process.env.VUE_APP_BASE_API_FN
      : window.MallcooApi.crmapi,
  // baseURL: process.env.VUE_APP_BASE_API_FN, // url = base url + request url
  withCredentials: true, // send cookies when cross-domain requests
  timeout: 50000, // request timeout
  headers: { "Content-Type": "application/json" }
});

// request interceptor
service.interceptors.request.use(
  config => {
    // do something before request is sent

    const arr = Object.keys(customlist);
    if (arr.length && arr.includes(config.url)) {
      config.baseURL = customlist[config.url];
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
    const res = response.data,
      code = res.m,
      msg = res.e;

    if (code == 1) {
      if (res.d && res.d.bizCode != 1 && !res.d.msg) {
        Message({
          message: "操作失败",
          type: "error",
          duration: 3 * 1000
        });
        return;
      }

      return res.d;
    }

    if (code > 20000) {
      if (!isHasGo) {
        isHasGo = true;
        // 销控
        MpGoHandle.init(res);
      }
    }

    // 没有权限重新获取所有集团接口
    if (code == 1006) {
      storage.remove("groupsLength");
      storage.remove("groupsData");
    }

    if (code == 5000) {
      Message({
        message: "系统异常,请稍后再试",
        type: "error",
        duration: 2 * 1000
      });
      return;
    }

    // Message({
    //   message: msg,
    //   type: "error",
    //   duration: 3 * 1000,
    //   onClose: () => {
    //     if (code === 1001 || code === 1002 || code === 1003) {
    //       store.dispatch("user/resetToken").then(() => {
    //         const href = window.MallcooApi.loginUrl;
    //         location.href =
    //           href ||
    //           `${process.env.VUE_APP_LOGIN}/login?callbackUrl=${encodeURIComponent(location.href)}`;
    //       });
    //     }
    //   }
    // });

    return res;
  },
  error => {
    if (error.config.timeout === 50000) {
      Message({
        message: "请求超时，请稍后再试。",
        type: "error",
        duration: 5 * 1000
      });
      return;
    } else {
      Message({
        message: error,
        type: "error",
        duration: 5 * 1000
      });
      return Promise.reject(error);
    }
  }
);

function request (opts) {
  const opts_mixin = { method: "post", ...opts },
    { groupId, projectId, appId } = store.getters;

  delete service.defaults.headers["groupId"];
  delete service.defaults.headers["projectId"];
  // 销控不识别projectId
  delete service.defaults.headers["mallId"];

  if (appId == 9) {
    service.defaults.headers["groupId"] = groupId;
  } else if (appId == 5) {
    service.defaults.headers["groupId"] = groupId;
    service.defaults.headers["projectId"] = projectId;
    // 销控不识别projectId
    service.defaults.headers["mallId"] = projectId;
  }

  return new Promise(function (resolve, reject) {
    return service(opts_mixin)
      .then(data => {
        resolve(data);
      })
      .catch(e => reject(e));
  });
}

export default request;

import axios from "axios";
import { Message } from "element-ui";
import store from "@/store";
import router from "@/router";

// create an axios instance
const service = axios.create({
  baseURL: process.env.VUE_APP_BASE_MESSAGEAPI, // url = base url + request url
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

    //1009：用户无功能权限（跳转无权限页面）
    if ([1009].includes(code)) {
      MpGoHandle.init(res);
    } else {
      Message({
        message: msg,
        type: "error",
        duration: 3 * 1000,
        onClose: () => { }
      });
    }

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

// 判断当前是否处于 CDP 路由（路径含 /cdp），用于自动携带 Project-Type: cdp 请求头
function isCdpRoute() {
  try {
    // 兼容 hash 模式与 history 模式：优先取 hash，再取 pathname
    const hash = (window.location.hash || "").replace(/^#/, "");
    const path = hash || window.location.pathname || "";
    return path.indexOf("/cdp") === 0 || path.indexOf("/cdp/") !== -1;
  } catch (e) {
    return false;
  }
}

function request(opts) {
  const opts_mixin = { method: "post", ...opts };
  if (store.getters.mallInfo.MallID && opts_mixin.method == "post") {
    opts_mixin.data.MallID = store.getters.mallInfo.MallID;
  }
  opts_mixin.headers = { ...(opts_mixin.headers || {}) };
  opts_mixin.headers["mallId"] = store.getters.mallId;
  // CDP 兼容：处于 /cdp 路由时自动携带 Project-Type: cdp 请求头
  if (isCdpRoute()) {
    opts_mixin.headers["Project-Type"] = "cdp";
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

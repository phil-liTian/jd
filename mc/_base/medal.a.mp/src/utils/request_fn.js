import axios from "axios";
import { Message } from "element-ui";
import store from "@/store";
import router from "@/router";
import config from "@/utils/config";
let isHasGo = false;
// create an axios instance
const service = axios.create({
  baseURL: config.baseMedailApi, // url = base url + request url·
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

    if (code == 1009) {
      // 没权限
      router.replace({ path: "/a/medal/noauth/index", query: { mallID: $route.query.mallID } });
    } else if (code == 321) {
      // 未购买此服务
      router.replace({
        path: "/a/medal/nopurchased/index",
        query: { mallID: $route.query.mallID, pid: res.d }
      });
    } else if (code >= 20000) {
      if (!isHasGo) {
        isHasGo = true;
        MpGoHandle.init(res);
      }
    } else {
      Message({
        message: msg,
        type: "error",
        duration: 3 * 1000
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

function request(opts) {
  const opts_mixin = { method: "post", ...opts };
  if (store.getters.mallInfo.MallID && opts_mixin.method == "post") {
    opts_mixin.data.MallID = store.getters.mallInfo.MallID;
  }
  service.defaults.headers["mallId"] = store.getters.mallId;

  return new Promise(function(resolve, reject) {
    return service(opts_mixin)
      .then(data => {
        resolve(data);
      })
      .catch(e => reject(e));
  });
}

export default request;

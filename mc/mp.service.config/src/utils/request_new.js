import axios from "axios";
import { Message } from "element-ui";
import store from "@/store";
import router from "@/router";

// create an axios instance
const service = axios.create({
  baseURL: process.env.VUE_APP_BUSINESS_API, // url = base url + request url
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
    const res = response.data
    const { m, d = {}, e } = res
    if (m === 1) {
      return d
    }
    
    const $route = router.app.$route;
    const query = {}
    const mallID = $route.query.mallID
    const mgroupID = $route.query.mgroupID
    if (mallID) {
      query.mallID = mallID
    }
    if (mgroupID) {
      query.mgroupID = mgroupID
    }
    if (
      [
        21000,
        21001,
        21002,
        21003,
        21010,
        21011,
        21012,
        21013,
        //1字开头的，以下是mp后台迁移首页跳转的权限、异常页面跳转
        1004,
        1005,
        1006,
        1007,
        1008,
        // 1009,
        21004,
        21014
      ].includes(m)
    ) {
      MpGoHandle.init(res);
    } else if (m === 1009) {
      // 没权限
      router.replace({ path: "/a/serviceconfig/noauth/index", query });
    } else if (m === 321) {
      // 未购买此服务
      router.replace({
        path: "/a/serviceconfig/nopurchased/index",
        query: { ...query, pid: d }
      });
    } else {
      Message({
        message: e,
        type: "error",
        duration: 5 * 1000
      });
    }

    return Promise.reject('')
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
  //service.defaults.headers["mallId"] = store.getters.mallId;

  return new Promise(function(resolve, reject) {
    return service(opts_mixin)
      .then(data => {
        resolve(data);
      })
      .catch(e => reject(e));
  });
}

export default request;

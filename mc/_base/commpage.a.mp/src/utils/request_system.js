import axios from "axios";
import { Message } from "element-ui";
import store from "@/store";
import Qs from "qs";

//https://mp-t.mallcoo.cn/Sysfunction/GetSysfunctionUrlByObj 专供此api

// create an axios instance
const service = axios.create({
  baseURL: process.env.VUE_APP_BASE_SYSTEMAPI, // url = base url + request url
  withCredentials: true, // send cookies when cross-domain requests
  timeout: 50000, // request timeout
  headers: { "Content-Type": "application/json" }
});

// service.defaults.headers.post["Content-Type"] = "application/x-www-form-urlencoded; charset=UTF-8";

// request interceptor
service.interceptors.request.use(
  config => {
    // do something before request is sent

    if (store.getters.token) {
      // let each request carry token
    }
    //请求头转换为表单形式
    // config.headers.post["Content-Type"] = "application/x-www-form-urlencoded; charset=UTF-8";
    // config.transformRequest = [
    //   function(data) {
    //     // 在请求之前对data传参进行格式转换
    //     data = Qs.stringify(data);
    //     return data;
    //   }
    // ];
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
    const success = res.success;
    const e = res.err || '';

    if (success) {
      return res;
    }
    Message({
      message: e,
      type: "error",
      duration: 5 * 1000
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
  if (store.getters.mallInfo.MallID && opts_mixin.method == "post") {
    opts_mixin.data.MallID = store.getters.mallInfo.MallID;
  }
  service.defaults.headers["mallId"] = store.getters.mallId;

  return new Promise(function (resolve, reject) {
    return service(opts_mixin)
      .then(data => {
        resolve(data);
      })
      .catch(e => reject(e));
  });
}

export default request;

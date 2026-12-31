import axios from "axios";
import { Message } from "element-ui";
import store from "@/store";

// create an axios instance
const service = axios.create({
  baseURL: process.env.VUE_APP_SAMPLEAPI,
  withCredentials: true,
  timeout: 50000,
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
    // const isHideErr = JSON.parse(error.config.data).hideErr || false;
    let isHideErr = false;
    if (response.config.data) {
      isHideErr = JSON.parse(response.config.data).hideErr || false;
    }
    const res = response.data;
    const code = res.m;
    const msg = res.e;
    if (res.m === 1 || res.success) {
      return res;
    }

    //1009：用户无功能权限（跳转无权限页面）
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
        1009,
        21004,
        21014
      ].includes(code)
    ) {
      MpGoHandle.init(res);
    } else {
      if (!isHideErr) {
        Message({
          message: msg,
          type: "error",
          duration: 3 * 1000,
          onClose: () => {}
        });
      }
    }

    return res;
  },
  error => {
    let isHideErr = false;
    if (error.config.data) {
      isHideErr = JSON.parse(error.config.data).hideErr || false;
    }
    if (!isHideErr) {
      Message({
        message: error.Message,
        type: "error",
        duration: 5 * 1000
      });
    }
    return Promise.reject(error);
  }
);

function request(opts) {
  const opts_mixin = { method: "post", ...opts };
  return new Promise(function(resolve, reject) {
    return service(opts_mixin)
      .then(data => {
        resolve(data);
      })
      .catch(e => reject(e));
  });
}

export default request;

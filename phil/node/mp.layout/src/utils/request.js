import axios from "axios";
import { Message } from "element-ui";

// create an axios instance
const service = axios.create({
  baseURL: process.env.VUE_APP_AUTHCONFIG,
  // baseURL: process.env.VUE_APP_BASE_MEDAILAPI, // url = base url + request url
  withCredentials: true, // send cookies when cross-domain requests
  timeout: 50000, // request timeout
  headers: { "Content-Type": "application/json" },
});

// request interceptor
service.interceptors.request.use(
  (config) => {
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
    const res = response.data;
    const code = res.m;
    const msg = res.e;

    if (code == 1) {
      return res;
    }

    if (response.config.url != "/api/auth/Frame/Basic/GetAuthConfig") {
      Message({
        message: msg,
        type: "error",
        duration: 3 * 1000,
      });
    }

    return res;
  },
  (error) => {
    Message({
      message: error,
      type: "error",
      duration: 5 * 1000,
    });
    return Promise.reject("");
  }
);

function request(opts) {
  const opts_mixin = { method: "post", ...opts };

  return new Promise(function(resolve, reject) {
    return service(opts_mixin)
      .then((data) => {
        resolve(data);
      })
      .catch((e) => reject(e));
  });
}

export default request;

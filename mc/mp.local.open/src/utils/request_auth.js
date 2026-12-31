import axios from "axios";
import { Message } from "element-ui";
import store from "@/store";
import config from "@/utils/config.js";

// create an axios instance
const service = axios.create({
  baseURL: config.baseApi, // url = base url + request url  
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
      // ['X-Token'] is a custom headers key
      // please modify it according to the actual situation
      config.headers['X-Token'] = store.getters.token;
    }
    return config;
  },
  error => {
    // do something with request error
    console.log(error); // for debug
    return Promise.reject(error);
  }
);

// response interceptor
service.interceptors.response.use(
  response => {
    const res = response.data;
    const code = res.m;
    const msg = res.e;
    if (res.m === 1 || res.success) {
      return res;
    }

    Message({
      message: msg || "Error",
      type: "error",
      duration: 3 * 1000,
      onClose: () => {
        if (code === 1001 || code === 1002 || code === 1003) {   
          store.dispatch("user/resetToken").then(() => {
            location.href = `${config.baseLogin}?callbackUrl=${encodeURIComponent(
              location.href
            )}`;
          });
        }
      }
    });

    return Promise.reject(new Error(msg || 'Error'));
  },
  error => {    
    console.log('err' + error); // for debug
    Message({
      message: error.message,
      type: "error",
      duration: 5 * 1000
    });
    return Promise.reject(error);
  }
);

function request(opts) {
  const opts_mixin = { method: "post", ...opts };
  return service(opts_mixin);
}

export default request;

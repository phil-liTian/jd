import axios from "axios";
import { Message, MessageBox } from "element-ui";
import store from "@/store";
import message from "../router/modules/message";
import config from "./config";

//https://msg.mp-t.mallcoo.cn//api/CommonToolApi/GetShortUrl专供此api

// create an axios instance
const service = axios.create({
  baseURL: config.msgApi, // url = base url + request url
  withCredentials: true, // send cookies when cross-domain requests
  timeout: 50000 // request timeout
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
    const e = res.e ? res.e : res.Message;

    if (code == 1) {
      return res;
    }

    const notAuthRes = /api is unauthorized to component rid/;
    if (notAuthRes.test(e)) {
      const notAuthTips =
        "小程序尚未授权url跳转小程序功能，请<a href='" +
        config.local +
        "WeixinMini/WeixinMiniList/?mallID=" +
        store.getters.mallId +
        "&groupID=4' target='blank' class='goAuthBtn'>点击前往</a>授权 ，使用管理员微信扫码后，选择项目小程序—修改权限集—勾选获取URL Scheme—授权";

      MessageBox({
        title: "温馨提示",
        message: notAuthTips,
        dangerouslyUseHTMLString: true
      }).catch(() => { });
    } else {
      Message({
        message: e,
        type: "error",
        duration: 5 * 1000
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

function request (opts) {
  const opts_mixin = { method: "post", ...opts };
  if (store.getters.mallInfo.MallID && opts_mixin.method == "post") {
    opts_mixin.data.MallID = store.getters.mallInfo.MallID;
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

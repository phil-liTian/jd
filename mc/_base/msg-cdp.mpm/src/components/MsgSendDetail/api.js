import axios from "axios";
import { Message } from "element-ui";

let appsrc = ''
let domainApi = ''

const lh = location.origin;
appsrc = "/api/msg2";
domainApi = `${lh}`

// 判断当前是否处于 CDP 路由（路径含 /cdp），用于自动携带 Project-Type: cdp 请求头
export function isCdpRoute() {
  try {
    const hash = (window.location.hash || "").replace(/^#/, "");
    const path = hash || window.location.pathname || "";
    return path.indexOf("/cdp") === 0 || path.indexOf("/cdp/") !== -1;
  } catch (e) {
    return false;
  }
}

// create an axios instance
const service = axios.create({
  baseURL: domainApi, // url = base url + request url
  withCredentials: true, // send cookies when cross-domain requests
  timeout: 50000, // request timeout
  headers: { "Content-Type": "application/json" }
});

// request interceptor
service.interceptors.request.use(
  config => {
    // do something before request is sent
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

function request (opts) {
  const opts_mixin = { method: "post", ...opts };
  const MallID = opts.data.mallId
  opts_mixin.headers = { ...(opts_mixin.headers || {}) };
  opts_mixin.headers["mallId"] = MallID;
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

//获取所有渠道
export function getChannels (data) {
  return request({
    url: appsrc + "/channel/getChannels",
    data
  });
}

//获取发送详情
export function getSendDetailPage (data) {
  return request({
    url: appsrc + "/record/getSendDetailPage",
    data
  });
}

//获取业务事件
export function getModuleEventByMall (data) {
  return request({
    url: appsrc + "/sendConfig/getModuleEventByMall",
    data
  });
}

//导出发送详情
export function exportSendDetail (data) {
  return request({
    url: appsrc + "/record/exportSendDetail",
    data
  });
}

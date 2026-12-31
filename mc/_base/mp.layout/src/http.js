/**
 * HTTP 请求类模块
 */

import { API_BASE_URL, AUTH_FAIL_CODE, buildLoginUrl } from "./config.js";

export class Http {
  constructor(baseUrl = API_BASE_URL) {
    this.baseUrl = baseUrl;
  }

  request(url, method, data) {
    return new Promise(async (resolve, reject) => {
      const response = await fetch(`${this.baseUrl || API_BASE_URL}${url}`, {
        method,
        body: JSON.stringify(data),
        credentials: "include",
        headers: {
          "Content-Type": "application/json",
        },
      });

      if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`);
      }

      const res = await response.json();
      // 开发环境跳过
      if (import.meta.env.DEV) {
        resolve(res.d || res.Data);
        return;
      }
      if (res.m === 1 || res.Code === 1) {
        resolve(res.d || res.Data);
      } else if ( res.m === AUTH_FAIL_CODE ) {
        // 跳转到登录页面
        window.location.href = buildLoginUrl();
      } else {
        MpGoHandle.init(res)
      }
    });
  }

  get(url, data) {
    return this.request(url, "get", data);
  }

  post(url, data) {
    return this.request(url, "post", data);
  }

  // 获取商场商户信息
  async getMallShopInfo(shopId) {
    if ( shopId == 0 ) return
    return this.request(`/api/shopping/MallShop/GetShopCompact?shopID=${shopId}`, "get");
  }

  // 获取商场基础信息
  async getMallBasicInfo(mallId) {
    return this.request("/api/pmsn/frame/get/basic", "post", { MallID: mallId });
  }
}
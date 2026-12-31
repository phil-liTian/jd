/**
 * HTTP 请求类模块
 */

import { DOMAIN_MP } from './config.js';

export class Http {
  constructor(baseUrl = "") {
    this.baseUrl = baseUrl || DOMAIN_MP;
  }

  request(url, method, data) {
    return new Promise(async (resolve, reject) => {
      const response = await fetch(`${this.baseUrl}${url}`, {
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
      } else if ( res.m === 1002 || res.m === 1001 ) {
        // 跳转到登录页面
        // const currentOrigin = window.location.origin;
        const currentPath = window.location.href;
        window.location.href = `${DOMAIN_MP}/a/passport/login?callbackUrl=${encodeURIComponent(currentPath)}`;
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
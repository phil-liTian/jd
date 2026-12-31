import request from "@/components/System/utils/request_sys";

// CDP 兼容：处于 /cdp 路由时接口需带 /org 前缀
function sysPrefix() {
  try {
    const hash = (window.location.hash || "").replace(/^#/, "");
    const path = hash || window.location.pathname || "";
    return path.indexOf("/cdp") === 0 || path.indexOf("/cdp/") !== -1 ? "/org" : "";
  } catch (e) {
    return "";
  }
}

export function getRes(data) {
  return request({
    url: sysPrefix() + "/sysfunction/GetSysfunctionResList",
    data
  });
}
export function updateRes(data) {
  return request({
    url: sysPrefix() + "/sysfunction/UpdateSysfunctionRes",
    data
  });
}
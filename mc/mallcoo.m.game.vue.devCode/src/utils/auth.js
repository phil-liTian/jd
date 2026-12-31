import jsCookie from "js-cookie";
import store from "@/store/index";

export function getToken() {
  if (ua.match(/CloudPay/i) == "cloudpay") {
    return decodeURIComponent(localStorage.getItem("_token")?.split?.("|")[0]);
  }
  return decodeURIComponent(jsCookie.get("_token"));
}

export function getMallId() {
  return localStorage.getItem("mallId");
}

export function getUid() {
  if (ua.match(/CloudPay/i) == "cloudpay") {
    return localStorage.getItem("_uid")?.split?.("|")[0];
  }
  return jsCookie.get("_uid");
}

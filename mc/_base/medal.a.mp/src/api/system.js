import request from "@/components/System/utils/request_sys";

export function getRes(data) {
  return request({
    url: "/mp/sysfunction/GetSysfunctionResList",
    data
  });
}
export function updateRes(data) {
  return request({
    url: "/mp/sysfunction/UpdateSysfunctionRes",
    data
  });
}

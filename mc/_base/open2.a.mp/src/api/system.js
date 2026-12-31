import request from "@/components/System/utils/request_sys";

export function getRes(data) {
  return request({
    url: "/api/mp/Sysfunction/GetSysfunctionResList",
    data
  });
}
export function updateRes(data) {
  return request({
    url: "/api/mp/Sysfunction/UpdateSysfunctionRes",
    data
  });
}

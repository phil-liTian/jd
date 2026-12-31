import { request } from "@/utils/request";

export function saveSysApp(data) {
  return request({
    url: "/menu2/app/save",
    method: "post",
    data: data,
  });
}

export function getSysAppById(id) {
  return request({
    url: "/menu2/app/get/" + id,
    method: "post",
  });
}

export function deleteSysAppById(id) {
  return request({
    url: "/menu2/app/delete/" + id,
    method: "post",
  });
}

export function getSysAppList() {
  return request({
    url: "/menu2/app/getList",
    method: "post",
  });
}


export function saveSysMenu(data) {
  return request({
    url: "/menu2/save",
    method: "post",
    data: data,
  });
}

export function getSysMenuById(id) {
  return request({
    url: "/menu2/get/" + id,
    method: "post",
  });
}

export function deleteSysMenuById(id) {
  return request({
    url: "/menu2/delete/" + id,
    method: "post",
  });
}

export function getListByAppId(data) {
  return request({
    url: "/menu2/getListByAppId",
    method: "post",
    data
  });
}
export function getListByAppId2(data) {
  return request({
    url: "/menu2/getListByAppId2",
    method: "post",
    data
  });
}



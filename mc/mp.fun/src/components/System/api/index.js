import request from "@/components/System/utils/request_sys";

export function getSelect(data) {
  return request({
    url: "/Sysfunction/CommonSysfunction",
    data
  });
}

export function getCategory(data) {
  return request({
    url: "/Sysfunction/GetSysfuncCategoryList",
    data
  });
}

export function getDetail(data) {
  return request({
    url: "/Sysfunction/SysfunctionList",
    data
  });
}

export function getShops(data) {
  return request({
    url: "/Sysfunction/GetShopListByMallID",
    data
  });
}

export function getChannels(data) {
  return request({
    url: "/Sysfunction/GetChannelListByMallID",
    data
  });
}

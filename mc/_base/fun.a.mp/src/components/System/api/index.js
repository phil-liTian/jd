import request from "@/components/System/utils/request_sys";

export function getSelect(data) {
  return request({
    url: "/mp/Sysfunction/CommonSysfunction",
    data
  });
}

export function getCategory(data) {
  return request({
    url: "/mp/Sysfunction/GetSysfuncCategoryList",
    data
  });
}

export function getDetail(data) {
  return request({
    url: "/mp/Sysfunction/SysfunctionList",
    data
  });
}

export function getShops(data) {
  return request({
    url: "/mp/Sysfunction/GetShopListByMallID",
    data
  });
}

export function getChannels(data) {
  return request({
    url: "/mp/Sysfunction/GetChannelListByMallID",
    data
  });
}

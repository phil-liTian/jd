import { request } from "@/utils/request";

export function getProjectBusinessPoolPage(data) {
  return request({
    url: "/projectBusinessPool/getPage",
    data,
  });
}

export function getProjectBusinessPoolDetail(data) {
  return request({
    url: "/projectBusinessPool/getDetail",
    data,
  });
}

export function addOrUpdateProjectBusinessPool(data) {
  return request({
    url: "/projectBusinessPool/addOrUpdate",
    data,
  });
}

export function getProjectBusinessPoolUsageDescriptions(data) {
  return request({
    url: "/projectBusinessPool/getUsageDescriptions",
    data,
  });
}

export function getProjectBusinessPoolUsageDescription(data) {
  return request({
    url: "/projectBusinessPool/getUsageDescription",
    data,
  });
}

export function deleteProjectBusinessPool(data) {
  return request({
    url: "/projectBusinessPool/delete",
    data,
  });
}

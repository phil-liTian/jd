import { request } from "@/utils/request";

export function getPoolList(data) {
  return request({
    url: "/pool/getBusinessPoolList",
    data,
  });
}

export function addPool(data) {
  return request({
    url: "/pool/addBusinessPool",
    data,
  });
}

export function updatePool(data) {
  return request({
    url: "/pool/updateBusinessPool",
    data,
  });
}

export function getPool(data) {
  return request({
    url: "/pool/getBusinessPool",
    data,
  });
}

export function getByGroupId(data) {
  return request({
    url: "/pool/getByGroupId",
    data,
  });
}


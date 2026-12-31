import { request } from "@/utils/request";

export function getMallApplyList(data) {
  return request({
    url: "/mall/apply/getList",
    data
  });
}

export function getMallApplyBriList() {
  return request({
    url: "/mall/apply/getBriList"
  });
}

export function getCityList(data) {
  return request({
    url: "/mall/apply/getCityList",
    data
  });
}

export function getMallApplyDetail(data) {
  return request({
    url: "/mall/apply/queryApplyDetail",
    data
  });
}

export function addMallApply(data) {
  return request({
    url: "/mall/apply/commit",
    data
  });
}

export function approveMallApply(data) {
  return request({
    url: "/mall/apply/approval",
    data
  });
};

export function addMallProdApply(data) {
  return request({
    url: "/mall/apply/prod/commit",
    data
  });
};

export function getMallProdApply(data) {
  return request({
    url: "/mall/apply/prod/get",
    data
  });
}

export function deleteMallApplyInfo(data) {
  return request({
    url: "/mall/apply/delete",
    data
  });
}
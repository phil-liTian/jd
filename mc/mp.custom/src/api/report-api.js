import { request } from "@/utils/request";
const baseUrl = process.env.VUE_APP_Custom;

export function getXiAnXianYangAirportShopRent(data) {
  return request({
    url: baseUrl + "/Report/GetXiAnXianYangAirportShopRent",
    data
  });
}

export function saveXiAnXianYangAirportShopRentDays(data) {
  return request({
    url: baseUrl + "/Report/SaveXiAnXianYangAirportShopRentDays",
    data
  });
}

export function getBIReport(data) {
  return request({
    url: baseUrl + "/Report/GetBIReport",
    data
  });
}

export function getBrookfieldMallHistoryScore(data) {
  return request({
    url: baseUrl + "/Brookfield/MallHistoryScore",
    data
  });
}

export function getBrookfieldGroupMemberCount(data) {
  return request({
    url: baseUrl + "/Brookfield/GroupMemberCount",
    data
  });
}

export function getBrookfieldGroupMemberLost(data) {
  return request({
    url: baseUrl + "/Brookfield/GroupMemberLost",
    data
  });
}

export function getBrookfieldGroupMemberGender(data) {
  return request({
    url: baseUrl + "/Brookfield/GroupMemberGender",
    data
  });
}

export function getBrookfieldGroupMemberAge(data) {
  return request({
    url: baseUrl + "/Brookfield/GroupMemberAge",
    data
  });
}

export function getBrookfieldGroupMallMemberAge(data) {
  return request({
    url: baseUrl + "/Brookfield/GroupMallMemberAge",
    data
  });
}

export function getBrookfieldMemberBonusTotal(data) {
  return request({
    url: baseUrl + "/Brookfield/MemberBonusTotal",
    data
  });
}

export function getBrookfieldBonusMemberTotalCount(data) {
  return request({
    url: baseUrl + "/Brookfield/BonusMemberTotalCount",
    data
  });
}

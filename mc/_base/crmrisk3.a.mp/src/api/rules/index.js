import { request_risk } from "@/utils/request";
import { request } from "@/utils/request";
import config from "@/utils/config";

export function setRisk(data) {
  return request_risk({
    url: "/risksetting/insertorupdate",
    method: "post",
    data
  });
}

export function getRiskSetting(data) {
  return request_risk({
    url: "/risksetting/get",
    method: 'get',
    params: data,
  });
}

export function getRiskPointList(data) {
  return request_risk({
    url: "/riskbonusrule/page",
    method: 'post',
    data,
  });
}

export function addRiskPoint(data) {
  return request_risk({
    url: "/riskbonusrule/insert",
    method: 'post',
    data,
  });
}

export function editRiskPoint(data) {
  return request_risk({
    url: "/riskbonusrule/update",
    method: 'post',
    data,
  });
}

export function deleteRiskPoint(data) {
  return request_risk({
    url: "/riskbonusrule/delete",
    method: 'get',
    params: data,
  });
}

export function enableRiskPoint(data) {
  return request_risk({
    url: "/riskbonusrule/enable",
    method: 'get',
    params: data,
  });
}

export function diableRiskPoint(data) {
  return request_risk({
    url: "/riskbonusrule/diable",
    method: 'get',
    params: data,
  });
}

export function getRiskPointRule(data) {
  return request_risk({
    url: "/riskbonusrule/get",
    method: 'get',
    params: data,
  });
}

export function getCategory(data) {
  return request_risk({
    url: "/category/simple/top/list",
    method: 'get',
    params: data,
  });
}

export function getShopList(data) {
  return request_risk({
    url: "/shop/listlevel",
    method: 'get',
    params: data,
  });
}

export function getProjects(data) {
  return request_risk({
    url: "/project/simplelist",
    method: 'get',
    params: data,
  });
}

//下载模版
export function downTemplate({ type }) {
  let baseURL= process.env.NODE_ENV == "development" ? 
          config.baseApiRisk : 
          window.MallcooApi.riskapi;


  let url = `${baseURL}/download/template?type=${type}`;

  location.href = url;
}
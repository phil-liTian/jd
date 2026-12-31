import { request } from "@/utils/request";

//查询用户资料字段配置列表
export function getFieldSettingList(params) {
    return request({
      url: "/userinfo/fieldsetting/list",
      params,
      method: "get",
    });
}

//更新
export function batchUpdateFieldSetting(data) {
  return request({
    url: "/userinfo/fieldsetting/batchupdate",
    data,
  });
}

//删除
export function deleteFieldSetting(id) {
  return request({
    url: "/userinfo/fieldsetting/delete/" + id,
    method: "post",
  });
}
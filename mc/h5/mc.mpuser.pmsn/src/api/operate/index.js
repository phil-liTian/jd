import { request } from "@/utils/request";

// 查询运营用户及其当前管理的商场
export function getOperatorUserApi(data) {
  return request({
    url: "mallBatch/user",
    method: "post",
    data,
  });
}

// 查询可分配商场（全部正常状态商场）
export function getAllMallApi() {
  return request({
    url: "mallBatch/allMall",
    method: "post",
  });
}

// 导入商场Excel（服务端解析，返回校验结果）
export function importMallApi(data) {
  return request({
    url: "mallBatch/importMall",
    method: "post",
    data,
    headers: { "Content-Type": "multipart/form-data" },
  });
}

// 保存运营用户的管理商场（全量覆盖）
export function saveMallsApi(data) {
  return request({
    url: "mallBatch/save",
    method: "post",
    data,
  });
}

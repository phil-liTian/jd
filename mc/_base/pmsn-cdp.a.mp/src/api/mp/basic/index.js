import { request_mp } from "@/utils/request";

// 根据code查询基础数据字典
export function getBasicListByCode(data) {
  return request_mp({
    url: "/api/home/basicData/getList/byCode",
    method: "post",
    data
  });
}

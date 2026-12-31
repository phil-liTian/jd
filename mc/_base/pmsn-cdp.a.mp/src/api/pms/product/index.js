import { request_pms } from "@/utils/request";

// 产品下拉列表
export function getProductBriList(data) {
    return request_pms({
      url: "/api/pms/product/getBirList",
      method:"post",
      data
    });
  }
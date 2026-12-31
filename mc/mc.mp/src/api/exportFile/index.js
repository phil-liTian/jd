import { request } from "@/utils/request";

// 查询下载列表
export function getExportFileList(data) {
  return request({
    url: "/export/getExportFileList",
    method: "post",
    data
  });
}

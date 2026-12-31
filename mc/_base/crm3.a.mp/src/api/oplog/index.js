import { request } from "@/utils/request";

// 获取操作日志列表
export function getOpLogs(data) {
    return request({
      url: "/oplog/pagelist",
      data,
      method: "post",
    });
}

// 获取操作日志详情
export function getOpLogDetail(data) {
    return request({
      url: "/oplog/detail",
      data,
      method: "get",
    });
}

// 查询指定的日志详情及前一条日志详情
export function getDefaultDiff(data) {
    return request({
      url: "/oplog/diff/default",
      data,
      method: "post",
    });
}
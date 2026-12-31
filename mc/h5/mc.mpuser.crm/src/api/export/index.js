import { request } from "@/utils/request";

// 获取导出任务列表
export function getExportTaskList(data) {
  return request({
    url: "/exporttask/page",
    data,
  });
}
// 获取集团列表
export function getAllGroups(params) {
  return request({
    url: "/organize/all",
    params,
    method: "get",
  });
}
// 查询所有项目
export function getAllProjects(params) {
  return request({
    url: "/project/baselist/bygroup",
    params,
    method: "get",
  });
}
// 查询任务详情项目
export function getExportTaskDetail(params) {
  return request({
    url: "/exporttask/detail",
    params,
    method: "get",
  });
}

// 下载
export function downloadExport(taskId) {
  window.open(
    `${process.env.VUE_APP_BASE_API}/crmdownload3/export?taskId=${taskId}`
  );
}

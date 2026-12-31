import { request } from "@/utils/request";

/** 测试URI指定数据库的连接。 */
export function testConnection(data) {
  return request({ url: "/dataMaintenance/testConnection", data });
}

/** 查询当前数据库集合。 */
export function listCollections(data) {
  return request({ url: "/dataMaintenance/listCollections", data });
}

/** 获取集合采样字段。 */
export function listFields(data) {
  return request({ url: "/dataMaintenance/listFields", data });
}

/** 只读预览条件和更新结果。 */
export function preview(data) {
  return request({ url: "/dataMaintenance/preview", data });
}

/** 按预览配置创建任务。 */
export function createTask(data) {
  return request({ url: "/dataMaintenance/createTask", data });
}

/** 受理启动或恢复任务。 */
export function start(data) {
  return request({ url: "/dataMaintenance/start", data });
}

/** 请求批次边界暂停。 */
export function pause(data) {
  return request({ url: "/dataMaintenance/pause", data });
}

/** 查询任务配置和进度。 */
export function getTask(data) {
  return request({ url: "/dataMaintenance/getTask", data });
}

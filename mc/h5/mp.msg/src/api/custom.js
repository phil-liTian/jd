import { request } from "@/utils/request";
const appsrc = "/api/msg2";

export function getRemindSendPageList(data, url = 'getRemindSendPageList') {
  return request({
    url: appsrc + "/CustomerBatch/" + url,
    data
  });
}

export function remindSend(data, url = 'remindSend') {
  return request({
    url: appsrc + "/CustomerBatch/" + url,
    data
  });
}

export function getTaskList(data, url) {
  return request({
    url: appsrc + "/CustomerBatch/" + url,
    data
  });
}

//删除任务
export function deleteTask(data, url) {
  return request({
    url: appsrc + "/CustomerBatch/" + url,
    data
  });
}

//保存主动推送任务
export function saveTask(data, url = 'saveTask') {
  return request({
    url: appsrc + "/CustomerBatch/" + url,
    data
  });
}

//获取主动配置详情
export function getTaskDetail(data, url = 'getTaskDetail') {
  return request({
    url: appsrc + "/CustomerBatch/" + url,
    data
  });
}
import request from '@/utils/request'

// 拜访任务分页列表
export function getJobPagerList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/visit/job/getPagerList',
    data,
  })
}
// 下发任务
export function jobDistribute(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/visit/job/distribute',
    data,
  })
}
// 查询一条拜访任务
export function jobGet(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/visit/job/get',
    data,
  })
}
// 保存拜访任务
export function jobSave(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/visit/job/save',
    data,
  })
}
// 查询一条自主拜访任务
export function jobGetOwnJob(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/visit/job/getOwnJob',
    data,
  })
}
// 查询自主拜访任务记录
export function jobGetOwnJobList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/visit/job/getOwnJobList',
    data,
  })
}
// 删除拜访任务
export function jobDelete(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/visit/job/delete',
    data,
  })
}
// 查看执行情况
export function jobGetExecuteList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/visit/job/getExecuteList',
    data,
  })
}
// 查看未拜访客户清单
export function jobGetUnVisitList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/visit/job/getUnVisitList',
    data,
  })
}
// 挖掘问题列表
export function questionList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/visit/question/list',
    data,
  })
}
// 处理挖掘问题
export function questionDo(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/visit/question/do',
    data,
  })
}

// 拜访记录分页列表
export function getNotePagerList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/visit/note/getPagerList',
    data,
  })
}

// 查看拜访记录详情
export function noteGet(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/visit/note/get',
    data,
  })
}

// 更换拜访人
export function noteChangeVisitUser(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/visit/note/changeVisitUser',
    data,
  })
}

// 保存拜访记录
export function noteSave(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/visit/note/save',
    data,
  })
}

// 项目项目看板客户拜访信息
export function noteGetMallVisitList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/visit/note/getMallVisitList',
    data,
  })
}

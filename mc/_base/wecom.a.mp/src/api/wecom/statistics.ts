import request from '@/utils/request'
const api = '/api/enterprisewx'

// 获取指定日期任务集合
export function getCorpJobListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpJob/today/list',
    data,
  })
}


// 获取活动日历
export function getActivityCalendarApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpActivity/getActivityCalendar',
    data,
  })
}

// 获取数据面板
export function getStatisticsDataApi(data: any): Promise<unknown> {
  return request({
    url: api + '/dataOverview/getCountByDate',
    data,
  })
}


import request from '@/utils/request'
import qs from 'qs'
import config from '@/utils/config'
const api = '/api/marketing'
const tuanapi = '/api'

/**
 * @Author: fdb
 * @Date: 2021-11-04 18:01:07
 * @Desc: 周期性团购保存
 */
export function cycleInfoGoodsSave(data: object): Promise<unknown> {
  return request({
    url: api + '/activityInfo/cycleInfoGoodsSave',
    data,
  })
}

/**
 * @Author: fdb
 * @Date: 2021-11-04 18:05:07
 * @Desc: 获取周期性团购详情
 */
export function getCycleActivityInfoDetailDto(data: object): Promise<unknown> {
  return request({
    url: api + '/activityInfo/getCycleActivityInfoDetailDto',
    data,
  })
}

/**
 * @Author: fdb
 * @Date: 2021-12-10 16:12:22
 * @Desc: 已参加过活动的商品
 */
export function activityGoodsCheckList(data: object): Promise<unknown> {
  return request({
    url: api + '/activityGoods/activityGoodsCheckList',
    data,
  })
}

/**
 * @Author: fdb
 * @Date: 2021-12-10 16:11:44
 * @Desc: 获取活动详情页的参与活动商品
 */
export function getGoodsList(data: object): Promise<unknown> {
  return request({
    // headers: { 'Content-Type': 'application/x-www-form-urlencoded; charset=UTF-8' },
    baseURL: config.tuanApiBase,
    url: '/TuanApi/GetTuanListByIds',
    data: data,
    // data: qs.stringify(data),
  })
}
/**
 * @Author: fdb
 * @Date: 2021-09-27 17:14:05
 * @Desc: 获取活动规则
 */
export function getActivityRules(): Promise<unknown> {
  return request({
    url: api + '/activityInfo/getActivityRules',
  })
}

/**
 * @Author: fdb
 * @Date: 2021-09-27 17:14:40
 * @Desc: 获取活动列表
 */
export function getActivityInfoList(data: object): Promise<unknown> {
  return request({
    url: api + '/activityInfo/getActivityInfoList',
    data,
  })
}

/**
 * @Author: fdb
 * @Date: 2021-09-30 16:46:12
 * @Desc: 保存活动详情
 */
export function rightsInterestsGoodsSave(data: object): Promise<unknown> {
  return request({
    url: api + '/activityInfo/rightsInterestsGoodsSave',
    data,
  })
}

/**
 * @Author: fdb
 * @Date: 2021-09-30 16:46:12
 * @Desc: 获取活动详情
 */
export function getActivityInfoDetailDto(data: object): Promise<unknown> {
  return request({
    url: api + '/activityInfo/getActivityInfoDetailDto',
    data,
  })
}

/**
 * @Author: fdb
 * @Date: 2021-09-27 19:17:32
 * @Desc: 修改上线、下线、删除状态
 */
export function activityInfoStatusUpdate(data: object): Promise<unknown> {
  return request({
    url: api + '/activityInfo/activityInfoStatusUpdate',
    data,
  })
}

/**
 * @Author: fdb
 * @Date: 2021-12-10 16:10:57
 * @Desc: 选择商品列表弹框里的分类
 */
export function getCategory(data: object): Promise<unknown> {
  return request({
    url: tuanapi + '/mp/Sysfunction/GetSysfuncCategoryList',
    data,
  })
}

/**
 * @Author: fdb
 * @Date: 2021-12-10 16:11:15
 * @Desc: 选择商品弹框里的商品列表
 */
export function getDetail(data: object): Promise<unknown> {
  return request({
    url: tuanapi + '/mp/Sysfunction/SysfunctionList',
    data,
  })
}

//获取全量限购详情
export function getQuotaActivityInfoDetailDto(data: object): Promise<unknown> {
  return request({
    url: api + '/activityInfo/getQuotaActivityInfoDetailDto',
    data,
  })
}

/**
 * @Author: fdb
 * @Date: 2021-04-11 21:23:07
 * @Desc: 全量限保存
 */
export function quotaInfoGoodsSave(data: object): Promise<unknown> {
  return request({
    url: api + '/activityInfo/quotaInfoGoodsSave',
    data,
  })
}
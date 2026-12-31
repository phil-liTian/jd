import request from '@/utils/request'
import type { PagerResult, BizResult as BizResultObject,PagerParams } from './types';
import { hbciapi as api } from './config'
/**
 * @description 创建/保存路况请求类
 * @interface CreateSaveRealTimeTrafficRequest
 * @property {number} [id] - ID
 * @property {number} type - 类型：1：高速；2：收费站；3：服务区
 * @property {number} roadConditionType - 路况类型：1：事故；2：管制；3：养护；4：其它；5：正常；6：关闭
 * @property {string} [expresswayCode] - 高速公路编号
 * @property {string} [expresswayName] - 高速公路名称
 * @property {string} [expresswaySection] - 高速路段
 * @property {string} [destination] - 高速类型的方向
 * @property {string} [cityName] - 所属城市
 * @property {string} [cityCode] - 所属城市编码
 * @property {string} [serviceAreaCode] - 收费站编号/服务区编号
 * @property {string} [serviceAreaName] - 收费站名称/服务区名称
 * @property {number} [direction] - 方向类型：1：出口；2：入口；3：出入口
 * @property {string} [roadConditionDetails] - 路况详情
 * @property {number} [releaseStatus] - 发布状态：1：已上线；2：已下线
 * @property {string} [maintainTime] - 养护时段
 * @property {number} MallID - 商场ID
 */
interface CreateSaveRealTimeTrafficRequest {
  id?: number;
  type: number;
  roadConditionType: number | string;
  expresswayCode?: string| number;
  expresswayName?: string;
  expresswaySection?: string| number;
  destination?: string| number;
  cityName?: string;
  cityCode?: string;
  serviceAreaCode?: string;
  serviceAreaName?: string;
  direction?: number | string;
  roadConditionDetails?: string;
  releaseStatus?: number;
  maintainTime?: string;
}


/**
 * @description 查询路况信息列表请求类
 * @interface RealTimeTrafficRequest
 * @property {number} [lastId] - 上一次所在页的最后一条数据id
 * @property {number} prePageIndex - 上一次的页索引，可以与当前页索引相同
 * @property {number} pageIndex - 页索引，从1开始
 * @property {number} pageSize - 每页数量，最小为1
 * @property {boolean} usePage - 是否使用分页,默认使用
 * @property {number} [type] - 类型(1：高速,2：收费站,3：服务区)
 * @property {string} [expresswayName] - 高速公路名称
 * @property {string} [name] - 收费站名称/服务区名称
 * @property {number} [roadConditionType] - 路况类型(1：事故,2：管制,3：养护,4：其它,5：正常,6：关闭)
 * @property {number} [releaseStatus] - 发布状态( 1：已上线, 2:已下线)
 * @property {number} [MallID] - 商场ID
 */
export interface RealTimeTrafficRequest  {
  type?: number;
  expresswayName?: string;
  name?: string;
  roadConditionType?: string | number;
  releaseStatus?: string | number;
} 

/**
 * @description 路况信息维护返回类
 * @interface RealTimeTrafficDto
 * @property {number} id - id
 * @property {string} createTime - 创建时间
 * @property {string} creator - 创建人
 * @property {number} creatorId - 创建人Id
 * @property {boolean} del - 是否删除
 * @property {string} destination - 高速类型的方向
 * @property {number | null} direction - 方向类型：1：出口；2：入口；3：出入口
 * @property {string} expresswayCode - 高速公路编号
 * @property {string} expresswayName - 高速公路名称
 * @property {string} expresswaySection - 高速路段
 * @property {number | null} maintainTimeEnd - 养护结束时间
 * @property {number | null} maintainTimeStart - 养护开始时间
 * @property {string} realTimeTrafficNo - 编号
 * @property {number} releaseStatus - 发布状态( 1:已上线,2：已下线)
 * @property {string} roadConditionDetails - 路况详情
 * @property {number} roadConditionType - 路况类型（1：事故，2：管制，3：养护，4：其它，5：正常，6：关闭）
 * @property {string} serviceAreaCode - 收费站编号/服务区编号
 * @property {string} serviceAreaName - 收费站名称/服务区名称
 * @property {number} type - 类型（1：高速，2：收费站，3：服务区）
 * @property {string} updateTime - 更新时间
 * @property {string | null} updator - 更新人
 * @property {number} updatorId - 更新人Id
 */
export interface RealTimeTrafficDto {
  id: number;
  createTime: string;
  creator: string;
  creatorId: number;
  del: boolean;
  destination: string;
  direction: number | null;
  expresswayCode: string;
  expresswayName: string;
  expresswaySection: string;
  maintainTimeEnd: number | null;
  maintainTimeStart: number | null;
  realTimeTrafficNo: string;
  releaseStatus: number;
  roadConditionDetails: string;
  roadConditionType: number;
  serviceAreaCode: string;
  serviceAreaName: string;
  type: number;
  updateTime: string;
  updator: string | null;
  updatorId: number;
}

/**
 * @description 新建/保存路况信息 (YApi ID: 60295)
 * @function saveSaveRealTimeTraffic
 * @param {CreateSaveRealTimeTrafficRequest} data - 请求数据
 * @returns {Promise<BizResultObject>} 返回结果
 */
export function saveSaveRealTimeTraffic (data: CreateSaveRealTimeTrafficRequest): Promise<BizResultObject<unknown>>{
  return request({
    url: `${api}/realTimeTraffic/saveSaveRealTimeTraffic`,
    method: 'POST',
    data,
  })
}

/**
 * @description 路况信息维护 (YApi ID: 60298)
 * @function getRealTimeTrafficPageList
 * @param {RealTimeTrafficRequest} data - 请求数据
 * @returns {Promise<BizResultObject<PagerRealTimeTrafficDto>>} 返回结果
 */
export function getRealTimeTrafficPageList (data: RealTimeTrafficRequest & PagerParams): Promise<PagerResult<RealTimeTrafficDto>> {
  return request({
    url: `${api}/realTimeTraffic/getRealTimeTrafficPageList`,
    method: 'POST',
    data,
  })
}

/**
 * @description 路况发布状态请求类
 * @interface TrafficStatusRequest
 * @property {number} [id] - ID
 * @property {number} trafficStatus - 路况发布状态：1:已上线；2:已下线
 * @property {number} [MallID] - 商场ID
 */
interface TrafficStatusRequest {
  id?: number;
  trafficStatus: number;
}

/**
 * @description 修改路况状态 (YApi ID: 60304)
 * @function changeTrafficStatus
 * @param {TrafficStatusRequest} data - 请求数据
 * @returns {Promise<BizResultObject<boolean>>} 返回结果
 */
export function changeTrafficStatus (data: TrafficStatusRequest): Promise<BizResultObject<boolean>> {
  return request({
    url: `${api}/realTimeTraffic/changeTrafficStatus`,
    method: 'POST',
    data,
  })
}

/**
 * @description 路况删除状态请求类
 * @interface TrafficDeleteStatusRequest
 * @property {number} [id] - ID
 * @property {number} trafficDeleteStatus - 路况删除状态：-1:删除
 * @property {number} [MallID] - 商场ID
 */
interface TrafficDeleteStatusRequest {
  id?: number;
  trafficDeleteStatus: number;
}

/**
 * @description 删除路况信息 (YApi ID: 60301)
 * @function deleteRealTimeTraffic
 * @param {TrafficDeleteStatusRequest} data - 请求数据
 * @returns {Promise<BizResultObject<boolean>>} 返回结果
 */
export function deleteRealTimeTraffic (data: TrafficDeleteStatusRequest): Promise<BizResultObject<boolean>> {
  return request({
    url: `${api}/realTimeTraffic/deleteRealTimeTraffic`,
    method: 'POST',
    data,
  })
}

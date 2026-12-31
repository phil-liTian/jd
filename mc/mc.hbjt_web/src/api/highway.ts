import request from '@/utils/request'
import type { BizResult, PagerResult ,PagerParams} from './types/index'
import type { HighwayInfoDTO, HighwayDTO, CreateSaveHighwayRequest, CreateSaveHighwayResponse } from './types/highway'
import { hbciapi as api } from './config'

/**
 * 导入高速信息
 * @id 60307
 * @description 用于导入高速信息的接口
 */
export function importHighwayInfo (data: { file: File }) {
  return request<BizResult<boolean>>({
    url: `${api}/highway/importHighwayInfo`,
    method: 'post',
    data,
    headers: {
      'Content-Type': 'multipart/form-data'
    }
  })
}

export interface GetHighwayPageParams {
  highwayKey?: string | string
  highwayClassification?: number | string
  status?: number| string
}
/**
 * 分页查询高速列表
 * @id 60310
 * @description 用于获取分页的高速列表信息
 */
export function getHighwayPage (data: PagerParams &GetHighwayPageParams) {
  return request<PagerResult<HighwayInfoDTO>>({
    url: `${api}/highway/getHighwayPage`,
    method: 'post',
    data
  })
}


/**
 * 获取全部高速
 * @id 60313
 * @description 用于获取所有高速信息的列表
 */
export function getHighwayList (data: { highwayKey?: string }) {
  return request<BizResult<HighwayDTO[]>>({
    url: `${api}/highway/getHighwayList`,
    method: 'post',
    data,
    extraData : {showLoading : false}
  })
}

/**
 * 查询高速详情
 * @id 60316
 * @description 用于获取单个高速的详细信息
 */
export function getHighwayDetail (data: { id: number }) {
  return request<BizResult<HighwayInfoDTO>>({
    url: `${api}/highway/getHighwayDetail`,
    method: 'post',
    data
  })
}

/**
 * 新建/保存高速
 * @id 60319
 * @description 用于创建新的高速信息或更新现有高速信息
 */
export function createSaveHighway (data: CreateSaveHighwayRequest) {
  return request<BizResult<CreateSaveHighwayResponse>>({
    url: `${api}/highway/createSave`,
    method: 'post',
    data
  })
}

/**
 * 修改高速状态
 * @id 60322
 * @description 用于修改高速的状态（开启、关闭或删除）
 */
export function changeHighwayStatus (data: { id: number; status: number }) {
  return request<BizResult<boolean>>({
    url: `${api}/highway/changeHighwayStatus`,
    method: 'post',
    data
  })
}

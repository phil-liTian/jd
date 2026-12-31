import request from '@/utils/request'

// common start
/**
 * 查询商户信息
 * @param data
 * @returns
 */
export function shopDataList(data: any): Promise<unknown> {
  return request({
    url: `/api/paas-custom/service/shopDataList`,
    data,
    extraData:{showLoading:false}
  })
}
// common end


/**
 * 查询券规则信息
 * @param data
 * @returns
 */
export function couponRuleDataList(data: any): Promise<unknown> {
  return request({
    url: `/api/paas-custom/service/couponRuleDataList`,
    data,
    extraData:{showLoading:false}
  })
}

/**
 * 根据编码获取基础数据列表
 * @param data { code: string }
 * @returns
 */
export function basicDataListByCode(data: any): Promise<unknown> {
  return request({
    url: `/api/paas-custom/service/basicDataListByCode`,
    data,
    extraData:{showLoading:false}
  })
}


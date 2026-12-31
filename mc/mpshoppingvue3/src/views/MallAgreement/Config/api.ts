import request from '@/utils/request'

/**
 * 获取商户协议信息
 * GET /api/shopping/MallAgreement/GetInfo
 * @param data - { mallId }
 * @returns Promise
 */
export function getMallAgreementInfoAPI(data: { mallId: number }): Promise<unknown> {
  return request({
    url: '/api/shopping/MallAgreement/GetInfo',
    method: 'get',
    params: data,
  })
}

/**
 * 保存商户协议
 * POST /api/shopping/MallAgreement/Save
 * @param data - MallAgreement 对象
 * @param mallID - 商场ID
 * @returns Promise
 */
export function saveMallAgreementAPI(data: any, mallID: number): Promise<unknown> {
  return request({
    url: `/api/shopping/MallAgreement/Save?mallID=${mallID}`,
    method: 'post',
    data:{...data,mallID},
  })
}
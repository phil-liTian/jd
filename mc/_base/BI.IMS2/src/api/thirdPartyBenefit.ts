import request from '@/utils/request'

// 新增、编辑第三方权益配置
export function saveBenefit(data: any) {
  return request({
    url: '/api/ims/thirdPartyBenefit/saveBenefit',
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}

// 更新权益配置状态
export function updateStatus(data: any) {
  return request({
    url: '/api/ims/thirdPartyBenefit/updateStatus',
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}

// 查询所有第三方权益配置
export function getBenefitList(data: any) {
  return request({
    url: '/api/ims/thirdPartyBenefit/getBenefitList',
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}

// 删除第三方权益配置
export function deleteBenefit(data: any) {
  return request({
    url: '/api/ims/thirdPartyBenefit/deleteBenefit',
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}

// 查询单个权益配置详情
export function getBenefit(data: any) {
  return request({
    url: '/api/ims/thirdPartyBenefit/getBenefit',
    method: 'post',
    data,
  })
}

// 查询单个权益配置详情
export function getBenefitByCode(data: any) {
  return request({
    url: '/api/ims/thirdPartyBenefit/getBenefitByCode',
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}

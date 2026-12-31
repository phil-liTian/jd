import request_auth from '@/utils/request_auth'
const api = '/api/gift/'
export function getPreferentialList(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'Preferential/GetPreferentialList',
    data,
  })
}


export function setDiscountSet(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'Preferential/SetDiscountSet',
    data,
  })
}

export function couponDeduction(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'Preferential/CouponDeduction',
    data,
  })
}

export function editCouponRightsSet(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'Preferential/EditCouponRightsSet',
    data,
  })
}
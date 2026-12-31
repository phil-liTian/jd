import request2 from '@/utils/request2'

export function getMarkorderInfoList(data: any) {
  return request2({
    url: '/mc/markDiscernOrder/getList',
    data,
  })
}
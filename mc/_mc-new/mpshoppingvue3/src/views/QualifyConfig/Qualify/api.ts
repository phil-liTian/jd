import request from '@/utils/request'

/**
 * 获取资质配置
 */
export function getQualifyConfig(data: { mallID: number; shopID: number }): Promise<{
  Code: number
  Data: {
    IsOpen: boolean
    Desc: string
  }
  Message: string
}> {
  return request({
    url: '/api/shopping/QualifyConfig/GetQualify',
    method: 'post',
    data,
  })
}

/**
 * 保存资质配置
 */
export function saveQualifyConfig(data: {
  mallID: number
  shopID: number
  IsOpen: boolean
  Desc: string
}): Promise<{
  Code: number
  Message: string
}> {
  return request({
    url: '/api/shopping/QualifyConfig/SaveQualify',
    method: 'post',
    params: { mallID: data.mallID },
    data,
  })
}
import request from '@/utils/request'

// pos start
/**
 * 学生认证记录列表
 * @param data
 * @returns
 */
export function verifyRecordList(data: any): Promise<unknown> {
  return request({
    url: `/api/paas-custom/student/verifyRecordList`,
    data,
  })
}

/**
 * 认证
 * @param data
 * @returns
 */
export function verify(data: any): Promise<unknown> {
  return request({
    url: `/api/paas-custom/student/verify`,
    data,
  })
}

/**
 * 认证校验
 * @param data
 * @returns
 */
export function verifyCheck(data: any): Promise<unknown> {
  return request({
    url: `/api/paas-custom/student/verifyCheck`,
    data,
  })
}

/**
 * 删除认证
 * @param data
 * @returns
 */
export function deleteVerify(data: any): Promise<unknown> {
  return request({
    url: `/api/paas-custom/student/deleteVerify`,
    data,
  })
}

/**
 * 批量认证
 * @param data
 * @returns
 */
export function batchVerify(data: any): Promise<unknown> {
  return request({
    url: `/api/paas-custom/student/batchVerify`,
    data,
  })
}

/**
 * 认证导出
 * @param data
 * @returns
 */
export function verifyExport(data: any): Promise<unknown> {
  return request({
    url: `/api/paas-custom/student/verifyExport`,
    data,
  })
}

/**
 * 学生认证页面配置
 * @param data
 * @returns
 */
export function verifyConfig(data: any): Promise<unknown> {
  return request({
    url: `/api/paas-custom/student/verifyConfig`,
    data,
  })
}

/**
 * 学生认证页面保存
 * @param data
 * @returns
 */
export function verifyConfigSave(data: any): Promise<unknown> {
  return request({
    url: `/api/paas-custom/student/verifyConfigSave`,
    data,
  })
}

import request from '@/utils/request'

const api = '/api/clyconfig'

/**
 * 适用范围主数据下拉接口（数据为用户中心同步镜像，只读）
 */

/** 集团列表 */
export const getScopeGroupList = () => {
  return request({
    url: api + '/group/list',
    method: 'post',
    data: {}
  })
}

/** 项目组列表 */
export const getScopeProjectGroupList = () => {
  return request({
    url: api + '/projectGroup/list',
    method: 'post',
    data: {}
  })
}

/** 业务项目列表 */
export const getScopeProjectList = () => {
  return request({
    url: api + '/project/list',
    method: 'post',
    data: {}
  })
}

/** 业务池列表（仅基准版有数据） */
export const getScopeBusinessPoolList = () => {
  return request({
    url: api + '/businessPool/list',
    method: 'post',
    data: {}
  })
}

/** 部署形态查询（页面功能开关由后端统一下发；基准版返回 deployEdition=base） */
export const getDeployEdition = () => {
  return request({
    url: api + '/envConfig/info',
    method: 'post',
    data: {},
    showLoading: false
  })
}

/** 查询项目组覆盖的项目清单（范围预览用） */
export const listScopeProjectsOfGroup = (projectGroupId: string | number) => {
  return request({
    url: api + '/projectGroup/listProject',
    method: 'post',
    data: { projectGroupId: Number(projectGroupId) }
  })
}

/** 查询业务池覆盖的项目清单（范围预览用，仅基准版有数据） */
export const listScopeProjectsOfPool = (businessPoolId: string | number) => {
  return request({
    url: api + '/businessPool/listProject',
    method: 'post',
    data: { businessPoolId: Number(businessPoolId) }
  })
}

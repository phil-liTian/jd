import request from '@/utils/request'
const api = '/api/org-cdp'
const orgapi = '/api/org-cdp/v1'

/**
 * @Author: fdb
 * @Date: 2022-05-19 18:14:08
 * @Desc: 获取项目列表
 */
export function getList(data: object): Promise<unknown> {
  return request({
    // url: api + '/project/list/page',
    url: orgapi + '/project/list/page',
    data,
  })
}

/**
 * @Author: fdb
 * @Date: 2022-05-19 21:03:47
 * @Desc: 获取城市
 */
export function getCityList(params: { depth: number }): Promise<unknown> {
  return request({
    method: 'get',
    url: api + '/regions/list/bydepth',
    params,
  })
}

/**
 * @Author:  fdb
 * @Date: 2022-05-20 11:23:07
 * @Desc: 获取项目类型
 * @Param:{[type]} a [description]
 */
export function getProjectType(): Promise<unknown> {
  return request({
    url: api + '/get/typelist',
  })
}

/**
 * @Author:  fdb
 * @Date: 2022-05-26 15:33:32
 * @Desc: 更新项目状态
 */
export function updateStatus(params: object): Promise<unknown> {
  return request({
    url: orgapi + '/project/update/status',
    params,
  })
}

/**
 * @Author:  fdb
 * @Date: 2022-05-26 15:34:54
 * @Desc: 新增项目
 * @Param:{[type]}
 */
export function addProject(data: object): Promise<unknown> {
  return request({
    url: orgapi + '/project/insert',
    data,
  })
}

/**
 * @Author:  fdb
 * @Date: 2022-05-30 21:27:54
 * @Desc: 获取项目详细信息
 */
export function getProject(params: { id: number }): Promise<unknown> {
  return request({
    method: 'get',
    url: orgapi + '/project/get',
    params,
  })
}

/**
 * @Author:  fdb
 * @Date: 2022-05-30 21:12:41
 * @Desc: 更新项目
 * @Param:{[type]}
 */
export function updateProject(data: object): Promise<unknown> {
  return request({
    url: orgapi + '/project/update/base',
    data,
  })
}

/**
 * @Author:  fdb
 * @Date: 2022-05-26 16:48:52
 * @Desc: 获取省市区
 * @Param:{[number]} parentId 父节点id
 */
export function getRegions(data: { parentId: number | string }): Promise<unknown> {
  return request({
    url: '/api/pms/service/getRegionListByParent',
    data,
    method: 'post',
  })
}

/**
 * @Author:  fdb
 * @Date: 2022-05-30 10:30:39
 * @Desc: 获取基础数据
 */
export function getBaseData(data: { code: number }): Promise<unknown> {
  return request({
    url: api + '/basic/data/get',
    data,
  })
}

/**
 * @Author: liyangyang83
 * @Desc: 根据编码获取基础数据字典（如：项目业态）
 */
export function getBasicDataByCode(data: { code: number }): Promise<unknown> {
  return request({
    url: '/api/home/basicData/getList/byCode',
    data,
  })
}

/**
 * @Author:  fdb
 * @Date: 2022-05-30 14:25:14
 * @Desc: 获取所属集团下拉数据
 */
export function getOrganizeAll(): Promise<unknown> {
  return request({
    method: 'get',
    url: api + '/organize/list/all',
  })
}

/**
 * @Author:  xm
 * @Desc: 根据项目ID查询用户协议配置
 */
export function getConfig(params: { projectId: number }): Promise<unknown> {
  return request({
    method: 'get',
    url: api + '/useragreement/config/get',
    params,
  })
}

/**
 * @Author:  xm
 * @Desc: 查询用户协议指定版本设置
 */
export function getVersion(params: { versionId: number }): Promise<unknown> {
  return request({
    method: 'get',
    url: api + '/useragreement/version/get',
    params,
  })
}

/**
 * @Author:  xm
 * @Desc: 分页查询用户协议历史版本
 */
export function getVersionList(data: object): Promise<unknown> {
  return request({
    url: api + '/useragreement/version/list/page',
    data,
  })
}
/**
 * @Author:  xm
 * @Desc: 新增协议版本
 */
export function saveVersion(data: object): Promise<unknown> {
  return request({
    url: api + '/useragreement/version/save',
    data,
  })
}

/**
 * @Author:  xm
 * @Desc: 分页查询授权记录
 */
export function getAuthorizationrecord(data: object): Promise<unknown> {
  return request({
    url: api + '/useragreement/authorizationrecord/list/page',
    data,
  })
}

/**
 * @Author:  xm
 * @Desc: 新增协议版本
 */
export function saveConfig(data: object): Promise<unknown> {
  return request({
    url: api + '/useragreement/config/save',
    data,
  })
}

/**
 * @Author: fdb
 * @Date: 2022-06-10 15:26:41
 * @Desc: 获取国际区号
 */
export function getInternationalMobile(): Promise<unknown> {
  return request({
    url: '/basic/data/international/mobile/code',
  })
}

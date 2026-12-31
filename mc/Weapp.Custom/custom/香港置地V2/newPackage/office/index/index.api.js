import { requestContent } from '../../apartment/Index/index.api'
import { isContentId } from './index.util'

export { getNearbyList } from '../../apartment/Index/index.api'

// 复用公寓模块的环境域名、签名请求与 m / d.bizCode 校验
export function getOfficeList () {
  return requestContent('office', 'getList')
}

export function getOfficeDetail (id) {
  if (!isContentId(id)) return Promise.reject(new Error('办公项目 ID 无效'))
  return requestContent('office', 'getDetail', id)
}

// C-11：商场公开全量列表，仅提交 mallId
export function getBuildingList () {
  return requestContent('officeBuilding', 'getList')
}

export function getBuildingDetail (id) {
  if (!isContentId(id)) return Promise.reject(new Error('写字楼栋 ID 无效'))
  return requestContent('officeBuilding', 'getDetail', id)
}

import request from '@/utils/request'
import qs from 'qs'
import { 
  memberCategoryListInfo, 
  memberConfiguresUpdateBizStatus,
  memberConfiguresUpdateSortNo,
  memberCards
} from '@/typedec/member'
const api = '/api/memberight'
// const api_ims = process.env.NODE_ENV === 'development' ? '/api_ims' : process.env.VUE_APP_LOCAL_IMS
const api_ims = process.env.VUE_APP_LOCAL_IMS


export function getMemberCategoryPage(data: memberCategoryListInfo): Promise<unknown> {
  return request({
    url: api + '/privilege/category/getPage',
    data,
  })
}

export function updateBizStatus(data: memberConfiguresUpdateBizStatus): Promise<unknown> {
  return request({
    url: api + '/privilege/category/updateBizStatus',
    data,
  })
}

export function savePrivilegeCategory(data: any): Promise<unknown> {
  return request({
    url: api + '/privilege/category/insertOrUpdate',
    data,
  })
}

export function updateSortNo(data: memberConfiguresUpdateSortNo): Promise<unknown> {
  return request({
    url: api + '/privilege/category/updateSortNo',
    data,
  })
}

export function getMemberCategoryList(data: memberCards): Promise<unknown> {
  return request({
    url: api + '/privilege/category/select/list',
    data,
  })
}

// Plus版本API

// 获取权益plus分类分页列表
export function getMemberCategoryPlusPage(data: memberCategoryListInfo): Promise<unknown> {
  return request({
    url: api + '/privilege/categoryplus/getPage',
    data,
  })
}

// 更新权益plus分类状态
export function updateBizStatusPlus(data: memberConfiguresUpdateBizStatus): Promise<unknown> {
  return request({
    url: api + '/privilege/categoryplus/updateBizStatus',
    data,
  })
}

// 保存权益plus分类
export function savePrivilegeCategoryPlus(data: any): Promise<unknown> {
  return request({
    url: api + '/privilege/categoryplus/insertOrUpdate',
    data,
  })
}

// 更新权益plus分类排序
export function updateSortNoPlus(data: memberConfiguresUpdateSortNo): Promise<unknown> {
  return request({
    url: api + '/privilege/categoryplus/updateSortNo',
    data,
  })
}

// 获取权益plus分类列表（选择器用）
export function getMemberCategoryPlusList(data: memberCards): Promise<unknown> {
  return request({
    url: api + '/privilege/categoryplus/select/list',
    data,
  })
}

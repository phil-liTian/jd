import request from '@/utils/request'
const api = '/api/base'
const orgapi = '/api/org-cdp'
import qs from 'qs'

/**
 * @Author:  fdb
 * @Date: 2022-05-31 17:19:40
 * @Desc: 获取商户列表
 */
export function getShopList(data: object): Promise<unknown> {
  return request({
    url: api + '/shop/list/page',
    data,
  })
}

/**
 * @Author:  fdb
 * @Date: 2022-05-31 15:04:40
 * @Desc: 获取业态
 * @Param:{[type]}
 */
export function getCategoryList(data: { projectId: number; code: number } = { projectId: 0, code: 0 }): Promise<unknown> {
  return request({
    url: api + '/category/all/list',
    data,
  })
}

/**
 * @Author:  fdb
 * @Date: 2022-06-01 14:39:51
 * @Desc: 修改权重
 */
export function updateWeight(data: object): Promise<unknown> {
  return request({
    url: api + '/shop/update/weight',
    data,
  })
}

/**
 * @Author:  fdb
 * @Date: 2022-06-01 14:41:50
 * @Desc: 删除商户
 */
export function deleteShop(params: object): Promise<unknown> {
  return request({
    url: api + '/shop/delete',
    params,
  })
}

/**
 * @Author:  fdb
 * @Date: 2022-06-01 19:46:12
 * @Desc:  调整商户状态
 */
export function updateShopStatus(data: object): Promise<unknown> {
  return request({
    url: api + '/shop/update/group/status',
    data,
  })
}

/**
 * @Author:  fdb
 * @Date: 2022-06-01 19:46:12
 * @Desc:  批量冻结商户
 */
export function batchShopStatus(data: object): Promise<unknown> {
  return request({
    url: api + '/shop/batch/update/status',
    data,
  })
}

/**
 * @Author: fdb
 * @Date: 2022-06-06 16:11:20
 * @Desc: 查询标签列表
 */
export function getTagList(data: object): Promise<unknown> {
  return request({
    url: api + '/project/tag/list/page',
    data,
  })
}

/**
 * @Author: fdb
 * @Date: 2022-06-06 17:04:16
 * @Desc: 新增标签
 */
export function addTag(data: object): Promise<unknown> {
  return request({
    url: api + '/project/tag/save',
    data,
  })
}

/**
 * @Author: fdb
 * @Date: 2022-06-06 17:41:21
 * @Desc: 删除标签
 */
export function deleteTag(params: object): Promise<unknown> {
  return request({
    url: api + '/project/tag/delete',
    params,
  })
}

/**
 * @Author: fdb
 * @Date: 2022-06-06 20:45:33
 * @Desc: 获取汉字全拼和首字母拼音
 * @Params: 获取汉字全拼和首字母拼音
 */
export function getPinYin(params: object): Promise<unknown> {
  return request({
    method: 'get',
    url: api + '/pinyin/getcomplex',
    params,
  })
}

/**
 * @Author: fdb
 * @Date: 2022-06-07 10:15:48
 * @Desc:  新增商户
 */
export function saveShop(data: object): Promise<unknown> {
  return request({
    url: api + '/shop/save',
    data,
  })
}

/**
 * @Author: fdb
 * @Date: 2022-06-07 20:08:25
 * @Desc: 获取商户详情
 */
export function getShop(params: object): Promise<unknown> {
  return request({
    method: 'get',
    url: api + '/shop/get',
    params,
  })
}

/**
 * @Author: fdb
 * @Date: 2022-06-07 16:07:37
 * @Desc: 获取标签下拉集合
 */
export function getTagSelect(params: object): Promise<unknown> {
  return request({
    method: 'get',
    url: api + '/project/tag/list/all',
    params,
  })
}

/**
 * @Author: fdb
 * @Date: 2022-06-08 20:28:16
 * @Desc:  新增或更新商户分享配置
 */
export function saveShare(data: object): Promise<unknown> {
  return request({
    url: api + '/shop/share/save',
    data,
  })
}

/**
 * @Author: fdb
 * @Date: 2022-06-09 11:06:18
 * @Desc: 获取商户分享配置
 */
export function getShare(params: object): Promise<unknown> {
  return request({
    method: 'get',
    url: api + '/shop/share/get',
    params,
  })
}

export function getShops(data: any): Promise<unknown> {
  return request({
    url: api + '/shop/base/list',
    data,
  })
}

export function getDevs(data: any): Promise<unknown> {
  return request({
    headers: { 'Content-Type': 'application/x-www-form-urlencoded; charset=UTF-8' },
    url: api + '/shop/thirdcode/developer/list',
    data: qs.stringify(data),
  })
}

export function getIdsList(data: any): Promise<unknown> {
  return request({
    url: api + '/shop/thirdcode/list/page',
    data,
  })
}

export function setThirdId(data: any): Promise<unknown> {
  return request({
    url: api + '/shop/thirdcode/save',
    data,
  })
}

export function deleteThirdId(data: any): Promise<unknown> {
  return request({
    headers: { 'Content-Type': 'application/x-www-form-urlencoded; charset=UTF-8' },
    url: api + '/shop/thirdcode/delete',
    data: qs.stringify(data),
  })
}

export function getDataList(): Promise<unknown> {
  return request({
    headers: { 'Content-Type': 'application/x-www-form-urlencoded; charset=UTF-8' },
    // url: api + '/basic/data/list',
    url: orgapi + '/basic/data/list',
  })
}

export function getDataTable(data: any): Promise<unknown> {
  return request({
    url: api + '/basic/data/multiple/get',
    data,
  })
}

export function saveBasicData(data: any): Promise<unknown> {
  return request({
    url: api + '/basic/data/save',
    data,
  })
}

export function deleteBasicData(data: any): Promise<unknown> {
  return request({
    headers: { 'Content-Type': 'application/x-www-form-urlencoded; charset=UTF-8' },
    url: api + '/basic/data/delete',
    data: qs.stringify(data),
  })
}

export function getMaxCode(data: any): Promise<unknown> {
  return request({
    method: 'get',
    headers: { 'Content-Type': 'application/x-www-form-urlencoded; charset=UTF-8' },
    url: api + '/basic/data/maxcode/get?parentId=' + data,
  })
}

export function saveDataSort(data: any): Promise<unknown> {
  return request({
    url: api + '/basic/data/sort',
    data,
  })
}

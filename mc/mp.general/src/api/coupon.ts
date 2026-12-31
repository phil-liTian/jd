import request from '@/utils/request'
const api = '/api/jdshop/'

export function getProductListAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'skurule/getSkuRuleList',
    data,
  })
}
//根据 skuid获取详情
export function getSKUDetailsAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'skurule/getSkuRule/byid',
    data,
  })
}
//根据 jdskuid获取详情
export function getJDSKUDetailsAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'skurule/getjdSku/byjdid',
    data,
  })
}
//新增 sku魔板
export function addSKUAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'skurule/update',
    data,
  })
}
//明细列表 list 以及导出
export function getDetailsAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'codeinfo/getCodeInfoList',
    data,
  })
}
export function exPortDetailsAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'codeinfo/exportCode',
    data,
  })
}

/**
 *
 * @param data
 * @returns
 */
//根据 jdskuid获取详情
export function jdimportThirdVCodeAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'skurule/importThirdVCode',
    data,
  })
}

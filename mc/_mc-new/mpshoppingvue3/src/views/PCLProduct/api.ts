import request from '@/utils/request'

const API_BASE = '/api/shopping/ProductChannel'

export function getChannelsAPI(id: number) {
  return request({
    url: `${API_BASE}/GetChannels/${id}`,
    method: 'get',
  })
}

export function batchChange3TPPriceAPI(data: any) {
  return request({
    url: '/PCLProduct/BatchChange3TPPrice',
    method: 'post',
    data,
  })
}

export function getCustomerCategorySearchListAPI(data: any) {
  return request({
    url: '/api/shopping/CustomerCategory/SearchListForPCL',
    method: 'post',
    data,
  })
}

export function findWareGroupsAPI(data: any) {
  return request({
    url: '/api/shopping/PCL/FindWareGroups',
    method: 'post',
    data,
  })
}

export function findSkusByGroupCodeAPI(data: any) {
  return request({
    url: '/api/shopping/PCL/FindSkusByGroupCode',
    method: 'post',
    data,
  })
}

export function saveTaxAPI(data: any) {
  return request({
    url: '/PCLProduct/SaveTax',
    method: 'post',
    data,
  })
}

export function getJDSkuListViewAPI(data: any) {
  return request({
    url: '/PCLProduct/JDSkuListView',
    method: 'post',
    data,
  })
}

export function getProductsListAPI(data: any) {
  return request({
    url: '/PCLProduct/PCL/GetProductList',
    method: 'post',
    data,
  })
}

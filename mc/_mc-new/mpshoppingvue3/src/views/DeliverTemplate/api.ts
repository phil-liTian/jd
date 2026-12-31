import request from '@/utils/request'

const API_BASE = '/api/shopping/DeliverTemplate'

/**
 * POST /api/shopping/DeliverTemplate/GetList
 * 获取运费模板列表
 * @param data - 查询参数
 */
export function DeliverTemplateGetListAPI(data: any) {
  return request({
    url: `${API_BASE}/Search`,
    method: 'post',
    data
  })
}
/**
 * POST /api/shopping/DeliverTemplate/GetList
 * 获取运费模板列表
 * @param data - 查询参数
 */
export function DeliverTemplateGetListPCLAPI(data: any) {
  return request({
    url: `${API_BASE}/SearchForPCL`,
    method: 'post',
    data
  })
}
/**
 * POST /api/shopping/DeliverTemplate/AddUpdate
 * 保存运费模板（新增或编辑）
 * @param data - 运费模板数据
 */
export function DeliverTemplateSaveAPI(data: any) {
  return request({
    url: `${API_BASE}/AddUpdate`,
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/DeliverTemplate/AddUpdateForPCL
 * 保存PCL运费模板（新增或编辑）
 * @param data - 运费模板数据
 */
export function DeliverTemplateSaveForPCLAPI(data: any) {
  return request({
    url: `${API_BASE}/AddUpdateForPCL`,
    method: 'post',
    data
  })
}

/**
 * GET /api/shopping/DeliverTemplate/GetDetailForPCL
 * 获取PCL运费模板详情
 * @param data - 运费模板数据
 */
export function DeliverTemplateGetDetailForPCLAPI(data: any) {
  return request({
    url: `${API_BASE}/GetForPCL`,
    method: 'get',
    params: data
  })
}

/**
 * POST /api/shopping/DeliverTemplate/Delete/{id}
 * 删除运费模板
 * @param id - 运费模板ID
 * @param mallID - 商场ID
 */
export function DeliverTemplateDeleteAPI(id: number, mallID: number) {
  return request({
    url: `${API_BASE}/Delete/${id}?mallID=${mallID}`,
    method: 'post'
  })
}

/**
 * GET /api/shopping/DeliverTemplate/GetDetail/{id}
 * 获取运费模板详情
 * @param id - 运费模板ID
 * @param mallID - 商场ID
 */
export function DeliverTemplateGetDetailAPI(data:any) {
  return request({
    url: `${API_BASE}/Get`,
    method: 'get',
    params:data
  })
}

/**
 * POST /api/shopping/DeliverTemplate/UpdateStatus
 * 更新运费模板状态
 * @param data - 包含id、status、mallID的数据
 */
export function DeliverTemplateUpdateStatusAPI(data: any) {
  return request({
    url: `${API_BASE}/UpdateStatus`,
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/DeliverTemplate/GetProvinceList
 * 获取省份列表
 */
export function DeliverTemplateGetProvinceListAPI() {
  return request({
    url: `${API_BASE}/GetProvinceList`,
    method: 'post'
  })
}

/**
 * POST /api/shopping/DeliverTemplate/GetCityList
 * 获取城市列表
 * @param provinceID - 省份ID
 */
export function DeliverTemplateGetCityListAPI(provinceID: number) {
  return request({
    url: `${API_BASE}/GetCityList`,
    method: 'post',
    data: { provinceID }
  })
}

/**
 * POST /api/shopping/DeliverTemplate/GetDistrictList
 * 获取区县列表
 * @param cityID - 城市ID
 */
export function DeliverTemplateGetDistrictListAPI(cityID: number) {
  return request({
    url: `${API_BASE}/GetDistrictList`,
    method: 'post',
    data: { cityID }
  })
}

/**
 * POST /api/shopping/DeliverTemplate/SavePickUpPreTime
 * 保存提货时段配置
 * @param data - 提货时段数据
 */
export function DeliverTemplateSavePickUpPreTimeAPI(data: any) {
  return request({
    url: `/api/shopping/ShopPickUpTimeConfig/SaveConfig`,
    method: 'post',
    data
  })
}

/**
 * GET /api/shopping/DeliverTemplate/GetPickUpPreTime
 * 获取提货时段配置
 * @param mallID - 商场ID
 */
export function DeliverTemplateGetPickUpPreTimeAPI(data:any) {
  return request({
    url: `/api/shopping/ShopPickUpTimeConfig/GetConfig`,
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/DeliverTemplate/GetPickUpList
 * 获取自提点列表
 * @param data - 查询参数
 */
export function DeliverTemplateGetPickUpListAPI(data: any) {
  return request({
    url: `/api/shopping/StorePickUpConfig/GetList`,
    method: 'get',
    params:data
  })
}

/**
 * POST /api/shopping/DeliverTemplate/SavePickUp
 * 保存自提点
 * @param data - 自提点数据
 */
export function DeliverTemplateSavePickUpAPI(data: any) {
  return request({
    url: `/api/shopping/StorePickUpConfig/Save`,
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/DeliverTemplate/DeletePickUp/{id}
 * 删除自提点
 * @param id - 自提点ID
 * @param mallID - 商场ID
 */
export function DeliverTemplateDeletePickUpAPI(data:any) {
  return request({
    url: `/api/shopping/StorePickUpConfig/DelPickUpConfig`,
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/DeliverTemplate/PickUpConfigIsBind
 * 检查自提点是否关联商品
 * @param mallID - 商场ID
 * @param pickUpConfigID - 自提点ID
 * @param groupID - 集团ID
 */
export function DeliverTemplatePickUpConfigIsBindAPI(data: any) {
  return request({
    url: `/api/shopping/ShopProduct/PickUpConfigIsBind`,
    method: 'post',
    data
  })
}
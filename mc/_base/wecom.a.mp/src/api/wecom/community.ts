import request from '@/utils/request'
const api = '/api/enterprisewx'
const home_api = '/api/home'

// =========客户联系人==========
// 客户联系人列表
export function getConcatListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpUser/contact/list',
    data,
  })
}

// 客户联系人下拉列表
export function getConcatDownListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpUser/contact/downList',
    data,
  })
}

// 配置了客户联系功能的成员下拉列表
export function getConcatDownList2Api(data: any): Promise<unknown> {
  return request({
    url: api + '/corpUser/followUsers/downList',
    data,
  })
}

// 客户联系人二维码列表
export function getConcatQrCodeListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpUser/contact/qrCodeList',
    data,
  })
}

// 客户联系人二维码Base64下载
export function getQrCodeBase64Api(data: any): Promise<unknown> {
  return request({
    url: api + '/corpUser/contact/getQrCodeBase64',
    data,
  })
}

// 角色列表
export function getRolesListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpUser/roles',
    data,
  })
}

// 在职继承客户
export function transferCustomerApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpUser/transferCustomer',
    data,
  })
}

// 离职继承客户
export function resignedTransferCustomerApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpUser/resignedTransferCustomer',
    data,
  })
}

// 企微客户下拉列表
export function getCorpUserDownListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpUser/downList',
    data,
  })
}

// 根据配置查询客户列表
export function getCustomerFilterCustomerApi(data: any): Promise<unknown> {
  return request({
    url: api + '/customerFilterConfig/customer/list',
    data,
  })
}

// 根据配置查询客户群列表
export function getCustomerFilterGroupApi(data: any): Promise<unknown> {
  return request({
    url: api + '/customerFilterConfig/group/list',
    data,
  })
}

// 判断客户联系人是否转接中
export function checkTransferStatusApi(data: any): Promise<unknown> {
  return request({
    url: api + '/transfer/checkTransferStatus',
    data,
  })
}

// 二维码列表
export function getContactQrcodeListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/contact/qrcode/list',
    data,
  })
}

// 二维码详情
export function getContactQrcodeDetailApi(data: any): Promise<unknown> {
  return request({
    url: api + '/contact/qrcode/detail',
    data,
  })
}

// 新增二维码
export function addContactQrcodeApi(data: any): Promise<unknown> {
  return request({
    url: api + '/contact/qrcode/add',
    data,
  })
}

// 编辑二维码
export function updateContactQrcodeApi(data: any): Promise<unknown> {
  return request({
    url: api + '/contact/qrcode/update',
    data,
  })
}

// 下载二维码
export function downloadQrcodeApi(data: any): Promise<unknown> {
  return request({
    url: api + '/contact/qrcode/download',
    data,
  })
}

// 客户联系人二维码下拉列表
export function getContactQrcodeSimListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/contact/qrcode/simList',
    data,
  })
}

// =========客户群==========
// 客户群下拉列表
export function getCorpGroupDownListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpGroup/downList',
    data,
  })
}

// 客户群列表
export function getCorpGroupListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpGroup/list',
    data,
  })
}

// 新增群二维码配置
export function addCorpGroupQrcodeApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpGroup/qrcode/add',
    data,
  })
}

// 客户群二维码详情
export function getCorpGroupQrcodeDetailApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpGroup/qrcode/detail',
    data,
  })
}

// 客户群二维码列表
export function getCorpGroupQrcodeListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpGroup/qrcode/list',
    data,
  })
}

// 编辑群二维码配置
export function updateCorpGroupQrcodeApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpGroup/qrcode/update',
    data,
  })
}

// 获取群二维码地址
export function getCorpGroupQrCodeUrlApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpGroup/qrcode/getListByCorpGroupId',
    data,
  })
}

// 客户群二维码下拉列表
export function getCorpGroupQrcodeSimListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpGroup/qrcode/simList',
    data,
  })
}

// 客户群二维码下拉列表
export function updateCorpGroupApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpGroup/update',
    data,
  })
}
// 添加自动拉群码图片
export function addGroupImageApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpGroup/qrcode/groupImageAdd',
    data,
  })
}

// 导出客户群
export function downloadGroupListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpGroup/export/list',
    data,
    // responseType: 'blob',
  })
}


// =========客户==========
// 客户列表
export function getCorpCustomerListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpCustomer/list',
    data,
  })
}
// 流失客户列表
export function getCustomerChurnListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/customer/loss/list',
    data,
  })
}
// 流失客户列表导出
export function getCustomerChurnListExportApi(data: any): Promise<unknown> {
  return request({
    url: api + '/customer/loss/export/list',
    data,
    responseType: 'blob',
  })
}

// 更新备注
export function updateCorpCustomerRemarkApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpCustomer/updateRemark',
    data,
  })
}

// 标签管理
export function updateCorpCustomerTagsApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpCustomer/updateTags',
    data,
  })
}

// 导出客户
export function downloadCorpCustomerListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpCustomer/export/list',
    data,
    // responseType: 'blob',
  })
}

// 客户画像
export function getCorpCustomerDetailApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpCustomer/detail',
    data,
  })
}

// =========标签==========

// 查询标签列表
// type: 1：客户, 2：客户联系人, 3：客户群
export function getCorpTagListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpTag/list',
    data,
  })
}

// 新增标签
export function addCorpTagApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpTag/add',
    data,
  })
}

// 删除标签
export function deleteCorpTagApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpTag/delete',
    data,
  })
}

// 编辑标签
export function updateCorpTagApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpTag/update',
    data,
  })
}

// =========会员卡==========

// 获取省市区
export function getRegionByLevelApi(data: any): Promise<unknown> {
  return request({
    url: home_api + '/region/getList/byLevel',
    data,
  })
}

// 获取省市区-子级
export function getRegionByParentIdApi(data: any): Promise<unknown> {
  return request({
    url: home_api + '/region/getList/byParentId',
    data,
  })
}

// =========自动、批量打标签管理==========
// 新增打标签任务
export function saveMarkTagJobConfigApi(data: any): Promise<unknown> {
  return request({
    url: api + '/markTagJob/save',
    data,
  })
}

// 打标签任务详情
export function getMarkTagJobConfigApi(data: any): Promise<unknown> {
  return request({
    url: api + '/markTagJob/config',
    params: data,
    method: 'get',
  })
}

// 获取打标签集合
export function getMarkTagJobListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/markTagJob/list',
    data,
  })
}

// 修改任务状态
export function updateMarkTagJobStatusApi(data: any): Promise<unknown> {
  return request({
    url: api + '/markTagJob/update/status',
    data,
  })
}

// 客户添加来源下拉框
export function getMarkTagJobAddWayListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/markTagJob/addWayList',
    data,
  })
}

// =========获客助手==========
// 获客助手列表
export function getCustomerAcquisitionListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/customerAcquisition/list',
    data,
  })
}

// 复制链接
export function getCustomerAcquisitionCopyUrlApi(data: any): Promise<unknown> {
  return request({
    url: api + '/customerAcquisition/copyUrl',
    data,
  })
}

// 获客助手详情
export function getCustomerAcquisitionDetailApi(data: any): Promise<unknown> {
  return request({
    url: api + '/customerAcquisition/detail',
    data,
  })
}

// 新增获客助手链接
export function addCustomerAcquisitionApi(data: any): Promise<unknown> {
  return request({
    url: api + '/customerAcquisition/save',
    data,
  })
}

// 新增数量
export function getCustomerAcquisitionOverCountApi(data: any): Promise<unknown> {
  return request({
    url: api + '/customerAcquisition/overCount',
    data,
  })
}
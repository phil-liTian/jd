import request from '@/utils/request'

// 结算中心 - 更新结算中心信息
export function updateSettlementCenter(data: any): Promise<any> {
  return request({
    url: `/api/pointsettlement/settlementCenter/update`,
    data
  })
}

// 结算中心 - 获取结算中心信息
export function getSettlementCenterInfo(data: any): Promise<any> {
  return request({
    url: `/api/pointsettlement/settlementCenter/getInfo`,
    data
  })
}

// 结算主体 - 获取清算主体列表
export function getSettlementUnitList(data: any): Promise<any> {
  return request({
    url: `/api/pointsettlement/settlementUnit/getList`,
    data
  })
}

// 结算主体 - 获取清算主体详情
export function getSettlementUnitDetail(data: any): Promise<any> {
  return request({
    url: `/api/pointsettlement/settlementUnit/getDetail`,
    data
  })
}

// 结算主体 - 新增清算主体
export function addSettlementUnit(data: any): Promise<any> {
  return request({
    url: `/api/pointsettlement/settlementUnit/add`,
    data
  })
}

// 结算主体 - 编辑清算主体
export function updateSettlementUnit(data: any): Promise<any> {
  return request({
    url: `/api/pointsettlement/settlementUnit/update`,
    data
  })
}

// 结算主体 - 删除清算主体
export function deleteSettlementUnit(data: any): Promise<any> {
  return request({
    url: `/api/pointsettlement/settlementUnit/delete`,
    data
  })
}

// 组织架构相关API（从organization.js迁移）
// 获取集团列表
export function getInnerGroupList(userId?: string | number, headers = {}): Promise<any> {
  let url = '/api/pmsn/organization/group/innerList/'
  if (userId) {
    url = url + '?userId=' + userId
  }
  return request({
    url: url,
    method: 'get',
    ...headers
  })
}

// 根据集团ID查询集团下属项目
export function getInnerGroupProjectList(id: string | number, userId?: string | number): Promise<any> {
  let url = '/api/pmsn/organization/project/innerList/' + id
  if (userId) {
    url = url + '?userId=' + userId
  }
  return request({
    url: url,
    method: 'get',
  })
}

// 根据ID获取组织信息-暂时用不上，之前这块逻辑通过列表拿到了
export function getOrgListByIds(ids: number[], headers = {}): Promise<any> {
  return request({
    url: '/api/pmsn/organization/getByIds',
    method: 'post',
    data: { orgIds: ids },
    ...headers
  })
}

// 业务对接人相关接口
// 获取业务对接人列表
export function getBusinessContacts(data: any): Promise<any> {
  return request({
    url: `/api/pmsn/account/getUsersByGroupId`,
    data
  })
}



// 中心积分结算单 - 获取结算单列表
export function getSettlementList(data: any): Promise<any> {
  return request({
    url: `/api/pointsettlement/settlement/getList`,
    data
  })
}

// 结算单对账 - 获取结算单对账列表
export function getSettlementReconciliationList(data: any): Promise<any> {
  return request({
    url: `/api/pointsettlement/settlementReconciliation/getList`,
    data
  })
}

// 结算单对账明细 - 获取对账单明细列表
export function getSettlementReconciliationDetailList(data: any): Promise<any> {
  return request({
    url: `/api/pointsettlement/settlementReconciliation/getDetailList`,
    data
  })
}

// 结算单/结算明细 - 结算导出
export function exportSettlement(data: any): Promise<any> {
  return request({
    url: `/api/pointsettlement/export`,
    method: 'get',
    params: data
  })
}

// 获取结算单状态变更日志（审批历史）
export function getStatusChangeLogs(data: any): Promise<any> {
  return request({
    url: `/api/pointsettlement/settlement/getStatusChangeLogs`,
    data
  })
}

// 获取收款记录列表
export function getPaymentRecordList(data: any): Promise<any> {
  return request({
    url: `/api/pointsettlement/settlement/getPaymentRecordList`,
    data
  })
}

// 确认收款
export function confirmPayment(data: any): Promise<any> {
  return request({
    url: `/api/pointsettlement/settlement/confirmPayment`,
    data
  })
}

// 重新生成结算单
export function regenerateSettlement(data: any): Promise<any> {
  return request({
    url: `/api/pointsettlement/settlement/regenerate`,
    data
  })
}

// 发起对账
export function initiateReconciliation(data: any): Promise<any> {
  return request({
    url: `/api/pointsettlement/settlement/initiateReconciliation`,
    data
  })
}

// 发起对账通知
export function initiateReconciliationNotification(data: any): Promise<any> {
  return request({
    url: `/api/pointsettlement/settlement/initiateReconciliationNotification`,
    data
  })
}

// 对账撤回
export function withdrawReconciliation(data: any): Promise<any> {
  return request({
    url: `/api/pointsettlement/settlement/withdrawReconciliation`,
    data
  })
}

// 确认账单（再次对账确认）
export function reconfirmReconciliation(data: any): Promise<any> {
  return request({
    url: `/api/pointsettlement/settlement/reconfirmReconciliation`,
    data
  })
}

// 获取结算中心变更记录列表
export function getSettlementCenterChangeLogList(data: any): Promise<any> {
  return request({
    url: `/api/pointsettlement/settlementCenter/getChangeLogList`,
    data
  })
}

// 获取结算主体变更记录列表
export function getSettlementUnitChangeLogList(data: any): Promise<any> {
  return request({
    url: `/api/pointsettlement/settlementUnit/changeLogList`,
    data
  })
}

// 获取清算单详情-审核页面
export function getSettlementDetail(data: any): Promise<any> {
  return request({
    url: `/api/pointsettlement/settlement/getDetail`,
    data
  })
}

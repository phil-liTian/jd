import request from '@/utils/request'

// 关联项目产品使用管理--启用-禁用
export function ChangeStatus(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/customerChargeManage/changeStatus',
    data,
  })
}
// 检查客户产品使用情况
export function ChargeCheck(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/customerChargeManage/check',
    data,
  })
}

// 客户产品使用管理--禁用 还需同步计费
export function CustomerDisable(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/customerChargeManage/customerDisable',
    data,
  })
}

// 客户产品使用管理--启用 还需同步计费
export function CustomerEnable(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/customerChargeManage/customerEnable',
    data,
  })
}

// 客户产品使用管理
export function GetUsePageList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/customerChargeManage/getUsePageList',
    data,
  })
}

// 关联项目产品使用管理
export function GetCustomerItemUsePageList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/customerChargeManage/item/getCustomerItemUsePageList',
    data,
  })
}

// 关联项目产品使用管理--启用-禁用操作记录
export function GetCustomerMallOperateList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/customerChargeManage/item/getCustomerMallOperateList',
    data,
  })
}

// 关联项目产品使用管理-首次
export function GetItemUsePageList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/customerChargeManage/item/getUsePageList',
    data,
  })
}

// 项目层--产品使用列表
export function GetMallProductUseList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/customerChargeManage/mall/getProductUseList',
    data,
  })
}

// 调整预警额度
export function UpdateAlarm(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/customerChargeManage/updateAlarm',
    data,
  })
}

// 调整信用额度
export function UpdateCredit(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/customerChargeManage/updateCredit',
    data,
  })
}

// 客户产品订单管理-调整服务到期时间
export function AdjustTime(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/customerChargeOrder/adjustTime',
    data,
  })
}

// 合同补录审核
export function ApContract(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/customerChargeOrder/apContract',
    data,
  })
}

// 主订单审核
export function OrderApprove(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/customerChargeOrder/approve',
    data,
  })
}

// 客户产品充值单-确认收款
export function ConfirmReceive(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/customerChargeOrder/confirmReceive',
    data,
  })
}

// 删除订单
export function OrderDelete(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/customerChargeOrder/delete',
    data,
  })
}

// 查询主订单详细信息
export function OrderGet(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/customerChargeOrder/get',
    data,
  })
}
// 客户计费流水-变更明细
export function GetChargeAscriptionDetailList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/customerChargeOrder/getChargeAscriptionDetailList',
    data,
  })
}
// 客户计费流水-变更明细
export function GetChargeInvokeDetailList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/customerChargeOrder/getChargeInvokeDetailList',
    data,
  })
}
// 客户计费流水
export function GetChargeInvokeList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/customerChargeOrder/getChargeInvokeList',
    data,
  })
}

// 客户产品充值单
export function GetChargeOrderList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/customerChargeOrder/getChargeOrderList',
    data,
  })
}
// 客户产品订单管理-查看梯度重置节点
export function GetGradientNodeList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/customerChargeOrder/getGradientNodeList',
    data,
  })
}
// 分页查询主订单列表
export function GetPagerList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/customerChargeOrder/getPagerList',
    data,
  })
}
// 客户产品订单管理
export function GetProductOrderList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/customerChargeOrder/getProductOrderList',
    data,
  })
}
// 客户产品充值单-查看凭证
export function GetReceiveFile(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/customerChargeOrder/getReceiveFile',
    data,
  })
}
// 客户产品订单管理-充值金额
export function Recharge(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/customerChargeOrder/recharge',
    data,
  })
}
// 补录合同
export function Replenish(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/customerChargeOrder/replenish',
    data,
  })
}
// 保存订单
export function OrderSave(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/customerChargeOrder/save',
    data,
  })
}
// 账单列表
export function GetBillList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms//customer/use/getBillList',
    data,
  })
}

// 新增客户
export function CustomerCommit(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/customer/commit',
    data,
  })
}
// 关联项目、关联用户
export function CustomerRelation(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/customer/customerRelation',
    data,
  })
}
// 查询客户管理列表
export function CustomerGetList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/customer/getList',
    data,
  })
}
// 获取客户列表--下拉
export function GetCustomerBirList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/customer/getCustomerBirList',
    data,
  })
}

// 获取合同编号
export function GetDownList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/customer/contract/getDownList',
    data,
  })
}

// 获取合同详情
export function GetContractDetail(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/customer/contract/getDetail',
    data,
  })
}

// 查询公司主体列表
export function GetCustomerBriList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/customerCompany/getBriList',
    data,
  })
}

// 操作记录
export function GetOpList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/customer/operate/getOpList',
    data,
  })
}

import  request_vip  from '@/utils/request_vip';
import qs from 'qs'
import{
  GetRefundPageRequest,
  ReRefundRequest,
  GetRefundDetailRequest,
  RefundAuditRequest
} from '@/typedec/vip'

//付费会员接口

//获取权益详情
export function getOnePrivilege(data: any): Promise<unknown> {
  return request_vip({
    url: '/api/MemberPlusPrivilegeAPI/Edit',
    data: data,
    method: "post",
  })
}


//保存权益
export function saveOnePrivilege(data: any): Promise<unknown> {
  return request_vip({
    url: '/api/MemberPlusPrivilegeAPI/DoSave',
    data: data,
    method: "post",
  })
}

//获取权益列表
export function getListPrivilege(data: any): Promise<unknown> {
  return request_vip({
    url: '/api/MemberPlusPrivilegeAPI/GetList',
    data: data,
    method: "post",
  })
}

//修改权益状态
export function changePrivilegeStatus(data: any): Promise<unknown> {
  return request_vip({
    url: '/api/MemberPlusPrivilegeAPI/ChangeStatus',
    data: data,
    method: "post",
  })
}

//修改权益排序值
export function changePrivilegeRank(data: any): Promise<unknown> {
  return request_vip({
    url: '/api/MemberPlusPrivilegeAPI/ChangeRank',
    data: data,
    method: "post",
  })
}



//退单列表相关接口 START

//获取退单列表分页
export function getPage(data: GetRefundPageRequest): Promise<unknown> {
  return request_vip({
    url: '/api/OrderRefund/GetRefundPage',
    data: data,
    method: "post",
  })
}
//excel导出退单列表
export function exportRefund(data: GetRefundPageRequest): Promise<unknown> {
  return request_vip({
    url: '/api/OrderRefund/ExportRefund',
    data: data,
    method: "post",
  })
}

//重新退款
export function reRefund(data: ReRefundRequest): Promise<unknown> {
  return request_vip({
    url: '/api/OrderRefund/ReRefund',
    data: data,
    method: "post",
  })
}

//获取退单明细
export function getRefundDetail(data: GetRefundDetailRequest): Promise<unknown> {
  return request_vip({
    url: '/api/OrderRefund/GetRefundDetail',
    data: data,
    method: "post",
  })
}

//退单审核
export function RefundAudit(data: RefundAuditRequest): Promise<unknown> {
  return request_vip({
    url: '/api/OrderRefund/RefundAudit',
    data: data,
    method: "post",
  })
}

//退单列表相关接口 END


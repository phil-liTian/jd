import request from '@/service';
/**
 * 获取部门财务信息
 */
export function selectFinance(data: any) {
  return request({
    url: '/manage/finance/selectFinance',
    method: 'POST',
    data,
  });
}
/**
 * 更新部门财务信息
 */
export function updateFinance(data: any) {
  return request({
    url: '/manage/finance/updateFinance',
    method: 'POST',
    data,
  });
}
/**
 * 获取开票信息
 */
export function getInvoiceInfo() {
  return request({
    url: '/manage/finance/getInvoiceInfo',
    method: 'POST',
    data: {},
  });
}

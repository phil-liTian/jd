import request from '@/utils/request'

function getInvoiceConfigPage(data: any): Promise<unknown> {
  return request({
    url: '/api/invoicecenter/InvoiceConfig/getInvoiceConfigPage',
    data,
  })
}

function changeInvoiceConfigStatus(data: any): Promise<unknown> {
  return request({
    url: '/api/invoicecenter/InvoiceConfig/changeInvoiceConfigStatus',
    data,
  })
}

function getInvoiceOrderPage(data: any): Promise<unknown> {
  return request({
    url: '/api/invoicecenter/InvoiceOrder/getInvoiceOrderPage',
    data,
  })
}

function enumList(data: any): Promise<unknown> {
  return request({
    url: '/api/invoicecenter/InvoiceConfig/enumList',
    data,
  })
}

function orderReject(data: any): Promise<unknown> {
  return request({
    url: '/api/invoicecenter/InvoiceOrder/orderReject',
    data,
  })
}

function orderLogs(data: any): Promise<unknown> {
  return request({
    url: '/api/invoicecenter/InvoiceOrder/orderLogs',
    data,
  })
}

function refreshInvoices(data: any): Promise<unknown> {
  return request({
    url: '/api/invoicecenter/InvoiceOrder/refreshInvoices',
    data,
  })
}

function exportInvoiceOrders(data: any): Promise<unknown> {
  return request({
    url: '/api/invoicecenter/InvoiceOrder/exportInvoiceOrders',
    data,
  })
}

function getMallList(data: any): Promise<unknown> {
  return request({
    url: '/api/invoicecenter/Common/getMallList',
    data,
  })
}

function getInvoiceConfig(data: any): Promise<unknown> {
  return request({
    url: '/api/invoicecenter/InvoiceConfig/getInvoiceConfig',
    data,
  })
}

function saveCompany(data: any): Promise<unknown> {
  return request({
    url: '/api/invoicecenter/InvoiceConfig/saveCompany',
    data,
  })
}

function saveInvoiceConfig(data: any): Promise<unknown> {
  return request({
    url: '/api/invoicecenter/InvoiceConfig/saveInvoiceConfig',
    data,
  })
}

function regionList(data: any): Promise<unknown> {
  return request({
    url: '/api/invoicecenter/InvoiceConfig/regionList',
    data,
  })
}

function saveGoodsConfig(data: any): Promise<unknown> {
  return request({
    url: '/api/invoicecenter/InvoiceConfig/saveGoodsConfig',
    data,
  })
}

function getGoodsConfig(data: any): Promise<unknown> {
  return request({
    url: '/api/invoicecenter/InvoiceConfig/getGoodsConfig',
    data,
  })
}

  export {
    getInvoiceConfigPage, getInvoiceConfig, changeInvoiceConfigStatus, getInvoiceOrderPage,
    enumList, orderReject, orderLogs, refreshInvoices, exportInvoiceOrders, 
    saveCompany, saveInvoiceConfig,regionList,getMallList,saveGoodsConfig,getGoodsConfig
  }
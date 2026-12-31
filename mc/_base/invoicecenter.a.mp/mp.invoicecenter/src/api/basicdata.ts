import request from '@/utils/request'

function getBasicDataConfigPage(data: any): Promise<unknown> {
  return request({
    url: '/api/invoicecenter/BasicDataConfig/getBasicDataConfigPage',
    data,
  })
}

function delBasicDataConfing(data: any): Promise<unknown> {
  return request({
    url: '/api/invoicecenter/BasicDataConfig/delBasicDataConfing',
    data,
  })
}

function getBasicDataConfig(data: any): Promise<unknown> {
  return request({
    url: '/api/invoicecenter/BasicDataConfig/getBasicDataConfig',
    data,
  })
}

function saveBasicDataConfig(data: any): Promise<unknown> {
  return request({
    url: '/api/invoicecenter/BasicDataConfig/saveBasicDataConfig',
    data,
  })
}

function getBasicDataConfigList(data: any): Promise<unknown> {
  return request({
    url: '/api/invoicecenter/BasicDataConfig/getBasicDataConfigList',
    data,
  })
}


function getBasicFieldConfigPage(data: any): Promise<unknown> {
  return request({
    url: '/api/invoicecenter/BasicFieldConfig/getBasicFieldConfigPage',
    data,
  })
}

function delBasicFieldConfig(data: any): Promise<unknown> {
  return request({
    url: '/api/invoicecenter/BasicFieldConfig/delBasicFieldConfing',
    data,
  })
}

function getBasicFieldConfig(data: any): Promise<unknown> {
  return request({
    url: '/api/invoicecenter/BasicFieldConfig/getBasicFieldConfig',
    data,
  })
}

function saveBasicFieldConfig(data: any): Promise<unknown> {
  return request({
    url: '/api/invoicecenter/BasicFieldConfig/saveBasicFieldConfig',
    data,
  })
}


function getMallInvoiceFieldSetList(data: any): Promise<unknown> {
  return request({
    url: '/api/invoicecenter/BasicFieldConfig/getMallInvoiceFieldSetList',
    data,
  })
}

function delMallInvoiceFieldSet(data: any): Promise<unknown> {
  return request({
    url: '/api/invoicecenter/BasicFieldConfig/delMallInvoiceFieldSet',
    data,
  })
}

function getMallInvoiceFieldSet(data: any): Promise<unknown> {
  return request({
    url: '/api/invoicecenter/BasicFieldConfig/getMallInvoiceFieldSet',
    data,
  })
}

function saveMallInvoiceFieldSet(data: any): Promise<unknown> {
  return request({
    url: '/api/invoicecenter/BasicFieldConfig/saveMallInvoiceFieldSet',
    data,
  })
}

function syncProductFieldSet(data: any): Promise<unknown> {
  return request({
    url: '/api/invoicecenter/BasicFieldConfig/syncProductFieldSet',
    data,
  })
}

function copyMallFieldSet(data: any): Promise<unknown> {
  return request({
    url: '/api/invoicecenter/BasicFieldConfig/copyMallFieldSet',
    data,
  })
}



function syncAllFieldSet(data: any): Promise<unknown> {
  return request({
    url: '/api/invoicecenter/BasicFieldConfig/syncAllFieldSet',
    data,
  })
}



export {
  getBasicDataConfigPage, delBasicDataConfing, getBasicDataConfig, saveBasicDataConfig,getBasicDataConfigList,
  getBasicFieldConfigPage, delBasicFieldConfig, getBasicFieldConfig, saveBasicFieldConfig,
  getMallInvoiceFieldSetList,delMallInvoiceFieldSet,getMallInvoiceFieldSet,saveMallInvoiceFieldSet,
  syncProductFieldSet,syncAllFieldSet,copyMallFieldSet
}
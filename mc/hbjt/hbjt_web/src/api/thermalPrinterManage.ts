import request from '@/service';

export function getList(data: any) {
  return request({
    url: '/serviceArea/getThermalPrinterList',
    method: 'post',
    data,
  });
}

export function checkPrinterBinding(data: any) {
  return request({
    url: '/serviceArea/checkPrinterBinding',
    method: 'post',
    data,
  });
}

export function addOrUpdateThermalPrinter(data: any) {
  return request({
    url: '/serviceArea/addOrUpdateThermalPrinter',
    method: 'post',
    data,
  });
}

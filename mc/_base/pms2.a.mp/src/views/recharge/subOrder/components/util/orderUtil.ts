import checkPermission from '@/utils/permission'

const getListString = (list: any[]) => {
  if (!list || list.length == 0) {
    return ''
  }
  let str = ''
  list.forEach((ele, index) => {
    str += list.length === index + 1 ? ele : ele + ','
  })
  return str
}

// 把参数拼接成url
export function obj2Param(obj) {
  var url = ''
  for (var key in obj) {
    if (obj[key] != null) {
      url += '&' + key + '=' + obj[key]
    }
  }
  if (url != '') {
    url.slice(0, 1)
    url = '?' + url
  }
  return url
}

export function initOperate(type: number, orderList: any, mallid: any): any {
  //type 1 首签 2补缴 4试用 5赠送
  orderList.forEach((element) => {
    if (type === 1 || type === 2) {
      element.contractNos = getListString(element.contractNoList)
      element.contractNames = getListString(element.contractNameList)
    }
    // element.signAreas = getListString(element.signArea)
    // element.optAreas = getListString(element.optArea)
    element.operate = []
    if (checkPermission('CheckPmsChargeOrderItemGet')) {
      element.operate.push({
        name: '查看主订单',
      })
    }


    if (type === 1 && !mallid) {
      if (checkPermission('CheckPmsChargeOrderItemOut')) {
        element.operate.push({
          name: '款项拨出',
        })
      }
      if (checkPermission('CheckPmsChargeOrderItemGet')) {
        element.operate.push({
          name: '款项拨出记录',
        })
      }
    }
  })

  return orderList
}
export default { initOperate, obj2Param }

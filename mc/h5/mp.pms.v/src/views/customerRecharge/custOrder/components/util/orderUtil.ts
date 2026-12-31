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

export function initOperate(type: number, orderList: any, customid: any): any {
  //type 1 付费 2免费
  orderList.forEach((element) => {
    if (type === 1 || type === 2) {
      element.contractNos = getListString(element.contractNoList)
      element.contractNames = getListString(element.contractNameList)
    }
    // element.signAreas = getListString(element.signArea)
    // element.optAreas = getListString(element.optArea)
    element.operate = []
    if (checkPermission('CustomerOrderApplyGet')) {
      element.operate.push({
        name: '查看主订单',
      })
    }

    if (type === 1) {
      if (checkPermission('CustomerOrderItemRecharge') && !customid) {
        element.operate.push({
          name: '充值金额',
        })
      }
      if ((checkPermission('GetChargeProductOrderList') && !customid) || (checkPermission('Customer_ChargeProductOrderList') && customid)) {
        element.operate.push({
          name: '关联充值单',
        })
      }
      if ((checkPermission('CustomerOrderItemApplyGet') && !customid) || (checkPermission('Customer_OrderItemApplyGet') && customid)) {
        element.operate.push({
          name: '查看梯度重置节点',
        })
      }
      if (checkPermission('CustomerOrderItemAdjust') && !customid) {
        element.operate.push({
          name: '调整服务到期时间',
        })
      }
      if (checkPermission('CustomerOrderItemApplyGet') && !customid) {
        element.operate.push({
          name: '操作记录',
        })
      }
    }
  })

  return orderList
}
export default { initOperate, obj2Param }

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
const getReleListString = (list1: any[], list2: any[]) => {
  if (!list1 || !list2 || list1.length == 0 || list2.length == 0) {
    return ''
  }
  let str = ''
  list1.forEach((ele, index) => {
    str += list1.length === index + 1 ? `[${ele}]${list2[index]}` : `[${ele}]${list2[index]}` + ','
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
  //type 1 付费订单 2补缴订单 4试用订单 5赠送订单
  orderList.forEach((element) => {
    if (type === 1) {
      element.contractNos = getListString(element.contractNoList)
      element.contractNames = getListString(element.contractNameList)
      element.partyFirsts = getListString(element.partyFirst)
      element.partySeconds = getListString(element.partySecond)
    }
    element.signAreas = getListString(element.signArea)
    element.optAreas = getListString(element.optArea)
    element.operate = []
    if (mallid) {
      if (element.orderApStatus === 2 && checkPermission('CheckPmsChargeOrderGet')) {
        element.operate.push({
          name: '查看子订单',
        })
      }
      return
    }
    switch (element.orderApStatus) {
      case 0: //未提交
        if (checkPermission('CheckPmsChargeOrderSave')) {
          element.operate.push({
            name: '编辑',
          })
        }
        if (checkPermission('CheckPmsChargeOrderSave')) {
          element.operate.push({
            name: '删除订单',
          })
        }
        break
      case 2: // 已通过
        if (type === 1) {
          switch (element.contractApStatus) {
            case 0: //待录入
            case 3: // 已驳回
              if (checkPermission('CheckPmsChargeOrderSave') && element.signType !== 1 && element.payStatus != 3) {
                element.operate.push({
                  name: '补录合同',
                })
                break
              }
          }
        }
        if ((type === 1 || type === 2) && element.payStatus === 1) {
          if (checkPermission('CheckPmsChargeOrderSave')) {
            element.operate.push({
              name: '取消交易',
            })
          }
          if (checkPermission('CheckPmsChargeOrderPay')) {
            element.operate.push({
              name: '确认收款',
            })
          }
        }
        if ((type === 1 || type === 2) && element.payStatus === 2 && checkPermission('CheckPmsChargeOrderGet')) {
          element.operate.push({
            name: '查看子订单',
          })
        }
        if ((type === 4 || type === 5) && checkPermission('CheckPmsChargeOrderGet')) {
          element.operate.push({
            name: '查看子订单',
          })
        }
        break
      case 3: // 已驳回
        if (checkPermission('CheckPmsChargeOrderSave')) {
          element.operate.push({
            name: '编辑',
          })
        }
        if ((type === 1 || type === 2) && checkPermission('CheckPmsChargeOrderSave') && element.payStatus === 1) {
          element.operate.push({
            name: '取消交易',
          })
        }
        if (checkPermission('CheckPmsChargeOrderSave')) {
          element.operate.push({
            name: '删除订单',
          })
        }
        break
    }
    if (element.payStatus === 3 && checkPermission('CheckPmsChargeOrderSave')) {
      //订单交易状态为取消交易
      element.operate.push({
        name: '编辑',
      })
    }

    if ((element.orderApStatus === 1 || (element.orderApStatus === 2 && element.contractApStatus === 1)) && element.payStatus !== 3 && checkPermission('CheckPmsChargeOrderApprove')) {
      element.operate.push({
        name: '销管审批',
      })
    }
    if (element.orderApStatus !== 0 && checkPermission('CheckPmsChargeOrderGet')) {
      element.operate.push({
        name: '查看订单详情',
      })
    }
    if (checkPermission('CheckPmsChargeOrderGet')) {
      element.operate.push({
        name: '操作记录',
      })
    }

  })

  return orderList
}
export default { initOperate, obj2Param }

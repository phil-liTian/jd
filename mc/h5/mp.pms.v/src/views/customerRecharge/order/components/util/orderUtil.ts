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

export function initOperate(type: number, orderList: any): any {
  //type 1 付费订单 2免费订单
  orderList.forEach((element) => {
    if (type === 1) {
      element.contractNos = getListString(element.contractNoList)
      element.contractNames = getListString(element.contractNameList)
      element.partyFirsts = getListString(element.partyFirst)
      element.partySeconds = getListString(element.partySecond)
    }
    // element.optAreas = getListString(element.optArea)
    element.operate = []

    switch (element.orderApStatus) {
      case 0: //未提交
        if (checkPermission('CustomerOrderApplyEdit')) {
          element.operate.push({
            name: '编辑',
          })
        }
        if (checkPermission('CustomerOrderApplyEdit')) {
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
              if (checkPermission('CustomerOrderApplyEdit') && element.signType !== 1) {
                element.operate.push({
                  name: '补录合同',
                })
                break
              }
          }
        }
        if (checkPermission('CustomerOrderItemApplyGet')) {
          element.operate.push({
            name: '查看子订单',
          })
        }
        break
      case 3: // 已驳回
        if (checkPermission('CustomerOrderApplyEdit')) {
          element.operate.push({
            name: '编辑',
          })
        }
        if (checkPermission('CustomerOrderApplyEdit')) {
          element.operate.push({
            name: '删除订单',
          })
        }
        break
    }

    if ((element.orderApStatus === 1 || (element.orderApStatus === 2 && element.contractApStatus === 1)) && checkPermission('CustomerOrderApplyGetApprove')) {
      element.operate.push({
        name: '销管审批',
      })
    }
    if (element.orderApStatus !== 0 && checkPermission('CustomerOrderApplyEdit')) {
      element.operate.push({
        name: '查看订单详情',
      })
    }
    if (checkPermission('CustomerOrderApplyGet')) {
      element.operate.push({
        name: '操作记录',
      })
    }
  })

  return orderList
}
export default { initOperate, obj2Param }

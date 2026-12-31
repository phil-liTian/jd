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

export function initOperate(type: number, orderList: any): any {
  //type 1 首签 2维保 3延期 4试用 5赠送
  orderList.forEach((element) => {
    if (type === 1 || type === 2) {
      element.contractNos = getListString(element.contractNoList)
      element.contractNames = getListString(element.contractNameList)
      element.partyFirsts = getListString(element.partyFirst)
      element.partySeconds = getListString(element.partySecond)
      element.signAreas = getListString(element.signAreaList)
    }
    element.optAreas = getListString(element.optAreaList)
    element.malls = getReleListString(element.mallIdList, element.mallNames)
    element.groups = getReleListString(element.groupIdList, element.groupNames)
    element.projects = getReleListString(element.projectIdList, element.projectName)
    element.operate = []
    switch (element.orderApStatus) {
      case 0: //未提交
        if (checkPermission('AddFirstOrderManage')) {
          element.operate.push({
            type: 1,
            name: '编辑',
          })
        }
        break
      case 2: // 已通过
        if (checkPermission('CheckPmsOrderList')) {
          element.operate.push({
            type: 3,
            name: '查看子订单',
          })
        }
        if (type === 1) {
          switch (element.contractApStatus) {
            case 0: //待录入
            case 3: // 已驳回
              if (checkPermission('PmsOrderReplenish') && element.signType !== 1) {
                element.operate.push({
                  type: 2,
                  name: '补录合同',
                })
                break
              }
          }
        }
        break
      case 3: // 已驳回
        if (checkPermission('AddFirstOrderManage') && type !== 3) {
          element.operate.push({
            type: 1,
            name: '编辑',
          })
        }
        break
      case 4: // 无需审核
        if (checkPermission('CheckPmsOrderList')) {
          element.operate.push({
            type: 3,
            name: '查看子订单',
          })
        }
        break
    }
    if ((element.orderApStatus === 1 || element.contractApStatus === 1) && checkPermission('PmsOrderApprove') && type !== 3) {
      element.operate.push({
        type: 5,
        name: '销管审批',
      })
    }
    if (
      (element.putStatus === 0 ||
        (element.putStatus === 1 && checkPermission('PmsOrderConfirmOpen')) ||
        (element.putStatus === 2 && checkPermission('PmsOrderConfirmOpen')) ||
        (element.putStatus === 3 && checkPermission('PmsOrderConfirmOnLine')) ||
        (element.putStatus === 4 && checkPermission('PmsOrderConfirmCheck'))) &&
      element.orderApStatus == 2 &&
      type === 1
    ) {
      element.operate.push({
        type: 6,
        name: '批量实施',
      })
    }
    if (checkPermission('PmsOpHistory')) {
      element.operate.push({
        type: 8,
        name: '操作记录',
      })
    }
    if (type === 1 || type === 2) {
      if (
        element.maintStatus !== 0 &&
        element.maintStatus !== 3 &&
        element.maintStatus !== 99 &&
        element.orderApStatus == 2 &&
        checkPermission('PmsOrderMaintConfirm')
      ) {
        element.operate.push({
          type: 7,
          name: '批量维保确认',
        })
      }
      if (element.contractType === 1 && element.orderApStatus === 2 && checkPermission('CheckPmsOrderDetail')) {
        element.operate.push({
          type: 4,
          name: '查看关联项目合同订单',
        })
      }
      if (element.orderApStatus !== 0 && checkPermission('CheckPmsOrderDetail')) {
        element.operate.push({
          type: 9,
          name: '查看订单详情',
        })
      }
      if (element.orderApStatus === 2 || element.contractApStatus === 2) {
        element.operate.push({
          type: 10,
          name: '销管改单',
        })
      }
    }
    if (checkPermission('PmsOrderDisable') && element.isEnable === 1) {
      element.operate.push({
        type: 11,
        name: '订单作废',
      })
    }
  })

  return orderList
}
export default { initOperate, obj2Param }

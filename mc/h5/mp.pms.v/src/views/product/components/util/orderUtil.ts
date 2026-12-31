import checkPermission from '@/utils/permission'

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
    element.malls = element.mallId && element.mallName ? `[${element.mallId}]${element.mallName}` : ''
    element.groups = element.groupId && element.groupName ? `[${element.groupId}]${element.groupName}` : ''
    element.projects = element.projectId && element.projectName ? `[${element.projectId}]${element.projectName}` : ''
    if (type === 1) {
      element.firstManager = element.firstProjectManagerId ? `[${element.firstProjectManager}]${element.firstProjectManagerName}` : ''
    }
    element.operate = []
    element.operate.push({
      type: 0,
      name: '查看主订单',
    })
    switch (element.putStatus) {
      case 11: //待开通
        if (checkPermission('PmsOrderConfirmOpen') && element.isEnable === 1) {
          element.operate.push({
            type: 1,
            name: '开通确认',
          })
        }
        break
      case 12: // 待上线
        if (checkPermission('PmsOrderDelayOnLine') && element.isEnable === 1) {
          element.operate.push({
            type: 2,
            name: '延期上线',
          })
        }
        if (checkPermission('PmsOrderConfirmOnLine') && element.isEnable === 1) {
          element.operate.push({
            type: 3,
            name: '上线确认',
          })
        }
        break
      case 13: // 待终验
        if (checkPermission('PmsOrderConfirmCheck') && element.isEnable === 1) {
          element.operate.push({
            type: 4,
            name: '终验确认',
          })
        }
        break
    }
    if (element.maintStatus === 11 && checkPermission('PmsOrderMaintConfirm') && (type === 1 || type === 2) && element.isEnable === 1) {
      element.operate.push({
        type: 5,
        name: '维保确认',
      })
    }
    if (checkPermission('PmsOpHistory')) {
      element.operate.push({
        type: 6,
        name: '操作记录',
      })
    }

    if (element.maintPeriod === 1 && type === 1 && element.isEnable === 1 && checkPermission('PmsOrderItemPeriod')) {
      element.operate.push({
        type: 7,
        name: '填写库存计收周期',
      })
    }

    if (element.maintPeriod === 2 && type === 1 && element.isEnable === 1 && checkPermission('PmsOrderItemPeriod')) {
      element.operate.push({
        type: 8,
        name: '查看库存计收周期',
      })
    }
    if (checkPermission('PmsOrderItemDisable')) {
      if (type === 1 && element.maintStatus !== 12 && element.isEnable === 1 && element.canDisable === 1) {
        element.operate.push({
          type: 9,
          name: '订单作废',
        })
      }
      if (type !== 1 && element.isEnable === 1) {
        element.operate.push({
          type: 9,
          name: '订单作废',
        })
      }
    }
    if (checkPermission('CheckUpdateOrderTime') && element.isEnable === 1) {
      element.operate.push({
        type: 10,
        name: '调整周期',
      })
    }
  })
  return orderList
}
export default { initOperate, obj2Param }

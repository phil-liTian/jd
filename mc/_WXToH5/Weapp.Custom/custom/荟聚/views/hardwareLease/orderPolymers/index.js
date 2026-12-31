import master from '../../../utils/app/master'
import common from '../../../utils/common'
import { getServiceOrderCount, orderCount } from '../../../extra/apis/user/index'
import {getPageUrl} from '../../../extra/extraUtils/extraUtils'
import { getModulesByName } from '../../../extra/apis/common'
import parseTemplate from '../../../extra/extraUtils/parseTemplate'

Page(master.build({
  data: {
    title: '我的订单',
    ...getPageUrl([
      {
        pre: 'custom',
        next: 'wxhj/myOrder',
        name: 'myOrder',
      },
      {
        pre: 'custom',
        next: 'hardwareLease/orderList',
        name: 'orderList',
      },
    ]),
  },
  onLoad () {
    this.getConfig()
    orderCount({
      uuid: common.getLigthUID(),
    }).then(res => {
      if(res.bizCode !== 1){
        return
      }
      this.setData({
        count: res.data,
      })
    })
    this.getServiceOrderCount()
  },
  getServiceOrderCount () {
    getServiceOrderCount().then(res => {
      if(res.bizCode !== 1){
        return
      }
      this.setData({
        serviceOrderCount: res.data,
      })
    })
  },
  getConfig (){
    getModulesByName({
      configNo: 'hardwareLease',
    }).then(res => {
      if (res.bizCode !== 1) {
        return
      }
      const item = res.data?.find(n => n.name === '订单聚合')
      if (item?.show) {
        this.setData({
          list: item?.elementList?.map(n => parseTemplate(n, ['photo'])),
        })
      }
    })
  },
}))


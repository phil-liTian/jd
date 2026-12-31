import master from '../../../utils/app/master'
import common from '../../../utils/common'
import {getPageUrl} from '../../../extra/extraUtils/extraUtils'
import {getOrderList,cancelOrder,refundOrder} from '../apis/index'

import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
Page(master.build({
  behaviors: [paginationBehaviors],
  data: {
    loading: true,
    ...(function () {
      const { statusBarHeight} = getApp().globalData
      return {
        navigationBarHeight: statusBarHeight + 44,
      }
    }()),
    ...getPageUrl([
      {pre: 'custom', next: 'parkingRentalOrderDetail?id=', name: 'orderDetail'},
      {pre: 'custom', next: 'parkingRentalIndex', name: 'index'},
    ]),
    searchType: 0,
    selectOptions: [{
      label: '全部',
      value: 0,
    }, {
      label: '待支付',
      value: 3,
    }, {
      label: '待生效',
      value: 4,
    },{
      label: '生效中',
      value: 5,
    },{
      label: '已完成',
      value: 1,
    },{
      label: '已取消',
      value: 2,
    }],
  },
  closePal () { 
    this.setData({
      isShowPay: false,
    })
  },
  onShow () {
    this.init()
  },
  init () {
    this.data.list = []
    this.data.pageIndex = 1
    this.getList()
  },
  selectSearchType ({ detail }) {
    this.setData({
      searchType: detail,
    })
    this.init()
  },
  async getListApi (params) {
    const {searchType} = this.data
    const res = await getOrderList({
      ...params,
      orderState: searchType,
    })
    this.setData({
      loading: false,
    })
    try{
      return res.data.data?.map(n => ({
        ...n,
        plateNo1: n.plateNo?.substring(0,2),
        plateNo2: n.plateNo?.substring(2),
        startDate: n?.startDate?.replace(/-/g, '.')?.split(' ')[0],
        endDate:n?.endDate?.replace(/-/g, '.')?.split(' ')[0],
      }))
    }catch (e) {
      console.log(e)
      return  []
    }
  },
  payHandler ({currentTarget:{dataset: {item}}}) {
    this.selectComponent('#popPay')?.accquireOrderInfo(item.payOrderID)
    this.setData({
      isShowPay: true,
    })
  },
  async cancelOrder ({currentTarget:{dataset: {item}}}) {
    this.setData({
      isShowConfirm: true,
      confirmContent: '确定取消订单？',
    })
    try{
      await this.selectComponent('#mcConfirm')?.data.promise
    }catch (e) {
      return
    }
    cancelOrder({
      id: item.id,
    }).then(res => {
      if (res.bizCode !== 1) {
        return
      }
      this.init()
      setTimeout(() => {
        common.showToast('取消成功')
      }, 500)
    })
  },
  async refundOrder ({currentTarget:{dataset: {item}}}) {
    this.setData({
      isShowConfirm: true,
      confirmContent: '确定退款并取消订单？',
    })
    try{
      await this.selectComponent('#mcConfirm')?.data.promise
    }catch (e) {
      return
    }
    refundOrder({
      id: item.id,
    }).then(res => {
      if (res.bizCode !== 1 && res.data) {
        return
      }
      this.init()
      setTimeout(() => {
        common.showToast('退款成功')
      }, 500)
    })
  },
  cancel () {
    this.setData({
      isShowConfirm: false,
    })
  },
}))


import master from '../../../utils/app/master'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
import {getParkInvoiceOrderList, preOpenInvoiceOrder} from './api'
import common from '../../../utils/common'

Page(master.build({
  behaviors: [paginationBehaviors],
  data: {
    list: [],
    checkedIndex: '',
    disabled: true,
  },
  onLoad () {
    this.getList()
  },
  onShow () {
    this.getListInit()
    this.setData({
      checkedIndex: '',
      disabled: true,
    })
  },
  async getListApi (params) {
    const {sT: startTime, eT: endTime, pN: plateNo} = this.options
    const res = await getParkInvoiceOrderList({
      ...params,
      startTime:`${startTime} 00:00:00`, 
      endTime: `${endTime} 23:59:59`,
      plateNo: decodeURIComponent(plateNo),
    })
    return res.data || []
  },
  changeChecked ({currentTarget: {dataset: {index, status}}}) {
    if (status !== 0) {
      this.preOpen({}, index)
      return
    }
    this.setData({
      [`list[${index}].selected`]: !this.data.list[index].selected,
    })
    this.setBtnStatus()
  },
  setBtnStatus () {
    this.setData({
      disabled: !this.data.list.some(n => n.selected),
    })
  },
  preOpen (e, index) {
    const {list, checkedIndex} = this.data
    let selectedList = list.filter(n => n.selected)
    if (selectedList?.length === 1) { 
      index = list.findIndex(n => n.selected)
      selectedList = []
    }
    const {
      bill_code: billCode,
      bill_id: billId,
      car_no: carNo,
      enter_time: enterTime,
      leave_time: leaveTime,
      pay_value: payValue,
    }
      = list[index || index === 0 ? index : checkedIndex] || {}
    preOpenInvoiceOrder({
      'bill_order_list': selectedList,
      'bill_code': billCode,
      'bill_id': billId,
      'car_no': carNo,
      'enter_time': enterTime,
      'leave_time': leaveTime,
      'pay_value': payValue,
      UUID: common.getLigthUID(),
    }).then(res => {
      if (res.bizCode === 1) {
        this.setData({
          disabled: true,
        })
        common.goRoutePage(res.data.returnUrl)
      }
    })
  },
}))

import master from '../../../utils/app/master'
import common from '../../../utils/common'
import {getModulesByName} from '../../../extra/apis/common'

Page(master.build({
  data: {
    ...(function () {
      const now = new Date()
      const lastMonth = new Date(now - 1000 * 60 * 60 * 24 * 30)

      return {
        startDate: common.dateFormat(lastMonth, 'yyyy-MM-dd'),
        endDate: common.dateFormat(now, 'yyyy-MM-dd'),
      }
    }()),
  },
  onLoad () {
    this.getConfig()
  },
  getConfig () {
    getModulesByName({
      templateName: '开票配置',
    }).then(res => {
      if (res.bizCode !== 1) {
        return
      }
      const item = res.data?.find(n => n.name === '说明')
      this.setData({
        desc: item.elementList[0]?.property?.desc?.value,
      })
    })
  },
  timeChange ({detail: {value}, currentTarget: {dataset: {name}}}) {
    console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', name, value)
    this.setData({
      [name]: value,
    })
  },
  plateChange ({detail: {isDisabled, plateNo}}) {
    this.setData({
      plateNo: isDisabled ? '' : plateNo,
    })
  },
  openHandler () {
    const {startDate: sT, endDate: eT, plateNo: pN} = this.data
    const {domain, mallId} = getApp().globalData
    common.goRoutePage(`${domain}a/custom/${mallId}/yjhj/invoiceList?pN=${encodeURIComponent(pN)}&sT=${sT}&eT=${eT}`)

  },
}))

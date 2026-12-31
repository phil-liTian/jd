import master from '../../../utils/app/master'
import common from '../../../utils/common'
import {getPageUrl} from '../../../extra/extraUtils/extraUtils'
import {getProductList, createOrder, getProductDayPartStockList, getProductPriceList,getProductDetail, getOrderList} from '../apis/index'

Page(master.build({
  data: {
    showPopup: false,
    panelType: '',
    currentType: 1,
    currentProduct: 0,
    count: 1,
    ...getPageUrl([{
      name: 'orderList',
      pre: 'custom',
      next: 'mgTicket/orderList?type=',
    }]),
  },
  async onLoad () {
    this.setData({
      today: common.dateFormat(new Date(), 'yyyy年MM月dd日'),
    })
    this.getProductList(0)
    this.getOrderCount(0)
    this.getOrderCount(1)
    await this.getProductList(1)
    this.changeType({
      currentTarget: {
        dataset: {
          type: 1,
        },
      },
    })
  },
  getProductList (currentType) {
    return getProductList({
      pageIndex: 1,
      pageSize: 4,
      isCurrentDate: currentType,
    }).then(res => {
      if(res.d.bizCode !== 1) {
        return
      }
      const list =  res.d.data.list
      this.setData({
        [`productList${currentType}`]: list,
      })
    })
  },
  getOrderCount (currentType) {
    getOrderList({
      pageIndex: 1,
      pageSize: 20,
      isCurrentDate: currentType,
    }).then(res => {
      if(res.d.bizCode !== 1) {
        return
      }
      this.setData({
        [`orderCount${currentType}`]: res.d?.data?.list?.reduce((res, n)=>{
          if([0, 1].includes(n.orderStatus)) {
            res += 1
          }
          return res
        }, 0),
      })
    })
  },
  getSessionList () {
    const {currentProduct, productList, selectedItem, currentType} = this.data
    const product = productList[currentProduct]
    const date = currentType === 1 ?new Date(): new Date(selectedItem.date)
    if(!date) {
      return
    }
    getProductDayPartStockList({
      date: common.dateFormat(date, 'yyyy-MM-dd'),
      productCode: product.code,
    }).then(res => {
      if(res.d.bizCode !== 1) {
        return
      }
      this.setData({
        sessionList: res.d.data,
      })

    })
  },
  getProductPriceList () {
    let nextFiveDays = this.getNextFiveDays()
    const {currentProduct, productList} = this.data
    const product = productList[currentProduct]
    getProductPriceList({
      startDate: common.dateFormat(new Date(nextFiveDays[0].date), 'yyyy-MM-dd'),
      endDate: common.dateFormat(new Date(nextFiveDays[4].date), 'yyyy-MM-dd'),
      productCode: product.code,
    }).then(res => {
      if(res.d.bizCode !== 1) {
        return
      }
      const list =  res.d.data
      let selectedItem = null
      nextFiveDays = nextFiveDays.map(day => {
        const item = list.find(n => {
          return new Date(+n.date).getTime() === new Date(day.date).getTime()
        })
        if(!selectedItem) {
          selectedItem = day
        }

        return {
          hasSession: !!item,
          ...(item || {}),
          ...day,
        }
      })
      this.setData({
        nextFiveDays,
        selectedItem,
      })
      this.getSessionList()

    })
  },
  getNextFiveDays () {
    const today = new Date(`${common.dateFormat(new Date(), 'yyyy/MM/dd')} 00:00:00`)
    const weeks = ['周日', '周一', '周二', '周三', '周四', '周五', '周六']
    const nextFiveDays = []

    for (let i = 1; i <= 5; i++) {
      const nextDay = new Date(today.getTime() + i * 24 * 60 * 60 * 1000)
      nextFiveDays.push({
        dateStr: common.dateFormat(nextDay, 'dd'),
        weekdayStr: weeks[nextDay.getDay()],
        date: nextDay.getTime(),
        dateFormatStr: common.dateFormat(nextDay, 'yyyy年MM月dd日'),
      })
    }
    return nextFiveDays
  },
  changeSession ({currentTarget: {dataset: {index}}}) {
    this.setData({
      selectedSessionIndex: index,
    })

  },
  changeDate ({currentTarget: {dataset: {item}}}) {
    this.setData({
      selectedItem: item,
    })
    this.getSessionList()
  },
  changeType ({currentTarget: {dataset: {type}}}) {
    this.setData({
      currentType: type,
    })
    this.setData({
      productList: this.data[`productList${type}`],
      selectedItem: null,
      selectedSessionIndex: null,
      currentProduct: 0,
    })
    if(type === 0) {
      this.getProductPriceList()
    }else {
      this.getSessionList()
    }
  },
  changeProduct ({currentTarget: {dataset: {index}}}) {
    this.setData({
      currentProduct: index,
      selectedSessionIndex: null,
      selectedItem: null,
    })
    this.getSessionList()
    if(this.data.currentType === 0) {
      this.getProductPriceList()
    }
  },
  changeCount ({currentTarget: {dataset: {type}}}) {
    const {count} = this.data
    const dis = type === 'minus' ? -1 : 1
    this.setData({
      count: Math.max(count + dis, 1),
    })
  },
  beforeSubmit () {
    const {currentProduct, productList, selectedSessionIndex } = this.data
    const product = productList[currentProduct]
    if(!selectedSessionIndex && selectedSessionIndex !== 0) {
      common.showToast('请选择预约时间段')
      return
    }
    getProductDetail({
      productCode: product.code,
    }).then(res => {
      if(res.d.bizCode !== 1) {
        return
      }
      this.setData({
        rule: res.d?.data?.productConfig?.bookRemind,
        showPopup: true,
        panelType: 'rule',
      })
    })
  },
  submit () {
    const {currentProduct, productList, count, currentType, selectedItem, sessionList, selectedSessionIndex} = this.data
    const product = productList[currentProduct]
    const session = sessionList?.[selectedSessionIndex] || {}

    createOrder({
      productCode: product.code,
      quantity: count,
      useDate: currentType === 1? common.dateFormat(new Date(), 'yyyy-MM-dd') : common.dateFormat(new Date(selectedItem.date), 'yyyy-MM-dd'),
      daypartName: session.daypartName,
      daypartEndTime: session.daypartEndTime,
      daypartStartTime: session.daypartStartTime,
    }).then(res => {
      if(res.d.bizCode !== 1) {
        this.setData({
          showPopup: true,
          panelType: 'error',
          error: res.d.msg,

        })
        return
      }
      this.setData({
        showPopup: true,
        panelType: 'success',
      })

    })
  },
  closeHandler () {
    this.setData({
      showPopup: false,
    })
  },

  showPopup ({currentTarget: {dataset: {type, item}}}) {
    this.setData({
      panelType: type,
      showPopup: true,
      currentItem: item,
    })
  },
}))

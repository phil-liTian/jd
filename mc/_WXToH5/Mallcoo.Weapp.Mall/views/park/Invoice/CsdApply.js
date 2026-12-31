// views/park/Invoice/CsdApply.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')

Page(
  master.build({
    data: {
      pid: 0,
      headTitle: '申请开票',
      activeName: 1,
      tabList: [{ label: '可开票' }, { label: '已开票' }],
      state1: {
        pageIndex: 1,
        pageSize: 10,
        isLoading: false,
        isOver: false,
        list: [],
        isCheckInvoice: false,
      },
      state2: {
        pageIndex: 1,
        pageSize: 10,
        isLoading: false,
        isOver: false,
        list: [],
        isCheckInvoice: true,
      },
      selectData: [],
      selectAll: false,
      selectDataIDs: [],
      totalAmount: 0,
      windowScrollHeight: getApp().globalData.windowHeight - (getApp().globalData.statusBarHeight + 44),
      topValue: getApp().globalData.statusBarHeight + 44,
    },
    onLoad(options) {
      const { pid, type } = options
      this.data.pid = pid
      this.setData({ activeName: +type || 1 })
    },
    onShow() {
      this.setData({ selectData: [], selectDataIDs: [], selectAll: false, totalAmount: 0, 'state1.list': [], 'state2.list': [] })
      this.getList({ first: true, state: `state${this.data.activeName}` })
    },
    getSelectDataIDs() {
      return this.data.selectData.map(item => item.OrderID)
    },
    getTotalAmount() {
      if (!this.data.selectData.length) return 0
      const amount = this.data.selectData.reduce((total, cur) => {
        return total + cur.NeedPayAmount
      }, 0)
      return common.priceToYuan(amount)
    },
    getSelectAll() {
      return this.data.state1.list.length === this.data.selectData.length && this.data.selectData.length > 0
    },
    loadMore() {
      this.getList({ first: false, state: `state${this.data.activeName}` })
    },
    async handleApplyInvoice() {
      if (!this.data.selectDataIDs.length) return
      wx.showLoading({
        title: '申请中...',
        mask: true,
      })
      common.invokeAPI(
        `${getApp().globalData.domain}api/park/Invoice/Apply`,
        {
          MallID: getApp().globalData.mallId,
          OrderIDs: this.data.selectDataIDs,
          UUID: await common.getLigthUID(),
        },
        {
          successCallback: res => {
            if (res?.m === 1 && res.d) {
              common.goRoutePage(`${getApp().globalData.domain}v/park/invoice/csdDetails?id=${res.d.ID}`)
            } else {
              this.gotoParkErrorPage({
                pid: this.data.pid,
                msg: res?.e || '车场暂不支持申领发票',
              })
            }
            wx.hideLoading()
          },
          errorCallback: res => {
            this.gotoParkErrorPage({
              pid: this.data.pid,
              msg: res?.e || '车场暂不支持申领发票',
            })
            wx.hideLoading()
          },
        }
      )
    },
    async getList({ first, state }) {
      if (first) {
        this.setData({ [`${state}.isLoading`]: false })
        this.setData({ [`${state}.isOver`]: false })
        this.setData({ [`${state}.pageIndex`]: 1 })
        this.setData({ [`${state}.list`]: [] })
      }

      if (this.data[state].isLoading || this.data[state].isOver) return

      this.setData({ [`${state}.isLoading`]: true })

      common.invokeAPI(
        `${getApp().globalData.domain}api/park/ParkFee/InvoiceList`,
        {
          MallID: getApp().globalData.mallId,
          IsCheckInvoice: this.data[state].isCheckInvoice,
          pageIndex: this.data[state].pageIndex,
          pageSize: this.data[state].pageSize,
          UUID: await common.getLigthUID(),
        },
        {
          successCallback: async res => {
            if (res.m === 1) {
              const result = res.d || []
              result.forEach(item => {
                item.displayNeedPayAmount = this.convertPriceToYuan(item.NeedPayAmount)
                item.displayParkingMinutes = this.convertMinutesToDHM(item.ParkingMinutes)
                item.selected = false
              })
              if (result?.length) {
                const newList = this.data[state].pageIndex === 1 ? result : this.data[state].list.concat(result)
                this.setData({ [`${state}.list`]: newList }, () => {
                  if (state === 'state1') {
                    this.setData({
                      selectAll: false,
                    })
                  }
                })

                if (result.length < this.data[state].pageSize) {
                  this.setData({ [`${state}.isOver`]: true })
                } else {
                  this.setData({ [`${state}.isOver`]: false })
                  this.setData({ [`${state}.pageIndex`]: this.data[state].pageIndex + 1 })
                }
              } else {
                this.setData({ [`${state}.isOver`]: true })
              }
              this.setData({ [`${state}.isLoading`]: false })
            } else {
              this.setData({ [`${state}.isLoading`]: false })
              this.$common.showToast('加载失败')
            }
          },
          errorCallback: () => {
            this.setData({ [`${state}.isLoading`]: false })
            this.$common.showToast('加载失败')
          },
        }
      )
    },
    convertMinutesToDHM(minutes) {
      const days = Math.floor(minutes / 1440)
      const hours = Math.floor((minutes % 1440) / 60)
      const remainingMinutes = minutes % 60

      let dhmString = ''
      if (days > 0) {
        dhmString += `${days}天`
      }
      if (hours > 0 || days > 0) {
        dhmString += `${hours}小时`
      }
      if (remainingMinutes > 0 || hours > 0 || days > 0) {
        dhmString += `${remainingMinutes}分钟`
      }

      return dhmString || '0分钟'
    },
    convertPriceToYuan(value) {
      if (value === undefined) return ''
      return common.priceToYuan(value)
    },
    handleClickTab(e) {
      const { index } = e.currentTarget.dataset
      if (this.data.activeName === index + 1) return
      this.setData({ activeName: index + 1 })
      console.log('this.data.activeName:', this.data.activeName)
      if (!this.data[`state${this.data.activeName}`].list.length) {
        this.getList({ first: true, state: `state${this.data.activeName}` })
      }
    },
    toggleCheckOne(e) {
      const { id, index } = e.currentTarget.dataset
      const curItem = this.data.state1.list[index]
      const find_index = this.data.selectData.findIndex(item => item.OrderID === id)
      if (find_index !== -1) {
        const newSelectData = [...this.data.selectData]
        newSelectData.splice(find_index, 1)
        this.setData({ selectData: newSelectData })
      } else {
        this.setData({ selectData: [...this.data.selectData, curItem] })
      }
      this.setData({
        [`state1.list[${index}].selected`]: !curItem.selected,
      })
      this.updatePageData()
    },
    toggleCheckAll() {
      const list = JSON.parse(JSON.stringify(this.data.state1.list))
      if (this.data.selectAll) {
        this.setData({ selectData: [] })
        list.forEach(item => {
          item.selected = false
        })
        this.setData({
          'state1.list': list,
        })
      } else {
        this.setData({ selectData: JSON.parse(JSON.stringify(this.data.state1.list)) })
        list.forEach(item => {
          item.selected = true
        })
        this.setData({
          'state1.list': list,
        })
      }
      this.updatePageData()
    },
    updatePageData() {
      this.setData({
        selectAll: this.getSelectAll(),
        selectDataIDs: this.getSelectDataIDs(),
        totalAmount: this.getTotalAmount(),
      })
    },
    gotoParkErrorPage(options) {
      common.goRoutePage(
        `${getApp().globalData.domain}a/parking/${getApp().globalData.mallId}/Error/Error?pid=${options.pid}&msg=${encodeURIComponent(options.msg)}`
      )
    },
  })
)

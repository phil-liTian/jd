var util = require('../utils/util.js')
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
const app = getApp()

Page(
  master.build({
    data: {
      pid: 0,
      headTitle: '申请开票',
      mallList: [],
      selectedMall: {},
      showMallPicker: false,
      invoiceType: 0, // 0=未知 1=ApplyInvoice方式 其他=CsdApply方式
      // ApplyInvoice 模式数据
      applyState: {
        orderList: [],
        pageIndex: 1,
        pageSize: 10,
        hasData: false,
        loadData: true,
        loading: false,
        loadText: '加载中',
        showLoadText: true,
        btnEnable: false,
        isCheckAll: false,
        totalAmount: 0,
        isParkInvoice: false,
        curParkID: 0,
        hasCheckedCount: 0,
        IsPark: 0,
      },
      isShow_modal: false,
      content_modal: '',
      // CsdApply 模式数据
      activeName: 1,
      tabList: [{ label: '可开票' }, { label: '已开票' }],
      state1: { pageIndex: 1, pageSize: 10, isLoading: false, isOver: false, list: [], isCheckInvoice: false },
      state2: { pageIndex: 1, pageSize: 10, isLoading: false, isOver: false, list: [], isCheckInvoice: true },
      selectData: [],
      selectAll: false,
      selectDataIDs: [],
      csdTotalAmount: 0,
      topValue: app.globalData.statusBarHeight + 44,
      windowScrollHeight: app.globalData.windowHeight - (app.globalData.statusBarHeight + 44),
      scrollViewHeight: app.globalData.windowHeight - (app.globalData.statusBarHeight + 44) - 88,
    },
    onLoad (options) {
      this.data.pid = options.pid || 0
      var tab = parseInt(options.tab) || 1
      var mallid = options.mallid || options.mallId || options.MallID || ''
      this.setData({ mallID: app.globalData.mallId, activeName: tab, paramMallId: mallid })
      this.getMallList()
    },
    onShow () {
      // 首次由getMallList回调触发getInvoiceSet，后续onShow才调用
      if (this.data.selectedMall && this.data.selectedMall.MallID) {
        this.getInvoiceSet()
      }
    },

    // ========== 商场选择 ==========
    async getMallList () {
      common.invokeAPI(
        `${app.globalData.domain}api/park/park/GetAllMallList`,
        { MallID: app.globalData.mallId, UUID: await common.getLigthUID() },
        {
          successCallback: res => {
            if (res.m === 1 && res.d && res.d.length > 0) {
              var list = res.d
              // 按InvoiceType从大到小排序
              list.sort(function (a, b) {
                return (b.InvoiceType || 0) - (a.InvoiceType || 0)
              })
              // InvoiceType=0的标记为不可点击
              for (var i = 0; i < list.length; i++) {
                if (!list[i].InvoiceType || list[i].InvoiceType === 0) {
                  list[i].disabled = true
                  list[i].DisplayName = `${list[i].MallName}（暂不支持线上开票）`
                } else {
                  list[i].disabled = false
                  list[i].DisplayName = list[i].MallName
                }
              }
              this.setData({ mallList: list })
              // 根据参数mallid自动选中商场
              var targetMallId = this.data.paramMallId || app.globalData.mallId
              var validList = list.filter(function (item) { return !item.disabled })
              var matched = validList.find(function (item) { return item.MallID == targetMallId })
              var selected = matched || validList[0] || {}
              if (selected.MallID) {
                this.setData({ selectedMall: selected })
                this.getInvoiceSet()
              }
            }
          },
          errorCallback: () => {},
        }
      )
    },
    toggleMallPicker () {
      this.setData({ showMallPicker: !this.data.showMallPicker })
    },
    closeMallPicker () {
      this.setData({ showMallPicker: false })
    },
    selectMall (e) {
      var index = e.currentTarget.dataset.index
      var mall = this.data.mallList[index]
      if (mall.disabled) return
      // 已选中的点击不做任何操作（单选不可取消）
      if (mall.MallID === this.data.selectedMall.MallID) return
      this.setData({
        selectedMall: mall,
        showMallPicker: false,
      })
      this.getInvoiceSet()
    },

    // ========== 开票类型判断 ==========
    getInvoiceSet () {
      var self = this
      var mallID = self.data.selectedMall.MallID || app.globalData.mallId
      util.invokeAPI_Util(util.apiPrefix('/Invoice/InvoiceSet'), { MallID: mallID }).then(res => {
        if (res.m == 1 && res.d != null) {
          var invoiceType = res.d.InvoiceType || 1
          self.setData({ invoiceType: invoiceType })
          self.resetAllState()
          self.refreshList()
        }
      })
    },
    resetAllState () {
      this.setData({
        // ApplyInvoice
        'applyState.orderList': [],
        'applyState.pageIndex': 1,
        'applyState.hasData': false,
        'applyState.loadData': true,
        'applyState.loading': false,
        'applyState.loadText': '加载中',
        'applyState.showLoadText': true,
        'applyState.btnEnable': false,
        'applyState.isCheckAll': false,
        'applyState.totalAmount': 0,
        'applyState.curParkID': 0,
        'applyState.hasCheckedCount': 0,
        // CsdApply
        selectData: [],
        selectAll: false,
        selectDataIDs: [],
        csdTotalAmount: 0,
        'state1.list': [],
        'state1.pageIndex': 1,
        'state1.isOver': false,
        'state1.isLoading': false,
        'state2.list': [],
        'state2.pageIndex': 1,
        'state2.isOver': false,
        'state2.isLoading': false,
      })
    },
    refreshList () {
      if (this.data.activeName === 1) {
        // 可开票tab
        if (this.data.invoiceType == 1) {
          this.getApplyList()
        } else {
          this.getCsdList({ first: true, state: 'state1' })
        }
      } else {
        // 已开票tab
        if (this.data.invoiceType == 1) {
          this.getInvoiceOrderList({ first: true })
        } else {
          this.getCsdList({ first: true, state: 'state2' })
        }
      }
    },

    // ========== ApplyInvoice 模式 ==========
    getApplyList () {
      var self = this
      if (!self.data.applyState.loadData) return
      var postData = {
        MallID: self.data.selectedMall.MallID || app.globalData.mallId,
        IsCheckInvoice: true,
        pageIndex: self.data.applyState.pageIndex,
        pageSize: self.data.applyState.pageSize,
        UUID: common.getLigthUID(),
      }
      self.setData({ 'applyState.loading': true })
      util.invokeAPI_Util(util.apiPrefix('/ParkFee/GetListICenter'), postData).then(res => {
        self.setData({ 'applyState.loading': false })
        var result = res.d
        var _pageIndex = self.data.applyState.pageIndex
        if (_pageIndex == 1 && (result == null || result.length == 0)) {
          self.setData({
            'applyState.loadData': false,
            'applyState.hasData': false,
            'applyState.showLoadText': false,
          })
        } else if (result == null || result.length == 0) {
          self.setData({
            'applyState.loadData': false,
            'applyState.loadText': '以上为全部',
            'applyState.showLoadText': false,
          })
        } else {
          for (var i = 0; i < result.length; i++) {
            result[i].FreeAmount = util.priceToYuan((result[i].ParkingFee - result[i].NeedPayAmount))
            result[i].NeedPayAmount = util.priceToYuan(result[i].NeedPayAmount)
            if (result[i].PayTime) {
              result[i].PayTime = common.dateFormat(result[i].PayTime, 'yyyy-MM-dd HH:mm')
            }
            result[i].isChecked = false
            if (self.data.applyState.isParkInvoice) {
              result[i].disabled = (self.data.applyState.curParkID != 0 && result[i].ParkID != self.data.applyState.curParkID)
            }
          }
          var list = self.data.applyState.orderList.concat(result)
          var isCheckAll = list.filter(i => !i.isChecked).length == 0
          if (result.length < self.data.applyState.pageSize) {
            self.setData({
              'applyState.isCheckAll': isCheckAll,
              'applyState.hasData': true,
              'applyState.orderList': list,
              'applyState.loadData': false,
              'applyState.loadText': '以上为全部',
            })
          } else {
            self.setData({
              'applyState.isCheckAll': isCheckAll,
              'applyState.hasData': true,
              'applyState.orderList': list,
              'applyState.pageIndex': _pageIndex + 1,
            })
          }
        }
      }).catch(() => {
        wx.showToast({ icon: 'none', title: '加载失败' })
      })
    },
    getApplyMore () {
      if (!this.data.applyState.loading) {
        this.getApplyList()
      }
    },
    applyCheckOne (e) {
      var self = this
      var list = self.data.applyState.orderList
      var total = self.data.applyState.totalAmount
      var order = list.find(item => item.OrderID == e.currentTarget.dataset.id)
      if (self.data.applyState.isParkInvoice) {
        if (self.data.applyState.curParkID == 0) {
          self.data.applyState.curParkID = order.ParkID
          list.forEach(item => { item.disabled = item.ParkID != self.data.applyState.curParkID })
        }
        if (self.data.applyState.curParkID != order.ParkID) return
      }
      if (order.disabled) return
      if (!order.isChecked) {
        total += order.NeedPayAmount - 0
        self.data.applyState.hasCheckedCount++
      } else {
        total -= order.NeedPayAmount - 0
        self.data.applyState.hasCheckedCount--
      }
      order.isChecked = !order.isChecked
      if (self.data.applyState.isParkInvoice && self.data.applyState.hasCheckedCount == 0) {
        self.data.applyState.curParkID = 0
        list.forEach(item => { item.disabled = false })
      }
      var allCheck = order.isChecked ? list.filter(i => !i.isChecked).length == 0 : false
      self.setData({
        'applyState.isCheckAll': allCheck,
        'applyState.orderList': list,
        'applyState.btnEnable': total > 0,
        'applyState.totalAmount': util.signFigures(total),
      })
    },
    applyCheckAll () {
      if (this.data.applyState.isParkInvoice) return
      var list = this.data.applyState.orderList
      var checkAll = this.data.applyState.isCheckAll
      var total = 0
      for (var i = 0; i < list.length; i++) {
        if (list[i].disabled) continue
        list[i].isChecked = !checkAll
        if (!checkAll) total += list[i].NeedPayAmount - 0
      }
      this.setData({
        'applyState.isCheckAll': !checkAll,
        'applyState.orderList': list,
        'applyState.btnEnable': total > 0,
        'applyState.totalAmount': util.signFigures(total),
      })
    },
    applyConfirm () {
      var self = this
      if (self.data.applyState.loading) return
      self.setData({ 'applyState.loading': true })
      var list = self.data.applyState.orderList
      var orderIds = []
      for (var i = 0; i < list.length; i++) {
        if (list[i].isChecked) orderIds.push(list[i].OrderID)
      }
      if (orderIds.length == 0) return
      var PkIds = [self.data.applyState.curParkID]
      var postData = {
        UID: self.uid || 0,
        MallID: self.data.selectedMall.MallID || app.globalData.mallId,
        OrderIDs: orderIds,
        ReturnUrl: `${self.data.mDomain}/${app.globalData.mallId}/Order/List?pid=${self.data.pid}`,
        IsPark: self.data.applyState.IsPark,
        PkIds: PkIds,
        UUID: common.getLigthUID(),
      }
      util.invokeAPI_Util(util.apiPrefix('/Invoice/ApplyIC'), postData).then(res => {
        self.setData({ 'applyState.loading': false })
        if (res != null && res.d != null) {
          if (res.m != 1) {
            self.setData({ isShow_modal: true, content_modal: res.e || '' })
            return
          }
          if (!common.isNullOrEmpty(res.d.ReturnUrl)) {
            util.newGoToPage(res.d.ReturnUrl)
          } else if (!common.isNullOrEmpty(res.d.InvoiceOrderNo)) {
            util.newGoToPage(`${self.data.siteDomain_invoiceCenter}/${app.globalData.mallId}/Invoice/Apply?orderno=${res.d.InvoiceOrderNo}`)
          }
        }
      }).catch(res => {
        self.setData({ 'applyState.loading': false })
        if (res && res.m != undefined) {
          self.setData({ isShow_modal: true, content_modal: res.e || '' })
          return
        }
        wx.showToast({ icon: 'none', title: '开票失败' })
      })
    },

    // ========== CsdApply 模式 ==========
    handleClickTab (e) {
      var index = e.currentTarget.dataset.index
      if (this.data.activeName === index + 1) return
      this.setData({ activeName: index + 1 })
      // 切换tab时加载对应数据
      if (this.data.activeName === 1) {
        if (this.data.invoiceType == 1) {
          this.setData({ 'applyState.loadData': true, 'applyState.pageIndex': 1, 'applyState.orderList': [] })
          this.getApplyList()
        } else {
          this.getCsdList({ first: true, state: 'state1' })
        }
      } else {
        if (this.data.invoiceType == 1) {
          this.getInvoiceOrderList({ first: true })
        } else {
          this.getCsdList({ first: true, state: 'state2' })
        }
      }
    },
    // ========== 发票中心已开票列表（invoiceType==1时已开票tab） ==========
    getInvoiceOrderList ({ first }) {
      if (first) {
        this.setData({
          'state2.isLoading': false,
          'state2.isOver': false,
          'state2.pageIndex': 1,
          'state2.list': [],
        })
      }
      if (this.data.state2.isLoading || this.data.state2.isOver) return
      this.setData({ 'state2.isLoading': true })
      var postData = {
        MallID: this.data.selectedMall.MallID || app.globalData.mallId,
        PageIndex: this.data.state2.pageIndex,
        PageSize: this.data.state2.pageSize,
        UID: common.getUid() || '',
        RefId: common.getLigthUID(),
      }
      common.invokeAPI(`${api.ApiRootUrl_Invoicecenter}InvoiceOrder/QueryInvoiceOrderList`, postData, {
        successCallback: res => {
          if (res == null || res.d == null || res.d.length < 1) {
            this.setData({ 'state2.isOver': true, 'state2.isLoading': false })
            return
          }
          var result = res.d
          result.forEach(item => {
            item.displayNeedPayAmount = this.convertPriceToYuan(item.Amount)
            item.ParkName = item.MallName || ''
            item.InvoiceOrderNo = item.InvoiceOrderNo || ''
            item.url = this.filterUrl(item)
          })
          var newList = this.data.state2.pageIndex === 1 ? result : this.data.state2.list.concat(result)
          this.setData({ 'state2.list': newList })
          if (result.length < this.data.state2.pageSize) {
            this.setData({ 'state2.isOver': true })
          } else {
            this.setData({ 'state2.pageIndex': this.data.state2.pageIndex + 1 })
          }
          this.setData({ 'state2.isLoading': false })
        },
        errorCallback: () => {
          this.setData({ 'state2.isLoading': false })
          wx.showToast({ icon: 'none', title: '加载失败' })
        },
      })
    },

    async getCsdList ({ first, state }) {
      if (first) {
        this.setData({
          [`${state}.isLoading`]: false,
          [`${state}.isOver`]: false,
          [`${state}.pageIndex`]: 1,
          [`${state}.list`]: [],
        })
      }
      if (this.data[state].isLoading || this.data[state].isOver) return
      this.setData({ [`${state}.isLoading`]: true })
      common.invokeAPI(
        `${app.globalData.domain}api/park/ParkFee/InvoiceList`,
        {
          MallID: this.data.selectedMall.MallID || app.globalData.mallId,
          IsCheckInvoice: this.data[state].isCheckInvoice,
          pageIndex: this.data[state].pageIndex,
          pageSize: this.data[state].pageSize,
          UUID: await common.getLigthUID(),
        },
        {
          successCallback: res => {
            if (res.m === 1) {
              var result = res.d || []
              result.forEach(item => {
                item.displayNeedPayAmount = this.convertPriceToYuan(item.NeedPayAmount)
                item.displayParkingMinutes = this.convertMinutesToDHM(item.ParkingMinutes)
                item.selected = false
              })
              if (result.length) {
                var newList = this.data[state].pageIndex === 1 ? result : this.data[state].list.concat(result)
                this.setData({ [`${state}.list`]: newList })
                if (state === 'state1') this.setData({ selectAll: false })
                if (result.length < this.data[state].pageSize) {
                  this.setData({ [`${state}.isOver`]: true })
                } else {
                  this.setData({ [`${state}.pageIndex`]: this.data[state].pageIndex + 1 })
                }
              } else {
                this.setData({ [`${state}.isOver`]: true })
              }
            } else {
              this.$common.showToast('加载失败')
            }
            this.setData({ [`${state}.isLoading`]: false })
          },
          errorCallback: () => {
            this.setData({ [`${state}.isLoading`]: false })
            this.$common.showToast('加载失败')
          },
        }
      )
    },
    csdLoadMore () {
      if (this.data.activeName === 2 && this.data.invoiceType == 1) {
        this.getInvoiceOrderList({ first: false })
      } else {
        this.getCsdList({ first: false, state: `state${this.data.activeName}` })
      }
    },
    toggleCsdCheckOne (e) {
      var { id, index } = e.currentTarget.dataset
      var curItem = this.data.state1.list[index]
      var findIdx = this.data.selectData.findIndex(item => item.OrderID === id)
      if (findIdx !== -1) {
        var newSelect = [...this.data.selectData]
        newSelect.splice(findIdx, 1)
        this.setData({ selectData: newSelect })
      } else {
        this.setData({ selectData: [...this.data.selectData, curItem] })
      }
      this.setData({ [`state1.list[${index}].selected`]: !curItem.selected })
      this.updateCsdPageData()
    },
    toggleCsdCheckAll () {
      var list = JSON.parse(JSON.stringify(this.data.state1.list))
      if (this.data.selectAll) {
        this.setData({ selectData: [] })
        list.forEach(item => { item.selected = false })
      } else {
        this.setData({ selectData: JSON.parse(JSON.stringify(this.data.state1.list)) })
        list.forEach(item => { item.selected = true })
      }
      this.setData({ 'state1.list': list })
      this.updateCsdPageData()
    },
    updateCsdPageData () {
      var selectAll = this.data.state1.list.length === this.data.selectData.length && this.data.selectData.length > 0
      var ids = this.data.selectData.map(item => item.OrderID)
      var amount = this.data.selectData.length ? common.priceToYuan(this.data.selectData.reduce((t, c) => t + c.NeedPayAmount, 0)) : 0
      this.setData({ selectAll: selectAll, selectDataIDs: ids, csdTotalAmount: amount })
    },
    async handleCsdApplyInvoice () {
      if (!this.data.selectDataIDs.length) return
      wx.showLoading({ title: '申请中...', mask: true })
      common.invokeAPI(
        `${app.globalData.domain}api/park/Invoice/Apply`,
        {
          MallID: this.data.selectedMall.MallID || app.globalData.mallId,
          OrderIDs: this.data.selectDataIDs,
          UUID: await common.getLigthUID(),
        },
        {
          successCallback: res => {
            wx.hideLoading()
            if (res && res.m === 1 && res.d) {
              common.goRoutePage(`${app.globalData.domain}v/park/invoice/csdDetails?id=${res.d.ID}`)
            } else {
              this.gotoParkErrorPage({ pid: this.data.pid, msg: res && res.e || '车场暂不支持申领发票' })
            }
          },
          errorCallback: res => {
            wx.hideLoading()
            this.gotoParkErrorPage({ pid: this.data.pid, msg: res && res.e || '车场暂不支持申领发票' })
          },
        }
      )
    },

    // ========== 工具方法 ==========
    convertMinutesToDHM (minutes) {
      var days = Math.floor(minutes / 1440)
      var hours = Math.floor((minutes % 1440) / 60)
      var remaining = minutes % 60
      var str = ''
      if (days > 0) str += `${days}天`
      if (hours > 0 || days > 0) str += `${hours}小时`
      if (remaining > 0 || hours > 0 || days > 0) str += `${remaining}分钟`
      return str || '0分钟'
    },
    convertPriceToYuan (value) {
      if (value === undefined) return ''
      return common.priceToYuan(value)
    },
    gotoParkErrorPage (options) {
      common.goRoutePage(
        `${app.globalData.domain}a/parking/${this.data.selectedMall.MallID || app.globalData.mallId}/Error/Error?pid=${options.pid}&msg=${encodeURIComponent(options.msg)}`
      )
    },
    modal_confirm () {
      this.setData({ isShow_modal: false })
    },
    filterUrl (data) {
      let url = ''
      if (data.InvoiceStatus == 2 || data.InvoiceStatus == 3 || data.InvoiceStatus == -3) {
        url = `${getApp().globalData.domain}a/invoicecenter/${app.globalData.mallId}/Invoice/Detail?orderno=${data.InvoiceOrderNo}&InvoiceMallId=${this.data.selectedMall.MallID || app.globalData.mallId}`
      } else if (data.InvoiceStatus == 1) {
        url = `${getApp().globalData.domain}a/invoicecenter/${app.globalData.mallId}/Invoice/Apply?orderno=${data.InvoiceOrderNo}&InvoiceMallId=${this.data.selectedMall.MallID || app.globalData.mallId}`
      } else {
        url = ''
      }
      return url
    },
  })
)
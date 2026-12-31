const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')

const PAGE_SIZE = 10
// 接口值换算：接口值 = 金贝数 * 10，1 金贝 = 0.1 元 => 接口值 / 10 = 元
const toYuan = v => Number(((Number(v || 0) / 10).toFixed(2)))

Component({
  properties: {
    // 订单需支付金额（元），即猫酷自有营销优惠后的待支付金额
    needPayAmount: {
      type: null,
      value: 0,
      observer: function (newVal, oldVal) {
        if (newVal === oldVal) return
        this._refreshByAmount()
      },
    },
    // 是否禁用（例如不支持的订单类型）
    disabled: {
      type: Boolean,
      value: false,
    },
  },

  data: {
    showEntry: false,
    tabIndex: 0, // 0 可用券  1 不可用券
    useableList: [],
    unuseableList: [],
    currentList: [],
    useableTotal: 0,
    unuseableTotal: 0,
    useableCount: 0, // 入口行显示可用张数
    loading: false,
    loadingMap: { 0: false, 1: false },
    noMore: false,
    pageIndex: { 0: 1, 1: 1 },
    // 已确认选中的券号
    selectedCodes: [],
    deductPrice: 0,
    // 弹窗内临时选中
    tempSelectedCount: 0,
    tempDeductPrice: 0,
    goldDialog: {
      isShow: false,
      tit: '金珼券',
      isShowBottomBtn: false,
      isShowClose: true,
      height: 1108,
    },
  },

  lifetimes: {
    attached () {
      this.getGoldConchList(0, true)
      this.getGoldConchList(1, true)
    },
  },

  methods: {
    /**
     * 获取金珼券列表
     * @param {Number} tabIndex 0 可用 1 不可用
     * @param {Boolean} isReset 是否重置分页
     */
    getGoldConchList (tabIndex, isReset) {
      const self = this
      if (self.data.loadingMap[tabIndex]) return
      const listType = tabIndex == 0 ? 1 : 2
      const pageIndex = isReset ? 1 : self.data.pageIndex[tabIndex]
      const mallId = getApp().globalData.mallId
      const url = `${api.ApiRootUrl_Shopping}goldConch/list?_mid=${mallId}`

      const loadingKey = `loadingMap.${tabIndex}`
      self.setData({ [loadingKey]: true, loading: tabIndex == self.data.tabIndex })
      common.invokeAPI(
        url,
        {
          MallId: mallId,
          ListType: listType,
          PageIndex: pageIndex,
          PageSize: PAGE_SIZE,
        },
        {
          successCallback (res) {
            self.setData({ [loadingKey]: false, loading: false })
            if (!(res && res.m === 1)) return
            const data = res.d || {}
            const list = (data.List || []).map(item => self._formatItem(item))
            const key = tabIndex == 0 ? 'useableList' : 'unuseableList'
            const oldList = isReset ? [] : self.data[key]
            const newList = oldList.concat(list)
            const total = Number(data.Total || 0)
            const updateData = {}
            updateData[key] = newList
            updateData[tabIndex == 0 ? 'useableTotal' : 'unuseableTotal'] = total
            updateData[`pageIndex.${tabIndex}`] = pageIndex + 1
            if (tabIndex == 0) {
              updateData.useableCount = total
            }
            const otherTotal = tabIndex == 0 ? self.data.unuseableTotal : self.data.useableTotal
            updateData.showEntry = !self.data.disabled && (total > 0 || otherTotal > 0)
            self.setData(updateData, () => {
              self._refreshByAmount()
            })
          },
          errorCallback (err) {
            self.setData({ [loadingKey]: false, loading: false })
            console.log('金珼券列表获取失败', err)
          },
        }
      )
    },

    _formatItem (item) {
      const balanceYuan = toYuan(item.Balance)
      const sceneDesc = item.SceneDesc || ''
      return Object.assign({}, item, {
        balanceCoin: item.Balance,
        coinNum: item.CoinNum,
        balanceYuan: balanceYuan,
        timeDesc: this._formatTime(item.UseStartTime, item.UseEndTime),
        checked: false,
        grayed: false,
        sceneOverflow: this._isSceneOverflow(sceneDesc),
      })
    },

    // 适用范围是否超出 1 行：按字号与可用宽度估算
    _isSceneOverflow (desc) {
      if (!desc) return false
      const txt = `适用范围：${desc}`
      // 可用宽度 ≈ 卡片宽 686 - 左右内边距 88*2 - icon 24 - 间距 8 ≈ 478rpx
      // 字号 28rpx，中文按 1 字宽 ≈ 28rpx，故单行约容纳 17 字
      const maxChars = 17
      return txt.length > maxChars
    },

    _formatTime (start, end) {
      const fmt = t => {
        if (!t) return ''
        return String(t).replace('T', ' ').split(' ')[0].replace(/\//g, '-')
      }
      const s = fmt(start)
      const e = fmt(end)
      if (!s && !e) return ''
      return `${s}-${e}有效`
    },

    /**
     * 根据当前待支付金额，刷新置灰状态、抵扣金额
     */
    _refreshByAmount () {
      const self = this
      const needPay = Number(self.data.needPayAmount || 0)
      let list = self.data.useableList || []
      let sum = 0
      // 先按已勾选顺序累计，超额的券自动取消勾选
      list = list.map(item => {
        if (item.checked) {
          if (sum >= needPay) {
            // 已经满额，多余的取消勾选
            return Object.assign({}, item, { checked: false })
          }
          sum = Number((sum + item.balanceYuan).toFixed(2))
        }
        return item
      })
      // 已勾选余额之和 >= 需支付金额时，其余未勾选置灰
      const reachLimit = needPay > 0 && sum >= needPay
      list = list.map(item => Object.assign({}, item, { grayed: !item.checked && (reachLimit || needPay <= 0) }))

      const deduct = self._calcDeduct(list, needPay)
      const selectedCodes = list.filter(o => o.checked).map(o => o.CardCode)
      self.setData(
        {
          useableList: list,
          currentList: self.data.tabIndex == 0 ? list : self.data.unuseableList,
          selectedCodes: selectedCodes,
          deductPrice: deduct,
          tempSelectedCount: selectedCodes.length,
          tempDeductPrice: deduct,
          noMore: self._isNoMore(),
        },
        () => {
          self._emit()
        }
      )
    },

    _calcDeduct (list, needPay) {
      let sum = 0
      list.forEach(item => {
        if (item.checked) sum += Number(item.balanceYuan || 0)
      })
      sum = Number(sum.toFixed(2))
      if (needPay > 0 && sum > needPay) sum = Number(Number(needPay).toFixed(2))
      return sum
    },

    _isNoMore () {
      const tabIndex = this.data.tabIndex
      const list = tabIndex == 0 ? this.data.useableList : this.data.unuseableList
      const total = tabIndex == 0 ? this.data.useableTotal : this.data.unuseableTotal
      return list.length >= total
    },

    // 回抛选中结果给页面
    _emit () {
      const list = this.data.useableList || []
      const selected = list.filter(o => o.checked)
      this.triggerEvent('getGoldConch', {
        showEntry: this.data.showEntry,
        deductPrice: this.data.deductPrice,
        cardCodes: selected.map(o => o.CardCode),
        list: selected,
      })
    },

    handleShowGoldDialog () {
      if (this.data.disabled) return
      if (!this.data.useableCount && !this.data.unuseableTotal) {
        common.showToast('暂无可用金珼券')
        return
      }
      this.setData({
        'goldDialog.isShow': true,
        tabIndex: 0,
        currentList: this.data.useableList,
        tempSelectedCount: this.data.selectedCodes.length,
        tempDeductPrice: this.data.deductPrice,
        noMore: this._isNoMore(),
      })
    },

    closeGoldPop () {
      this.setData({ 'goldDialog.isShow': false })
    },

    handleChangeTab (e) {
      const index = Number(e.currentTarget.dataset.index)
      if (index === this.data.tabIndex) return
      const list = index == 0 ? this.data.useableList : this.data.unuseableList
      this.setData({ tabIndex: index, currentList: list }, () => {
        this.setData({ noMore: this._isNoMore() })
        if (!list.length) {
          this.getGoldConchList(index, true)
        }
      })
    },

    handleLoadMore () {
      if (this.data.loadingMap[this.data.tabIndex] || this._isNoMore()) return
      this.getGoldConchList(this.data.tabIndex, false)
    },

    // 整个券区域可点击选中
    handleSelectItem (e) {
      if (this.data.tabIndex != 0) return
      const index = Number(e.currentTarget.dataset.index)
      const list = (this.data.useableList || []).slice()
      const item = list[index]
      if (!item) return
      // 未勾选且置灰时不可选；已勾选的可以反选
      if (!item.checked && item.grayed) return
      const needPay = Number(this.data.needPayAmount || 0)
      list[index] = Object.assign({}, item, { checked: !item.checked })

      // 重新计算置灰
      let sum = 0
      list.forEach(o => {
        if (o.checked) sum += Number(o.balanceYuan || 0)
      })
      sum = Number(sum.toFixed(2))
      const reachLimit = needPay > 0 && sum >= needPay
      const newList = list.map(o => Object.assign({}, o, { grayed: !o.checked && (reachLimit || needPay <= 0) }))
      const deduct = this._calcDeduct(newList, needPay)

      this.setData({
        useableList: newList,
        currentList: newList,
        tempSelectedCount: newList.filter(o => o.checked).length,
        tempDeductPrice: deduct,
      })
    },

    // 适用范围：点击感叹号icon弹窗展示完整内容
    handleShowScenePop (e) {
      const desc = e.currentTarget.dataset.desc || ''
      if (!desc) return
      wx.showModal({
        title: '适用范围',
        content: desc,
        showCancel: false,
        confirmText: '知道了',
        confirmColor: '#aa6c35',
      })
    },

    handleSaveGold () {
      const list = this.data.useableList || []
      const selected = list.filter(o => o.checked)
      this.setData(
        {
          'goldDialog.isShow': false,
          selectedCodes: selected.map(o => o.CardCode),
          deductPrice: this.data.tempDeductPrice,
        },
        () => {
          this._emit()
        }
      )
    },

    // 对外：重置选择（页面金额变化导致需要清空时调用）
    resetSelected () {
      const list = (this.data.useableList || []).map(o => Object.assign({}, o, { checked: false, grayed: false }))
      this.setData(
        {
          useableList: list,
          currentList: this.data.tabIndex == 0 ? list : this.data.unuseableList,
          selectedCodes: [],
          deductPrice: 0,
          tempSelectedCount: 0,
          tempDeductPrice: 0,
        },
        () => {
          this._emit()
        }
      )
    },
  },
})
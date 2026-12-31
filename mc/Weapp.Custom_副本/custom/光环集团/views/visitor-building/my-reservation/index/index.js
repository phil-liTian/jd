import master from '../../../../utils/app/master'
import {
  getNJGHMyReservationOrders,
  cancelNJGHReservation,
  getNJGHSubOrderDetail,
  getNJGHSubOrderCodes
} from '../../../../extra/apis/customv3'

// 卡片背景图（设计稿提供）
const CARD_BG_URLS = [
  'https://i1.mallcoo.cn/sp_mall/8ada0813-f733-4ea2-afc5-683e23135adf.png',
  'https://i1.mallcoo.cn/sp_mall/84db0000-2439-44d9-9d35-f934a193621c.png',
]

// 订单状态：1待支付 2待核销 3已核销 4已取消 5已过期 6已退款 10部分核销
const STATUS_STAMP_MAP = {
  // 待支付：业务上视为已失效
  1: 'https://i1.mallcoo.cn/sp_mall/7fu8af38-5d5d-40cf-a5fe-8ca63e4531d5.png',
  // 已核销
  3: 'https://i1-t.mallcoo.cn/sp_mall/8bc1z2f9-c311-446e-887e-8327ce6cd33c.png',
  // 部分核销
  10: 'https://i1-t.mallcoo.cn/sp_mall/82db57e2-be80-48a4-9bca-8c1d0091ca8a.png',
  // 已取消
  4: 'https://i1.mallcoo.cn/sp_mall/7fu8af38-5d5d-40cf-a5fe-8ca63e4531d5.png',
  // 已过期/已退款 与取消章一致兜底
  5: 'https://i1.mallcoo.cn/sp_mall/7fu8af38-5d5d-40cf-a5fe-8ca63e4531d5.png',
  6: 'https://i1.mallcoo.cn/sp_mall/7fu8af38-5d5d-40cf-a5fe-8ca63e4531d5.png',
}

Page(
  master.build({
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      loading: true,
      list: [],
      // 弹框
      showPopup: false,
      panelType: '', // detail=条形码弹框 cancel=取消确认弹框
      currentItem: null,
      // 条形码列表：[{ uniqueCode, isVerified, barcodeUrl }]
      barcodeList: [],
      currentBarcode: 0,
      canceling: false,
      // 支付组件
      isShowPay: false,
    },

    onLoad () {
      this.loadList()
    },

    onShow () {
      // 支付回跳后刷新列表
      if (!this.data.loading) {
        this.loadList()
      }
    },

    /** 拉取我的预约订单列表 */
    loadList () {
      this.setData({ loading: true })
      getNJGHMyReservationOrders({})
        .then(res => {
          // 业务数据在 res.d.data，为订单数组
          const data = (res && res.d && res.d.data) || []
          const list = (Array.isArray(data) ? data : []).map(item =>
            this.decorateOrder(item)
          )
          this.setData({ loading: false, list })
        })
        .catch(err => {
          console.error('[my-reservation] loadList error', err)
          this.setData({ loading: false, list: [] })
        })
    },

    /** 补充展示字段 */
    decorateOrder (item) {
      const status = item.orderStatus
      return Object.assign({}, item, {
        reserveDateText: this.formatDate(item.reserveDate),
        // 预约人数：接口字段 personCount（兼容 PersonCount 及旧字段 quantity）
        personCount: item.personCount || item.PersonCount || item.quantity || item.Quantity || 0,
        // 设计稿：仅待核销(2)为可操作的深色文案，其余状态均为浅灰（待支付1业务上视为已失效，与已失效样式一致）
        textLight: status !== 2,
        canCancel: status === 2,
        // 待支付视为已失效：不展示「去支付」入口
        canPay: false,
        // 仅待核销(2)/部分核销(10)可打开条形码弹框（核销码通过 GetSubOrderCodes 按需获取）
        // 已核销(3)/其余状态：码均已使用或已失效，入口置灰不可点
        canShowQrCode: status === 2 || status === 10,
        statusStamp: STATUS_STAMP_MAP[status] || '',
        // 卡片背景图：设计稿提供两张交替
        cardBg: CARD_BG_URLS[0],
      })
    },

    /** yyyy-MM-dd → yyyy年M月D日 */
    formatDate (dateStr) {
      if (!dateStr) return ''
      const parts = String(dateStr).split('-')
      if (parts.length !== 3) return dateStr
      return `${parts[0]}年${Number(parts[1])}月${Number(parts[2])}日`
    },

    /** 按核销码组装条形码列表：verifyTime 非空视为已核销，未核销排在前面 */
    buildBarcodeList (codes) {
      const { domain, mallId } = getApp().globalData
      return (Array.isArray(codes) ? codes : [])
        .map(c => {
          const uniqueCode = c && (c.uniqueCode || c.UniqueCode || c.code || c.Code)
          // verifyTime 非空或 isVerified 为真均视为已核销
          const isVerified = !!(c && (c.verifyTime || c.VerifyTime)) || !!(c && (c.isVerified || c.IsVerified))
          return uniqueCode ? { uniqueCode, isVerified, barcodeUrl: `${domain}a/home/${mallId}/service/CreateQrCode?code=${uniqueCode}&w=450&h=450` } : null
        })
        .filter(Boolean)
        .sort((a, b) => (a.isVerified === b.isVerified ? 0 : a.isVerified ? 1 : -1))
    },

    /** 打开条形码弹框 */
    openBarcodePopup (item, barcodeList) {
      this.setData({
        panelType: 'detail',
        currentItem: item,
        showPopup: true,
        barcodeList,
        currentBarcode: 0,
      })
    },

    /** 打开弹框：条形码 / 取消确认 */
    onShowPopup (e) {
      const { type, item } = e.currentTarget.dataset
      if (!item) return
      if (type === 'detail' && !item.canShowQrCode) return
      if (type === 'cancel' && !item.canCancel) return

      if (type === 'detail') {
        // 待核销(2)/部分核销(10)：调用 GetSubOrderCodes 按需获取核销码
        if (item.orderStatus === 2 || item.orderStatus === 10) {
          wx.showLoading({ title: '加载中...', mask: true })
          getNJGHSubOrderCodes({ SubOrderId: item.id })
            .then(res => {
              wx.hideLoading()
              // 业务数据在 res.d.data，为核销码数组
              const codes = (res && res.d && res.d.data) || []
              const barcodeList = this.buildBarcodeList(codes)
              if (!barcodeList.length) {
                wx.showToast({ title: '暂无核销码', icon: 'none' })
                return
              }
              this.openBarcodePopup(item, barcodeList)
            })
            .catch(err => {
              wx.hideLoading()
              console.error('[my-reservation] GetSubOrderCodes error', err)
              wx.showToast({ title: '核销码加载失败，请重试', icon: 'none' })
            })
          return
        }
        // 其他状态（如已核销带剩余未核销码）：使用列表数据中的 codes
        const barcodeList = this.buildBarcodeList(item.codes)
        if (!barcodeList.length) return
        this.openBarcodePopup(item, barcodeList)
        return
      }
      this.setData({
        panelType: type,
        currentItem: item,
        showPopup: true,
        barcodeList: [],
        currentBarcode: 0,
      })
    },

    onClosePopup () {
      const { panelType, currentItem } = this.data
      this.setData({
        showPopup: false,
        currentItem: null,
        barcodeList: [],
        currentBarcode: 0,
        panelType: '',
      })
      // 二维码弹框关闭后：调用 GetSubOrderDetail 刷新当前子订单状态（核销状态可能已变化）
      if (panelType === 'detail' && currentItem && currentItem.id) {
        this.refreshOrderDetail(currentItem)
      }
    },

    /** 根据 SubOrderId 查询子订单详情并刷新列表中当前订单的状态 */
    refreshOrderDetail (item) {
      getNJGHSubOrderDetail({ SubOrderId: item.id })
        .then(res => {
          // 业务数据在 res.d.data
          const detail = (res && res.d && res.d.data) || null
          if (!detail) return
          const idx = this.data.list.findIndex(o => o.id === item.id)
          if (idx < 0) return
          // 详情字段与列表字段可能存在命名差异，以详情返回值覆盖后重新 decorate
          const decorated = this.decorateOrder(Object.assign({}, this.data.list[idx], detail))
          this.setData({ [`list[${idx}]`]: decorated })
        })
        .catch(err => {
          console.error('[my-reservation] refreshOrderDetail error', err)
        })
    },

    /** 二维码轮播切换时更新当前索引 */
    onBarcodeChange (e) {
      this.setData({ currentBarcode: e.detail.current })
    },

    /** 去支付：拉起 mc-poppay 支付组件 */
    onGoPay (e) {
      const { item } = e.currentTarget.dataset
      if (!item || !item.canPay) return
      // 关闭其他弹层，避免与支付组件叠加
      this.onClosePopup()
      const launchPay = outTradeNo => {
        if (!outTradeNo) {
          wx.showToast({ title: '支付信息缺失，请稍后重试', icon: 'none' })
          return
        }
        if (!this.popPay) {
          this.popPay = this.selectComponent('#popPay')
        }
        this.popPay.accquireOrderInfo(outTradeNo)
        this.setData({ isShowPay: true })
      }
      // 列表数据已有支付参数时直接拉起
      if (item.outTradeNo) {
        launchPay(item.outTradeNo)
        return
      }
      // 缺少支付参数时根据 SubOrderId 查询子订单详情补齐
      wx.showLoading({ title: '加载中...', mask: true })
      getNJGHSubOrderDetail({ SubOrderId: item.id })
        .then(res => {
          wx.hideLoading()
          // 业务数据在 res.d.data
          const data = (res && res.d && res.d.data) || null
          if (
            data &&
            data.orderStatus !== undefined &&
            data.orderStatus !== 1
          ) {
            wx.showToast({
              title: '订单状态已变更，请刷新后重试',
              icon: 'none',
            })
            this.loadList()
            return
          }
          launchPay(data && (data.outTradeNo || data.OutTradeNo))
        })
        .catch(err => {
          wx.hideLoading()
          console.error('[my-reservation] getOrderDetail error', err)
          wx.showToast({ title: '订单信息加载失败，请重试', icon: 'none' })
        })
    },

    /** 支付组件关闭 */
    onPayClose () {
      this.setData({ isShowPay: false })
    },

    /** 支付成功：刷新列表 */
    onPaySuccess () {
      this.setData({ isShowPay: false })
      wx.showToast({ title: '支付成功', icon: 'none' })
      this.loadList()
    },

    /** 支付失败 */
    onPayFail (e) {
      console.error('[my-reservation] pay fail', e && e.detail)
      this.setData({ isShowPay: false })
      wx.showToast({ title: '支付未完成', icon: 'none' })
    },

    /** 确认取消预约 */
    onConfirmCancel () {
      const { currentItem, canceling } = this.data
      if (!currentItem || canceling) return
      this.setData({ canceling: true })
      // 取消预约接口入参：SubOrderId，取列表返回值的 id
      cancelNJGHReservation({ SubOrderId: currentItem.id })
        .then(() => {
          this.setData({ canceling: false })
          this.onClosePopup()
          wx.showToast({ title: '取消成功', icon: 'none' })
          this.loadList()
        })
        .catch(err => {
          console.error('[my-reservation] cancel error', err)
          this.setData({ canceling: false })
          wx.showToast({ title: '网络异常，请重试', icon: 'none' })
        })
    },

    /** 阻止弹层内容触摸事件冒泡（catchtouchmove 绑定） */
    onModalStopProp () {
      // 空实现：仅用于拦截冒泡，阻止背景滚动穿透
    },
  })
)

const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const { getApartmentBilling, getBillingIdentity } = require('../../../extra/apis/billing')

// Figma 固定素材，经指定资源后台上传并逐一验证。
const BILLING_ASSETS = {
  hero: 'https://i1.mallcoo.cn/sp_mall/8defrb4c-6596-4f8a-ab8e-9d174bd6e485.png',
  noticeInfo: 'https://i1.mallcoo.cn/sp_mall/87e7r771-4f58-4a2a-92b2-6fcd11a7e126.svg',
  monthArrow: 'https://i1.mallcoo.cn/sp_mall/8fe0r4f4-8fe6-48d5-8c41-7dc73d2cfc0e.svg',
  empty: 'https://i1.mallcoo.cn/sp_mall/87e9r391-fcda-49bb-98c4-60bba26205ea.png',
}


const FIRST_MONTH = '2026-01'
const TEST_FIRST_MONTH = '2024-01'
function isBillingTestEnvironment () {
  // 只认可项目配置中的测试域名；空值、正式域名或相似域名均保留正式规则。
  return /^https:\/\/m-t\.mallcoo\.cn(?:\/|$)/i.test(getApp().globalData.domain || '')
}

function monthValue (date) {
  return `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}`
}

function monthLabel (month) {
  const parts = month.split('-')
  return `${parts[0]}年${Number(parts[1])}月`
}

function dateLabel (value) {
  const match = /^(\d{4})-(\d{2})-(\d{2})$/.exec(value || '')
  if (!match) throw new Error('账单日期格式不正确，请重试')
  return `${match[1]}年${Number(match[2])}月${Number(match[3])}日`
}

function formatAmount (value) {
  if (typeof value !== 'number' || !Number.isFinite(value)) {
    throw new Error('账单金额格式不正确，请重试')
  }
  const parts = Number(value).toFixed(2).split('.')
  return `${parts[0].replace(/\B(?=(\d{3})+(?!\d))/g, ',')}.${parts[1]}`
}

// 页面与Canvas使用同一字体序列，避免导出时落到默认Arial/宋体。
function setBillFont (ctx, size, weight = 400, serif = false, spacing = 0) {
  const family = serif ? '"Noto Serif SC", "Songti SC", serif' : '"PingFang SC", -apple-system, BlinkMacSystemFont, "Helvetica Neue", sans-serif'
  ctx.font = `${weight} ${size}px ${family}`
  if ('letterSpacing' in ctx) ctx.letterSpacing = `${spacing}px`
}

function roundRect (ctx, x, y, width, height, radius) {
  ctx.beginPath()
  ctx.moveTo(x + radius, y)
  ctx.arcTo(x + width, y, x + width, y + height, radius)
  ctx.arcTo(x + width, y + height, x, y + height, radius)
  ctx.arcTo(x, y + height, x, y, radius)
  ctx.arcTo(x, y, x + width, y, radius)
  ctx.closePath()
}

function wrapText (ctx, value, width) {
  const lines = []
  let line = ''
  for (const char of Array.from(String(value || ''))) {
    if (char === '\n') {
      lines.push(line)
      line = ''
    } else if (line && ctx.measureText(line + char).width > width) {
      lines.push(line)
      line = char
    } else {
      line += char
    }
  }
  lines.push(line)
  return lines
}

Page(master.build({
  data: {
    phase: 'loading',
    message: '',
    bill: null,
    month: '',
    monthLabel: '',
    minMonth: FIRST_MONTH,
    maxMonth: '',
    canSelectMonth: false,
    monthMenuOpen: false,
    monthOptions: [],
    monthMenuHeight: 0,
    monthScrollIntoView: '',
    monthScrollbarHeight: 0,
    monthScrollbarTop: 0,
    monthArrowImage: BILLING_ASSETS.monthArrow,
    noticeInfoImage: BILLING_ASSETS.noticeInfo,
    heroImage: BILLING_ASSETS.hero,
    emptyImage: BILLING_ASSETS.empty,
    saving: false,
  },

  onShow () {
    // 系统相册设置页返回时不重拉账单，保留正在保存的数据快照。
    if (!this.data.saving) this.loadPage()
  },

  onUnload () {
    this._disposed = true
    this._requestId = (this._requestId || 0) + 1
    this._canvas = null
  },

  onPullDownRefresh () {
    return this.loadPage().then(() => wx.stopPullDownRefresh())
  },

  async loadPage () {
    if (this.data.saving) return
    const requestId = this._requestId = (this._requestId || 0) + 1
    this.setData({ bill: null, message: '', phase: 'loading', monthMenuOpen: false, canSelectMonth: false })
    if (!common.isLogin()) {
      this.setData({ phase: 'login', message: '请登录后查询账单', canSelectMonth: false })
      return
    }
    try {
      const identityRes = await getBillingIdentity()
      if (this._disposed || requestId !== this._requestId) return
      if (!common.isLogin()) {
        this.setData({ phase: 'login', message: '请登录后查询账单' })
        return
      }
      const identityDetail = identityRes && identityRes.d
      if (!identityRes || identityRes.m !== 1 || !identityDetail || identityDetail.bizCode !== 1) {
        throw new Error((identityDetail && identityDetail.msg) || (identityRes && identityRes.e) || '身份查询失败，请重试')
      }
      const identity = identityDetail.data
      if (!identity || typeof identity.verified !== 'boolean' || !Array.isArray(identity.relations)) {
        throw new Error('公寓身份信息返回异常，请重试')
      }
      // C-21 返回全部有效入住关系；关联公司档案时不开放账单，户主也不例外。
      const hasCompanyProfile = identity.relations.some(relation => relation && relation.companyProfile === true)
      const canViewBill = identity.verified && !hasCompanyProfile &&
        identity.relations.some(relation => relation && relation.residentType === 'owner')
      if (!canViewBill) {
        this.setData({
          phase: 'case2',
          message: '当前账单查看功能仅对合同签约主体开放。如需了解账单详情，请联系户主或公司相关联系人。',
        })
        return
      }
      const now = new Date()
      const testEnvironment = isBillingTestEnvironment()
      const minMonth = testEnvironment ? TEST_FIRST_MONTH : FIRST_MONTH
      // 在16日起开放当月；测试环境放宽最早可查月份。
      const includeCurrentMonth = now.getDate() > 15
      const lastMonth = new Date(now.getFullYear(), now.getMonth() - (includeCurrentMonth ? 0 : 1), 1)
      const maxMonth = monthValue(lastMonth)
      this.setData({ minMonth })
      if (maxMonth < minMonth) {
        this.setData({
          phase: 'empty',
          message: `账单自${monthLabel(minMonth)}起提供查询，当月账单于每月15日后开放`,
          month: '',
          monthLabel: '',
          maxMonth,
          canSelectMonth: false,
        })
        return
      }
      let month = this.data.month
      if (!/^\d{4}-(0[1-9]|1[0-2])$/.test(month) || month < minMonth || month > maxMonth) month = maxMonth
      this.setData({ month, monthLabel: monthLabel(month), maxMonth, canSelectMonth: true })
      const res = await getApartmentBilling(month)
      if (this._disposed || requestId !== this._requestId) return
      // 请求中退出登录，不继续展示该会员账单。
      if (!common.isLogin()) {
        this.setData({ bill: null, phase: 'login', message: '请登录后查询账单', canSelectMonth: false })
        return
      }
      const detail = res && res.d
      if (!res || res.m !== 1 || !detail) throw new Error((res && res.e) || '账单查询失败，请重试')
      if (detail.bizCode !== 1) {
        this.setData({ phase: 'business', message: detail.msg || res.e || '账单查询失败，请重试' })
        return
      }
      const data = detail.data
      if (!data || data.month !== month || !Array.isArray(data.items)) {
        throw new Error('账单数据不完整，请重试')
      }
      const bill = {
        ...data,
        periodLabel: `${dateLabel(data.periodStart)} - ${dateLabel(data.periodEnd)}`,
        // 无费用月份可能没有账单日期；页面与保存图片均隐藏空日期。
        billingDateLabel: data.billDate ? dateLabel(data.billDate) : '',
        items: data.items.map(item => ({
          ...item,
          displayAmount: formatAmount(item.amount),
        })),
        displayTotal: formatAmount(data.totalAmount),
      }
      // 空明细是有效的零费用账单，不据此回退月份或补造费用。
      this.setData({ phase: 'ready', bill, message: '' })
    } catch (error) {
      if (this._disposed || requestId !== this._requestId) return
      // 通用请求也可能直接 reject 业务失败响应。
      const detail = error && error.d
      const business = error && error.m === 1 && detail && detail.bizCode !== 1
      this.setData({
        phase: business ? 'business' : 'error',
        bill: null,
        canSelectMonth: false,
        message: (detail && detail.msg) || error.message || error.e || '账单查询失败，请重试',
      })
    }
  },

  login () {
    common.goAuthPage(this.pageUrl || '/views/content/billing/index')
  },

  retry () {
    return this.loadPage()
  },

  toggleMonthMenu () {
    if (this.data.saving || !this.data.canSelectMonth) return
    if (this.data.monthMenuOpen) {
      this.closeMonthMenu()
      return
    }
    const [firstYear, firstMonth] = this.data.minMonth.split('-').map(Number)
    const [lastYear, lastMonth] = this.data.maxMonth.split('-').map(Number)
    const options = []
    for (let value = firstYear * 12 + firstMonth - 1; value <= lastYear * 12 + lastMonth - 1; value++) {
      const month = `${Math.floor(value / 12)}-${String(value % 12 + 1).padStart(2, '0')}`
      options.push({ value: month, label: monthLabel(month) })
    }
    if (!options.length) return
    // Figma：每项36px，内容上下各4px，最多六项合计224px。
    const height = Math.min(options.length, 6) * 36 + 8
    const contentHeight = options.length * 36 + 8
    const trackHeight = Math.max(0, height - 30)
    const thumbHeight = Math.min(trackHeight, Math.max(24, trackHeight * height / contentHeight))
    const selectedIndex = options.findIndex(option => option.value === this.data.month)
    const initialScroll = Math.min(Math.max(0, selectedIndex) * 36, contentHeight - height)
    const progress = contentHeight > height ? initialScroll / (contentHeight - height) : 0
    this._monthMenuHeight = height
    this._monthMenuContentHeight = contentHeight
    this._monthScrollbarTravel = trackHeight - thumbHeight
    this.setData({
      monthOptions: options,
      monthMenuHeight: Number((height * 750 / 393).toFixed(2)),
      monthMenuOpen: true,
      monthScrollIntoView: `billing-month-${this.data.month}`,
      monthScrollbarHeight: Number((thumbHeight * 750 / 393).toFixed(2)),
      monthScrollbarTop: Number((progress * this._monthScrollbarTravel * 750 / 393).toFixed(2)),
    })
  },

  closeMonthMenu () {
    if (this.data.monthMenuOpen) this.setData({ monthMenuOpen: false, monthScrollIntoView: '' })
  },

  stopMonthTouch () {
    // 遮罩接收触摸移动，避免下拉列表打开时滚动后面的账单。
  },

  onMonthMenuScroll (event) {
    const { scrollTop, scrollHeight } = event.detail
    // 原生事件为运行时px；通过实际内容高度的比例计算，不直接当作设计px。
    const maximum = scrollHeight * (1 - this._monthMenuHeight / this._monthMenuContentHeight)
    const progress = maximum > 0 ? Math.max(0, Math.min(1, scrollTop / maximum)) : 0
    this.setData({ monthScrollbarTop: Number((progress * this._monthScrollbarTravel * 750 / 393).toFixed(2)) })
  },

  changeMonth (event) {
    if (this.data.saving || !this.data.canSelectMonth) return
    const month = event.currentTarget.dataset.month
    if (!/^\d{4}-(0[1-9]|1[0-2])$/.test(month) || month < this.data.minMonth || month > this.data.maxMonth) {
      common.showToast('请选择可查询的账单月份')
      return
    }
    this.closeMonthMenu()
    if (month === this.data.month) return
    this.setData({ month, monthLabel: monthLabel(month) })
    this.loadPage()
  },

  async saveBill () {
    if (this.data.saving || this.data.phase !== 'ready' || !this.data.bill) return
    if (!common.isLogin()) {
      this.loadPage()
      return
    }
    this.setData({ saving: true })
    wx.showLoading({ title: '正在生成账单', mask: true })
    let filePath
    try {
      // 捕获当前成功响应，不在导出时重新请求，避免月份和金额发生变化。
      filePath = await this.renderBillImage(this.data.bill, this.data.monthLabel)
      if (this._disposed) return
      wx.hideLoading()
      await this.saveToAlbum(filePath)
      if (!this._disposed) wx.showToast({ title: '保存成功', icon: 'success' })
    } catch (error) {
      if (!this._disposed && !/cancel/.test(error.errMsg || '')) common.showToast(error.message || '账单图片保存失败，请重试')
    } finally {
      if (filePath) wx.getFileSystemManager().unlink({ filePath, fail: () => { /* 临时文件可能已由系统清理。 */ } })
      if (!this._disposed) {
        wx.hideLoading()
        this.setData({ saving: false })
      }
    }
  },

  async saveToAlbum (filePath) {
    const save = () => new Promise((resolve, reject) => wx.saveImageToPhotosAlbum({ filePath, success: resolve, fail: reject }))
    try {
      await save()
    } catch (error) {
      if (this._disposed) return
      if (!/auth|authorize|permission|denied|deny/i.test(error.errMsg || '')) throw error
      const result = await new Promise((resolve, reject) => wx.showModal({
        title: '保存账单',
        content: '请在设置中允许保存到相册，再保存账单图片。',
        confirmText: '去设置',
        success: resolve,
        fail: reject,
      }))
      if (!result.confirm || this._disposed) throw { errMsg: 'save:cancel' }
      const setting = await new Promise((resolve, reject) => wx.openSetting({ success: resolve, fail: reject }))
      if (this._disposed) return
      if (!setting.authSetting['scope.writePhotosAlbum']) throw new Error('尚未开启相册保存权限')
      await save()
    }
  },

  async renderBillImage (bill, label) {
    const canvas = await new Promise((resolve, reject) => {
      this.createSelectorQuery().select('#billingCanvas').fields({ node: true }).exec(result => {
        const node = result && result[0] && result[0].node
        if (node) resolve(node)
        else reject(new Error('账单图片初始化失败，请重试'))
      })
    })
    if (this._disposed) throw new Error('页面已关闭')
    const ctx = canvas.getContext('2d')
    const loadImage = src => new Promise((resolve, reject) => {
      const image = canvas.createImage()
      image.onload = () => resolve(image)
      image.onerror = () => reject(new Error('账单素材加载失败，请重试'))
      image.src = src
    })
    const hero = await loadImage(BILLING_ASSETS.hero)
    if (this._disposed) throw new Error('页面已关闭')
    setBillFont(ctx, 14)
    const apartmentLines = wrapText(ctx, bill.apartmentName, 326)
    const roomLines = wrapText(ctx, bill.roomNumber, 326)
    const periodLines = wrapText(ctx, bill.periodLabel, 264)
    const billingDateLines = bill.billingDateLabel ? wrapText(ctx, bill.billingDateLabel, 264) : []
    const heroHeight = Math.max(165, 16 + 24 + 6 + apartmentLines.length * 24 + 2 + roomLines.length * 24 + 12 + periodLines.length * 20 + (billingDateLines.length ? 2 + billingDateLines.length * 20 : 0) + 15)
    const rows = bill.items.map(item => {
      setBillFont(ctx, 20, 600, false, 0.2)
      const amountWidth = ctx.measureText(item.displayAmount).width
      const nameWidth = Math.max(60, 334 - amountWidth - 12)
      setBillFont(ctx, 16, 600)
      const lines = wrapText(ctx, item.transactionName, nameWidth)
      setBillFont(ctx, 14)
      const subtitleLines = item.subtitle ? wrapText(ctx, item.subtitle, nameWidth) : []
      const textHeight = lines.length * 24 + (subtitleLines.length ? 1 + subtitleLines.length * 21 : 0)
      return { ...item, lines, subtitleLines, textHeight, height: Math.max(70, textHeight + 24) }
    })
    const expenseTop = 12 + heroHeight + 12
    const expenseHeight = 65 + rows.reduce((sum, row) => sum + row.height, 0) + 10 + 56
    const height = expenseTop + expenseHeight + 24
    // 输出完整长账单；控制像素总量，避免超长内容导致 Canvas 静默裁切。
    const scale = height > 4000 ? 1 : 2
    if (height > 16000) throw new Error('账单内容过长，暂无法保存为单张图片')
    canvas.width = 390 * scale
    canvas.height = Math.ceil(height * scale)
    ctx.scale(scale, scale)
    ctx.textBaseline = 'top'
    ctx.fillStyle = '#fbf5ee'
    ctx.fillRect(0, 0, 390, height)
    ctx.save()
    roundRect(ctx, 16, 12, 358, heroHeight, 12)
    ctx.clip()
    ctx.fillStyle = '#fff'
    ctx.fillRect(16, 12, 358, heroHeight)
    const ratio = Math.max(358 / hero.width, heroHeight / hero.height)
    const imageWidth = hero.width * ratio
    const imageHeight = hero.height * ratio
    ctx.drawImage(hero, 16 + (358 - imageWidth) / 2, 12 + (heroHeight - imageHeight) / 2, imageWidth, imageHeight)
    ctx.restore()
    ctx.fillStyle = '#000'
    setBillFont(ctx, 20, 600, false, 0.2)
    ctx.fillText(`${label}账单`, 32, 28)
    let y = 58
    setBillFont(ctx, 14)
    for (const line of apartmentLines) { ctx.fillText(line, 32, y); y += 24 }
    y += 2
    for (const line of roomLines) { ctx.fillText(line, 32, y); y += 24 }
    y += 12
    ctx.fillStyle = 'rgba(0,0,0,0.5)'
    ctx.fillText('账单周期', 32, y)
    ctx.fillStyle = '#000'
    for (const line of periodLines) { ctx.fillText(line, 94, y); y += 20 }
    if (billingDateLines.length) {
      y += 2
      ctx.fillStyle = 'rgba(0,0,0,0.5)'
      ctx.fillText('账单日期', 32, y)
      ctx.fillStyle = '#000'
      for (const line of billingDateLines) { ctx.fillText(line, 94, y); y += 20 }
    }
    ctx.save()
    roundRect(ctx, 16, expenseTop, 358, expenseHeight, 12)
    ctx.clip()
    ctx.fillStyle = '#fff'
    ctx.fillRect(16, expenseTop, 358, expenseHeight)
    ctx.fillStyle = '#000'
    setBillFont(ctx, 20, 600, true)
    ctx.fillText('费用明细', 28, expenseTop + 12)
    setBillFont(ctx, 14)
    ctx.fillStyle = 'rgba(0,0,0,0.5)'
    ctx.textAlign = 'right'
    ctx.fillText('金额（元）', 362, expenseTop + 20)
    ctx.textAlign = 'left'
    ctx.strokeStyle = '#f9fafb'
    ctx.beginPath()
    ctx.moveTo(16, expenseTop + 55)
    ctx.lineTo(374, expenseTop + 55)
    ctx.stroke()
    y = expenseTop + 65
    for (let index = 0; index < rows.length; index++) {
      const row = rows[index]
      ctx.fillStyle = '#000'
      // 截图稿14742:55780左右12px；页面稿为16px，分别按原型处理。
      const textX = 28
      const textY = y + (row.height - row.textHeight) / 2
      setBillFont(ctx, 16, 600)
      row.lines.forEach((line, lineIndex) => ctx.fillText(line, textX, textY + lineIndex * 24))
      ctx.fillStyle = 'rgba(0,0,0,0.5)'
      setBillFont(ctx, 14)
      row.subtitleLines.forEach((line, lineIndex) => ctx.fillText(line, textX, textY + row.lines.length * 24 + 1 + lineIndex * 21))
      ctx.fillStyle = '#000'
      setBillFont(ctx, 20, 600, false, 0.2)
      ctx.textAlign = 'right'
      ctx.fillText(row.displayAmount, 362, y + (row.height - 24) / 2)
      ctx.textAlign = 'left'
      y += row.height
      if (index < rows.length - 1) {
        ctx.strokeStyle = 'rgba(0,0,0,0.2)'
        ctx.lineWidth = 0.5
        ctx.beginPath()
        ctx.moveTo(28, y)
        ctx.lineTo(362, y)
        ctx.stroke()
      }
    }
    y += 10
    ctx.fillStyle = '#ede0d1'
    ctx.fillRect(16, y, 358, 56)
    ctx.fillStyle = '#000'
    setBillFont(ctx, 20, 600, true)
    ctx.fillText('账单总金额', 32, y + 18)
    setBillFont(ctx, 12)
    ctx.textAlign = 'right'
    ctx.fillText('元', 358, y + 22)
    setBillFont(ctx, 20, 600, false, 0.2)
    ctx.fillText(bill.displayTotal, 342, y + 18)
    ctx.restore()
    this._canvas = canvas
    return new Promise((resolve, reject) => wx.canvasToTempFilePath({
      canvas,
      destWidth: canvas.width,
      destHeight: canvas.height,
      fileType: 'png',
      success: result => resolve(result.tempFilePath),
      fail: () => reject(new Error('账单图片生成失败，请重试')),
    }, this))
  },
}))

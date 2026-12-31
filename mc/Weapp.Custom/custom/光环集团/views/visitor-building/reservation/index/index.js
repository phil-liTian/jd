import master from '../../../../utils/app/master'
import common from '../../../../utils/common'
import { getNJGHReservationConfig, submitNJGHReservation, getNJGHTimeSlotStock, getNJGHColumnTickets } from '../../../../extra/apis/customv3'

/**
 * 生成未来 7 天列表（从今天开始），每项含 { name, date, weekDay, offset }
 * weekDay: 1-7（周一=1 ... 周日=7）
 * offset: 相对于今天的偏移天数（0-6），0 表示今天
 * @returns {Array}
 */
function buildWeekDays () {
  const weekNames = ['周日', '周一', '周二', '周三', '周四', '周五', '周六']
  const now = new Date()
  const days = []
  for (let i = 0; i < 7; i++) {
    const d = new Date(now)
    d.setDate(d.getDate() + i)
    const jsDay = d.getDay() // 0=周日, 1=周一 ... 6=周六
    const weekDay = jsDay === 0 ? 7 : jsDay
    days.push({
      name: weekNames[jsDay],
      date: d.getDate(),
      weekDay,
      offset: i,
    })
  }
  return days
}

/**
 * 格式化选中日期为 "YYYY年M月D日"
 */
function formatDateText (dayOffset) {
  const now = new Date()
  const d = new Date(now)
  d.setDate(d.getDate() + dayOffset)
  return `${d.getFullYear()}年${d.getMonth() + 1}月${d.getDate()}日`
}

/**
 * 格式化选中日期为接口入参格式 "yyyy-MM-dd"
 */
function formatDateParam (dayOffset) {
  const now = new Date()
  const d = new Date(now)
  d.setDate(d.getDate() + dayOffset)
  const pad = n => (n < 10 ? `0${n}` : `${n}`)
  return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}`
}

/**
 * 将 "HH:mm"（或 "HH:mm-ss"）时段起始时间解析为分钟数，用于按 startTime 升序排序
 * 无法解析时返回极大值，排到列表末尾
 */
function toStartMinutes (timeText) {
  const m = /^(\d{1,2}):(\d{2})/.exec(String(timeText || ''))
  return m ? parseInt(m[1], 10) * 60 + parseInt(m[2], 10) : Number.MAX_SAFE_INTEGER
}

/**
 * 将 timeSlots 转为渲染用列表
 * weekDay 为当前选中日期的星期（1-7），仅展示 openDays 包含该星期且该天有该时段的记录
 * dayOffset 为选中日期相对今天的偏移（0=今天），今天时已过时段置灰不可选
 * limitType===0 -> "剩余张数：不限制"
 * limitType===1 -> "剩余张数：X"（X = maxCapacity）
 */
function buildTimes (timeSlots, weekDay, dayOffset) {
  if (!Array.isArray(timeSlots)) return []
  const isToday = dayOffset === 0
  const nowMinutes = isToday ? new Date().getHours() * 60 + new Date().getMinutes() : -1
  return timeSlots
    .filter(slot => {
      const openDays = slot && (slot.openDays || slot.OpenDays)
      if (!openDays) return true // 未配置 openDays 时默认展示
      const dayArr = String(openDays).split(',').map(s => parseInt(s.trim(), 10)).filter(n => !isNaN(n))
      if (!dayArr.length) return true
      return weekDay !== undefined && weekDay !== null ? dayArr.includes(weekDay) : true
    })
    .map(slot => {
      const startTime = slot.startTime || slot.StartTime || ''
      const endTime = slot.endTime || slot.EndTime || ''
      const time = `${startTime}-${endTime}`
      const limitType = slot.limitType !== undefined && slot.limitType !== null ? slot.limitType : slot.LimitType
      const maxCapacity = slot.maxCapacity || slot.MaxCapacity || 0
      let remainText
      if (limitType === 0) {
        remainText = '剩余张数：不限制'
      } else {
        remainText = `剩余张数：${maxCapacity}`
      }
      // 今天时，结束时间已过的时段置灰
      let disabled = false
      if (isToday && endTime) {
        const parts = endTime.split(':')
        const endMinutes = parseInt(parts[0], 10) * 60 + parseInt(parts[1], 10)
        if (!isNaN(endMinutes) && endMinutes <= nowMinutes) {
          disabled = true
        }
      }
      const remain = limitType === 0 ? Infinity : maxCapacity
      return { id: slot.id || slot.Id || '', time, remainText, limitType: limitType === 1 ? 1 : 0, disabled, remain }
    })
    // 按时段开始时间 startTime 升序排序
    .sort((a, b) => toStartMinutes(a.time) - toStartMinutes(b.time))
}

Page(master.build({
  data: {
    navigationBarHeight: getApp().globalData.statusBarHeight + 44,
    bannerImages: [],
    currentBanner: 0,
    columns: [],
    currentTickets: [],
    activeTab: 0,
    selectedTicket: 0,
    ticketCount: 1,
    selectedDay: 0,
    selectedTime: 0,
    days: [],
    times: [],
    currentDateText: '',
    visitNotice: '',
    serviceContent: '',
    bottomBtnText: '完成预约',
    selectedTicketPriceType: 0,
    selectedTicketPrice: '0',
    totalPrice: '0',
    showNoticeModal: false,
    showSuccessModal: false,
    submitting: false,
    pageLoaded: false,
    allTimesDisabled: false,
  },

  onLoad () {
    this.loadConfig()
  },

  /** 页面重新显示时刷新数据（从支付页返回等场景） */
  onShow () {
    // 首次加载由 onLoad 触发，避免重复请求
    if (this.data.pageLoaded) {
      this.loadConfig()
    }
  },

  /** 配置接口未获取到数据：提示并返回上一页，页面内容不渲染（pageLoaded 保持 false） */
  onConfigEmpty () {
    wx.showToast({ title: '暂无数据', icon: 'none' })
    setTimeout(() => {
      wx.navigateBack({ delta: 1 })
    }, 1500)
  },

  /**
   * 加载参观预约配置
   * 接口返回 JSON 字符串，需 JSON.parse
   * pageConfig.bannerUrls 为相对路径，需 formatImgUrl 格式化
   * columns 动态渲染 Tab，每个 column.tickets[0].timeSlots 为时段
   */
  loadConfig () {
    getNJGHReservationConfig({})
      .then(res => {
        const raw = res && res.d && res.d.data
        let parsed
        try {
          parsed = typeof raw === 'string' ? JSON.parse(raw) : raw
        } catch (e) {
          console.error('[reservation] JSON.parse error', e)
          this.onConfigEmpty()
          return
        }
        if (!parsed) {
          console.error('[reservation] config 数据为空')
          this.onConfigEmpty()
          return
        }
        const pageConfig = parsed.pageConfig || {}
        const columns = Array.isArray(parsed.columns) ? parsed.columns : []
        if (!columns.length) {
          console.error('[reservation] columns 为空')
          this.onConfigEmpty()
          return
        }
        const bannerUrls = Array.isArray(pageConfig.bannerUrls) ? pageConfig.bannerUrls : []
        const bannerImages = bannerUrls.map(url => common.formatImgUrl(url, null, null, 1, 100, '_raw'))
        const visitNotice = pageConfig.visitNotice || ''
        this.setData({ bannerImages, columns, visitNotice }, () => {
          this.selectColumn(0)
          // 配置加载完成后才放行页面内容渲染
          this.setData({ pageLoaded: true })
        })
      })
      .catch(err => {
        console.error('[reservation] loadConfig error', err)
        this.onConfigEmpty()
      })
  },

  /**
   * 选中某个 column（按 index），通过 ColumnId 调用 GetColumnTickets 接口获取票种列表
   * 1. 取该 column 的 ColumnId，调接口获取 tickets
   * 2. 取 tickets[0].timeSlots
   * 3. 合并 openDays，过滤 7 天列表
   * 4. 构建 times
   * 5. 更新底部按钮文本、服务内容
   */
  selectColumn (index) {
    const { columns } = this.data
    if (!columns || !columns.length) {
      console.warn('[reservation] selectColumn: columns 为空')
      return
    }
    const column = columns[index]
    if (!column) {
      console.warn(`[reservation] selectColumn: columns[${index}] 不存在`)
      return
    }
    const columnId = column.columnId || column.ColumnId || column.id || column.Id || ''
    if (!columnId) {
      console.warn('[reservation] selectColumn: columnId 为空')
      return
    }
    console.log('[reservation] selectColumn: columnId=', columnId)
    // 先设置 activeTab，给用户即时反馈
    this.setData({ activeTab: index, currentTickets: [] })
    getNJGHColumnTickets({ ColumnId: columnId })
      .then(res => {
        const raw = res && res.d && res.d.data
        let parsed
        try {
          parsed = typeof raw === 'string' ? JSON.parse(raw) : raw
        } catch (e) {
          console.error('[reservation] GetColumnTickets JSON.parse error', e)
          return
        }
        const tickets = Array.isArray(parsed) ? parsed : (parsed && Array.isArray(parsed.data) ? parsed.data : (Array.isArray(parsed.tickets) ? parsed.tickets : []))
        // 保存完整 tickets 列表，供按钮区域循环展示
        const currentTickets = tickets.map(t => ({
          id: t.id || t.Id || '',
          ticketName: t.ticketName || t.TicketName || '',
          priceType: t.priceType !== undefined ? t.priceType : t.PriceType,
          price: t.price || t.Price || 0,
          serviceContent: t.serviceContent || t.ServiceContent || '',
          timeSlots: t.timeSlots || t.TimeSlots || [],
          iconUrl: t.iconUrl || t.IconUrl ? common.formatImgUrl(t.iconUrl || t.IconUrl, 74, 83, 1, 100, '_raw') : '',
        }))
        const ticket = tickets[0] || null
        const timeSlots = ticket ? (ticket.timeSlots || ticket.TimeSlots || []) : []
        console.log('[reservation] selectColumn: tickets.length=', tickets.length)
        const allDays = buildWeekDays()
        const days = allDays
        const times = buildTimes(timeSlots, days.length ? days[0].weekDay : undefined, days.length ? days[0].offset : undefined)
        // 底部按钮文本
        let bottomBtnText = '完成预约'
        if (ticket) {
          const priceType = ticket.priceType !== undefined ? ticket.priceType : ticket.PriceType
          const price = ticket.price || ticket.Price || 0
          if (priceType === 0) {
            bottomBtnText = '免费预约'
          } else if (priceType === 1) {
            bottomBtnText = `完成预约（¥${price}）`
          }
        }
        const serviceContent = ticket ? (ticket.serviceContent || ticket.ServiceContent || '') : ''
        // 提取价格信息用于底部栏展示
        let selectedTicketPriceType = 0
        let selectedTicketPrice = '0'
        if (ticket) {
          const pType = ticket.priceType !== undefined ? ticket.priceType : ticket.PriceType
          selectedTicketPriceType = pType || 0
          selectedTicketPrice = pType === 1 ? String(ticket.price || ticket.Price || '0') : '0'
        }
        // 自动选择第一个可选时段
        const firstAvailable = times.findIndex(t => !t.disabled)
        const allTimesDisabled = !times.length || times.every(t => t.disabled)

        this.setData({
          currentTickets,
          selectedTicket: 0,
          ticketCount: 1,
          days,
          times,
          selectedDay: 0,
          selectedTime: firstAvailable < 0 ? 0 : firstAvailable,
          allTimesDisabled,
          bottomBtnText,
          serviceContent,
          selectedTicketPriceType,
          selectedTicketPrice,
          totalPrice: selectedTicketPriceType === 1 ? String((parseFloat(selectedTicketPrice) || 0) * 1) : '0',
          currentDateText: days.length ? formatDateText(days[0].offset) : '',
        }, () => {
          this.loadTimeSlotStock()
        })
      })
      .catch(err => {
        console.error('[reservation] GetColumnTickets error', err)
      })
  },

  /** 轮播图切换 */
  onBannerChange (e) {
    this.setData({ currentBanner: e.detail.current })
  },

  /** Tab 切换 */
  onTabTap (e) {
    const index = Number(e.currentTarget.dataset.index)
    this.selectColumn(index)
  },

  /** 票种切换（同一栏目下多个票种） */
  onTicketTap (e) {
    const index = Number(e.currentTarget.dataset.index)
    const { currentTickets } = this.data
    const ticket = currentTickets[index]
    if (!ticket) return
    const timeSlots = ticket.timeSlots || []
    const allDays = buildWeekDays()
    const days = allDays
    const times = buildTimes(timeSlots, days.length ? days[0].weekDay : undefined, days.length ? days[0].offset : undefined)
    // 底部按钮文本
    let bottomBtnText = '完成预约'
    const priceType = ticket.priceType
    const price = ticket.price
    if (priceType === 0) {
      bottomBtnText = '免费预约'
    } else if (priceType === 1) {
      bottomBtnText = `完成预约（¥${price}）`
    }
    // 提取价格信息用于底部栏展示
    let selectedTicketPriceType = 0
    let selectedTicketPrice = '0'
    if (ticket) {
      const pType = ticket.priceType
      selectedTicketPriceType = pType || 0
      selectedTicketPrice = pType === 1 ? String(ticket.price || '0') : '0'
    }
    // 自动选择第一个可选时段
    const firstAvailable = times.findIndex(t => !t.disabled)
    const allTimesDisabled = !times.length || times.every(t => t.disabled)

    this.setData({
      selectedTicket: index,
      ticketCount: 1,
      days,
      times,
      selectedDay: 0,
      selectedTime: firstAvailable < 0 ? 0 : firstAvailable,
      allTimesDisabled,
      bottomBtnText,
      serviceContent: ticket.serviceContent || '',
      selectedTicketPriceType,
      selectedTicketPrice,
      totalPrice: selectedTicketPriceType === 1 ? String((parseFloat(selectedTicketPrice) || 0) * 1) : '0',
      currentDateText: days.length ? formatDateText(days[0].offset) : '',
    }, () => {
      this.loadTimeSlotStock()
    })
  },

  /** 我的预约 */
  onMyReservation () {
    common.goRoutePage(`${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/visitorBuilding/myReservation`)
  },

  /** 选择日期 */
  onDayTap (e) {
    const index = Number(e.currentTarget.dataset.index)
    const { days, currentTickets, selectedTicket } = this.data
    const day = days[index]
    if (!day) return
    // 根据选中日期的 weekDay 重新过滤时段
    const ticket = currentTickets[selectedTicket]
    const timeSlots = (ticket && ticket.timeSlots) || []
    const times = buildTimes(timeSlots, day.weekDay, day.offset)
    // 自动选择第一个可选时段
    const firstAvailable = times.findIndex(t => !t.disabled)
    const allTimesDisabled = !times.length || times.every(t => t.disabled)
    this.setData({
      selectedDay: index,
      ticketCount: 1,
      times,
      selectedTime: firstAvailable < 0 ? 0 : firstAvailable,
      allTimesDisabled,
      currentDateText: formatDateText(day.offset),
    }, () => {
      // 张数重置为 1 后同步重置总价
      this.updateTotalPrice()
      this.loadTimeSlotStock()
    })
  },

  /** 选择时段（已满时段不可选） */
  onTimeTap (e) {
    const index = Number(e.currentTarget.dataset.index)
    const timeItem = this.data.times[index]
    if (!timeItem || timeItem.disabled) return
    this.setData({ selectedTime: index, ticketCount: 1 }, () => {
      // 张数重置为 1 后同步重置总价
      this.updateTotalPrice()
      this.adjustTicketCount()
    })
  },

  /**
   * 查询时段剩余量并刷新 times
   * 票种切换（onTicketTap/selectColumn）与日期切换（onDayTap）后触发
   * 接口返回 d.data = [{ slotId, limitType, maxCapacity, bookedCount, remainCount }]
   * limitType===0：不限制；limitType===1：按 remainCount 刷新"剩余张数：X"，<=0 时置灰不可选
   */
  loadTimeSlotStock () {
    const { currentTickets, selectedTicket, days, selectedDay } = this.data
    const ticket = currentTickets[selectedTicket]
    const day = days[selectedDay]
    if (!ticket || !ticket.id || !day) return
    getNJGHTimeSlotStock({
      MallID: getApp().globalData.mallId,
      TicketId: ticket.id,
      ReserveDate: formatDateParam(day.offset),
    })
      .then(res => {
        // 接口返回完整结构 {m,e,d:{bizCode,msg,data:[...]}}，业务数据在 res.d.data
        const raw = res && res.d && res.d.data
        const list = Array.isArray(raw) ? raw : (raw && Array.isArray(raw.data) ? raw.data : [])
        // 保留原始 timeSlots 以获取 startTime/endTime 等展示信息
        const rawSlots = (ticket && ticket.timeSlots) || []
        const rawMap = {}
        rawSlots.forEach(s => {
          const sid = String(s.id || s.Id || '')
          if (sid) rawMap[sid] = s
        })
        // 用接口返回的时段列表重建 times，同时合并库存信息
        const isToday = day.offset === 0
        const nowMinutes = isToday ? new Date().getHours() * 60 + new Date().getMinutes() : -1
        const times = list.map(item => {
          const sid = String(item.slotId || item.SlotId || item.id || item.Id || '')
          const raw = rawMap[sid] || {}
          const startTime = raw.startTime || raw.StartTime || item.startTime || item.StartTime || item.starttime || ''
          const endTime = raw.endTime || raw.EndTime || item.endTime || item.EndTime || item.endtime || ''
          const time = `${startTime}-${endTime}`
          const limitType = item.limitType !== undefined && item.limitType !== null ? item.limitType : (raw.limitType !== undefined && raw.limitType !== null ? raw.limitType : raw.LimitType)
          // 今天时，结束时间已过的时段置灰
          let expired = false
          if (isToday && endTime) {
            const parts = endTime.split(':')
            const endMinutes = parseInt(parts[0], 10) * 60 + parseInt(parts[1], 10)
            if (!isNaN(endMinutes) && endMinutes <= nowMinutes) {
              expired = true
            }
          }
          if (limitType !== 1) {
            return { id: sid, time, remainText: '剩余张数：不限制', limitType: 0, disabled: expired, remain: Infinity }
          }
          const remain = Number(item.remainCount) || 0
          return {
            id: sid,
            time,
            remainText: `剩余张数：${remain}`,
            limitType: 1,
            disabled: expired || remain <= 0,
            remain,
          }
        })
        // 按时段开始时间 startTime 升序排序
        times.sort((a, b) => toStartMinutes(a.time) - toStartMinutes(b.time))
        // 当前选中时段若不存在或不可选，重置到第一个可选时段
        const { selectedTime } = this.data
        let nextSelectedTime = selectedTime
        if (!times.length || selectedTime >= times.length || times[selectedTime].disabled) {
          nextSelectedTime = times.findIndex(t => !t.disabled)
        }
        const allTimesDisabled = !times.length || times.every(t => t.disabled)
        this.setData({
          times,
          selectedTime: nextSelectedTime < 0 ? 0 : nextSelectedTime,
          allTimesDisabled,
        }, () => {
          this.adjustTicketCount()
        })
      })
      .catch(err => {
        console.error('[reservation] GetTimeSlotStock error', err)
      })
  },

  /** 获取当前选中时段的最大可选张数（limitType===0 不限制返回5，limitType===1 返回 min(remain, 5)） */
  getSelectedTimeMaxCount () {
    const { times, selectedTime } = this.data
    const timeItem = times[selectedTime]
    if (!timeItem) return 5
    if (timeItem.limitType === 1 && timeItem.remain !== Infinity) {
      return Math.min(timeItem.remain, 5)
    }
    return 5
  },

  /** 如果当前 ticketCount 超过选中时段的剩余张数，自动调低 */
  adjustTicketCount () {
    const maxCount = this.getSelectedTimeMaxCount()
    if (this.data.ticketCount > maxCount) {
      this.setData({ ticketCount: Math.max(1, maxCount) }, () => {
        this.updateTotalPrice()
      })
    }
  },

  /** 更新总价：单价 × 张数 */
  updateTotalPrice () {
    const { selectedTicketPriceType, selectedTicketPrice, ticketCount } = this.data
    if (selectedTicketPriceType === 1) {
      const unitPrice = parseFloat(selectedTicketPrice) || 0
      const total = unitPrice * ticketCount
      // 保留两位小数，去除末尾多余的0
      this.setData({ totalPrice: total % 1 === 0 ? String(total) : total.toFixed(2).replace(/\.?0+$/, '') })
    } else {
      this.setData({ totalPrice: '0' })
    }
  },

  /** 减少票数 */
  onMinus () {
    if (this.data.ticketCount > 1) {
      this.setData({ ticketCount: this.data.ticketCount - 1 }, () => {
        this.updateTotalPrice()
      })
    }
  },

  /** 增加票数（不超过选中时段剩余张数，最多5张） */
  onPlus () {
    const maxCount = this.getSelectedTimeMaxCount()
    if (this.data.ticketCount >= maxCount) return
    this.setData({ ticketCount: this.data.ticketCount + 1 }, () => {
      this.updateTotalPrice()
    })
  },

  /** 点击预约，先弹出参观须知 */
  onSubmit () {
    this.setData({ showNoticeModal: true })
  },

  /** 参观须知弹窗：同意，提交预约 */
  onNoticeAgree () {
    if (this.data.submitting) return
    const { currentTickets, selectedTicket, ticketCount, selectedDay, selectedTime, days, times } = this.data
    const ticket = currentTickets[selectedTicket]
    const day = days[selectedDay]
    const timeItem = times[selectedTime]
    if (!ticket || !ticket.id) {
      wx.showToast({ title: '请选择票种', icon: 'none' })
      return
    }
    if (!day || !timeItem || !timeItem.id) {
      wx.showToast({ title: '请选择日期和时段', icon: 'none' })
      return
    }
    this.setData({ showNoticeModal: false })
    this.setData({ submitting: true })
    wx.showLoading({ title: '提交中...', mask: true })
    const params = {
      ticketId: ticket.id,
      reservationDate: formatDateParam(day.offset),
      timeSlotId: timeItem.id,
      ticketCount,
      // 支付完成后查看预约的跳转链接
      ReturnUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/visitorBuilding/myReservation`,
    }
    submitNJGHReservation(params)
      .then(res => {
        wx.hideLoading()
        this.setData({ submitting: false })
        // 预约接口调用后刷新当前选中天的可选时段（库存已变化）
        this.loadTimeSlotStock()
        // 业务数据在 res.d.data：{ OrderNo, OrderStatus, PayOrderId, ExpireTime }
        const data = (res && res.d && res.d.data) || {}
        const orderStatus = data && (data.OrderStatus || data.orderStatus)
        if (orderStatus === 1) {
          // 收费票：携带 OrderNo 通过 common.goRoutePage 跳转到支付页面
          const orderNo = data && (data.OrderNo || data.orderNo)
          common.goRoutePage(`${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/visitorBuilding/reservationPayment?orderNo=${orderNo}`,'navigateTo')
        } else {
          // OrderStatus === 2 或其他成功态：弹出预约成功弹框
          this.setData({ showSuccessModal: true })
        }
      })
      .catch(err => {
        wx.hideLoading()
        this.setData({ submitting: false })
        console.error('[reservation] submit error', err)
        wx.showToast({ title: '预约失败', icon: 'none' })
      })
  },

  /** 参观须知弹窗：取消 */
  onNoticeCancel () {
    this.setData({ showNoticeModal: false })
  },

  /** 预约成功弹框：查看预约 */
  onSuccessViewReservation () {
    this.setData({ showSuccessModal: false })
    const myReservationUrl = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/visitorBuilding/myReservation`
    common.goRoutePage(myReservationUrl, 'redirectTo')
  },

  /** 预约成功弹框：我知道了 */
  onSuccessClose () {
    this.setData({ showSuccessModal: false })
  },

  /** 阻止弹窗下页面滚动穿透 */
  noop () {
    return false
  },

}))
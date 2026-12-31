import { goRoutePage } from '../../../utils/route/route.js'
import { formatLabels } from '../../utilsv3/common.js'

// Status 枚举 → flag class(与 Mall/views/activity/list 保持一致)
// 1=进行中 → flag2；2=即将开始 → flag1；3=已结束 → flag3
const STATUS_FLAG_MAP = { 1: 'flag2', 2: 'flag1', 3: 'flag3' }

Component({
  properties: {
    // 单条活动原始数据(由父组件从接口拉取后原样下传,本组件内做归一化)
    item: {
      type: Object,
      value: {},
    },
  },

  data: {
    locationIcon: 'https://i1.mallcoo.cn/sp_mall/89bbhd04-66de-4e43-90bb-acd54b34c32d.png',
    id: '',
    title: '',
    mall: '',
    tags: [],
    selLabels: [],
    flag: '',
    time: '',
    weekday: '',
    address: '',
    image: '',
    joinCount: '0',
    // 价格/积分展示(按官方 PayType 口径归一化)
    // priceType: free=免费 / score=积分 / amount=金额 / mix=混合
    priceType: 'free',
    points: '0', // 积分数值(score/mix 时有效)
    pointsLabel: '积分', // 积分单位(取全局 jifen)
    amount: '0', // 金额数值(amount/mix 时有效)
    path: '',
  },

  observers: {
    'item' (val) {
      if (!val || typeof val !== 'object') return
      this._updateFromItem(val)
    },
  },

  lifetimes: {
    attached () {
      if (this.data.item && typeof this.data.item === 'object') {
        this._updateFromItem(this.data.item)
      }
    },
  },

  methods: {
    // 从 raw item 解析展示字段
    _updateFromItem (item) {
      const mallId = (getApp() && getApp().globalData && getApp().globalData.mallId) || ''
      const id = item.ID || item.Id || ''
      const price = this._parsePrice(item)
      const timeResult = this._parseTime(item)
      this.setData({
        id,
        title: item.Name || '',
        mall: item.ActAddress || item.MallName || item.ShopName || '',
        tags: this._parseTags(item),
        selLabels: this._parseSelTags(item),
        flag: this._parseStatus(item),
        time: timeResult.time,
        weekday: timeResult.weekday,
        address: item.ActAddress || '',
        image: item.HeadImage || item.Photo || item.PhotoUrl || '',
        joinCount: String(item.SignCount || item.JoinCount || item.JoinNum || '0'),
        priceType: price.priceType,
        points: price.points,
        pointsLabel: price.pointsLabel,
        amount: price.amount,
        path: this._buildDetailPath(mallId, id),
      })
    },

    // 解析价格/积分(与官方口径一致: 按 PayType 分流)
    // PayType 0=免费 1=积分(PayBonus) 2=金额(PayAmount) 3=混合(PayBonus+PayAmount)
    // 参考 Mall/views/activity/join/join.js 与 record/detail.js
    _parsePrice (item) {
      const jifen = (getApp() && getApp().globalData && getApp().globalData.jifen) || '积分'
      const hasVal = v => v !== null && v !== undefined
      const bonus = hasVal(item.PayBonus) ? item.PayBonus : (hasVal(item.Bonus) ? item.Bonus : 0)
      const money = hasVal(item.PayAmount) ? item.PayAmount : 0
      const payType = Number(item.PayType || 0)
      switch (payType) {
      case 1:
        return { priceType: 'score', points: String(bonus), pointsLabel: jifen, amount: '0' }
      case 2:
        return { priceType: 'amount', points: '0', pointsLabel: jifen, amount: String(money) }
      case 3:
        return { priceType: 'mix', points: String(bonus), pointsLabel: jifen, amount: String(money) }
      default:
        return { priceType: 'free', points: '0', pointsLabel: jifen, amount: '0' }
      }
    },

    // 解析标签(取接口真实字段 ActLabels,元素为字符串)
    // 规则: 命中特殊前缀(业主/办公/黑金/白金/金卡)的标签显示图标,不参与 3 色循环;
    //       其余普通标签按从左到右的顺序独立做 3 色循环
    _parseTags (item) {
      return formatLabels(item.ActLabels)
    },

    // 解析选择标签(ActSelLabels): 仅做 3 色循环, 不走图标分支
    _parseSelTags (item) {
      if (!item || !Array.isArray(item.ActSelLabels) || item.ActSelLabels.length === 0) return []
      return item.ActSelLabels.map((label, idx) => ({
        text: String(label || '').trim(),
        typeIndex: idx % 3,
      })).filter(item => item.text)
    },

    // 解析状态 flag class
    _parseStatus (item) {
      if (item.flag) return item.flag
      return STATUS_FLAG_MAP[item.Status] || ''
    },

    // 解析时间区间(对齐 views/activity/list 的 buildActCaptionTime 口径)
    // 同一天: time = "2026.08.06 09:00", weekday = "周四"
    // 跨天:   time = "2026.08.06 - 2026.08.31", weekday = ""
    _parseTime (item) {
      // 后端已拼好的文本优先(兼容旧数据)
      if (item.TimeText) return { time: item.TimeText, weekday: '' }
      if (item.ActTime) return { time: item.ActTime, weekday: '' }
      if (item.TimeRange) return { time: item.TimeRange, weekday: '' }
      const start = item.StartTime || item.BeginTime
      const end = item.EndTime
      const startDate = start ? new Date(start) : null
      const endDate = end ? new Date(end) : null
      // 判断同一天
      if (startDate && endDate && !isNaN(startDate.getTime()) && !isNaN(endDate.getTime())) {
        const sameDay = startDate.getFullYear() === endDate.getFullYear() &&
          startDate.getMonth() === endDate.getMonth() && startDate.getDate() === endDate.getDate()
        if (sameDay) {
          const pad = n => String(n).padStart(2, '0')
          const time = `${startDate.getFullYear()}.${pad(startDate.getMonth() + 1)}.${pad(startDate.getDate())} ${pad(startDate.getHours())}:${pad(startDate.getMinutes())}`
          const weekDays = ['周日', '周一', '周二', '周三', '周四', '周五', '周六']
          return { time, weekday: weekDays[startDate.getDay()] }
        }
      }
      // 跨天: 日期范围, 无 weekday
      const startText = this._formatDate(start)
      const endText = this._formatDate(end)
      let range = ''
      if (startText && endText) {
        range = `${startText}-${endText}`
      } else {
        range = startText || endText || ''
      }
      return { time: range, weekday: '' }
    },

    // 格式化为 yyyy.MM.dd(对齐 common.dateFormat 'yyyy.MM.dd')
    _formatDate (str) {
      if (!str) return ''
      const d = new Date(str)
      const pad = n => String(n).padStart(2, '0')
      if (isNaN(d.getTime())) {
        // 无法解析时按字符串兜底: 取日期部分, / 改 .
        return String(str).split(' ')[0].replace(/[/-]/g, '.')
      }
      return `${d.getFullYear()}.${pad(d.getMonth() + 1)}.${pad(d.getDate())}`
    },

    // 拼装活动详情页 path(对齐 views/activity/list 的 href 逻辑)
    // 官方固定跳 activity/detailV2?id={ID}; 不拼 domain, 由 goRoutePage 处理
    _buildDetailPath (mallId, id) {
      if (!mallId || !id) return ''
      return `a/hui/${mallId}/activity/detailV2?id=${id}`
    },

    // 点击卡片跳转详情
    onCardTap () {
      const { path } = this.data
      if (path) {
        goRoutePage(path)
      } else {
        this.triggerEvent('cardtap')
      }
    },

    // 点击"立刻参加"按钮
    onJoinTap () {
      const { id, path } = this.data
      if (path) {
        goRoutePage(path)
        return
      }
      this.triggerEvent('jointap', { id })
    },
  },
})
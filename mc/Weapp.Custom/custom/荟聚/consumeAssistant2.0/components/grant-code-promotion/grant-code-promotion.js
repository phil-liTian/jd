const common = require('../../../../utils/common.js')

Component({
  properties: {
    message: {
      type: Object,
      value: {},
      observer(newVal) {
        if (newVal && newVal.ui && newVal.ui.mcObj && newVal.ui.mcObj.list) {
          this.handleMessageObj(newVal)
        }
      },
    },
    newMessageId: { type: String, value: '' },
  },

  data: {
    // 头部静态 UI 资源（与 activity-display 保持一致）
    iconParking: 'https://i1.mallcoo.cn/sp_mall/81ef6a17-4cee-445c-a543-2d285c637fc4.png',
    iconParkTextImage: 'https://i1.mallcoo.cn/sp_mall/8be3649f-c0c5-4b84-a622-e7ae7731c2b8.png',

    // 口令优惠列表（已映射形态，来源 mcObj.list[]）
    // promotionId <- ID / name <- Name / banner <- Photo / validity <- StartTime + EndTime
    promotions: [
      {
        promotionId: 'mock_gc_1',
        name: '上海荟聚 会员专享口令优惠',
        banner: 'https://i1.mallcoo.cn/sp_mall/85abgb40-9161-4c10-8fb5-da3fc07af212.png',
        validity: '2025.10.17-2026.10.31',
      },
      {
        promotionId: 'mock_gc_2',
        name: 'HOKA 口令立减券',
        banner: 'https://i1.mallcoo.cn/sp_mall/89a2g16f-aa26-4e89-8b43-37e938279674.png',
        validity: '2026.2.1-2027.2.1',
      },
    ],
  },

  methods: {
    handleMessageObj(message) {
      const list = message.ui.mcObj.list || []
      const promotions = list.map(item => ({
        promotionId: item.id,
        name: item.name || '',
        banner: item.Photo || '',
        validity: this.formatValidity(item.startTime, item.endTime),
      }))
      this.setData({ promotions })
    },

    // 'yyyy-MM-dd HH:mm:ss' + 'yyyy-MM-dd HH:mm:ss' -> 'yyyy.M.d-yyyy.M.d'
    formatValidity(startTime, endTime) {
      const toDate = val => {
        if (!val || typeof val !== 'string') return ''
        return val.split(' ')[0].replace(/-/g, '.')
      }
      const start = toDate(startTime)
      const end = toDate(endTime)
      if (start && end) return start + '-' + end
      return start || end || ''
    },

    onReceiveTap(e) {
      const index = e.currentTarget.dataset.index
      const item = this.data.promotions[index]
      common.goRoutePage(`${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/promotion/detail?id=${item.promotionId}`)
    },
  },
})

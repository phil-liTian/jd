const common = require('../../../../utils/common.js')

Component({
  properties: {
    message: {
      type: Object,
      value: {},
      observer(newVal) {
        if (newVal && newVal.ui && newVal.ui.mcObj && newVal.ui.mcObj.promotions) {
          this.handleMessageObj(newVal)
        }
      },
    },
    newMessageId: { type: String, value: '' },
    iconParking: {
      type: String,
      value: 'https://i1.mallcoo.cn/sp_mall/84aai9a2-0d3b-457b-8c83-27d46206be6f.png',
    },
    iconParkTextImage: {
      type: String,
      value: 'https://i1.mallcoo.cn/sp_mall/8ea6i628-53b9-4671-90d2-3b2f85fb5223.png',
    },
  },

  data: {
    // 活动列表（promotionType === '活动'，大图卡片）
    activities: [
      {
        promotionId: 'mock_act_1',
        promotionType: '活动',
        banner: 'https://i1.mallcoo.cn/sp_mall/85abgb40-9161-4c10-8fb5-da3fc07af212.png',
        name: '上海荟聚 会员福利社群招募',
        validity: '2025.10.17-2026.10.31',
        category: '',
        url: '',
      },
      {
        promotionId: 'mock_act_2',
        promotionType: '活动',
        banner: 'https://i1.mallcoo.cn/sp_mall/89a2g16f-aa26-4e89-8b43-37e938279674.png',
        name: 'HOKA会员活动',
        validity: '',
        category: '',
        url: '',
      },
    ],
    // 团购列表（promotionType === '团购'，样式二：产品图+现价+划线价）
    coupons2: [
      {
        promotionId: 'mock_tg_1',
        promotionType: '团购',
        thumbnail: 'https://i1.mallcoo.cn/sp_mall/8aa7g7b9-7bff-4a3e-a1f4-dd72416972d1.png',
        name: '228元儿童教育券包',
        purchasePrice: 9.9,
        crossedPrice: 50.0,
        url: '',
      },
    ],
    // 优惠列表（promotionType === '优惠'，样式三：商品图+标题+有效期）
    coupons3: [
      {
        promotionId: 'mock_yh_1',
        promotionType: '优惠',
        thumbnail: 'https://i1.mallcoo.cn/sp_mall/82abh2e0-6ea3-4c56-933e-f5fcd447b9e8.png',
        name: '京东养车优惠券',
        validity: '2026.2.1 - 2027.2.1',
        url: '',
      },
    ],
  },

  methods: {
    handleMessageObj(message) {
      const promotions = message.ui.mcObj.promotions || []
      // 格式化有效期：yyyy-mm-dd-yyyy-mm-dd -> yyyy.mm.dd-yyyy.mm.dd
      // 仅替换日期内部的 -，保留中间的区间分隔符 -
      const formatValidity = val => (typeof val === 'string' && val ? val.replace(/(\d{4})-(\d{1,2})-(\d{1,2})/g, '$1.$2.$3') : val || '')
      const activities = promotions
        .filter(p => p.promotionType === '活动')
        .map(item => {
          // 处理 memberLimitStr：将中英文逗号统一替换为 /
          if (item.memberLimitStr) {
            item = {
              ...item,
              memberLimitStr: item.memberLimitStr.replace(/，/g, '/').replace(/,/g, '/'),
            }
          }
          return {
            ...item,
            validity: formatValidity(item.validity),
          }
        })
      const coupons2 = promotions.filter(p => p.promotionType === '团购')
      const coupons3 = promotions
        .filter(p => p.promotionType === '优惠')
        .map(item => ({
          ...item,
          validity: formatValidity(item.validity),
        }))
      this.setData({ activities, coupons2, coupons3 })
    },

    onStatusTap(e) {
      const index = e.currentTarget.dataset.index
      const activities = this.data.activities
      const updated = activities.map((item, i) => {
        if (i === index) return { ...item, statusSelected: !item.statusSelected }
        return item
      })
      this.setData({ activities: updated })
    },

    onEnrollTap(e) {
      const index = e.currentTarget.dataset.index
      const item = this.data.activities[index]
      if (item && item.url) {
        common.goRoutePage(item.url)
      } else {
        this.triggerEvent('enrolltap', { index, item })
      }
    },

    onCoupon2Tap(e) {
      const index = e.currentTarget.dataset.index
      const item = this.data.coupons2[index]
      if (item && item.url) {
        common.goRoutePage(item.url)
      }
    },

    onCoupon3Tap(e) {
      const index = e.currentTarget.dataset.index
      const item = this.data.coupons3[index]
      if (item && item.url) {
        common.goRoutePage(item.url)
      }
    },

    onGuideTap() {
      this.triggerEvent('sendMessageEvent', { value: '游逛指南' })
    },
  },
})

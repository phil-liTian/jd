Component({
  options: {
    addGlobalClass: true,
  },
  externalClasses: [
    'ext-price',   // 覆盖积分值/金额等数字样式（gp-points / gp-money）
    'ext-label',   // 覆盖积分单位/元等文案样式（gp-label / gp-unit）
    'ext-plus',    // 覆盖"+"号样式（gp-plus）
  ],
  properties: {
    // 积分商品数据（来自父组件，字段已归一化或原始接口字段均可）
    rawItem: {
      type: Object,
      value: {},
    },
    // 是否显示市场价
    showMarketPrice: {
      type: Boolean,
      value: false,
    },
    // 是否显示VIP标识
    showVipIcon: {
      type: Boolean,
      value: false,
    },
  },

  data: {
    // 纯积分
    isPointsOnly: false,
    // 积分+现金
    isMixed: false,
    // 积分值（格式化后）
    pointsText: '',
    // 现金值（格式化后）
    moneyText: '',
    // 市场价
    marketPriceText: '',
    // 是否VIP价
    isVipPrice: false,
    // 积分单位文案（从 getApp().globalData.jifen 取）
    jifen: '积分',
  },

  observers: {
    'rawItem' (val) {
      if (!val || typeof val !== 'object') return
      this._processPrice(val)
    },
  },

  lifetimes: {
    attached () {
      // 获取全局积分单位文案
      const jifen = getApp()?.globalData?.jifen || '积分'
      this.setData({ jifen })

      if (this.data.rawItem && typeof this.data.rawItem === 'object') {
        this._processPrice(this.data.rawItem)
      }
    },
  },

  methods: {
    /**
     * 处理积分换礼价格展示逻辑
     * 参考 Mall/views/gift/index/index.js 中列表数据处理逻辑
     *
     * 支持字段（优先取归一化字段，其次取原始接口字段）：
     * - payType / PayType: 0=纯积分, 1=积分+现金
     * - points / b / DiscountBonus: 积分值（VIP时取 DiscountBonus）
     * - payMoney / PayMoney / DiscountPayMoney: 现金值（VIP时取 DiscountPayMoney）
     * - isVipPrice / IsVipPrice: 是否VIP价
     * - marketPrice / MarketPrice: 市场价
     */
    _processPrice (item) {
      // 优先取归一化字段，其次原始字段
      const payType = item.payType !== undefined ? item.payType : item.PayType
      const isVipPrice = !!(item.isVipPrice !== undefined ? item.isVipPrice : item.IsVipPrice)
      const marketPrice = item.marketPrice !== undefined ? item.marketPrice : item.MarketPrice

      // 积分值
      let integralRaw
      if (isVipPrice && (item.DiscountBonus !== undefined || item.discountBonus !== undefined)) {
        integralRaw = item.discountBonus !== undefined ? item.discountBonus : item.DiscountBonus
      } else {
        integralRaw = item.points !== undefined ? item.points : item.b
      }

      // 现金值
      let payMoneyRaw
      if (isVipPrice && (item.DiscountPayMoney !== undefined || item.discountPayMoney !== undefined)) {
        payMoneyRaw = item.discountPayMoney !== undefined ? item.discountPayMoney : item.DiscountPayMoney
      } else {
        payMoneyRaw = item.payMoney !== undefined ? item.payMoney : item.PayMoney
      }

      // 格式化数值（千分位）
      const pointsText = this._numSeparateFormat(integralRaw)
      const moneyText = this._numSeparateFormat(payMoneyRaw)
      const marketPriceText = marketPrice ? this._numSeparateFormat(marketPrice) : ''

      // 判断展示模式
      const hasPoints = integralRaw !== undefined && integralRaw !== null && integralRaw !== '' && Number(integralRaw) > 0
      const isPointsOnly = payType === 0 && hasPoints
      const isMixed = payType === 1

      this.setData({
        isPointsOnly,
        isMixed,
        pointsText,
        moneyText,
        marketPriceText,
        isVipPrice: this.properties.showVipIcon && isVipPrice,
      })
    },

    // 千分位格式化（纯字符串实现，兼容所有机型；与 common.wxs toThousands 算法一致）
    _numSeparateFormat (num) {
      if (num === undefined || num === null || num === '') return '0'
      const n = Number(num)
      if (isNaN(n)) return '0'
      if (n === 0) return '0'
      let sym = ''
      let m = n
      if (m < 0) { sym = '-'; m = 0 - m }
      let info = m.toFixed(0).toString().split('.')
      m = info[0]
      let result = ''
      while (m.length > 3) {
        result = ',' + m.slice(-3) + result
        m = m.slice(0, m.length - 3)
      }
      if (m) { result = m + result }
      info[0] = result
      return sym + info.join('.')
    },
  },
})
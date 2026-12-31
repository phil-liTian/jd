/*
 * @Author: JoyCode Agent
 * @Date: 2026-06-05
 * @Description: 会员信息组件
 */
import { getAppConfig } from '../../../../extra/apis/config'
import { getUnreadMessageCount } from '../../../../extra/apis/msg'
import { getConsumeAmonutSum, getMemberRaidersCard, getUserAndMallCard } from '../../../../extra/apis/user/index'
import common from '../../../../utils/common'
import behavior from '../../../../extra/components/commonBehavior.js'

const DEFAULT_TEXT_COLOR = '#333333'
const CURRENT_YEAR = new Date().getFullYear()

Component({
  behaviors: [behavior],
  data: {
    items: [],
    isLogin: false,
    currentScrollLeft: 0,
    showLeftArrow: false,
    showRightArrow: false,
  },

  lifetimes: {
    attached () {
      this._itemWidth = Math.round(156 * wx.getSystemInfoSync().windowWidth / 750)
      this._scrollLeft = 0
      this._clientWidth = 0
      wx.nextTick(() => {
        wx.createSelectorQuery().in(this)
          .select('.scroll-container')
          .boundingClientRect(rect => {
            if (rect) this._clientWidth = rect.width
          })
          .exec()
      })
      this.initData()
    },
  },

  methods: {
    async initData () {
      try {
        const isLogin = common.isLogin()
        const config = await this.loadConfig()
        // 非登录态不请求用户数据，用占位值渲染横滑区，点击触发登录
        const [bonus, msgCount, consume, cardLevel] = isLogin
          ? await this.fetchUserData()
          : ['--', '--', null, null]
        const items = this.buildItems(config, bonus, msgCount, consume, cardLevel)
        const flatCount = items.reduce((n, item) => n + (item.type === 'custom-scroll' ? item.items.length : 1), 0)
        this.setData({ items, isLogin, showRightArrow: flatCount > 0 })
      } catch (e) {
        console.log('%c ===>', 'font-size:20px;color:#f00;', '初始化会员信息组件失败:', e)
      }
    },

    async loadConfig () {
      try {
        const config = await getAppConfig('THUserCenterConfig')
        return config || {}
      } catch (e) {
        console.log('%c ===>', 'font-size:20px;color:#f00;', '获取配置失败:', e)
        return {}
      }
    },

    fetchUserData () {
      if(!common.isLogin()) {
        return
      }
      return Promise.all([
        this.getBonus(),
        this.getMessageCount(),
        this.getConsumeAmount(),
        this.fetchCardLevel(),
      ])
    },

    async fetchCardLevel () {
      if(!common.isLogin()) {
        return
      }
      try {
        const res = await getMemberRaidersCard()
        if (res.m !== 1) return null
        const allLevels = res.d?.MemberCardConfigList || []
        const currentConfigId = res.d?.MenberCardConfigID
        const currentItem = allLevels.find(item => item.ID === currentConfigId)
        return currentItem?.CardLevel ?? null
      } catch (e) {
        console.log('%c ===>', 'font-size:20px;color:#f00;', '获取卡级失败:', e)
        return null
      }
    },

    buildItems (config, bonus, msgCount, consume, cardLevel) {
      const items = []
      const cardLevels = config.cardLevels
      const cardColor = this.getCardColor(null, cardLevels, cardLevel)

      this.addFixedItems(items, bonus, msgCount, consume, cardColor)
      this.addCustomFixedItem(items, config, cardColor)
      this.addScrollItems(items, config, cardColor)

      return items
    },

    addFixedItems (items, bonus, msgCount, consume, cardColor) {
      items.push({
        type: 'fixed',
        key: 'bonus',
        topValue: bonus,
        bottomText: '积分余额',
        textColor: cardColor,
      })

      items.push({
        type: 'fixed',
        key: 'qrcode',
        bottomText: '会员码',
        icon: 'https://i1.mallcoo.cn/sp_mall/7578ke96-986d-42a1-8b0d-6e3016ed8d4d.png',
        textColor: cardColor,
      })

      items.push({
        type: 'fixed',
        key: 'message',
        topValue: msgCount,
        bottomText: '新消息',
        textColor: cardColor,
      })

      items.push({
        type: 'fixed',
        key: 'consume',
        topValue: consume === null ? '--' : `¥${common.numFormat(consume)}`,
        bottomText: '累计消费',
        textColor: cardColor,
      })
    },

    addCustomFixedItem (items, config, cardColor) {
      if (!config.fixedImage && !config.fixedText) return

      items.splice(3, 0, {
        type: 'custom',
        key: 'custom1',
        image: (config.fixedImage || '').split('|')[0],
        bottomText: config.fixedText,
        link: config.fixedLink?.Url || config.fixedLink,
        textColor: cardColor,
      })
    },

    addScrollItems (items, config, cardColor) {
      if (!config.scrollList?.length) return

      const scrollItems = config.scrollList
        .sort((a, b) => a.sort - b.sort)
        .map(item => ({
          image: (item.image || '').split('|')[0],
          bottomText: item.text,
          link: item.link?.Url || item.link,
          textColor: cardColor,
        }))

      items.push({
        type: 'custom-scroll',
        key: 'scrollItems',
        items: scrollItems,
      })
    },

    async getBonus () {
      try {
        const res = await getUserAndMallCard({ MallId: getApp().globalData.mallId })
        const bonus = res.d?.Bonus ?? 0
        return this.formatBonus(bonus)
      } catch (e) {
        console.log('%c ===>', 'font-size:20px;color:#f00;', '获取积分余额失败:', e)
        return 0
      }
    },

    // 与页面 memberCenter 的 Bonus2 逻辑保持一致：超 1w 做 "Xw" 缩写
    formatBonus (bonus) {
      if (bonus > 9999) {
        return bonus > 1000000 ? '100w+' : `${parseInt((bonus / 10000) * 10) / 10}w`
      }
      return bonus
    },

    async getMessageCount () {
      try {
        const res = await getUnreadMessageCount({})
        return res.d?.count ?? 0
      } catch (e) {
        console.log('%c ===>', 'font-size:20px;color:#f00;', '获取未读消息数量失败:', e)
        return 0
      }
    },

    async getConsumeAmount () {
      try {
        const res = await getConsumeAmonutSum({
          MallID: getApp().globalData.mallId,
          UserID: getApp().globalData.userId,
          Year: CURRENT_YEAR,
        })
        return res.d?.ConsumeAmountSum || 0
      } catch (e) {
        console.log('%c ===>', 'font-size:20px;color:#f00;', '获取累计消费金额失败:', e)
        return 0
      }
    },

    getCardColor (cardLevelColors, globalCardLevels, cardLevel) {
      console.log('%c ===>', 'font-size:20px;color:#5c5c;', cardLevelColors, globalCardLevels, cardLevel)
      if (cardLevelColors?.length) {
        const hit = cardLevelColors.find(c => parseInt(c.cardLevel) === parseInt(cardLevel))
        if (hit?.color) return hit.color
      }
      if (globalCardLevels?.length) {
        const hit = globalCardLevels.find(c => parseInt(c.cardLevel) === parseInt(cardLevel))
        console.log('%c ===>', 'font-size:20px;color:#5c5c;', hit)
        if (hit?.textColor) return hit.textColor
      }
      return DEFAULT_TEXT_COLOR
    },

    getItemUrl (key, link) {
      const { domain, mallId } = getApp().globalData
      if (key === 'bonus' || key === 'consume') return `${domain}a/user/${mallId}/point/list`
      if (key === 'message') return `${domain}a/user/${mallId}/Notice/List`
      return link || ''
    },

    handleItemTap (e) {
      const { key, link } = e.currentTarget.dataset
      // 会员码：登录态才打开，非登录态去登录
      if (key === 'qrcode') {
        if (this.data.isLogin) this.selectComponent('#memberQrcode').openQrcode()
        else common.goAuthPage()
        return
      }
      const target = this.getItemUrl(key, link)
      // 非登录态统一走登录，登录后跳到目标页
      if (!this.data.isLogin) {
        common.goAuthPage(target)
        return
      }
      if (target) common.goRoutePage(target)
    },

    handleScroll (e) {
      const { scrollLeft, scrollWidth } = e.detail
      this._scrollLeft = scrollLeft
      const showLeftArrow = scrollLeft >= this._itemWidth
      const showRightArrow = this._clientWidth > 0 && scrollLeft + this._clientWidth < scrollWidth
      this.setData({ showLeftArrow, showRightArrow })
    },

    handleArrowLeft () {
      this._scrollLeft = Math.max(0, this._scrollLeft - this._itemWidth)
      this.setData({ currentScrollLeft: this._scrollLeft })
    },

    handleArrowRight () {
      this._scrollLeft += this._itemWidth
      this.setData({ currentScrollLeft: this._scrollLeft })
    },
  },
})

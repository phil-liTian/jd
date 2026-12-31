import {
  getUserAndMallCard,
  getMemberCardConfig,
  getDynamicMallCard,
  getMallCardUpCondition,
  getAboutToExpireCoupon
} from '../../../apis/user'
import { getUserIdentity } from '../../../apis/userIdentity'
import { MEMBER_QR_GRADIENTS } from '../../../config/homeConstants'
import { isLogin, goRoutePage, numSeparateFormat } from '../../../../utils/common.js'
import { formatNonZeroMoney } from '../../../extraUtils/money'

/* 由卡级配置生成星标数据：当前等级及以下 = 激活态（白色）。
 * levels 为接口返回的等级配置（已按 CardLevel 升序去重），每项 { level, char }。
 * connActive: 当前星与前一星之间的连接线激活态 —— 前一颗星激活即点亮。
 * 星级行超宽进入横向滚动后从容器左缘排列，首星若居中对齐，文字左半会溢出到滚动
 * 起点之外（scroll-view 不支持向左滚回），较长卡级名称被裁掉；文字统一保持居中，
 * 由 measureStarLabels 实测溢出后向星级行两端注入等量 padding 兜住首末星文字，
 * 中间星两侧溢出则由连接线最小宽度吸收。 */
function buildLevelStars (levels, cardLevel) {
  const stars = levels.map(item => ({
    level: item.level,
    char: item.char,
    active: item.level <= cardLevel,
  }))
  stars.forEach((s, i) => {
    s.connActive = i > 0 && stars[i - 1].active
  })
  return stars
}

/* 弹窗底色：卡级专属渐变（Figma「会员等级专用色」），未知等级回退尚级(1) */
function buildQrBgStyle (cardLevel) {
  const tier = MEMBER_QR_GRADIENTS[cardLevel] || MEMBER_QR_GRADIENTS[1]
  return `background: linear-gradient(180deg, ${tier.start} 0%, ${tier.end} 100%)`
}

Component({
  data: {
    visible: false,
    /* 弹窗滚动容器距顶偏移（状态栏 + 导航栏 44px），避免内容被固定头部遮挡 */
    overlayTop: 0,
    /* 会员信息 */
    cardTitle: '',
    levelStars: [],
    /* 星级连接线统一最小宽度（px，取各段按星底文字实测宽度算出的最大值）
     * 0 时连接线回落到样式的 min-width 兜底值 */
    connMinWidth: 0,
    /* 星级行左右 padding（px，按首/末星文字实测溢出量的最大值），保证居中文字
     * 不被滚动容器裁掉 */
    starsPad: 0,
    /* 弹窗底色：卡级专属渐变（MEMBER_QR_GRADIENTS），空值时回落 SCSS 尚级默认 */
    qrBgStyle: '',
    /* 星标图片 */
    starActiveUrl: 'https://i1.mallcoo.cn/sp_mall/8efcrc7b-83f4-4cbf-85e7-b2fa5220ad45.png',
    starInactiveUrl: 'https://i1.mallcoo.cn/sp_mall/88f4r872-c748-49b1-a03b-02a3546df2dd.png',
    /* 卡级配置（接口返回的等级列表，供 buildLevelStars 使用） */
    levels: [],
    /* 当前会员等级 */
    cardLevel: 0,
    /* 券到期提醒 */
    couponText: '',
    /* 升级进度 */
    percent: 0,
    upgradeTip: '',
    /* 二维码 */
    qrCodeUrl: '',
    qrLoading: false,
    /* 二维码自动刷新间隔（秒），0 表示不展示提示 */
    refreshTime: 0,
    /* 距下次自动刷新的剩余秒数 */
    refreshCountdown: 0,
    /* 信息列表 —— 会员卡号 + 认证公寓/企业（接口无企业类型/适用范围字段，保持空不展示） */
    cardNo: '',
    apartmentName: '',
    enterpriseName: '',
    scope: '',
  },

  lifetimes: {
    attached () {
      const { statusBarHeight = 0 } = getApp().globalData || {}
      this.setData({ overlayTop: statusBarHeight + 44 })
    },

    detached () {
      this.clearRefreshTimer()
    },
  },

  pageLifetimes: {
    hide () {
      this.clearRefreshTimer()
    },
  },

  methods: {
    /* 外部调用：打开弹窗，并行拉取各路数据。
     * 无会员号（未登录 / 已登录未开卡）不弹窗，直接跳开卡页，
     * 开卡完成后按当前页 pageUrl 回跳返回。 */
    open () {
      if (!isLogin()) {
        this.gotoOpenCard()
        return
      }
      getUserAndMallCard()
        .then(res => {
          const d = res && res.d
          if (!d || !d.CardNo) {
            this.gotoOpenCard()
            return
          }
          this.setData({ visible: true, qrLoading: true })
          this.applyMemberCard(d)
          this.loadLevels()
          this.loadQrCode()
          this.loadUpgrade()
          this.loadIdentity()
          this.loadCouponCount()
        })
        .catch(() => this.gotoOpenCard())
    },

    /* 跳开卡页（obc，页面内部自行处理登录）：redirectUrl 取宿主页 pageUrl */
    gotoOpenCard () {
      const pages = getCurrentPages()
      const page = pages[pages.length - 1]
      const { domain, mallId } = getApp().globalData
      const redirectUrl = (page && page.pageUrl) || ''
      goRoutePage(`${domain}a/user/${mallId}/obc?redirectUrl=${encodeURIComponent(redirectUrl)}`)
    },

    /* 跳我的礼券页：点击券到期提醒，进入「我的礼券」 */
    goCoupon () {
      const { domain, mallId } = getApp().globalData
      goRoutePage(`${domain}a/coupon/${mallId}`)
    },

    /* 会员卡数据写入：等级、卡名、卡号（open 首响直接复用，不重复请求） */
    applyMemberCard (d) {
      const cardLevel = Number(d.CardLevel) || 0
      this.setData({
        cardTitle: d.CardTitle || '',
        cardNo: d.CardNo || '',
        cardLevel,
        qrBgStyle: buildQrBgStyle(cardLevel),
      }, () => this.updateLevelStars())
    },

    /* 卡级配置：读取全部会员等级名称，按 CardLevel 升序去重 */
    loadLevels () {
      return getMemberCardConfig()
        .then(res => {
          const list = (res && res.d) || []
          const seen = {}
          const levels = list
            .filter(item => item && typeof item.CardLevel === 'number')
            .sort((a, b) => a.CardLevel - b.CardLevel)
            .reduce((acc, item) => {
              if (!seen[item.CardLevel]) {
                seen[item.CardLevel] = true
                acc.push({ level: item.CardLevel, char: item.Title || '' })
              }
              return acc
            }, [])
          this.setData({ levels }, () => this.updateLevelStars())
        })
        .catch(() => {})
    },

    /* levels / cardLevel 任一就绪后重新生成星标 */
    updateLevelStars () {
      const { levels, cardLevel } = this.data
      if (!levels.length) return
      const levelStars = buildLevelStars(levels, cardLevel)
      this.setData({ levelStars, connMinWidth: 0, starsPad: 0 }, () => this.measureStarLabels())
    },

    /* 连接线最小宽度按星底文字实测宽度计算，防止相邻文字重叠。
     * 星底文字 nowrap 且统一居中（两侧溢出）。相邻两颗星的文字溢出量之和 + 文字间距，
     * 扣除星标自身左右 margin（各 3px）后，即为该段连接线所需的最小宽度；所有连接线
     * 统一取各段的最大值，不足样式兜底值 rpx(20) 时沿用兜底。
     * 同时取首星文字左溢出、末星文字右溢出的最大值作为星级行左右 padding：星级行
     * 超宽可横向滚动时，居中文字的溢出半段落入 padding 内，不会被滚动容器裁掉。
     * 设计稿按 393px 宽换算 px，与 scss 的 rpx 函数口径一致。 */
    measureStarLabels () {
      const query = this.createSelectorQuery()
      query.selectAll('.wbc-qr__star-item').boundingClientRect()
      query.selectAll('.wbc-qr__star-lbl').boundingClientRect()
      query.exec(res => {
        const items = (res && res[0]) || []
        const labels = (res && res[1]) || []
        if (items.length < 2 || items.length !== labels.length) return
        const { windowWidth = 393 } = wx.getSystemInfoSync()
        const toPx = design => design * windowWidth / 393
        const baseMin = toPx(20)
        const labelGap = toPx(8)
        const itemMargin = toPx(3) * 2
        let connMinWidth = baseMin
        for (let i = 1; i < items.length; i++) {
          const rightOverflow = Math.max(0, labels[i - 1].right - items[i - 1].right)
          const leftOverflow = Math.max(0, items[i].left - labels[i].left)
          const need = rightOverflow + leftOverflow + labelGap - itemMargin
          connMinWidth = Math.max(connMinWidth, Math.ceil(need))
        }
        const firstLeftOverflow = Math.max(0, items[0].left - labels[0].left)
        const lastRightOverflow = Math.max(0, labels[labels.length - 1].right - items[items.length - 1].right)
        const starsPad = Math.ceil(Math.max(firstLeftOverflow, lastRightOverflow))
        this.setData({ connMinWidth, starsPad })
      })
    },

    /* 动态会员码：二维码 + 按 RefreshTime 定时刷新（单位秒）
     * 标准版 initPageData.getMallCard：接口返回的 QrCode 是码值字符串，
     * 需经 CreateQrCode 服务转为图片 URL，不能直接当 src 用。
     */
    loadQrCode (noCache) {
      return getDynamicMallCard(noCache)
        .then(res => {
          const d = res && res.d
          if (!d) {
            this.setData({ qrLoading: false })
            return
          }
          const { domain, mallId } = getApp().globalData
          let qrCodeUrl = ''
          if (d.QrCode) {
            const code = encodeURIComponent(d.QrCode)
            qrCodeUrl = `${domain}a/home/${mallId}/service/CreateQrCode?code=${code}&w=440&h=440`
          }
          this.setData({
            qrCodeUrl,
            qrLoading: false,
            refreshTime: Number(d.RefreshTime) || 0,
          })
          this.scheduleRefresh(d.RefreshTime)
        })
        .catch(() => {
          this.setData({ qrLoading: false })
        })
    },

    /* 升级条件：消费进度 + 「再消费 X 元升级为 Y」文案
     * V2 接口条件可能在 GradeConditionList（或关系）或 GradeConditionListAnd
     * （且关系，二维数组），合并展开后优先取「财年 / 一年内 / 年度」的按年消费条件，
     * 无按年条件时兜底首条「消费」类条件
     * （与 wbc-center-member-info 的 pickConsumeCondition 同口径）。 */
    loadUpgrade () {
      return getMallCardUpCondition()
        .then(res => {
          const d = res && res.d
          if (!d) return
          const next = d.NextMemberCardName
          const conditions = (d.GradeConditionList || []).concat(...(d.GradeConditionListAnd || []))
          const isConsume = item => /消费/.test((item && item.ConditionTitle) || '')
          const hit = conditions.find(item => isConsume(item) && /财年|一年|年内|年度/.test(item.ConditionTitle)) || conditions.find(isConsume)
          // 已是最高级或无消费类条件：隐藏进度条
          if (!next || !hit) {
            this.setData({ upgradeTip: '', percent: 0 })
            return
          }
          const current = Number(hit.CurrentValue) || 0
          const target = Number(hit.ConditionNumberValue) || 0
          const remain = Math.max(0, target - current)
          const remainText = numSeparateFormat(formatNonZeroMoney(remain))
          const percent = target > 0 ? Math.min(100, Math.round(current / target * 100)) : 0
          this.setData({
            percent,
            upgradeTip: `再消费 ${remainText} 元升级为${next}会员`,
          })
        })
        .catch(() => {})
    },

    /* 办公/公寓身份：认证企业（企业名 company）、适用范围（办公楼名 + 楼层）、认证公寓 */
    loadIdentity () {
      return getUserIdentity()
        .then(identity => {
          const patch = {}
          if (identity.hasOffice && identity.company) {
            patch.enterpriseName = identity.company
            patch.scope = [identity.officeBuildingName, identity.floor]
              .filter(Boolean).join(' ')
          }
          if (identity.hasApartment && Array.isArray(identity.relations) && identity.relations.length) {
            patch.apartmentName = identity.relations[0].apartmentName || ''
          }
          this.setData(patch)
        })
        .catch(() => {})
    },

    /* 读券列表，统计7天内过期的数量
     * GetAboutToExpireCoupon 传 PageType: 2，服务端已按「7天内过期」筛选返回
     * （与 mycoupon 页 GetNotAboutToExpireCoupon 的调用口径对应），
     * 客户端无需再按日期过滤，直接取数量即可。 */
    loadCouponCount () {
      getAboutToExpireCoupon()
        .then(res => {
          const list = (res && res.d) || []
          const count = list.length
          this.setData({
            couponText: count > 0 ? `${count}张券7天内过期` : '',
          })
        })
        .catch(() => {})
    },

    /* 手动刷新（同标准版 getMallCardNew）：点击提示行立即拉取新码，
     * 需绕过接口的 5s 请求缓存；loadQrCode 内会重置自动刷新倒计时；
     * 加载中不重复触发 */
    refreshQr () {
      if (this.data.qrLoading) return
      this.setData({ qrLoading: true })
      this.loadQrCode(true)
    },

    /* 二维码定时刷新：refreshTime 单位秒。
     * 每秒递减倒计时，减到 0 时拉取新码；请求成功后按最新 RefreshTime 重新计时 */
    scheduleRefresh (refreshTime) {
      this.clearRefreshTimer()
      const seconds = Number(refreshTime)
      if (!seconds || seconds <= 0) {
        this.setData({ refreshCountdown: 0 })
        return
      }
      this.setData({ refreshCountdown: seconds })
      this.refreshTimer = setInterval(() => {
        const next = Number(this.data.refreshCountdown) - 1
        if (next > 0) {
          this.setData({ refreshCountdown: next })
          return
        }
        this.setData({ refreshCountdown: seconds })
        this.loadQrCode()
      }, 1000)
    },

    close () {
      this.clearRefreshTimer()
      this.setData({ visible: false })
      this.triggerEvent('close')
    },

    noop () {},

    clearRefreshTimer () {
      if (!this.refreshTimer) return
      clearInterval(this.refreshTimer)
      this.refreshTimer = null
    },
  },
})

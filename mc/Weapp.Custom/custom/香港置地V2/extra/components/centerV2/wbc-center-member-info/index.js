const { formatNonZeroMoney } = require('../../../extraUtils/money')
import commonBehavior from '../../commonBehavior'
import { getUserIdentity, refreshUserIdentity } from '../../../apis/userIdentity'
import { getUserAndMallCard, getMallCardUpCondition } from '../../../apis/user'
import { CENTER_ROUTES, CENTER_TEXTS } from '../../../config/centerConstants'
import { MEMBER_BADGE_IMAGES, MEMBER_TIER_BACKGROUNDS } from '../../../config/homeConstants'

/* 卡级背景图取服务配置 MEMBER_TIER_BACKGROUNDS */

Component({
  behaviors: [commonBehavior],

  data: {
    isLogin: false,
    /* 消费进度：等级标签 + 进度条（可选保级里程碑）+ 状态文案 */
    currentLevel: '',
    currentBadge: '',
    nextLevel: '',
    nextBadge: '',
    percent: 0,
    consumedTip: '',
    progressTip: '',
    progressVisible: false,
    showKeepMilestone: false,
    keepPercent: 0,
    backUrl: CENTER_ROUTES.center,
    memberRaiders: CENTER_ROUTES.memberRaiders,
    /* 卡级背景：未登录用尚级(1) */
    memberBgStyle: '',
  },

  lifetimes: {
    attached () {
      this.load()
    },
  },

  /* 从子页面返回时身份可能已变（刚登录 / 刚完成认证），重新拉一次。
   * refreshUserIdentity 保证同一 tick 内多个组件只触发一次请求。 */
  pageLifetimes: {
    show () {
      this.load(refreshUserIdentity())
    },
  },

  methods: {
    load (identityPromise) {
      return (identityPromise || getUserIdentity())
        .then(identity => {
          if (!identity.isLogin) {
            // CASE3 未登录：用尚级(1) 背景，整区降为用户小卡的登录引导态
            var tier1 = MEMBER_TIER_BACKGROUNDS[1]
            var bgStyle1 = tier1 && tier1.image ? `background-image: url(${tier1.image})` : ''
            this.setData({
              isLogin: false,
              percent: 0,
              consumedTip: '',
              progressTip: '',
              progressVisible: false,
              showKeepMilestone: false,
              keepPercent: 0,
              currentLevel: '',
              currentBadge: '',
              nextLevel: '',
              nextBadge: '',
              memberBgStyle: bgStyle1,
            })
            return null
          }
          this.setData({ isLogin: true })
          const currentLevelPromise = this.loadCurrentLevel()
          return Promise.all([currentLevelPromise, this.loadUpgrade(currentLevelPromise)])
        })
        .catch(() => null)
    },

    /* 当前等级标签。与用户小卡同一个接口，instance 的 isSavePromise 会复用同一次请求 */
    loadCurrentLevel () {
      return getUserAndMallCard()
        .then(res => {
          const d = res && res.d
          if (!d) return
          const cardLevel = Number(d.CardLevel)
          var tier = MEMBER_TIER_BACKGROUNDS[cardLevel] || MEMBER_TIER_BACKGROUNDS[1]
          var bgStyle = ''
          if (tier && tier.image) {
            bgStyle = `background-image: url(${tier.image})`
          }
          this.setData({
            currentLevel: d.CardTitle || '',
            currentBadge: MEMBER_BADGE_IMAGES[cardLevel] || '',
            nextBadge: MEMBER_BADGE_IMAGES[cardLevel + 1] || '',
            memberBgStyle: bgStyle,
          })
          return d
        })
        .catch(() => null)
    },

    /**
     * 消费进度来自升降级条件接口，升级/保级分别取「年度消费」类条件。
     * - 最低级：只按升级目标展示进度
     * - 中间级：按升级目标展示进度，保级目标作为里程碑
     * - 最高级：只按保级目标展示进度
     * 文案优先提示当前更紧急的动作：未保级时先提示保级，已保级后再提示升级/尊享权益。
     */
    loadUpgrade (currentLevelPromise) {
      const conditionPromise = getMallCardUpCondition()
      const cardPromise = currentLevelPromise || Promise.resolve(null)
      return Promise.all([conditionPromise, cardPromise])
        .then(([res, cardData]) => {
          const d = res && res.d
          if (!d) return
          const upgrade = this.pickConsumeCondition(
            this.flattenConditions(d.GradeConditionList)
              .concat(this.flattenConditions(d.GradeConditionListAnd))
          )
          const keep = this.pickConsumeCondition(
            this.flattenConditions(d.GradingGradeConditionList)
              .concat(this.flattenConditions(d.GradingGradeConditionListAnd))
          )
          const hasNextLevel = Boolean(d.NextMemberCardName && upgrade)
          const hasKeepRule = Boolean(keep)
          if (!hasNextLevel && !hasKeepRule) {
            // 没有可量化的年度消费规则时不编数字，整个进度区不展示
            this.setData({
              nextLevel: '',
              percent: 0,
              consumedTip: '',
              progressTip: '',
              progressVisible: false,
              showKeepMilestone: false,
              keepPercent: 0,
            })
            return
          }

          const currentLevel = (cardData && cardData.CardTitle) || this.data.currentLevel
          const isKeepReached = hasKeepRule && (
            typeof d.IsGraded === 'boolean' ? d.IsGraded : keep.current >= keep.total
          )
          const patch = {
            nextLevel: hasNextLevel ? d.NextMemberCardName : '',
            progressVisible: true,
            consumedTip: this.formatConsumedTip(hasNextLevel ? upgrade.current : keep.current),
            showKeepMilestone: hasNextLevel && hasKeepRule,
            keepPercent: 0,
          }

          if (hasNextLevel) {
            patch.percent = upgrade.percent
            if (hasKeepRule) {
              patch.keepPercent = this.calcPercent(keep.total, upgrade.total)
            }
            if (!hasKeepRule || isKeepReached) {
              patch.progressTip = this.formatUpgradeTip(d.NextMemberCardName, upgrade.remaining)
            } else {
              patch.progressTip = this.formatKeepTip(keep.remaining)
            }
            return this.setData(patch)
          }

          patch.percent = keep.percent
          patch.progressTip = isKeepReached
            ? CENTER_TEXTS.topKeepTip.replace('{level}', this.formatMemberName(currentLevel))
            : this.formatKeepTip(keep.remaining)
          this.setData(patch)
        })
        .catch(() => null)
    },

    /* 条件列表可能是一层或两层嵌套（升级且关系为二维数组，保级且关系为一层数组），统一展开 */
    flattenConditions (list) {
      if (!Array.isArray(list)) return []
      return list.reduce((result, item) => (
        Array.isArray(item) ? result.concat(this.flattenConditions(item)) : (item ? result.concat([item]) : result)
      ), [])
    },

    /* 或关系 + 且关系的条件合并后找消费条件，优先取「财年 / 一年内 / 年度」的按年口径
     * （接口会同时返回「今日消费」等短期条件，与按年统计文案不符）；
     * 值不可用时返回 null，不渲染进度文案 */
    pickConsumeCondition (conditions) {
      const isConsume = item => /消费/.test((item && item.ConditionTitle) || '')
      const isAnnual = item => /财年|一年|年内|年度/.test((item && item.ConditionTitle) || '')
      const hit = conditions.find(item => isConsume(item) && isAnnual(item)) || conditions.find(isConsume)
      if (!hit) return null
      const current = Number(hit.CurrentValue)
      const total = Number(hit.ConditionNumberValue)
      if (!Number.isFinite(current) || !Number.isFinite(total) || total <= 0) return null
      return {
        current,
        total,
        remaining: Math.max(0, Number((total - current).toFixed(2))),
        percent: this.calcPercent(current, total),
      }
    },

    calcPercent (current, total) {
      if (!Number.isFinite(Number(current)) || !Number.isFinite(Number(total)) || Number(total) <= 0) return 0
      return Math.max(0, Math.min(100, Number((Number(current) / Number(total) * 100).toFixed(2))))
    },

    formatUpgradeTip (nextLevel, remaining) {
      return CENTER_TEXTS.upgradeTip
        .replace('{amount}', this.formatAmount(remaining))
        .replace('{level}', this.formatLevelName(nextLevel))
    },

    formatKeepTip (remaining) {
      return CENTER_TEXTS.keepTip.replace('{amount}', this.formatAmount(remaining))
    },

    formatConsumedTip (current) {
      return CENTER_TEXTS.consumedTip.replace('{amount}', this.formatAmount(current))
    },

    /* 卡名可能带/不带「会员」后缀，文案统一输出「XX会员权益」 */
    formatMemberName (name) {
      const text = name || ''
      return /会员$/.test(text) ? text : `${text}会员`
    },

    /* 进度文案按产品口径输出「XX等级」 */
    formatLevelName (name) {
      const text = (name || '').replace(/会员$/, '')
      return `${text}等级`
    },

    /* 千分位，设计稿样例「300000」按 300,000 展示 */
    formatAmount (value) {
      const parts = String(formatNonZeroMoney(value)).split('.')
      parts[0] = parts[0].replace(/\B(?=(\d{3})+(?!\d))/g, ',')
      return parts.join('.')
    },

    /* 打开会员码弹窗（用户小卡二维码按钮触发；进度区点击走 gotoPage 跳升降级攻略） */
    openQrcode () {
      const qrcode = this.selectComponent('#memberQrcode')
      if (qrcode) qrcode.open()
    },
  },
})
